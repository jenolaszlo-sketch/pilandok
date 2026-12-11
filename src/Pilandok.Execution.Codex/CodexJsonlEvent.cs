using System.Text.Json;

namespace Pilandok.Execution.Codex;

/// <summary>
/// Observed `codex exec --json` event shapes. Only shapes seen on the wire are
/// modeled; anything else arrives as <see cref="Unknown"/> and is counted, so
/// a CLI schema change can never silently become a false fact.
/// </summary>
public abstract record CodexJsonlEvent
{
    private CodexJsonlEvent()
    {
    }

    /// <summary>First event of a run; carries the durable thread identity.</summary>
    public sealed record ThreadStarted(string ThreadId) : CodexJsonlEvent;

    /// <summary>A model turn began.</summary>
    public sealed record TurnStarted : CodexJsonlEvent
    {
        /// <summary>Gets the singleton turn-started event.</summary>
        public static TurnStarted Instance { get; } = new();

        private TurnStarted()
        {
        }
    }

    /// <summary>
    /// Parsed token usage for one completed turn. Null members are unknown,
    /// never zero-filled: absent or non-numeric usage stays unknown.
    /// </summary>
    public sealed record CodexUsage(long? InputTokens, long? CachedInputTokens, long? OutputTokens);

    /// <summary>
    /// A model turn completed. This is the only event that verifies task
    /// completion: a process exit without one cannot claim success.
    /// </summary>
    public sealed record TurnCompleted(CodexUsage? Usage) : CodexJsonlEvent;

    /// <summary>A transport-level error event.</summary>
    public sealed record ErrorEvent(string Message) : CodexJsonlEvent;

    /// <summary>A turn ended in failure.</summary>
    public sealed record TurnFailed(string Message) : CodexJsonlEvent;

    /// <summary>An event shape this adapter does not model.</summary>
    public sealed record Unknown(string Type, string Raw) : CodexJsonlEvent;

    /// <summary>
    /// A stdout line that is not a well-formed JSONL event (invalid JSON, a
    /// non-object root, or a non-string type). Classified as a protocol
    /// failure by the adapter: it is counted separately and can never yield
    /// success.
    /// </summary>
    public sealed record Malformed(string Raw) : CodexJsonlEvent;

    /// <summary>
    /// Parses one JSONL line. Blank lines return null; malformed lines return
    /// <see cref="Malformed"/>; well-formed but unmodeled shapes return
    /// <see cref="Unknown"/>. This method is total: it never throws on any
    /// input, so a hostile or buggy CLI cannot crash the parser mid-stream.
    /// </summary>
    public static CodexJsonlEvent? TryParse(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(line);
        }
        catch (JsonException)
        {
            return new Malformed(Truncate(line));
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("type", out var kind)
                || kind.ValueKind != JsonValueKind.String)
            {
                return new Malformed(Truncate(line));
            }

            var type = kind.GetString() ?? string.Empty;
            return type switch
            {
                "thread.started" when TryGetString(root, "thread_id", out var id)
                    => new ThreadStarted(id),
                "turn.started" => TurnStarted.Instance,
                "turn.completed" => new TurnCompleted(ParseUsage(root)),
                "error" when TryGetString(root, "message", out var message)
                    => new ErrorEvent(message),
                "turn.failed" when TryGetNestedMessage(root, out var nested)
                    => new TurnFailed(nested),
                _ => new Unknown(type, Truncate(line)),
            };
        }
    }

    private static bool TryGetString(JsonElement element, string name, out string value)
    {
        value = string.Empty;
        if (element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var property)
            && property.ValueKind == JsonValueKind.String)
        {
            value = property.GetString() ?? string.Empty;
            return true;
        }

        return false;
    }

    private static bool TryGetNestedMessage(JsonElement root, out string message)
    {
        message = string.Empty;
        if (root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("error", out var error)
            && error.ValueKind == JsonValueKind.Object)
        {
            return TryGetString(error, "message", out message);
        }

        return false;
    }

    private static CodexUsage? ParseUsage(JsonElement root)
    {
        // Schema tolerance: usage was observed with input_tokens,
        // cached_input_tokens and output_tokens, nested in a "usage" object;
        // flat event-level fields are accepted too. Anything else stays
        // unknown rather than zero-filled. Full CLI schema versions are
        // tracked in docs/codex-protocol-support.md.
        var scope = root;
        if (root.TryGetProperty("usage", out var nested)
            && nested.ValueKind == JsonValueKind.Object)
        {
            scope = nested;
        }

        var input = GetOptionalTokens(scope, "input_tokens");
        var cached = GetOptionalTokens(scope, "cached_input_tokens");
        var output = GetOptionalTokens(scope, "output_tokens");
        return input is null && cached is null && output is null
            ? null
            : new CodexUsage(input, cached, output);
    }

    private static long? GetOptionalTokens(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetInt64(out var number)
        && number >= 0
            ? number
            : null;

    private static string Truncate(string value) =>
        value.Length <= 1_024 ? value : value[..1_024];
}

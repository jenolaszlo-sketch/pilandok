using System.Text.Json;
using System.Text.RegularExpressions;

namespace Pilandok.Architecture.Feasibility;

/// <summary>
/// Deterministic adapter with its own file-backed attempt journal. The journal
/// stands in for the external runtime's records, which is what makes the two
/// restart windows distinguishable: the coordinator's dispatch marker alone
/// never proves that the external side effect started.
/// </summary>
public sealed class FileBackedDeterministicAdapter : IRuntimeAdapter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    private readonly string _journalRoot;
    private readonly IReadOnlyDictionary<string, ObservationOutcome> _behaviour;

    public FileBackedDeterministicAdapter(
        string journalRoot,
        string adapterId,
        string capability,
        IReadOnlyDictionary<string, ObservationOutcome>? behaviour = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(journalRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(adapterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(capability);
        _journalRoot = Path.GetFullPath(journalRoot);
        Directory.CreateDirectory(_journalRoot);
        AdapterId = adapterId;
        Capability = capability;
        _behaviour = behaviour ?? new Dictionary<string, ObservationOutcome>(StringComparer.Ordinal);
    }

    public string AdapterId { get; }

    public string Capability { get; }

    public int StartCalls { get; private set; }

    public async Task<RuntimeStartResult> StartAsync(
        RuntimeStartRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        StartCalls++;

        // The external runtime records that the attempt started *before* the
        // effect completes. That entry is the durable evidence recovery uses.
        await WriteAttemptAsync(
            request.AttemptId,
            ExternalAttemptStatus.InProgress,
            $"attempt accepted by {AdapterId}",
            cancellationToken).ConfigureAwait(false);

        return new RuntimeStartResult(
            true,
            $"{AdapterId}|{request.WorkItemId}|{request.AttemptId}",
            null);
    }

    public async Task<RuntimeObservation> ObserveAsync(
        string handle,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(handle);
        var segments = handle.Split('|', 3);
        var workItemId = segments.Length >= 3 ? segments[1] : string.Empty;
        var attemptId = segments.Length >= 3 ? segments[2] : segments[^1];

        var outcome = _behaviour.TryGetValue(workItemId, out var configured)
            ? configured
            : ObservationOutcome.Succeeded;

        var summary = outcome switch
        {
            ObservationOutcome.Succeeded => "external operation completed",
            ObservationOutcome.Failed => "external operation failed (deterministic fixture)",
            ObservationOutcome.Indeterminate => "external operation outcome could not be established",
            ObservationOutcome.RuntimeDisconnected => "external runtime connection lost",
            _ => "unknown",
        };

        var status = outcome switch
        {
            ObservationOutcome.Succeeded => ExternalAttemptStatus.Succeeded,
            ObservationOutcome.Failed => ExternalAttemptStatus.Failed,
            _ => ExternalAttemptStatus.InProgress,
        };

        await WriteAttemptAsync(attemptId, status, summary, cancellationToken).ConfigureAwait(false);
        return new RuntimeObservation(outcome, summary, "sha256:evidence/v1:" + attemptId);
    }

    public async Task<ExternalAttemptQuery> QueryAttemptAsync(
        string attemptId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attemptId);
        var entry = await ReadAttemptAsync(attemptId, cancellationToken).ConfigureAwait(false);
        return entry is null
            ? new ExternalAttemptQuery(ExternalAttemptStatus.NotStarted, null)
            : new ExternalAttemptQuery(entry.Status, entry.Summary);
    }

    /// <summary>Test control: seed an attempt journal entry without starting.</summary>
    public Task SeedAttemptAsync(
        string attemptId,
        ExternalAttemptStatus status,
        string summary,
        CancellationToken cancellationToken = default) =>
        WriteAttemptAsync(attemptId, status, summary, cancellationToken);

    private string PathFor(string attemptId)
    {
        // Attempt ids contain stage names with '/' and are not file names.
        var digest = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(attemptId)))
            .ToLowerInvariant();
        return Path.Combine(_journalRoot, digest + ".json");
    }

    private async Task WriteAttemptAsync(
        string attemptId,
        ExternalAttemptStatus status,
        string summary,
        CancellationToken cancellationToken)
    {
        var path = PathFor(attemptId);
        var temp = path + ".tmp-" + Guid.NewGuid().ToString("N");
        await using (var stream = new FileStream(
            temp,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            4096,
            FileOptions.Asynchronous))
        {
            await JsonSerializer.SerializeAsync(
                stream,
                new AttemptJournalEntry(attemptId, status, summary),
                SerializerOptions,
                cancellationToken).ConfigureAwait(false);
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        }

        File.Move(temp, path, overwrite: true);
    }

    private async Task<AttemptJournalEntry?> ReadAttemptAsync(
        string attemptId,
        CancellationToken cancellationToken)
    {
        var path = PathFor(attemptId);
        if (!File.Exists(path))
        {
            return null;
        }

        await using var stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete,
            4096,
            FileOptions.Asynchronous);
        return await JsonSerializer
            .DeserializeAsync<AttemptJournalEntry>(stream, SerializerOptions, cancellationToken)
            .ConfigureAwait(false);
    }

    private sealed record AttemptJournalEntry(
        string AttemptId,
        ExternalAttemptStatus Status,
        string Summary);
}

/// <summary>
/// Second, independent adapter implementation. It keeps attempt state in
/// memory instead of a journal, which proves the coordinator depends on the
/// contract and not on one persistence shape. It is deliberately not durable:
/// the recovery scenarios use the file-backed adapter.
/// </summary>
public sealed class InMemoryDeterministicAdapter : IRuntimeAdapter
{
    private readonly Dictionary<string, ExternalAttemptStatus> _attempts = new(StringComparer.Ordinal);
    private readonly IReadOnlyDictionary<string, ObservationOutcome> _behaviour;

    public InMemoryDeterministicAdapter(
        string adapterId,
        string capability,
        IReadOnlyDictionary<string, ObservationOutcome>? behaviour = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(adapterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(capability);
        AdapterId = adapterId;
        Capability = capability;
        _behaviour = behaviour ?? new Dictionary<string, ObservationOutcome>(StringComparer.Ordinal);
    }

    public string AdapterId { get; }

    public string Capability { get; }

    public int StartCalls { get; private set; }

    public Task<RuntimeStartResult> StartAsync(
        RuntimeStartRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        StartCalls++;
        _attempts[request.AttemptId] = ExternalAttemptStatus.InProgress;
        return Task.FromResult(new RuntimeStartResult(
            true,
            $"{AdapterId}|{request.WorkItemId}|{request.AttemptId}",
            null));
    }

    public Task<RuntimeObservation> ObserveAsync(
        string handle,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(handle);
        var segments = handle.Split('|', 3);
        var workItemId = segments.Length >= 3 ? segments[1] : string.Empty;
        var attemptId = segments.Length >= 3 ? segments[2] : segments[^1];

        var outcome = _behaviour.TryGetValue(workItemId, out var configured)
            ? configured
            : ObservationOutcome.Succeeded;

        _attempts[attemptId] = outcome switch
        {
            ObservationOutcome.Succeeded => ExternalAttemptStatus.Succeeded,
            ObservationOutcome.Failed => ExternalAttemptStatus.Failed,
            _ => ExternalAttemptStatus.InProgress,
        };

        return Task.FromResult(new RuntimeObservation(
            outcome,
            outcome == ObservationOutcome.Succeeded
                ? "in-memory external operation completed"
                : "in-memory external operation did not confirm success",
            "sha256:evidence/in-memory:" + attemptId));
    }

    public Task<ExternalAttemptQuery> QueryAttemptAsync(
        string attemptId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attemptId);
        return Task.FromResult(_attempts.TryGetValue(attemptId, out var status)
            ? new ExternalAttemptQuery(status, "in-memory attempt register")
            : new ExternalAttemptQuery(ExternalAttemptStatus.NotStarted, null));
    }
}

/// <summary>
/// Bounded redaction for observation text before it becomes durable evidence.
/// Telemetry and execution records carry classifications, never credentials.
/// </summary>
public static partial class Redaction
{
    [GeneratedRegex(
        @"(?i)(bearer\s+)[A-Za-z0-9._\-]+|(?i)((?:token|password|secret|api[_-]?key)\s*[=:]\s*)[^\s,;]+|(?i)(authorization\s*:\s*)[^\r\n]+",
        RegexOptions.CultureInvariant)]
    private static partial Regex SecretPattern();

    public static string Scrub(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return SecretPattern().Replace(value, match =>
        {
            if (match.Groups[1].Success) return match.Groups[1].Value + "<redacted>";
            if (match.Groups[2].Success) return match.Groups[2].Value + "<redacted>";
            return match.Groups[3].Value + "<redacted>";
        });
    }
}


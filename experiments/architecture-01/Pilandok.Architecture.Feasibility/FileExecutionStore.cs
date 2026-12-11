using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pilandok.Architecture.Feasibility;

/// <summary>
/// Bounded file-backed execution store used only by the feasibility slice.
/// One JSON document per execution, atomic replace via temp file + move, and
/// optimistic concurrency through an explicit expected revision. This is a
/// test persistence implementation, not a production durable store.
/// </summary>
public sealed class FileExecutionStore : IExecutionStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string _root;
    private readonly SemaphoreSlim _writeGate = new(1, 1);

    public FileExecutionStore(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _root = Path.GetFullPath(root);
        Directory.CreateDirectory(_root);
    }

    public static JsonSerializerOptions Options => SerializerOptions;

    public async Task<bool> TryCreateAsync(
        ExecutionRecord record,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);
        await _writeGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var path = PathFor(record.ExecutionId);
            if (File.Exists(path))
            {
                return false;
            }

            foreach (var other in Directory.EnumerateFiles(_root, "*.json"))
            {
                var existing = await ReadAsync(other, cancellationToken).ConfigureAwait(false);
                if (existing is not null &&
                    string.Equals(existing.IdempotencyKey, record.IdempotencyKey, StringComparison.Ordinal))
                {
                    return false;
                }
            }

            await WriteAsync(path, record, cancellationToken).ConfigureAwait(false);
            return true;
        }
        finally
        {
            _writeGate.Release();
        }
    }

    public async Task<ExecutionRecord?> GetAsync(
        string executionId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        return await ReadAsync(PathFor(executionId), cancellationToken).ConfigureAwait(false);
    }

    public async Task<ExecutionRecord?> FindByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        foreach (var file in Directory.EnumerateFiles(_root, "*.json").OrderBy(path => path, StringComparer.Ordinal))
        {
            var record = await ReadAsync(file, cancellationToken).ConfigureAwait(false);
            if (record is not null &&
                string.Equals(record.IdempotencyKey, idempotencyKey, StringComparison.Ordinal))
            {
                return record;
            }
        }

        return null;
    }

    public async Task<IReadOnlyList<ExecutionRecord>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var records = new List<ExecutionRecord>();
        foreach (var file in Directory.EnumerateFiles(_root, "*.json").OrderBy(path => path, StringComparer.Ordinal))
        {
            var record = await ReadAsync(file, cancellationToken).ConfigureAwait(false);
            if (record is not null)
            {
                records.Add(record);
            }
        }

        return records;
    }

    public async Task<ExecutionRecord> UpdateAsync(
        ExecutionRecord record,
        long expectedRevision,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);
        await _writeGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var path = PathFor(record.ExecutionId);
            var current = await ReadAsync(path, cancellationToken).ConfigureAwait(false)
                ?? throw new StoreConcurrencyException(
                    $"Execution '{record.ExecutionId}' no longer exists.");

            if (current.Revision != expectedRevision)
            {
                throw new StoreConcurrencyException(
                    $"Execution '{record.ExecutionId}' moved from revision {expectedRevision} to {current.Revision}.");
            }

            var next = record with
            {
                Revision = expectedRevision + 1,
                UpdatedAt = record.UpdatedAt,
            };
            await WriteAsync(path, next, cancellationToken).ConfigureAwait(false);
            return next;
        }
        finally
        {
            _writeGate.Release();
        }
    }

    private string PathFor(string executionId)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            if (executionId.Contains(invalid, StringComparison.Ordinal))
            {
                throw new ArgumentException("Execution id is not a safe file name.", nameof(executionId));
            }
        }

        return Path.Combine(_root, executionId + ".json");
    }

    private static async Task<ExecutionRecord?> ReadAsync(
        string path,
        CancellationToken cancellationToken)
    {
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
            .DeserializeAsync<ExecutionRecord>(stream, SerializerOptions, cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task WriteAsync(
        string path,
        ExecutionRecord record,
        CancellationToken cancellationToken)
    {
        var temp = path + ".tmp-" + Guid.NewGuid().ToString("N");
        await using (var stream = new FileStream(
            temp,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            4096,
            FileOptions.Asynchronous))
        {
            await JsonSerializer
                .SerializeAsync(stream, record, SerializerOptions, cancellationToken)
                .ConfigureAwait(false);
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        }

        File.Move(temp, path, overwrite: true);
    }
}


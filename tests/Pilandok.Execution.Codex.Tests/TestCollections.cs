using Xunit;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// Deterministic test partitioning for the Codex suite
/// (PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01).
///
/// <para>
/// <b>CodexHostState</b> groups every test class that mutates process-wide
/// state (environment variables, the process current directory) or spawns
/// real child processes against the OS. Tests in one xUnit collection run
/// sequentially, so these classes can no longer observe each other's
/// half-mutated environment or a shifted current directory while running.
/// Everything else (scripted process factories, the fake filesystem,
/// memory-stream readers) keeps running in parallel and is deterministic by
/// construction.
/// </para>
/// <para>
/// The partition is a determinism boundary, not a coverage partition: no test
/// was removed or excluded from mutation qualification. The real-process
/// witnesses remain in the mutation suite and keep their observable
/// contracts, with bounded children so a suite run is fast and does not hold
/// a runner (or a mutation campaign) hostage.
/// </para>
/// </summary>
[CollectionDefinition("CodexHostState")]
public sealed class CodexHostStateCollection
{
    // Definition only; no shared fixture state is required because the
    // collection's purpose is sequential execution of host-state mutators.
}
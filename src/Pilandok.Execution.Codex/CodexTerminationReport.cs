namespace Pilandok.Execution.Codex;

/// <summary>
/// How termination of the direct child process was established. A kill is a
/// request, not a confirmation: exit is "observed" only when the adapter
/// captured it, and an issued kill without an observed exit is unconfirmed.
/// </summary>
public enum CodexProcessTerminationKind
{
    /// <summary>The operation has not reached a terminal outcome yet.</summary>
    Running = 0,

    /// <summary>The adapter observed the child process exit and captured its exit code.</summary>
    ExitObserved = 1,

    /// <summary>A kill was requested but the adapter has not observed the process exit.</summary>
    KillRequestedUnconfirmed = 2,
}

/// <summary>
/// Termination report for one tracked Codex process. Descendant termination
/// is never reported as confirmed: process-tree kill is requested through the
/// OS API but is not verified afterwards on any supported platform.
/// </summary>
/// <param name="Handle">The tracked operation handle.</param>
/// <param name="ProcessTermination">How the direct child's termination was established.</param>
/// <param name="KillRequested">Whether a kill was ever requested for this operation.</param>
/// <param name="DescendantTerminationConfirmed">Always false: descendant termination is unconfirmed.</param>
/// <param name="Note">Human-readable provenance of the confirmation level.</param>
public sealed record CodexTerminationReport(
    ExternalOperationHandle Handle,
    CodexProcessTerminationKind ProcessTermination,
    bool KillRequested,
    bool DescendantTerminationConfirmed,
    string Note);

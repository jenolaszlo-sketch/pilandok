using System.Text.Json.Serialization;
using Pilandok.Planning;
using Pilandok.Execution;

namespace Pilandok.Architecture.Feasibility;

/// <summary>
/// Aggregate lifecycle of one plan execution. Deliberately separate from
/// <see cref="DelegationState"/>: one plan execution contains many delegated
/// work-item attempts, each of which is a Qingniao delegation.
/// </summary>
public enum PlanExecutionState
{
    Created,
    Validated,
    AwaitingAuthorization,
    AwaitingApproval,
    Ready,
    Running,
    Completed,
    Failed,
    Cancelled,
    RecoveryRequired,
    Indeterminate,
}

public enum AuthorizationOutcomeKind
{
    Allowed,
    Denied,
    Unavailable,
}

public enum ApprovalRequirementKind
{
    NotRequired,
    Required,
    Rejected,
}

public enum ObservationOutcome
{
    Succeeded,
    Failed,
    Indeterminate,
    RuntimeDisconnected,
}

public enum ExternalAttemptStatus
{
    Unknown,
    NotStarted,
    InProgress,
    Succeeded,
    Failed,
}

public enum ExecutionStatusKind
{
    Completed,
    Rejected,
    PendingApproval,
    Cancelled,
    Failed,
    Indeterminate,
    RecoveryRequired,
    AlreadyRunning,
}

/// <summary>
/// A work item derived from a Guihua <see cref="PlannedStage"/>. The plan model
/// stays provider-neutral; the required capability is the only execution-side
/// fact the translator adds.
/// </summary>
public sealed record PlanWorkItem(
    string WorkItemId,
    string StageId,
    IReadOnlyList<string> DependsOn,
    string RequiredCapability,
    IReadOnlyList<string> InputArtifacts);

/// <summary>
/// Immutable canonical plan: Guihua's planning stage plan plus the exact
/// revision identity and the translated work items. Modifying any member
/// changes <see cref="Revision"/>, which invalidates prior approvals.
/// </summary>
public sealed record CanonicalPlan(
    string PlanId,
    string Revision,
    PlanningStagePlan StagePlan,
    IReadOnlyList<PlanWorkItem> WorkItems,
    string DefinitionCatalogueVersion);

public sealed record PlanValidationResult(bool IsValid, IReadOnlyList<string> Errors)
{
    public static PlanValidationResult Valid { get; } = new(true, []);
}

/// <summary>One delegated attempt for one work item.</summary>
public sealed record WorkItemExecution(
    string WorkItemId,
    string StageId,
    string RequiredCapability,
    IReadOnlyList<string> InputArtifacts,
    DelegationState State,
    string? AttemptId,
    string? RuntimeHandle,
    int Attempt,
    string? FailureReason,
    string? LastObservationSummary,
    string? LastObservationHash,
    bool SideEffectMayHaveOccurred,
    bool Completed);

public sealed record AuthorizationRecord(
    string WorkItemId,
    int Attempt,
    AuthorizationOutcomeKind Outcome,
    string Reason,
    string? EvidenceReference,
    DateTimeOffset EvaluatedAt);

public sealed record ApprovalRecord(
    string ApprovalId,
    string ExecutionId,
    string PlanRevision,
    string WorkItemId,
    int Attempt,
    string GrantorScope,
    string Decision,
    DateTimeOffset IssuedAt,
    DateTimeOffset? ExpiresAt);

public sealed record ObservationRecord(
    string WorkItemId,
    string? AttemptId,
    ObservationOutcome Outcome,
    string Summary,
    string EvidenceHash,
    bool Refused,
    string? RefusalReason,
    DateTimeOffset ObservedAt);

/// <summary>Durable aggregate record. The only executable truth of the experiment.</summary>
public sealed record ExecutionRecord
{
    public required string ExecutionId { get; init; }
    public required string IdempotencyKey { get; init; }
    public required string PlanId { get; init; }
    public required string PlanRevision { get; init; }
    public required string DefinitionCatalogueVersion { get; init; }
    public required PlanExecutionState State { get; init; }
    public required long Revision { get; init; }
    public required IReadOnlyList<WorkItemExecution> WorkItems { get; init; }
    public required IReadOnlyList<AuthorizationRecord> Authorizations { get; init; }
    public required IReadOnlyList<ApprovalRecord> Approvals { get; init; }
    public required IReadOnlyList<ObservationRecord> Observations { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
    public string? CancelRequestKey { get; init; }
    public string? TerminalReason { get; init; }
    public string? RecoveryNote { get; init; }

    [JsonIgnore]
    public bool IsTerminal => State is
        PlanExecutionState.Completed or PlanExecutionState.Failed or PlanExecutionState.Cancelled;
}

public sealed record ExecutionResult(
    ExecutionStatusKind Status,
    string? ExecutionId,
    PlanExecutionState State,
    IReadOnlyList<string> Diagnostics,
    ExecutionRecord? Record);

public sealed record AuthorizationRequest(
    string ExecutionId,
    string PlanId,
    string PlanRevision,
    string WorkItemId,
    int Attempt,
    string RequiredCapability);

public sealed record AuthorizationOutcome(
    AuthorizationOutcomeKind Kind,
    string Reason,
    string? EvidenceReference);

public sealed record ApprovalRequest(
    string ExecutionId,
    string PlanId,
    string PlanRevision,
    string WorkItemId,
    int Attempt,
    string RequiredCapability);

public sealed record ApprovalRequirement(ApprovalRequirementKind Kind, string Reason);

public sealed record RuntimeStartRequest(
    string ExecutionId,
    string PlanRevision,
    string WorkItemId,
    string AttemptId,
    string RequiredCapability,
    IReadOnlyList<string> InputArtifacts,
    string? AuthorizationEvidenceReference,
    string? ApprovalId);

public sealed record RuntimeStartResult(bool Accepted, string? Handle, string? FailureReason);

public sealed record RuntimeObservation(
    ObservationOutcome Outcome,
    string Summary,
    string? EvidenceHash);

public sealed record ExternalAttemptQuery(ExternalAttemptStatus Status, string? Summary);

public interface IRuntimeAdapter
{
    string AdapterId { get; }

    string Capability { get; }

    Task<RuntimeStartResult> StartAsync(RuntimeStartRequest request, CancellationToken cancellationToken = default);

    Task<RuntimeObservation> ObserveAsync(string handle, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runtime-side inquiry used by recovery. The coordinator cannot infer
    /// whether an external effect occurred from its own marker alone.
    /// </summary>
    Task<ExternalAttemptQuery> QueryAttemptAsync(string attemptId, CancellationToken cancellationToken = default);
}

public interface IAuthorizationProvider
{
    Task<AuthorizationOutcome> AuthorizeAsync(
        AuthorizationRequest request,
        CancellationToken cancellationToken = default);
}

public interface IApprovalAuthority
{
    Task<ApprovalRequirement> EvaluateAsync(
        ApprovalRequest request,
        CancellationToken cancellationToken = default);
}

public interface IExecutionStore
{
    Task<bool> TryCreateAsync(ExecutionRecord record, CancellationToken cancellationToken = default);

    Task<ExecutionRecord?> GetAsync(string executionId, CancellationToken cancellationToken = default);

    Task<ExecutionRecord?> FindByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExecutionRecord>> ListAsync(CancellationToken cancellationToken = default);

    Task<ExecutionRecord> UpdateAsync(
        ExecutionRecord record,
        long expectedRevision,
        CancellationToken cancellationToken = default);
}

public sealed class StoreConcurrencyException(string message) : Exception(message);

public sealed class StaleObservationException(string message) : Exception(message);

public sealed class ApprovalBindingException(string message) : Exception(message);

public sealed class InvalidTransitionException(string message) : Exception(message);


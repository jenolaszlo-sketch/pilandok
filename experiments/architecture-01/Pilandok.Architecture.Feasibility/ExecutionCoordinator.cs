using Pilandok.Execution;

namespace Pilandok.Architecture.Feasibility;

/// <summary>
/// Bounded execution supervisor for the feasibility slice. It owns the
/// aggregate lifecycle and enforces the two gates that the architecture makes
/// non-negotiable: structural admission before any durable execution record,
/// and current authorization plus approval immediately before each dispatch.
/// </summary>
public sealed class ExecutionCoordinator
{
    private readonly IExecutionStore _store;
    private readonly IReadOnlyDictionary<string, IRuntimeAdapter> _adapters;
    private readonly IAuthorizationProvider? _authorization;
    private readonly IApprovalAuthority? _approval;
    private readonly IReadOnlySet<string> _trustedApprovalScopes;
    private readonly TimeProvider _time;

    public ExecutionCoordinator(
        IExecutionStore store,
        IEnumerable<IRuntimeAdapter> adapters,
        IAuthorizationProvider? authorization = null,
        IApprovalAuthority? approval = null,
        IReadOnlySet<string>? trustedApprovalScopes = null,
        TimeProvider? time = null)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(adapters);
        _store = store;
        _adapters = adapters
            .GroupBy(adapter => adapter.Capability, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Single(), StringComparer.Ordinal);
        _authorization = authorization;
        _approval = approval;
        _trustedApprovalScopes = trustedApprovalScopes
            ?? new HashSet<string>(["approver.human"], StringComparer.Ordinal);
        _time = time ?? TimeProvider.System;
    }

    public IReadOnlySet<string> Capabilities =>
        _adapters.Keys.ToHashSet(StringComparer.Ordinal);

    public async Task<ExecutionResult> ExecuteAsync(
        CanonicalPlan plan,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);

        var existing = await _store.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
        {
            if (!string.Equals(existing.PlanRevision, plan.Revision, StringComparison.Ordinal))
            {
                return new ExecutionResult(
                    ExecutionStatusKind.Rejected,
                    existing.ExecutionId,
                    existing.State,
                    ["Idempotency key was already used for a different plan revision."],
                    existing);
            }

            return existing.IsTerminal
                ? Map(existing, [])
                : await DriveWithRetryAsync(existing, cancellationToken).ConfigureAwait(false);
        }

        var catalogue = PlanFixtures.CreateCatalogue();
        var validation = PlanAdmission.Validate(
            plan,
            catalogue,
            new HashSet<string>(StringComparer.Ordinal),
            Capabilities);
        if (!validation.IsValid)
        {
            return new ExecutionResult(
                ExecutionStatusKind.Rejected,
                null,
                PlanExecutionState.Created,
                validation.Errors,
                null);
        }

        var now = _time.GetUtcNow();
        var record = new ExecutionRecord
        {
            ExecutionId = Guid.NewGuid().ToString("N"),
            IdempotencyKey = idempotencyKey,
            PlanId = plan.PlanId,
            PlanRevision = plan.Revision,
            DefinitionCatalogueVersion = plan.DefinitionCatalogueVersion,
            State = PlanExecutionState.Validated,
            Revision = 0,
            WorkItems = PlanAdmission.Order(plan)
                .Select(item => new WorkItemExecution(
                    item.WorkItemId,
                    item.StageId,
                    item.RequiredCapability,
                    item.InputArtifacts,
                    DelegationState.Queued,
                    null,
                    null,
                    0,
                    null,
                    null,
                    null,
                    false,
                    false))
                .ToArray(),
            Authorizations = [],
            Approvals = [],
            Observations = [],
            CreatedAt = now,
            UpdatedAt = now,
        };

        if (!await _store.TryCreateAsync(record, cancellationToken).ConfigureAwait(false))
        {
            var raced = await _store.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken)
                .ConfigureAwait(false);
            return raced is null
                ? new ExecutionResult(
                    ExecutionStatusKind.Rejected,
                    null,
                    PlanExecutionState.Created,
                    ["Execution identity could not be created."],
                    null)
                : await DriveWithRetryAsync(raced, cancellationToken).ConfigureAwait(false);
        }

        return await DriveWithRetryAsync(record, cancellationToken).ConfigureAwait(false);
    }

    public async Task<ExecutionResult> ResumeAsync(
        string executionId,
        CancellationToken cancellationToken = default)
    {
        var record = await _store.GetAsync(executionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Execution '{executionId}' was not found.");
        return record.IsTerminal
            ? Map(record, [])
            : await DriveWithRetryAsync(record, cancellationToken).ConfigureAwait(false);
    }

    public async Task<ExecutionResult> RequestCancelAsync(
        string executionId,
        string cancelKey,
        string reason,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cancelKey);
        var record = await _store.GetAsync(executionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Execution '{executionId}' was not found.");

        if (record.CancelRequestKey is not null)
        {
            if (!string.Equals(record.CancelRequestKey, cancelKey, StringComparison.Ordinal)
                || !string.Equals(record.TerminalReason, reason, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "A different cancellation request already owns this execution.");
            }

            return Map(record, ["Cancel replayed idempotently."]);
        }

        if (record.IsTerminal)
        {
            return Map(record, ["Cancel ignored: execution is already terminal."]);
        }

        var items = record.WorkItems
            .Select(item => item.State == DelegationState.Running
                ? item with { State = DelegationState.Cancelled, FailureReason = "cancellation requested" }
                : item)
            .ToArray();
        var cancelled = await TransitionAsync(
            record with { WorkItems = items, CancelRequestKey = cancelKey },
            PlanExecutionState.Cancelled,
            reason,
            cancellationToken).ConfigureAwait(false);

        return Map(cancelled, ["Cancellation recorded as terminal intent."]);
    }

    public async Task<ExecutionResult> SubmitApprovalAsync(
        string executionId,
        ApprovalRecord approval,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(approval);
        var record = await _store.GetAsync(executionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Execution '{executionId}' was not found.");

        if (record.IsTerminal)
        {
            throw new ApprovalBindingException("A terminal execution cannot accept an approval.");
        }

        if (!string.Equals(approval.ExecutionId, record.ExecutionId, StringComparison.Ordinal))
        {
            throw new ApprovalBindingException("Approval belongs to a different execution.");
        }

        if (!string.Equals(approval.PlanRevision, record.PlanRevision, StringComparison.Ordinal))
        {
            throw new ApprovalBindingException(
                "Approval was issued for a stale plan revision and cannot authorize this execution.");
        }

        var item = record.WorkItems.FirstOrDefault(candidate =>
            string.Equals(candidate.WorkItemId, approval.WorkItemId, StringComparison.Ordinal))
            ?? throw new ApprovalBindingException("Approval references an unknown work item.");

        if (approval.Attempt != item.Attempt + 1)
        {
            throw new ApprovalBindingException(
                "Approval attempt does not match the next dispatch attempt for this work item.");
        }

        if (!_trustedApprovalScopes.Contains(approval.GrantorScope))
        {
            throw new ApprovalBindingException(
                $"Approval grantor scope '{approval.GrantorScope}' is not a trusted approval authority.");
        }

        if (approval.ExpiresAt is { } expiresAt && expiresAt <= _time.GetUtcNow())
        {
            throw new ApprovalBindingException("Approval has expired.");
        }

        if (!string.Equals(approval.Decision, "Approved", StringComparison.Ordinal))
        {
            throw new ApprovalBindingException("Only an approved decision can be submitted.");
        }

        var updated = record with
        {
            Approvals = [.. record.Approvals, approval],
            UpdatedAt = _time.GetUtcNow(),
        };

        if (record.State == PlanExecutionState.AwaitingApproval)
        {
            updated = updated with { State = PlanExecutionState.Ready };
        }

        updated = await _store.UpdateAsync(updated, record.Revision, cancellationToken)
            .ConfigureAwait(false);

        return Map(updated, ["Approval accepted and bound to the current plan revision."]);
    }

    /// <summary>
    /// External observation injection. Duplicate identical observations are
    /// idempotent; late or conflicting observations after a terminal state are
    /// retained as refused evidence and cannot change state.
    /// </summary>
    public async Task<ExecutionResult> RecordObservationAsync(
        string executionId,
        string attemptId,
        RuntimeObservation observation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(observation);
        var record = await _store.GetAsync(executionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Execution '{executionId}' was not found.");

        var pair = record.WorkItems
            .Select((item, position) => (item, position))
            .FirstOrDefault(candidate => string.Equals(candidate.item.AttemptId, attemptId, StringComparison.Ordinal));
        if (pair.item is null)
        {
            throw new StaleObservationException(
                "Observation does not match any attempt of this execution.");
        }

        var (item, position) = (pair.item, pair.position);
        var summary = Redaction.Scrub(observation.Summary);

        var duplicate = record.Observations.Any(existing =>
            string.Equals(existing.AttemptId, attemptId, StringComparison.Ordinal)
            && existing.Outcome == observation.Outcome
            && string.Equals(existing.Summary, summary, StringComparison.Ordinal));
        if (duplicate)
        {
            return Map(record, ["Duplicate observation ignored idempotently."]);
        }

        if (record.IsTerminal || item.State is DelegationState.Completed
            or DelegationState.Failed or DelegationState.Cancelled
            or DelegationState.BudgetExceeded or DelegationState.AuthorityDenied
            or DelegationState.NeedsSupervisor)
        {
            var refused = record with
            {
                Observations = [.. record.Observations, new ObservationRecord(
                    item.WorkItemId,
                    attemptId,
                    observation.Outcome,
                    summary,
                    observation.EvidenceHash ?? "sha256:unavailable",
                    true,
                    "Observation arrived after the attempt or execution was already terminal.",
                    _time.GetUtcNow())],
                UpdatedAt = _time.GetUtcNow(),
            };
            var persisted = await _store.UpdateAsync(refused, record.Revision, cancellationToken)
                .ConfigureAwait(false);
            return Map(persisted, ["Late observation retained as refused evidence."]);
        }

        if (item.State != DelegationState.Running)
        {
            throw new InvalidTransitionException(
                $"Work item '{item.WorkItemId}' is not running and cannot accept an observation.");
        }

        var updatedRecord = await ApplyObservationAsync(
            record,
            item,
            position,
            attemptId,
            observation,
            summary,
            cancellationToken).ConfigureAwait(false);
        return Map(updatedRecord, []);
    }

    /// <summary>
    /// Restart recovery: reconstruct from durable records and ask the runtime
    /// journal what actually happened. A dispatch marker without runtime
    /// evidence is never treated as safe to repeat.
    /// </summary>
    public async Task<IReadOnlyList<ExecutionResult>> RecoverAsync(
        CancellationToken cancellationToken = default)
    {
        var records = await _store.ListAsync(cancellationToken).ConfigureAwait(false);
        var results = new List<ExecutionResult>();
        foreach (var record in records.Where(candidate => !candidate.IsTerminal))
        {
            var current = record;
            var running = current.WorkItems
                .Select((item, position) => (item, position))
                .Where(pair => pair.item.State == DelegationState.Running)
                .ToArray();
            if (running.Length == 0)
            {
                results.Add(Map(current, ["Execution is not in flight; no recovery required."]));
                continue;
            }

            var (item, position) = running[0];
            var adapter = ResolveAdapter(item.RequiredCapability);
            var query = adapter is null || item.AttemptId is null
                ? new ExternalAttemptQuery(ExternalAttemptStatus.Unknown, null)
                : await adapter.QueryAttemptAsync(item.AttemptId, cancellationToken).ConfigureAwait(false);

            switch (query.Status)
            {
                case ExternalAttemptStatus.NotStarted:
                {
                    var reset = item with
                    {
                        State = DelegationState.Queued,
                        AttemptId = null,
                        RuntimeHandle = null,
                        SideEffectMayHaveOccurred = false,
                        FailureReason = "recovered: runtime confirms the attempt never started",
                    };
                    current = await TransitionAsync(
                        ReplaceItem(current, position, reset),
                        PlanExecutionState.Ready,
                        null,
                        cancellationToken).ConfigureAwait(false);
                    current = current with
                    {
                        RecoveryNote = "Runtime journal proves no external effect; safe to re-dispatch.",
                    };
                    current = await _store.UpdateAsync(
                        current with { UpdatedAt = _time.GetUtcNow() },
                        current.Revision,
                        cancellationToken).ConfigureAwait(false);
                    break;
                }

                case ExternalAttemptStatus.Succeeded:
                {
                    var reconciled = item with
                    {
                        State = DelegationState.Completed,
                        Completed = true,
                        LastObservationSummary = query.Summary ?? "reconciled from runtime journal",
                    };
                    current = ReplaceItem(current, position, reconciled);
                    current = current.WorkItems.All(candidate => candidate.Completed)
                        ? await TransitionAsync(
                            current, PlanExecutionState.Completed, null, cancellationToken).ConfigureAwait(false)
                        : await TransitionAsync(
                            current, PlanExecutionState.Ready, null, cancellationToken).ConfigureAwait(false);
                    break;
                }

                case ExternalAttemptStatus.Failed:
                {
                    var failed = item with
                    {
                        State = DelegationState.Failed,
                        FailureReason = query.Summary ?? "reconciled failure from runtime journal",
                    };
                    current = ReplaceItem(current, position, failed);
                    current = await TransitionAsync(
                        current,
                        PlanExecutionState.Failed,
                        "Reconciled failure from the external runtime journal.",
                        cancellationToken).ConfigureAwait(false);
                    break;
                }

                default:
                {
                    current = await TransitionAsync(
                        current,
                        PlanExecutionState.RecoveryRequired,
                        "Coordinator restarted while an external attempt may have started; outcome is indeterminate.",
                        cancellationToken).ConfigureAwait(false);
                    current = current with
                    {
                        RecoveryNote = "Do not re-dispatch. Reconcile with the external runtime before retrying.",
                    };
                    current = await _store.UpdateAsync(
                        current with { UpdatedAt = _time.GetUtcNow() },
                        current.Revision,
                        cancellationToken).ConfigureAwait(false);
                    break;
                }
            }

            results.Add(Map(current, []));
        }

        return results;
    }

    /// <summary>Reconcile an indeterminate execution with an authoritative external outcome.</summary>
    public async Task<ExecutionResult> ReconcileAsync(
        string executionId,
        string attemptId,
        RuntimeObservation observation,
        CancellationToken cancellationToken = default)
    {
        var record = await _store.GetAsync(executionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Execution '{executionId}' was not found.");
        if (record.State is not (PlanExecutionState.RecoveryRequired or PlanExecutionState.Indeterminate))
        {
            throw new InvalidTransitionException(
                $"Execution '{executionId}' is {record.State} and is not awaiting reconciliation.");
        }

        var match = record.WorkItems
            .Select((item, position) => (item, position))
            .FirstOrDefault(candidate => string.Equals(candidate.item.AttemptId, attemptId, StringComparison.Ordinal));
        if (match.item is null)
        {
            throw new StaleObservationException("Reconciliation does not match any attempt.");
        }

        var baseRecord = record with { State = PlanExecutionState.Running };
        var updated = await ApplyObservationAsync(
            baseRecord,
            match.item,
            match.position,
            attemptId,
            observation,
            Redaction.Scrub(observation.Summary),
            cancellationToken).ConfigureAwait(false);
        return Map(updated, ["Reconciled from an authoritative external observation."]);
    }

    /// <summary>
    /// Drives an execution while tolerating optimistic-concurrency loss. A
    /// conflict is resolved by reloading the durable record; the winner's
    /// state is authoritative, so a losing driver never re-dispatches a
    /// work item that already has an in-flight attempt.
    /// </summary>
    private async Task<ExecutionResult> DriveWithRetryAsync(
        ExecutionRecord record,
        CancellationToken cancellationToken)
    {
        const int MaxAttempts = 12;
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            try
            {
                return await DriveAsync(record, cancellationToken).ConfigureAwait(false);
            }
            catch (StoreConcurrencyException)
            {
                record = await _store.GetAsync(record.ExecutionId, cancellationToken)
                        .ConfigureAwait(false)
                    ?? throw new StoreConcurrencyException(
                        $"Execution '{record.ExecutionId}' disappeared during contention.");
            }
        }

        throw new StoreConcurrencyException(
            $"Execution '{record.ExecutionId}' did not reach a stable state after {MaxAttempts} conflicts.");
    }

    private async Task<ExecutionResult> DriveAsync(
        ExecutionRecord record,
        CancellationToken cancellationToken)
    {
        for (var position = 0; position < record.WorkItems.Count; position++)
        {
            var current = record.WorkItems[position];
            if (current.Completed)
            {
                continue;
            }

            if (current.State is DelegationState.Failed or DelegationState.Cancelled
                or DelegationState.BudgetExceeded or DelegationState.AuthorityDenied
                or DelegationState.NeedsSupervisor)
            {
                return Map(await TransitionAsync(
                    record,
                    PlanExecutionState.Failed,
                    $"Work item '{current.WorkItemId}' is {current.State}.",
                    cancellationToken).ConfigureAwait(false), []);
            }

            if (current.State == DelegationState.Running)
            {
                return Map(record, ["Execution already has an in-flight attempt; no second dispatch."]);
            }

            if (_authorization is not null)
            {
                record = await TransitionAsync(
                    record,
                    PlanExecutionState.AwaitingAuthorization,
                    null,
                    cancellationToken).ConfigureAwait(false);

                var decision = await _authorization.AuthorizeAsync(
                    new AuthorizationRequest(
                        record.ExecutionId,
                        record.PlanId,
                        record.PlanRevision,
                        current.WorkItemId,
                        current.Attempt + 1,
                        current.RequiredCapability),
                    cancellationToken).ConfigureAwait(false);

                record = record with
                {
                    Authorizations = [.. record.Authorizations, new AuthorizationRecord(
                        current.WorkItemId,
                        current.Attempt + 1,
                        decision.Kind,
                        decision.Reason,
                        decision.EvidenceReference,
                        _time.GetUtcNow())],
                };
                record = await _store.UpdateAsync(record with { UpdatedAt = _time.GetUtcNow() }, record.Revision, cancellationToken)
                    .ConfigureAwait(false);

                if (decision.Kind != AuthorizationOutcomeKind.Allowed)
                {
                    var denied = current with
                    {
                        State = DelegationState.AuthorityDenied,
                        FailureReason = decision.Reason,
                    };
                    record = ReplaceItem(record, position, denied);
                    return Map(await TransitionAsync(
                        record,
                        PlanExecutionState.Failed,
                        $"Authorization {decision.Kind}: {decision.Reason}",
                        cancellationToken).ConfigureAwait(false), []);
                }

                record = await TransitionAsync(
                    record, PlanExecutionState.Ready, null, cancellationToken).ConfigureAwait(false);
            }

            if (_approval is not null)
            {
                var requirement = await _approval.EvaluateAsync(
                    new ApprovalRequest(
                        record.ExecutionId,
                        record.PlanId,
                        record.PlanRevision,
                        current.WorkItemId,
                        current.Attempt + 1,
                        current.RequiredCapability),
                    cancellationToken).ConfigureAwait(false);

                if (requirement.Kind == ApprovalRequirementKind.Rejected)
                {
                    return Map(await TransitionAsync(
                        record,
                        PlanExecutionState.Failed,
                        $"Approval rejected: {requirement.Reason}",
                        cancellationToken).ConfigureAwait(false), []);
                }

                if (requirement.Kind == ApprovalRequirementKind.Required)
                {
                    record = await TransitionAsync(
                        record,
                        PlanExecutionState.AwaitingApproval,
                        null,
                        cancellationToken).ConfigureAwait(false);

                    var approval = FindValidApproval(record, current);
                    if (approval is null)
                    {
                        return Map(record, [$"Approval required: {requirement.Reason}"]);
                    }

                    record = await TransitionAsync(
                        record, PlanExecutionState.Ready, null, cancellationToken).ConfigureAwait(false);
                }
            }

            // Dispatch is only legal from Ready. Re-entering from Running means a
            // previous attempt finished and another work item can now be tried.
            if (record.State != PlanExecutionState.Ready)
            {
                record = await TransitionAsync(
                    record, PlanExecutionState.Ready, null, cancellationToken).ConfigureAwait(false);
            }

            var adapter = ResolveAdapter(current.RequiredCapability);
            if (adapter is null)
            {
                record = ReplaceItem(record, position, current with
                {
                    State = DelegationState.Failed,
                    FailureReason = "no runtime adapter advertises the required capability",
                });
                return Map(await TransitionAsync(
                    record,
                    PlanExecutionState.Failed,
                    $"Required capability '{current.RequiredCapability}' is no longer available.",
                    cancellationToken).ConfigureAwait(false), []);
            }

            var attempt = current.Attempt + 1;
            var attemptId = $"{record.ExecutionId}:{current.WorkItemId}:{attempt}:{Guid.NewGuid():N}";
            var dispatched = current with
            {
                State = DelegationState.Running,
                Attempt = attempt,
                AttemptId = attemptId,
                FailureReason = null,
            };
            record = await TransitionAsync(
                ReplaceItem(record, position, dispatched),
                PlanExecutionState.Running,
                null,
                cancellationToken).ConfigureAwait(false);

            var start = await adapter.StartAsync(
                new RuntimeStartRequest(
                    record.ExecutionId,
                    record.PlanRevision,
                    current.WorkItemId,
                    attemptId,
                    current.RequiredCapability,
                    current.InputArtifacts,
                    record.Authorizations.LastOrDefault()?.EvidenceReference,
                    record.Approvals.LastOrDefault()?.ApprovalId),
                cancellationToken).ConfigureAwait(false);

            if (!start.Accepted || start.Handle is null)
            {
                record = ReplaceItem(record, position, dispatched with
                {
                    State = DelegationState.Failed,
                    FailureReason = start.FailureReason ?? "runtime refused the start",
                });
                return Map(await TransitionAsync(
                    record,
                    PlanExecutionState.Failed,
                    start.FailureReason ?? "Runtime refused the start before any effect.",
                    cancellationToken).ConfigureAwait(false), []);
            }

            record = await _store.UpdateAsync(
                ReplaceItem(record, position, dispatched with
                {
                    RuntimeHandle = start.Handle,
                    SideEffectMayHaveOccurred = true,
                }) with { UpdatedAt = _time.GetUtcNow() },
                record.Revision,
                cancellationToken).ConfigureAwait(false);

            var observation = await adapter.ObserveAsync(start.Handle, cancellationToken).ConfigureAwait(false);
            record = await ApplyObservationAsync(
                record,
                record.WorkItems[position],
                position,
                attemptId,
                observation,
                Redaction.Scrub(observation.Summary),
                cancellationToken).ConfigureAwait(false);

            if (record.State is PlanExecutionState.Failed
                or PlanExecutionState.Indeterminate
                or PlanExecutionState.RecoveryRequired)
            {
                return Map(record, []);
            }
        }

        record = await TransitionAsync(
            record, PlanExecutionState.Completed, null, cancellationToken).ConfigureAwait(false);
        return Map(record, []);
    }

    private async Task<ExecutionRecord> ApplyObservationAsync(
        ExecutionRecord record,
        WorkItemExecution item,
        int position,
        string attemptId,
        RuntimeObservation observation,
        string summary,
        CancellationToken cancellationToken)
    {
        var observationRecord = new ObservationRecord(
            item.WorkItemId,
            attemptId,
            observation.Outcome,
            summary,
            observation.EvidenceHash ?? "sha256:unavailable",
            false,
            null,
            _time.GetUtcNow());

        var next = observation.Outcome switch
        {
            ObservationOutcome.Succeeded => item with
            {
                State = DelegationState.Completed,
                Completed = true,
                LastObservationSummary = summary,
                LastObservationHash = observation.EvidenceHash,
            },
            ObservationOutcome.Failed => item with
            {
                State = DelegationState.Failed,
                FailureReason = summary,
                LastObservationSummary = summary,
            },
            ObservationOutcome.Indeterminate => item with
            {
                State = DelegationState.NeedsSupervisor,
                FailureReason = summary,
                LastObservationSummary = summary,
            },
            _ => item with
            {
                State = DelegationState.NeedsSupervisor,
                FailureReason = summary,
                LastObservationSummary = summary,
            },
        };

        record = ReplaceItem(record, position, next) with
        {
            Observations = [.. record.Observations, observationRecord],
            UpdatedAt = _time.GetUtcNow(),
        };

        var aggregate = observation.Outcome switch
        {
            ObservationOutcome.Succeeded => next.Completed && record.WorkItems.All(candidate => candidate.Completed)
                ? PlanExecutionState.Completed
                : PlanExecutionState.Running,
            ObservationOutcome.Failed => PlanExecutionState.Failed,
            ObservationOutcome.Indeterminate => PlanExecutionState.Indeterminate,
            _ => PlanExecutionState.RecoveryRequired,
        };

        var reason = observation.Outcome switch
        {
            ObservationOutcome.Failed => summary,
            ObservationOutcome.Indeterminate => "External outcome is indeterminate; recovery and reconciliation required.",
            ObservationOutcome.RuntimeDisconnected => "External runtime disconnected; recovery and reconciliation required.",
            _ => null,
        };

        return await TransitionAsync(record, aggregate, reason, cancellationToken).ConfigureAwait(false);
    }

    private ApprovalRecord? FindValidApproval(ExecutionRecord record, WorkItemExecution item)
    {
        var now = _time.GetUtcNow();
        return record.Approvals.LastOrDefault(approval =>
            string.Equals(approval.PlanRevision, record.PlanRevision, StringComparison.Ordinal)
            && string.Equals(approval.WorkItemId, item.WorkItemId, StringComparison.Ordinal)
            && approval.Attempt == item.Attempt + 1
            && _trustedApprovalScopes.Contains(approval.GrantorScope)
            && string.Equals(approval.Decision, "Approved", StringComparison.Ordinal)
            && (approval.ExpiresAt is null || approval.ExpiresAt > now));
    }

    private IRuntimeAdapter? ResolveAdapter(string capability) =>
        _adapters.TryGetValue(capability, out var adapter) ? adapter : null;

    private async Task<ExecutionRecord> TransitionAsync(
        ExecutionRecord record,
        PlanExecutionState next,
        string? reason,
        CancellationToken cancellationToken)
    {
        if (record.State == next && reason is null)
        {
            return await _store.UpdateAsync(record with { UpdatedAt = _time.GetUtcNow() }, record.Revision, cancellationToken)
                .ConfigureAwait(false);
        }

        PlanExecutionStateMachine.Ensure(record.State, next, record.ExecutionId);
        var updated = record with
        {
            State = next,
            TerminalReason = reason ?? record.TerminalReason,
            UpdatedAt = _time.GetUtcNow(),
        };
        return await _store.UpdateAsync(updated, record.Revision, cancellationToken).ConfigureAwait(false);
    }

    private static ExecutionRecord ReplaceItem(
        ExecutionRecord record,
        int position,
        WorkItemExecution item)
    {
        var items = record.WorkItems.ToArray();
        items[position] = item;
        return record with { WorkItems = items };
    }

    private static ExecutionResult Map(ExecutionRecord record, IReadOnlyList<string> diagnostics)
    {
        var status = record.State switch
        {
            PlanExecutionState.Completed => ExecutionStatusKind.Completed,
            PlanExecutionState.Cancelled => ExecutionStatusKind.Cancelled,
            PlanExecutionState.Failed => ExecutionStatusKind.Failed,
            PlanExecutionState.Indeterminate => ExecutionStatusKind.Indeterminate,
            PlanExecutionState.RecoveryRequired => ExecutionStatusKind.RecoveryRequired,
            PlanExecutionState.AwaitingApproval => ExecutionStatusKind.PendingApproval,
            _ => ExecutionStatusKind.AlreadyRunning,
        };
        return new ExecutionResult(status, record.ExecutionId, record.State, diagnostics, record);
    }
}




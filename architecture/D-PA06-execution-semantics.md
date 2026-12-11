# D-PA06 — Execution semantics (what the code actually guarantees)

Three engines exist. None of them, alone, is the platform.

## Guihua — planning

| Property | Mechanism | Evidence |
| --- | --- | --- |
| Plans are data, not code | `PlanningStagePlan` records | `PlanningStagePlan.cs` |
| Admission is deterministic | `PlanningStageValidator.Validate` | kind flow, acyclicity, revisions, catalogue version |
| Catalogue is versioned | `PlanningStageCatalogue.Version = sha256:planning-stages/v1:` | `PlanningStageCatalogue` record |
| Loop is budgeted | iterations, mutations, structural iterations, model calls, tokens | `PlanningLoopBudget` |
| Checkpoints exist | `PlanningCheckpoint`, `PlanningLoopOutcome` | `PlanningLoopContracts.cs` |
| Artifacts are content-addressed | `CanonicalJsonContentHash` v2 | `CanonicalJsonContentHash.cs` |
| Persistence is single-writer | content store + mutable index | archaeology, `FileSystemArtifactRepository` |

Known Guihua defects (from source archaeology, not inferred):

1. `PlanningLoop.RunSingleAsync` executes `ProduceStagesAsync` before the
   `Finish` case rejects `ProduceStages`, so a `Finish` decision carrying stages
   publishes artifacts and then fails.
2. `AcceptanceCriteria` is declared and never read.
3. `PlanningBinding.Capability` is rendered into prompt text but never enforced.
4. `ArtifactStatus.Approved/Rejected` exist but the catalogue always writes
   `Validated`.
5. Staleness (`InvalidateAsync`/`RevalidateAsync`) is implemented but never
   called by the loop.
6. `MaxTotalTokens` cannot trigger with the shipped Zhinu host (`ReportedTokens`
   is always null).

## Qingniao — delegation execution

| Property | Mechanism | Evidence |
| --- | --- | --- |
| Nine-state lifecycle | `DelegationState` | `DelegationContracts.cs:198` |
| Terminal immutability | `DelegationLifecycle.IsTerminal` | six terminal states |
| Revision monotonicity | `ValidateProgress` | same-revision immutability |
| Provider start is fail-closed | mandatory `IProviderStartAuthorizer` | `InMemoryDelegationCoordinator.cs:1126-1186` |
| Admission is optional | defaults to admit-all | `DelegationRuntime.cs:27-31` |
| Authority preflight is conditional | only when grant/authority present | coordinator `:294-305` |
| Approval is checkpoint-scoped | `Approve` + captured handle | coordinator `:859-953` |
| Direct resume is refused | throws | coordinator `:628-632` |
| Cancellation is durable intent | key + reason replay | `CancelAsync` |
| Late results are fenced | reserved revision | `ReconcileProviderReturnAsync` |
| Durable recovery is absent | 256-entry process-local store | `DelegationExecutionStore.cs:110` |

Semantic consequence: Qingniao guarantees **at-most-once dispatch per revision
under one process**, and **fail-closed start**, but it does not guarantee
survival across process death. That is exactly the Zhinu gap.

## Zhinu — durable substrate (read-only Mamag source)

| Property | Guarantee | Source |
| --- | --- | --- |
| Step execution | effectively-once (lease + generation) | `docs/semantics.md` |
| Delegate calls | at-least-once | `docs/semantics.md` |
| Signals | exactly-once | `docs/semantics.md` |
| Lease safety | fencing tokens, atomic cutover | `StateMachines.cs`, semantics |
| Waiting | parked waits, resume by generation | semantics |
| External operations | handles + semantic fingerprint | semantics |
| Approval | durable checkpoint, re-evaluated | `docs/workflow-authorization.md` |
| External effects | **no silent exactly-once** | semantics |

## Composition semantics (the platform claim)

The platform may claim, and only claim:

- one canonical plan revision per execution identity;
- at-most-once dispatch per attempt within one coordinator process;
- fail-closed authorization at the point of start;
- durable recovery **when and only when** a durable substrate (Zhinu) backs the
  coordinator;
- reconciliation, not exactly-once, for external effects.

The platform may **not** claim:

- exactly-once external effects;
- that an approval token is a capability;
- that a path check is an OS sandbox;
- that an in-memory coordinator survives restart.

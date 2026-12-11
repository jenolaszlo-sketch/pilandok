# D-PA08 — Canonical plan model

## Design rule

The platform does **not** invent a second plan model. It reuses Guihua's
`PlanningStagePlan` verbatim and adds only execution-side facts in a wrapper.
This avoids the classic failure where planner and executor drift.

## Identity

| Identity | Definition | Lifetime |
| --- | --- | --- |
| `PlanId` | host-assigned objective identity | stable across revisions |
| `Revision` | `sha256:plan/v1:` + canonical hash of the stage plan | changes on any content edit |
| `ExecutionId` | durable execution identity | one per admitted revision execution |
| `WorkItemId` | the stage instance name (`kind/name`) | stable within a revision |
| `AttemptId` | `execution:workitem:attempt:nonce` | one per dispatch |
| `IdempotencyKey` | caller-supplied submission identity | one execution per key |
| `ApprovalId` | approval identity | bound to execution + revision + item + attempt |

Rule: **revision change invalidates every approval and every prior execution
binding.** A new revision is a new execution; it is never an in-place edit.

## Versioning

- Definition catalogue: `sha256:planning-stages/v1:<hash>`; a plan records the
  catalogue version it was built against and is rejected if it differs.
- Input artifacts: pinned as `kind/name@revision`; unknown revisions are
  rejected by `PlanningStageValidator`.
- Plan revision: content hash of the stage plan; verified at admission.
- Contract version: `plan/v1` in the revision prefix; a future incompatible
  change must use `plan/v2`, never reuse `v1`.

## Dependencies

- `DependsOn` is a list of upstream **instance names** (full identities).
- The graph must be acyclic; `PlanningStageValidator.Order` returns empty on a
  cycle and admission rejects it.
- Execution order is the deterministic topological order; ties resolve by the
  validator's queue order.
- A work item may start only when all `DependsOn` items are `Completed`.

## Bindings

Each work item binds:

| Binding | Meaning |
| --- | --- |
| `StageId` | catalogue definition to execute |
| `RequiredCapability` | adapter capability needed at dispatch |
| `InputArtifacts` | pinned revisions consumed |
| `Workspace` | host-approved candidate directory |
| `Authority` | requested authority scope (optional) |
| `Approval` | approval binding when required |

## Capabilities

- The coordinator advertises a set of capabilities, one per registered adapter.
- A plan requiring an unadvertised capability is rejected at admission (S03).
- Capability is re-checked at dispatch; an adapter that disappeared fails the
  item closed (no implicit provider selection).

## Preconditions

An item may be dispatched only if all hold:

1. plan revision equals the execution's recorded revision;
2. all dependencies completed;
3. no attempt is currently in flight for the item;
4. authorization (when configured) returned `Allowed` for this attempt;
5. approval (when required) is bound to execution, revision, item, attempt,
   trusted grantor, and unexpired;
6. an adapter advertising the capability exists;
7. the item is not terminal.

## Completion

- A work item completes only on an authoritative observation of success.
- Completion is recorded with evidence hash, summary, attempt id, and timestamp.
- The execution completes when every work item is completed; a single failure
  or indeterminate outcome prevents completion.
- A late observation after completion is retained as **refused** evidence and
  cannot reopen the execution (S14).

## Approval

Approval is a record, not a token:

```text
ApprovalRecord {
  ApprovalId, ExecutionId, PlanRevision, WorkItemId, Attempt,
  GrantorScope, Decision, IssuedAt, ExpiresAt?
}
```

Acceptance requires: matching execution, matching revision, known work item,
attempt equal to the next attempt, trusted grantor, unexpired, decision
`Approved`. Any mismatch is an `ApprovalBindingException` (S07, S08).

## Failure

| Failure | Effect |
| --- | --- |
| admission failure | no execution record |
| authorization denied/unavailable | item `AuthorityDenied`, execution `Failed` |
| runtime start refused | item `Failed`, execution `Failed` |
| observation failed | item `Failed`, execution `Failed` |
| observation indeterminate | item `NeedsSupervisor`, execution `Indeterminate` |
| runtime disconnected | execution `RecoveryRequired` |
| recovery uncertainty | execution `RecoveryRequired`, no re-dispatch |

## Cancellation

- A cancellation request carries a `CancelRequestKey` and a reason.
- First request terminalizes the execution and marks running items cancelled.
- Same key + same reason replays idempotently.
- Same key + different reason is refused.
- Cancellation after terminal is ignored, not applied.
- Cancellation before dispatch produces zero side effects (S15).

## Constraints

- `MaxAttempts` per definition bounds retries; retries are same-generation.
- Budgets bound worker calls, retries, iterations, mutations, tokens.
- Concurrency: optimistic revision on every durable write; a losing writer
  reloads and never re-dispatches an in-flight item (S10).
- Durability: the store must be atomic per record and single-writer per
  execution; the experiment's file store is explicitly not production-grade.

## Mapping to real code

| Model element | Real type |
| --- | --- |
| stage plan | `Penghou.Guihua.PlanningStagePlan` |
| stage definition | `Penghou.Guihua.PlanningStageDefinition` |
| catalogue | `Penghou.Guihua.PlanningStageCatalogue` |
| admission | `Penghou.Guihua.PlanningStageValidator` |
| revision hash | `Penghou.Guihua.CanonicalJsonContentHash` |
| lifecycle | `Penghou.Qingniao.DelegationState` / `DelegationLifecycle` |
| work-item execution | slice `WorkItemExecution` |
| approval | slice `ApprovalRecord` |

The slice's `CanonicalPlan` and `PlanWorkItem` are **translation types**, not a
competing plan model: `CanonicalPlan.StagePlan` *is* the Guihua plan.

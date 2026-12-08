# D-PA11 — Lifecycle state machine

## States

| State | Meaning | Terminal |
| --- | --- | --- |
| `Created` | plan received, not admitted | no |
| `Validated` | admission passed, no durable execution yet | no |
| `AwaitingAuthorization` | waiting for a per-attempt authority decision | no |
| `AwaitingApproval` | waiting for a bound human/system approval | no |
| `Ready` | dispatchable, gates satisfied | no |
| `Running` | at least one attempt started | no |
| `Completed` | all work items completed | yes |
| `Failed` | terminal failure | yes |
| `Cancelled` | durable cancellation intent | yes |
| `RecoveryRequired` | outcome uncertain; reconciliation needed | no |
| `Indeterminate` | external outcome unknown | no |

`Created` and `Validated` are pre-persistence/at-persistence states. The
experiment persists the record already in `Validated`; `Created` is the
in-memory return state for a rejected submission.

## Transitions

Legend for `Actor`: `H` host, `C` coordinator, `X` external runtime, `T` time.

| From -> To | Trigger | Precondition | Actor | Persisted before side effect | Side effects | On failure | Observable |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Created -> Validated | submit | deterministic admission passes | C | yes (record create) | none | stays Created, returns diagnostics | `validated` |
| Validated -> Ready | drive | no auth, no approval required | C | yes | none | terminal Failed | `ready` |
| Validated -> AwaitingAuthorization | drive | auth provider configured | C | yes | none | Failed | `authorization_pending` |
| Validated -> AwaitingApproval | drive | approval authority says Required | C | yes | none | Failed | `approval_pending` |
| Validated -> Failed | drive | no adapter for capability | C | yes | none | n/a | `failed` |
| Validated -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| AwaitingAuthorization -> Ready | decision Allowed | decision is explicit `Allowed` | C | yes | none | Failed | `ready` |
| AwaitingAuthorization -> AwaitingApproval | decision Allowed | approval required | C | yes | none | Failed | `approval_pending` |
| AwaitingAuthorization -> Failed | decision Denied/Unavailable | any non-Allowed | C | yes | **none** | n/a | `authority_denied` |
| AwaitingAuthorization -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| Ready -> AwaitingApproval | drive | approval required | C | yes | none | Failed | `approval_pending` |
| Ready -> Running | dispatch | gates satisfied, adapter present | C | **yes: attempt id + Running** | adapter start | Failed | `running` |
| Ready -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| Ready -> Failed | drive | adapter disappeared | C | yes | none | n/a | `failed` |
| AwaitingApproval -> Ready | approval accepted | full binding + unexpired | C | yes | none | binding error, state unchanged | `approval_accepted` |
| AwaitingApproval -> Failed | approval rejected | decision rejected | C | yes | none | n/a | `failed` |
| AwaitingApproval -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| Running -> Ready | attempt complete | more items remain | C | yes | none | n/a | `progress` |
| Running -> AwaitingAuthorization | next item | auth required | C | yes | none | Failed | `authorization_pending` |
| Running -> AwaitingApproval | next item | approval required | C | yes | none | Failed | `approval_pending` |
| Running -> Completed | all items complete | every item `Completed` | C | yes | none | n/a | `completed` |
| Running -> Failed | observation failed / start refused | failure is authoritative | C | yes | none | n/a | `failed` |
| Running -> Cancelled | cancel | non-terminal | C | yes | cancellation of running item is terminal intent | n/a | `cancelled` |
| Running -> Indeterminate | observation indeterminate | outcome unknown | C | yes | **none** (no retry) | n/a | `indeterminate` |
| Running -> RecoveryRequired | runtime disconnected | outcome unknown | C | yes | none | n/a | `recovery_required` |
| RecoveryRequired -> Ready | recovery query | journal says `NotStarted` | C | yes | none | stays RecoveryRequired | `replay_safe` |
| RecoveryRequired -> Running | reconcile | authoritative success for in-flight attempt | C | yes | none | Failed | `reconciled` |
| RecoveryRequired -> Completed | reconcile | reconciled item is last | C | yes | none | n/a | `completed` |
| RecoveryRequired -> Failed | recovery query | journal says `Failed` | C | yes | none | n/a | `failed` |
| RecoveryRequired -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| RecoveryRequired -> Indeterminate | reconcile | still unknown | C | yes | none | n/a | `indeterminate` |
| Indeterminate -> Completed | reconcile success | authoritative success, all complete | C | yes | none | n/a | `completed` |
| Indeterminate -> Failed | reconcile failure | authoritative failure | C | yes | none | n/a | `failed` |
| Indeterminate -> Cancelled | cancel | non-terminal | C | yes | none | n/a | `cancelled` |
| any -> same | duplicate observation | identical evidence | C | revision bump only | none | n/a | `duplicate_ignored` |

## Invariants

1. No transition leaves a terminal state.
2. `Running` may only be entered from `Ready` or `RecoveryRequired`.
3. An external effect is attempted only after the `Running` record (with attempt
   id) is durable — never before.
4. `AuthorityDenied` is reached only from a non-`Allowed` explicit decision.
5. `RecoveryRequired` never re-dispatches without an external `NotStarted` proof.
6. `Indeterminate` is never silently converted to failure or success.
7. Every transition is a durable write with an expected revision; a conflict
   reloads, it does not overwrite.

## Work-item sub-state

Each work item carries a `DelegationState` from Qingniao
(`Queued, Running, Completed, Failed, Cancelled, BudgetExceeded,
NeedsSupervisor, WaitingForSupervisor, AuthorityDenied`). The aggregate state
above is a *plan* lifecycle; the work-item state is a *delegation* lifecycle.
They are deliberately separate: one plan execution contains many delegation
attempts.

## Observability

Every transition emits: execution id, from, to, attempt id (if any), reason,
and a monotonic revision. The experiment records these in the durable record and
in the runtime journal; a production host must export them as telemetry with
the same fields, redacted (P: no credentials in evidence).

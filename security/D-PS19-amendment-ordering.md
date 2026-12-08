# D-PS19 — Architecture amendment: durable ordering contract (Phase H)

Amends D-PA11 (lifecycle state machine) and D-PA14 (QH-07/QH-08 assessment).

## Amendment B1 — no exactly-once claim, anywhere

The feasibility slice (S13a/S13b/S13c, re-run green on the candidate, D-PS22)
distinguishes the three crash windows and shows the runtime journal can prove
completion after a crash while the aggregate state still reads
`InProgress`/`NotStarted`. Therefore: **the platform provides
at-least-once dispatch with idempotency keys and reconciliation, never
exactly-once external effects.** Any architecture text implying exactly-once
must be corrected; D-PA11/D-PA14 already avoid the claim and this amendment
makes it explicit and binding for future documents.

## Amendment B2 — durable ordering contract

The binding ordering obligations are:

1. A delegation effect is durable only when its journal entry is durable
   (write-ahead before dispatch marker).
2. Observation/reconciliation is the only path that advances aggregate state
   across a crash; crash-window states must be distinguishable
   (`NotStarted` / `InProgress` / `Succeeded`).
3. Re-entry edges `Running → Ready / AwaitingAuthorization / AwaitingApproval`
   are legal and must be preserved (re-planned after interruption).
4. Duplicate and late observations are absorbed by revision fencing (S14,
   S18), not by deduplication claims.
5. `PlanExecutionState` (Guihua aggregate) and Qingniao `DelegationState`
   remain intentionally separate; no cross-component state merge.

# D-PA18 — Adversarial register

Status vocabulary: `resolved` (executable control exists), `contained` (bounded
by design + test), `accepted` (residual, documented), `open` (must be fixed
before production).

| # | Attack | Effect if unhandled | Control | Evidence | Status |
| --- | --- | --- | --- | --- | --- |
| A01 | Tamper with the plan after admission | execute a different plan than approved | content-bound revision; admission recomputes the hash | S19 | resolved |
| A02 | Reuse an approval from an older revision | unauthorized dispatch | approval binds `PlanRevision` | S07 | resolved |
| A03 | Forge an approval from an untrusted grantor | unauthorized dispatch | trusted grantor scope set | S08 | resolved |
| A04 | Use an expired approval | stale authorization | `ExpiresAt` checked at acceptance | boundary code; covered by design | contained |
| A05 | Make authorization unavailable and hope for fail-open | unauthorized dispatch | only explicit `Allowed` proceeds | S05 | resolved |
| A06 | Deny authorization but let a queued start race through | unauthorized side effect | gate runs before the `Running` write | S04 | resolved |
| A07 | Submit the same work concurrently | duplicate executions/effects | idempotency key + optimistic create | S10 | resolved |
| A08 | Reuse an idempotency key for a different plan | wrong plan executed | revision comparison on key reuse | S09 | resolved |
| A09 | Crash between dispatch marker and external start, then replay blindly | duplicate effect | external journal `NotStarted` required | S13a | resolved |
| A10 | Crash after external start, then replay | duplicate effect | `InProgress` -> `RecoveryRequired`, no replay | S13b | resolved |
| A11 | Deliver a late observation after terminal state | reopen completed work | refused evidence, state unchanged | S14 | resolved |
| A12 | Deliver a duplicate observation | duplicated evidence / revision churn | duplicate detection | S14 | resolved |
| A13 | Cancel while an attempt is in flight | orphaned external effect | durable intent; item terminalised; provider cancel is provider-owned | S15 + D-PA14 | contained |
| A14 | Withdraw the capability between admission and dispatch | undispatched plan / wrong adapter | capability re-checked at dispatch | boundary code | contained |
| A15 | Leak a credential through observation text | secret in durable evidence | regex redaction before persistence | S17 | contained |

## Material counterexamples that changed the design

1. **Multi-item dispatch deadlock (found by S01/S06).** The first state machine
   had no `Running -> Ready` edge, so the second work item could not be
   dispatched. Fixed by explicit re-entry edges. This is the strongest argument
   for executable feasibility over paper design.
2. **Cancellation replay ordering (found by S15).** The terminal short-circuit
   ran before the replay check, so a repeated cancel was reported as "ignored"
   and a conflicting reason was not refused. Fixed by checking the cancel key
   first.
3. **Concurrent dispatch duplication (found by S10).** Two drivers could both
   observe `Ready`. Fixed by reload-on-conflict and the invariant that a
   `Running` item is never re-dispatched.
4. **Root substitution (X6).** Path-string containment cannot detect replacement
   of the approved root. Recorded as an accepted residual with MEDIUM severity
   under shared roots; not resolved.
5. **Refusal mapping (X5/X7).** A genuine workspace refusal escapes as
   `UnauthorizedAccessException`. Recorded as an open defect; fail-closed but
   contract-breaking.

## Residual risks accepted for the design (not production)

| Risk | Why accepted | Mitigation required |
| --- | --- | --- |
| Check-to-spawn TOCTOU | cannot be closed by path strings | object identity + handle-relative spawn |
| External effect duplication | exactly-once is impossible without provider support | reconciliation + idempotent providers |
| Secret in child argv/environment | provider/host obligation | env allowlist, stdin prompt, redaction |
| In-memory Qingniao store | process-local by design | durable sink |

## Attack surface explicitly out of scope

- Model prompt injection changing the plan: handled by deterministic admission,
  but the planner's objective text remains host-controlled.
- Malicious provider output: bounded parsing, `Unknown` events, success requires
  `turn.completed`; a rogue CLI is outside the trust boundary.
- Multi-tenant isolation: not implemented; the authority seam is the future hook.

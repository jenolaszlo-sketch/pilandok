# PILANDOK-ARCHITECTURE-01 â€” feasibility slice results

- Generated: 2026-12-08T06:24:50.4154837+00:00
- .NET: 10.0.12
- Overall: PASS (21/21)

| Id | Scenario | Result |
| --- | --- | --- |
| S01 | Happy path | PASS |
| S02 | Structural rejection: cyclic plan | PASS |
| S03 | Capability rejection | PASS |
| S04 | Authorization denied | PASS |
| S05 | Authorization unavailable | PASS |
| S06 | Approval gate | PASS |
| S07 | Negative control: stale-revision approval | PASS |
| S08 | Negative control: untrusted approval grantor | PASS |
| S09 | Idempotent submission and revision conflict | PASS |
| S10 | Concurrent submission | PASS |
| S11 | Runtime failure mid-plan | PASS |
| S12 | Indeterminate outcome and reconciliation | PASS |
| S13a | Crash window A: dispatch marker without runtime evidence | PASS |
| S13b | Crash window B: runtime journal entry without observation | PASS |
| S13c | Crash window C: runtime proof of completion | PASS |
| S14 | Duplicate and late observations | PASS |
| S15 | Cancellation semantics | PASS |
| S16 | Two adapters and capability routing | PASS |
| S17 | Secret redaction before persistence | PASS |
| S18 | Durability and revision fencing | PASS |
| S19 | Negative control: plan tampering | PASS |

## S01 â€” Happy path

**Result:** PASS

**Objective:** Prove that a Guihua-admitted plan can be translated into work items, dispatched through a runtime adapter, observed and recorded as completed with durable evidence.

**Hypothesis:** A three-stage acyclic plan with one capable adapter reaches Completed with three completed work items and exactly three adapter starts.

**Inputs:**
- plan: analysis/intake -> code/core -> evidence/verify
- capability: stage.deterministic
- idempotencyKey: key-happy

**Expected:** Status Completed; three completed work items; adapter StartCalls = 3; durable record reloads as Completed.

**Actual:** Completed after 3 adapter starts at revision 13.

**Assertions (negative controls included):**
- PASS: aggregate status is Completed
- PASS: a durable execution record was returned
- PASS: the plan translated into three work items
- PASS: every work item is completed
- PASS: work items were dispatched in dependency order
- PASS: the adapter started exactly three attempts
- PASS: three observations were recorded as evidence
- PASS: no authorization evidence exists when no provider is configured
- PASS: record state is Completed
- PASS: the durable record reloads as Completed

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S01`

## S02 â€” Structural rejection: cyclic plan

**Result:** PASS

**Objective:** Prove that an inadmissible plan never creates durable execution state and never reaches a runtime adapter.

**Hypothesis:** Guihua's own validator rejects the dependency cycle, so the coordinator returns Rejected with no execution record and zero adapter starts.

**Inputs:**
- plan: analysis/intake depends on evidence/verify (cycle)
- capability: stage.deterministic

**Expected:** Status Rejected; no execution record; adapter StartCalls = 0; diagnostics name the cycle.

**Actual:** Rejected with 3 diagnostic(s); store empty.

**Assertions (negative controls included):**
- PASS: status is Rejected
- PASS: no execution record is produced for a rejected plan
- PASS: the adapter was never invoked
- PASS: diagnostics name the dependency cycle
- PASS: the durable store contains no execution

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S02`

## S03 â€” Capability rejection

**Result:** PASS

**Objective:** Prove that a plan requiring a capability no adapter advertises is rejected before any durable execution state exists.

**Hypothesis:** Admission compares the plan's capability profile against the coordinator's advertised capabilities and rejects the mismatch.

**Inputs:**
- plan capability: stage.unavailable
- advertised capability: stage.deterministic

**Expected:** Status Rejected; diagnostics name the unsupported capability; no execution record.

**Actual:** Rejected before any durable state or dispatch.

**Assertions (negative controls included):**
- PASS: status is Rejected
- PASS: diagnostics name the unsupported capability
- PASS: no adapter was invoked
- PASS: no durable execution record exists

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S03`

## S04 â€” Authorization denied

**Result:** PASS

**Objective:** Prove that an explicit authorization denial fails closed: terminal failure, recorded evidence, and no provider start.

**Hypothesis:** A Denied outcome drives the work item to AuthorityDenied and the execution to Failed without invoking the adapter.

**Inputs:**
- authorization provider: Denied
- policy reason: workspace is not trusted

**Expected:** Status Failed; work item AuthorityDenied; authorization evidence recorded; adapter StartCalls = 0.

**Actual:** Denied and terminal with zero starts.

**Assertions (negative controls included):**
- PASS: status is Failed
- PASS: no provider start was attempted after denial
- PASS: the failed execution is recorded
- PASS: record state is Failed
- PASS: one authorization decision is recorded
- PASS: the recorded decision is Denied
- PASS: the work item is AuthorityDenied
- PASS: the terminal reason preserves the denial

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S04`

## S05 â€” Authorization unavailable

**Result:** PASS

**Objective:** Prove that an unavailable authorization decision is treated as denial, not as permission.

**Hypothesis:** An Unavailable outcome produces the same fail-closed path as Denied, because absence of a decision is never consent.

**Inputs:**
- authorization provider: Unavailable

**Expected:** Status Failed; work item AuthorityDenied; adapter StartCalls = 0.

**Actual:** Unavailable treated as denial with zero starts.

**Assertions (negative controls included):**
- PASS: status is Failed
- PASS: no provider start was attempted
- PASS: the work item is AuthorityDenied
- PASS: the terminal reason records unavailability

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S05`

## S06 â€” Approval gate

**Result:** PASS

**Objective:** Prove that a required approval halts execution before dispatch and that a correctly bound approval releases it.

**Hypothesis:** The execution stops at AwaitingApproval with zero starts; an approval bound to execution identity, plan revision, work item and attempt moves it back to Ready and completes.

**Inputs:**
- approval authority: Required for analysis/intake
- grantor scope: approver.human
- expiry: +30 minutes

**Expected:** PendingApproval with zero starts; after submission, Completed with three starts and a recorded approval.

**Actual:** Held for approval then completed with 3 starts.

**Assertions (negative controls included):**
- PASS: execution halts at AwaitingApproval
- PASS: no dispatch happens before approval
- PASS: an execution identity was created
- PASS: approval moves the execution back to Ready
- PASS: the approval is recorded durably
- PASS: execution completes after approval
- PASS: all work items completed
- PASS: exactly one start per work item

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S06`

## S07 â€” Negative control: stale-revision approval

**Result:** PASS

**Objective:** Prove that an approval issued for a different plan revision cannot authorize the current execution.

**Hypothesis:** The binding check on plan revision throws ApprovalBindingException and leaves the execution awaiting approval with zero starts.

**Inputs:**
- approval bound to revision: sha256:plan/v1:stale
- execution revision: the current canonical revision

**Expected:** ApprovalBindingException; execution remains AwaitingApproval; adapter StartCalls = 0.

**Actual:** Stale approval refused with zero starts.

**Assertions (negative controls included):**
- PASS: pending execution exists
- PASS: a stale-revision approval is refused
- PASS: the refusal leaves the execution awaiting approval
- PASS: no dispatch occurred

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S07`

## S08 â€” Negative control: untrusted approval grantor

**Result:** PASS

**Objective:** Prove that approval authority is scoped: a structurally valid approval from an untrusted grantor is refused.

**Hypothesis:** A grantor scope outside the trusted approval set throws ApprovalBindingException even when identity, revision, attempt and decision are correct.

**Inputs:**
- grantor scope: approver.attacker
- trusted scopes: approver.human

**Expected:** ApprovalBindingException; no state change; zero starts.

**Actual:** Untrusted grantor refused with zero starts.

**Assertions (negative controls included):**
- PASS: pending execution exists
- PASS: an untrusted grantor is refused
- PASS: no state change occurred
- PASS: no dispatch occurred

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S08`

## S09 â€” Idempotent submission and revision conflict

**Result:** PASS

**Objective:** Prove that idempotency keys identify one execution and that reusing a key for a different plan revision is refused.

**Hypothesis:** The same key and plan return the same execution identity; a different plan revision under the same key is rejected without extra dispatch.

**Inputs:**
- key: key-idem
- plan A: original rationale
- plan B: different rationale, different revision

**Expected:** Same execution id for the replay; Rejected for the conflicting revision; exactly three starts in total.

**Actual:** One execution, one set of effects, conflict refused.

**Assertions (negative controls included):**
- PASS: the replay returns the same execution identity
- PASS: the replay reports the completed state
- PASS: the replay caused no additional starts
- PASS: the altered plan has a different revision
- PASS: the conflicting revision is rejected
- PASS: the conflict is reported against the original execution
- PASS: diagnostics name the revision conflict
- PASS: the conflicting request caused no extra dispatch

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S09`

## S10 â€” Concurrent submission

**Result:** PASS

**Objective:** Prove that two simultaneous submissions of the same work do not create duplicate executions or duplicate external attempts.

**Hypothesis:** Optimistic concurrency on the durable store admits exactly one execution and exactly one start per work item, even under contention.

**Inputs:**
- two concurrent ExecuteAsync calls
- same idempotency key
- same store instance

**Expected:** One execution record; both callers see one execution identity; three adapter starts; final state Completed.

**Actual:** Two concurrent callers, one execution, 3 starts.

**Assertions (negative controls included):**
- PASS: both callers observe one execution identity
- PASS: contention produced exactly one start per work item
- PASS: the execution completes
- PASS: exactly one execution record exists

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S10`

## S11 â€” Runtime failure mid-plan

**Result:** PASS

**Objective:** Prove that a deterministic runtime failure terminates the plan, preserves completed work, and does not re-dispatch finished items.

**Hypothesis:** Failure on the second work item yields Failed with the first item completed, the second failed, the third untouched, and exactly two starts.

**Inputs:**
- adapter behaviour: code/core => Failed

**Expected:** Status Failed; work items [Completed, Failed, Queued]; adapter StartCalls = 2; terminal reason recorded.

**Actual:** Failed on the second item; completed work preserved.

**Assertions (negative controls included):**
- PASS: status is Failed
- PASS: the failed execution is recorded
- PASS: the first work item remains completed
- PASS: the second work item is Failed
- PASS: the third work item was never dispatched
- PASS: exactly two starts occurred
- PASS: a terminal reason is recorded

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S11`

## S12 â€” Indeterminate outcome and reconciliation

**Result:** PASS

**Objective:** Prove that an indeterminate external outcome is not treated as failure or success, and that only an authoritative external observation can resolve it.

**Hypothesis:** The execution enters Indeterminate with the work item needing supervision; reconciliation with an authoritative outcome resumes and completes the plan.

**Inputs:**
- adapter behaviour: code/core => Indeterminate
- reconciliation observation: Succeeded

**Expected:** Indeterminate after the first pass; Completed after reconciliation and resumption; three starts in total.

**Actual:** Indeterminate held, reconciled, then completed.

**Assertions (negative controls included):**
- PASS: status is Indeterminate
- PASS: the indeterminate execution is recorded
- PASS: the affected work item is held for supervision
- PASS: no further dispatch occurred after the indeterminate result
- PASS: the attempt identity is recorded
- PASS: reconciliation marks the work item completed
- PASS: the plan completes after reconciliation
- PASS: only the remaining work item was dispatched

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S12`

## S13a â€” Crash window A: dispatch marker without runtime evidence

**Result:** PASS

**Objective:** Prove that a durable dispatch marker alone never justifies repeating an effect, and that replay is allowed only when the runtime journal proves the attempt never started.

**Hypothesis:** Recovery queries the runtime journal, finds NotStarted, resets the item to Queued, and safely re-dispatches it.

**Inputs:**
- injected crash: during StartAsync, before the runtime journal entry
- idempotencyKey: key-crash-a

**Expected:** Interrupted execution is Running with an empty journal; recovery returns Ready with a no-effect note; resumption completes with three starts.

**Actual:** Journal-proven no-effect replay completed.

**Assertions (negative controls included):**
- PASS: the injected crash interrupted dispatch
- PASS: the interrupted execution is durable
- PASS: the dispatch marker survived while the operation was incomplete
- PASS: the dispatch marker names the attempt
- PASS: the runtime journal proves the attempt never started
- PASS: the coordinator did not claim that an effect occurred
- PASS: recovery processed the interrupted execution
- PASS: recovery reset the work item to a dispatchable state
- PASS: recovery records why replay is safe
- PASS: the execution completes after safe re-dispatch
- PASS: all work items completed
- PASS: the item was re-dispatched exactly once alongside the rest

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S13a`

## S13b â€” Crash window B: runtime journal entry without observation

**Result:** PASS

**Objective:** Prove that when the runtime may have started the effect, recovery refuses to guess and requires reconciliation instead of re-dispatch.

**Hypothesis:** Recovery observes an InProgress journal entry, enters RecoveryRequired, and dispatches nothing; reconciliation with authoritative success resolves it.

**Inputs:**
- injected crash: after the runtime journal entry, before observation
- reconciliation observation: Succeeded

**Expected:** RecoveryRequired with zero recovery starts; reconciliation marks the attempt completed; only the two remaining items are dispatched.

**Actual:** RecoveryRequired, reconciled, no re-dispatch of the uncertain attempt.

**Assertions (negative controls included):**
- PASS: the injected crash interrupted dispatch after start
- PASS: the interrupted execution is durable
- PASS: the runtime journal shows the attempt started
- PASS: recovery processed the interrupted execution
- PASS: recovery refuses to guess when the attempt may have started
- PASS: recovery dispatched nothing
- PASS: recovery records the no-redispatch rule
- PASS: reconciliation completes the crashed attempt from runtime evidence
- PASS: reconciliation did not re-execute the effect
- PASS: remaining work items complete
- PASS: only the two remaining work items were dispatched

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S13b`

## S13c â€” Crash window C: runtime proof of completion

**Result:** PASS

**Objective:** Prove that runtime evidence of completion is adopted, and that recovery does not repeat an effect the runtime already recorded as successful.

**Hypothesis:** Recovery sees Succeeded in the runtime journal, marks the crashed work item completed without dispatching it, and only runs the remaining items.

**Inputs:**
- injected crash after start
- runtime journal seeded: Succeeded

**Expected:** First work item completed by reconciliation; exactly two further starts; final state Completed.

**Actual:** Runtime-proven completion adopted; only two further starts.

**Assertions (negative controls included):**
- PASS: the injected crash interrupted dispatch
- PASS: the interrupted execution is durable
- PASS: recovery processed the interrupted execution
- PASS: the crashed attempt is recorded completed from runtime evidence
- PASS: the execution returns to a dispatchable state
- PASS: the execution completes
- PASS: the already-completed effect was not repeated

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S13c`

## S14 â€” Duplicate and late observations

**Result:** PASS

**Objective:** Prove that observation ingestion is idempotent for duplicates and that a late observation can never reopen a terminal execution.

**Hypothesis:** An identical observation is ignored without appending evidence; a conflicting late observation is retained as refused evidence and the terminal state is unchanged.

**Inputs:**
- duplicate: same attempt, same outcome, same summary
- late: different outcome after completion

**Expected:** Duplicate adds no evidence; late observation is marked refused; state remains Completed.

**Actual:** Duplicate ignored; late observation retained but not applied.

**Assertions (negative controls included):**
- PASS: execution completed
- PASS: the first attempt is recorded
- PASS: an identical observation is recognised as a duplicate
- PASS: the duplicate appended no evidence
- PASS: a late observation cannot reopen a completed execution
- PASS: the late observation is retained as refused
- PASS: the refusal records its reason

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S14`

## S15 â€” Cancellation semantics

**Result:** PASS

**Objective:** Prove that cancellation is a durable terminal intent with idempotent replay and conflict detection, and that cancelling before dispatch causes no side effects.

**Hypothesis:** The first cancellation key terminates the execution; the same key and reason replay idempotently; a different reason is refused; zero starts occur.

**Inputs:**
- execution awaiting approval
- cancelKey: cancel-1
- conflicting request: same key, different reason

**Expected:** Cancelled; replay reports idempotent; conflicting request throws InvalidOperationException; adapter StartCalls = 0.

**Actual:** Cancelled before dispatch with idempotent replay.

**Assertions (negative controls included):**
- PASS: pending execution exists
- PASS: the execution is Cancelled
- PASS: the replay reports Cancelled
- PASS: the replay is reported as idempotent
- PASS: a different cancellation reason is refused
- PASS: no dispatch occurred before or after cancellation

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S15`

## S16 â€” Two adapters and capability routing

**Result:** PASS

**Objective:** Prove that the coordinator is adapter-independent: two different adapter implementations serve two distinct capabilities without cross-talk.

**Hypothesis:** Each plan dispatches only through the adapter advertising its capability, and each adapter starts exactly its own three work items.

**Inputs:**
- adapter A: file-backed, stage.deterministic
- adapter B: in-memory, stage.alternate
- two plans, two idempotency keys

**Expected:** Both plans complete; adapter A StartCalls = 3; adapter B StartCalls = 3; two capabilities advertised.

**Actual:** Two independent adapters, two capabilities, no cross-talk.

**Assertions (negative controls included):**
- PASS: the primary capability completes
- PASS: the alternate capability completes
- PASS: the file-backed adapter served its three work items
- PASS: the in-memory adapter served its three work items
- PASS: two capabilities are advertised

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S16`

## S17 â€” Secret redaction before persistence

**Result:** PASS

**Objective:** Prove that runtime observation text is redacted before it becomes durable evidence.

**Hypothesis:** A summary carrying a bearer credential is persisted with the credential replaced, and no stored file contains the raw value.

**Inputs:**
- adapter summary: 'runtime ok; Authorization: Bearer sk-live-SECRET-TOKEN'

**Expected:** Completed; every observation summary contains '<redacted>'; no stored JSON file contains the raw token.

**Actual:** Redaction applied across 1 durable file(s).

**Assertions (negative controls included):**
- PASS: the execution completes
- PASS: the execution is recorded
- PASS: every observation summary is redacted
- PASS: no in-memory evidence retains the raw credential
- PASS: durable evidence files exist
- PASS: no stored evidence file contains the raw credential

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S17`

## S18 â€” Durability and revision fencing

**Result:** PASS

**Objective:** Prove that records survive a store restart and that stale writers cannot overwrite durable state.

**Hypothesis:** A new store instance reads the completed record with its revision intact; an update with an obsolete expected revision throws StoreConcurrencyException and writes nothing.

**Inputs:**
- completed execution
- stale write: expectedRevision = 0
- attempted field: TerminalReason = tampered

**Expected:** Record reloads as Completed; stale write refused; durable TerminalReason unchanged.

**Actual:** Record survives restart; stale writer fenced.

**Assertions (negative controls included):**
- PASS: the execution completed durably
- PASS: a new store instance reads the completed record
- PASS: the revision is preserved across restart
- PASS: a stale expected revision is refused
- PASS: the refused write did not modify durable state

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S18`

## S19 â€” Negative control: plan tampering

**Result:** PASS

**Objective:** Prove that plan revision identity is content-bound: mutating a plan after admission invalidates it.

**Hypothesis:** Changing the plan's rationale without recomputing the revision causes admission to reject the plan as inconsistent.

**Inputs:**
- plan mutated after creation: rationale changed, revision preserved

**Expected:** Status Rejected; diagnostics name the revision mismatch; no execution record.

**Actual:** Content-bound revision refused the mutation.

**Assertions (negative controls included):**
- PASS: the tampered plan is rejected
- PASS: diagnostics name the revision mismatch
- PASS: no adapter was invoked
- PASS: no execution record was created

**Evidence directory:** `D:\temp\pilandok-g5\pilandok\experiments\architecture-01\evidence\latest\S19`

# D-TDS09 — Planning.Durable Architectural Assessment

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Reviewer: independent architectural review (D-TDS10). Register integrity
verified independently: the 57-row classified register maps 1:1 to the
`Survived` set of the mirrored Stryker report (run 49398359961), with zero
line or mutator mismatches.

## 1. Structural findings

### 1.1 Asynchronous correctness

All 25 awaits in `ZhinuPlanningExecutionHost` carry `ConfigureAwait(false)`;
the host holds no thread-affine state (the only mutable field,
`ConcurrentDictionary _runs`, is concurrent) and no await is followed by a
context-sensitive operation. The host is a library executed under callers'
synchronization contexts, so `ConfigureAwait(false)` is the correct
library convention; the flip to `(true)` is a latent deadlock hazard for
consumers that block on the task under a non-pumping context. Treatment:
**retain unchanged.**

### 1.2 Fail-closed guards that no admitted engine state can reach

The engine throws `WorkflowExecutionFailedException` for failed runs inside
`WaitForCompletionAsync` (witnessed: TQR_DUR03/04), so the host's own
status-check throws (lines 72-77, 116, 176, 179-180) never execute. These
are not redundant conditions but the host's defense against an engine
contract change — priced at zero, and removing them would weaken the exact
fail-closed boundary this component exists to uphold. Treatment: **retain.**

### 1.3 One genuinely dead condition

`Increment`'s `|| number < 0` guard is dead: `int.TryParse` with
`NumberStyles.None` forbids any sign, so a successful parse already yields
`number ≥ 0`. TQR_DUR22's `"-1"` case fails the parse itself, not the sign
test. Treatment: **delete the dead condition** (approved by the review;
documented as a population change in D-TDS17).

### 1.4 Fork-point fallbacks

The `??` fallbacks and the node-less throw cover an external nullable
`ExecutionOrder` from the compiler; the left operand of the order
expression is the primary contract traversal. Treatment: **retain.**

### 1.5 The `RunError` chain and one inconsistent report row

Sibling mutants at line 358: id 162 is Killed while id 163 is Survived with
replacement `"no detail"`; live probes prove the two are observationally
identical for failed runs (the engine always supplies `Error`, so the
fallback never fires and both must fail the suite). One of the two rows is
a reporting/timing artifact. Treatment: **163 reclassified as killable**;
the durable round must be re-dispatched before quoting the final figure
(executed — see D-TDS17).

### 1.6 Version-`0` boundary

Unreachable through the public surface: the host always registers version
"1" first and `RegisterAsync` requires an existing tracked run, so a
recovered run carrying "0" cannot be produced. This is the concrete
evidence that the deleted sign check was dead.

## 2. Structuring options considered and rejected

| Proposal | Verdict | Reason |
|----------|---------|--------|
| Delete the 25 `ConfigureAwait(false)` arguments | **REJECT** | converts equivalent mutants into non-mutants by introducing a real deadlock regression for blocking consumers — measurement gaming |
| Collapse the `RunError` `??` chain to one fallback | **REJECT** | deletes mutants without deleting behavior — the prohibited pattern |
| Remove the host status-check throws | **REJECT** | fail-closed guards at zero cost |
| Restructure fork-point fallbacks | **REJECT** | no engineering value |
| Delete `|| number < 0` | **APPROVE (implemented)** | genuine dead-condition removal; honest mutant loss, no behavior change |
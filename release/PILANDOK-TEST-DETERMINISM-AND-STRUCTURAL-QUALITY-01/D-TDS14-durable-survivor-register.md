# D-TDS14 — Planning.Durable Survivor Classification Register

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Machine-readable register: `durable-survivor-table.csv` (57 rows: mutant id,
source location, original/mutated behavior, affected contract, reachability
analysis, classification, evidence). Source register:
`release/PILANDOK-TEST-QUALITY-REMEDIATION-01/survivors/register-R4-durable-project-planning-durable-run-49398359961-classified.csv`.

## 1. Method

Every one of the 57 surviving mutants at the final durable round (run
49398359961, report mirrored) was re-derived against the source line and the
real collaborators. The predecessor's classification was **not** assumed; each
survivor was adjudicated against: the engine's documented throwing behavior,
the compiler's result shapes, the host's own guards, and the catalogue the
host is configured with.

## 2. Results by class

| Class | Count | Verdict |
|-------|-------|---------|
| E1 — ConfigureAwait-equivalent | 25 | **Classification upheld.** All 25 boolean-true survivors sit on `ConfigureAwait(false)` arguments in `ZhinuPlanningExecutionHost` (lines 54, 57, 60, 66, 67, 69, 71, 99, 100, 103, 114, 115, 131, 132, 150, 157, 170, 171, 173, 175, 203, 219, 230, 251, 254). The host is a library executed under callers' synchronization contexts; the awaits carry no synchronization contract that the flip would change. **Treatment: retain.** |
| E2 — unreachable through the public contract | 31 | **Classification upheld for 26; 5 reclassified as reachable-with-fixture** (below). |
| E3 — boundary-equivalent | 1 | **Upheld.** Line 323 `Concat`→`Except`: `Then` and `Else` children are disjoint sets, so the replacement is value-identical for every producible plan. |

## 3. E2 detail and dispositions

### 3a. Engine-throws-first status guards (lines 72, 75, 76, 116, 176, 179, 180) — 8 mutants, **retain as justified defensive behavior**

`WorkflowEngine.WaitForCompletionAsync` throws
`WorkflowExecutionFailedException` for failed runs before the host's own
status checks execute, so those checks are unreachable through the public
API with the admitted engine. Disposition: **retain** — they are the host's
fail-closed backstop for an engine contract change, and removing them would
weaken the exact boundary this component exists to uphold. The independent
reviewer's concurrence is recorded in D-TDS10.

### 3b. Admission-failure branch (lines 220, 231, 233, 234, 235) — 5 mutants, **reclassified: reachable with a catalogue fixture**

The host compiles planning DSLs with
`new WorkflowAdmissionService(new WorkflowCompiler(catalogue, capabilityPolicy: new CapabilityGrantPolicy("policy/1", [])))`.
An `infer ... tools <toolset>` node requests capabilities the empty grant
policy does not carry, so a DSL containing one fails admission after a
successful compile. The durable test catalogue registers only activity
descriptors, which is why no admitted-else-failed DSL exists in the suite.
Disposition: **reachable — a new fixture (an inference profile descriptor +
toolset + a tools-using DSL) makes these five mutants killable without any
production change.** Recorded as remediation item E-DUR-A.

### 3c. Fork-point fallbacks (lines 293, 299, 307 ×5, 310 ×2) — 9 mutants, **retain**

The compiler always emits an execution order and unique structural paths, so
the fallback branches are unreachable. They are the resolution walker's
conservative behavior for a hostile or future compiler. Disposition:
**retain as justified defensive behavior**; equivalent-mutant classification
upheld (with E-DUR-A, five of these become independently verifiable via the
deterministic contract witnesses of the existing fork-point tests — noted as
already killed: lines 324/329 were killed by the predecessor).

### 3d. Version guard (line 273) — 1 mutant, **retain**

`Increment` rejects non-numeric and negative versions; workflow versions are
assigned by the host from 1, so the guard is defensive. The `NumberStyles.None`
parse already rejects "-1" (the `number < 0` branch is dead); the mutant flips
the guard to `<= 0` which only differs for version "0" — unreachable through
the host's own version assignment.

### 3e. Recovered fingerprint sentinel (line 210) and fork actor (line 167) — 2 mutants, **retain**

Neither value influences any comparison or observable outcome through the
public surface (the sentinel never matches a candidate fingerprint; the actor
is not surfaced in the evidence summary).

### 3f. Repeat-body traversal (line 334) — 1 mutant, **retain**

The Fuwen DSL `repeat` construct does not compile under the durable test
catalogue (verified locally during this commission: the DSL grammar rejects
the construct without loop-state descriptors), so the branch is unreachable
in the current suite. Retained as legitimate platform support.

### 3g. Failure-text fallbacks (line 346 "null" output literal, 358 ×2 `RunError` chain) — 2 mutants, **retain**

A JSON-null output cannot satisfy the admitted `string` type, and failed runs
always carry an engine error, so the double-null fallback is unreachable.

### 3h. Compile-failure guard (line 220 is in 3b; see above)

## 4. Population arithmetic

- Total survivors 57 = 25 E1 + 31 E2 + 1 E3, **0 killable** as measured.
- With E-DUR-A realized (admission-failure fixture), 5 mutants move from E2 to
  killable, leaving the worst-case ceiling at (134 − 25 − 26 − 1) / 134 =
  **61.19 %**. The 80 % gate remains unreachable without production
  restructuring or a governed measurement-policy evolution — the finding is
  preserved, not worked around (see D-TDS16).
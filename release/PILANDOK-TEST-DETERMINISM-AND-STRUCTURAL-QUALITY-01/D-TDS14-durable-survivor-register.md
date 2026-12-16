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

### 3b. Admission-failure branch (lines 231, 233, 234, 234, 235) - 5 mutants, **reclassified: reachable with an admission-failure fixture** (the compile-failure guard at line 220 is a sixth E2 row in the same method but needs a *compile*-failure DSL, a different fixture - see section 5.8) - 5 mutants, **reclassified: reachable with a catalogue fixture**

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

## 5. Arithmetic reconciliation (added at commission closure)

An independent re-review found that section 3 and section 4 of this register
did not reconcile against the machine-readable register, and that two different
theoretical ceilings were in circulation (61.19 % and 60.00 %). This section
resolves both from admitted raw evidence. Every figure below is reproducible
from the mirrored Stryker reports; no source or policy was altered.

### 5.1 The two competing populations

The commission measured Planning.Durable twice around the approved
dead-condition deletion. Both rounds are admitted raw evidence:

| Round | Candidate source | Total mutants | Executed (K+S) | Killed | Survived | Timeout | CompileError | Ignored |
|-------|------------------|---------------|----------------|---------|-----------|---------|--------------|---------|
| R4 (49398359961) | **pre-deletion** | **170** | **134** | 77 | 57 | 2 | 7 | 27 |
| D2 (49522911688) | **post-deletion** | **166** | **130** | 74 | 56 | 2 | 7 | 27 |

Both rounds exclude the same 36 mutants (2 timeout + 7 compile-error + 27
ignored) from the DKR denominator; 170 - 36 = 134 and 166 - 36 = 130. The
population identity `170` is therefore not a stale baseline constant â€” it is
R4's measured total, and it is the reason the W5 baseline gate flagged drift.

### 5.2 What the deletion removed

R4 to D2 diff keyed on `file | mutatorName | replacement` (id and line keys are
unstable because the mid-file deletion renumbered ids and shifted lines):

- removed **4**, added **0**, status-changed **0**
- removed: **3 Killed, 1 Survived**, all four attributable to the deleted
  `|| number < 0` guard â€” the condition's boolean flip, the logical-operator
  flip, the negated-parse expression, and the `number <= 0` boundary mutant.

The earlier draft of D-TDS17 asserted that all four removed mutants "were
survivors before deletion"; that was wrong (three were Killed) and was corrected
at the first terminal review.

### 5.3 E2 register coverage: 31 rows, 28 enumerated

`durable-survivor-table.csv` (the machine-readable register) holds **31** E2
rows. Section 3's prose enumerates **28**. The three-row gap decomposes exactly:

| Section | Lines declared | Lines in register | Mutants declared | Mutants in register | Delta |
|---------|----------------|-------------------|------------------|---------------------|-------|
| 3a engine-throws-first | 7 | 7 | 8 | 7 | **+1 overstated** |
| 3b admission-failure | 5 | 5 | 5 | **6** | **-1 understated** |
| 3c fork-point fallbacks | 4 | 4 | 9 | 9 | 0 |
| 3d version guard | 1 | 1 | 1 | 1 | 0 |
| 3e sentinel / fork actor | 2 | 2 | 2 | 2 | 0 |
| 3f repeat-body traversal | 1 | 1 | 1 | 1 | 0 |
| 3g failure-text fallbacks | 2 | 2 | 2 | **3** | **-1 understated** |
| *unassigned* | - | **lines 134 and 204** | 0 | **2** | **-2 unassigned** |
| **Total** | | | **28** | **31** | **-3** |

Three defects, all in the prose rather than the register: 3a claims eight
mutants while listing seven lines; 3b undercounts line 234 (which carries two
mutants, not one); and 3g undercounts the `RunError` chain, which carries two
surviving rows (the `Error?.ToString()` row and the `"no detail"` fallback), not
one. Two register rows â€” line 134 (`Admitted revision has no readable plan.`, a
nullable-dereference guard over an engine-produced value this host does not own)
and line 204 (`ThenByDescending` to `ThenBy` latest-run tie-break, an ordering
contract the public SQLite engine cannot reproduce deterministically) â€” carried
**no disposition at all**. They are now dispositioned in 5.5 below.

### 5.4 The two theoretical ceilings

Both ceiling figures in circulation are arithmetically correct. They differ
because they are computed on **different populations**, and neither document
said so.

**Ceiling A â€” pre-deletion candidate (R4 source, population 170):**

- survivors 57 = 25 E1 + 31 E2 + 1 E3
- with remediation item E-DUR-A realized (a catalogue fixture making 5 of the
  31 E2 killable), retained constrained survivors = 57 - 5 = 52
- ceiling = (134 - 52) / 134 = **61.19 %**
- denominator 134 = 170 total - 36 excluded

**Ceiling B â€” post-deletion candidate (D2 source, population 166) â€” the current
code state:**

- survivors 56 = 25 E1 + 30 E2 + 1 E3 (E2 is 30, not 31, because the one removed
  survivor was the line-273 E2 boundary mutant)
- with E-DUR-A realized, retained constrained survivors = 56 - 5 = 51
- ceiling = (130 - 51) / 130 = **60.77 %**
- denominator 130 = 166 total - 36 excluded

**D-TDS24's declared 60.00 % was wrong.** Its formula
`(130 - 25 - 26 - 1) / 130 = 60.00 %` combines the post-deletion denominator
(130) with the **pre-deletion** retained-E2 count (31 - 5 = 26). The
post-deletion retained-E2 count is 30 - 5 = 25, giving 60.77 %. D-TDS24 is
corrected to 60.77 % with the population stated. The business conclusion is
unchanged: both ceilings are far below the 80 % gate, so the defect was in the
reporting, not the conclusion.

### 5.5 Dispositions for the two previously unassigned rows

- **Line 134** (`Admitted revision has no readable plan.`) â€” **retain.** A
  nullable-dereference guard over a value the engine produces and this host does
  not own; defensive, fail-closed, cheap.
- **Line 204** (`ThenByDescending` to `ThenBy` latest-run tie-break) â€” **retain,
  recorded as a coverage gap.** The tie-break direction is a real ordering
  contract that the public SQLite engine cannot reproduce deterministically
  (`CreatedAt` is assigned by the store, so a tie cannot be forced from a test).
  This is a measurement gap, not a defect, and is disclosed as such.

### 5.6 Structural-constrained accounting

- Of 56 post-deletion survivors, **0 are unclassified**: 25 E1 + 30 E2 + 1 E3
  = 56.
- **5** of the 30 E2 (the admission-failure branch) are addressable by a test
  fixture alone â€” the E-DUR-A remediation item requires no production change and
  no policy change.
- **51** survivors remain structurally constrained after E-DUR-A, of which 25
  are the ConfigureAwait equivalence class and 25 are unreachable guards and
  boundary-equivalent expressions.

### 5.7 Ceiling validity conditions

Both ceilings are **conditional, not demonstrated**: they assume every mutant
not classified as structurally constrained is killable, and they assume the
admitted engine, compiler and catalogue contracts hold. The ceilings cease to
apply if (a) the engine stops throwing before the host's own status guards, so
the E2 guards become reachable; (b) the compiler stops emitting an execution
order, so the fork-point fallbacks become reachable; (c) the DSL gains a
`repeat` construct or an infer-with-toolset profile, activating lines 334 and
the 3b branch; (d) a synchronization-context-bearing caller makes a
`ConfigureAwait` flip observable; or (e) the population changes, which moves the
denominator. No production restructuring was performed to raise these ceilings,
and none is proposed.

### 5.8 The E-DUR-A count: 5, and why a sixth row is not part of it

Two independent reviewers disagreed on the size of the E-DUR-A set (5 versus 6),
because the admission-failure method contains **six** E2 rows and the documents
did not separate them. The register resolves it:

| Line | Mutator | In the E-DUR-A set? | Fixture required |
|------|---------|---------------------|------------------|
| 220 | Logical mutation on `!compiled.Succeeded \|\| compiled.Plan is null` | **no** | a DSL that fails to *compile* |
| 231 | Logical mutation on `!admission.Succeeded \|\| admission.Receipt is null` | yes | a DSL that compiles but fails *admission* |
| 233 | Statement mutation on the `throw` | yes | admission failure |
| 234 (a) | String mutation | yes | admission failure |
| 234 (b) | String mutation | yes | admission failure |
| 235 | String mutation on the diagnostic format | yes | admission failure |

E-DUR-A is therefore **5 mutants**, exactly as section 2 records (31 E2 - 26
retained = 5). The six-row count is the size of the *method*, not the size of the
*fixture set*. The ceilings in 5.4 use 5 and are unaffected.

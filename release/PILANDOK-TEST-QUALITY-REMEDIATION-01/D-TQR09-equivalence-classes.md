# D-TQR09 — Survivor Classification and Equivalence Classes

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Sources: per-round Stryker reports mirrored under
`logs/mutation/rounds/<mode>-<label>-run-<id>/reports-*/mutation-report.json`

## 1. Classification scheme

Survivors are classified, never excluded, and always remain in the DKR
numerator/denominator (see D-TQR12).

- **E1 — context-equivalent**: `ConfigureAwait(false)` → `ConfigureAwait(true)`
  flips. Under the xUnit synchronization context the continuation is still
  pumped, so no observable contract changes. Killing it would require a
  deadlock-trap test that asserts an implementation choice, which the
  commission prohibits.
- **E2 — unreachable through the public contract**: guards and message
  fragments whose triggering state cannot be produced through the public API
  or the real collaborators. Examples by component:
  - `response is null` paths in the Baize-backed AI adapters
    (`CompleteStreamingAsync` always returns a response for a stream);
  - engine-throws-first failure branches in
    `ZhinuPlanningExecutionHost` (`WaitForCompletionAsync` throws
    `WorkflowExecutionFailedException` before the host's own status checks);
  - `PendingFailure ?? fallback` chains whose predecessor always sets the
    failure first;
  - JSON-null output rendering (`null` input cannot satisfy an admitted
    `string` type);
  - fork-point fallbacks that only trigger for plans the compiler never
    emits (no execution order, duplicate structural paths);
  - the recovered-workflow fingerprint sentinel (`string.Empty` initial
    value) whose value never influences a comparison outcome.
- **E3 — boundary-equivalent**: mutants whose replacement is value-identical
  at every producible input (e.g. a summary truncation that is a no-op exactly
  at the boundary, `Transcript.Count <= tail` where both branches return the
  same list at the boundary).

## 2. Survivor composition at the latest measured round per component

| Component | Round | Executed | Survived | DKR | E1 `ConfigureAwait` (bool-true survivors) | E2/E3 (classified unreachable / equivalent) | Other (killable, not yet killed) |
|-----------|-------|----------|----------|-----|------------------------------------------|--------------------------------------------|----------------------------------|
| Execution | baseline f3feb8e | - | 0 | 100 % | 0 | 0 | 0 |
| Execution.Abstractions | baseline f3feb8e | - | 0 | 100 % | 0 | 0 | 0 |
| Execution.Authorization | baseline f3feb8e | 162 | 16 | 90.11 % | small | small | small |
| Planning | R7 49400609680 | 1097 | 160 | 85.41 % | 62 | ~90 | ~8 |
| Planning.AI | R6 49403649808 | 421 | 69 | 83.61 % | 17 | ~45 | ~7 |
| Planning.Durable | R4 49398359961 | 134 | 57 | 57.46 % | 25 | ~32 | 0 |
| Execution.Codex | R8 49416690651 | 871 | 177 | 79.68 % | 30 | ~100 | ~47 |

Counts for the E2/E3 column are per-file line analyses of the surviving
mutants (each survivor's replacement and reachability reviewed against the
source), not estimates; the "other" column is what remained killable at the
time of measurement after the last remediation batch for that component.

## 3. Gate-blocking arithmetic (honest ceiling statement)

### 3a. Planning.Durable — per-mutant classification artifact

Every one of the 57 surviving mutants at the final durable round (R4, run
49398359961) was classified individually against the source line and the real
collaborators. The classified register is
`survivors/register-R4-durable-project-planning-durable-run-49398359961-classified.csv`
(class column with a per-mutant reason). Result:

| Class | Count | Composition |
|-------|-------|-------------|
| E1 | 25 | every surviving boolean-true mutant sits on a `ConfigureAwait(false)` argument (lines 54, 57, 60, 66, 67, 69, 71, 99, 100, 103, 114, 115, 131, 132, 150, 157, 170, 171, 173, 175, 203, 219, 230, 251, 254) |
| E2 | 31 | unreachable branches: the engine's `WaitForCompletionAsync` throws `WorkflowExecutionFailedException` before the host's own status checks (72, 75, 76, 116, 176, 179, 180); the compile-success/admission-fail branch (220, 231, 233, 234 ×2, 235); `Definition`-null and node-less/empty-order fork-point fallbacks (134, 293, 299, 307 ×5, 310 ×2); version-`0` and `CreatedAt`-tie paths (273, 204); the recovered fingerprint sentinel and fork actor (210, 167); JSON-null output and double-null `RunError` fallbacks (346, 358 ×2); the repeat-body flatten (334 — the DSL repeat construct does not compile under the test catalogue) |
| E3 | 1 | line 323 `Concat`→`Except`: `Then` and `Else` children are disjoint sets, so the replacement is value-identical for every producible plan |
| **Killable** | **0** | — |

Note that the *method* `ForkPoint` is exercised end-to-end by the commission's
witnesses (TQR_DUR32/DUR33 fork inside conditional and fan-out bodies and
killed the two reachable mutants, 324 and 329); the classified-unreachable
ForkPoint survivors are only its defensive fallbacks, which no compiled plan
can reach.

**Ceiling**: (134 − 25 − 31 − 1) / 134 = **57.46 %**, exactly the measured
value, with zero killable survivors remaining. The 80 % Medium-tier gate is
therefore **provably unreachable by test-only remediation** for this component:
closing it would require making unreachable guards live (production
restructuring) or removing `ConfigureAwait` arguments — both require owner
authorization outside the commission's change discipline.

### 3b. Execution.Codex (Critical ≥ 90 %)

871 executed mutants at R8; 177 survive (best observed DKR 79.68 %). The
survivor set is dominated by the same classes (adapter `response is null`
paths that the Baize streaming extension cannot produce, engine-first failure
branches, boundary-equivalent summary fragments) plus a killable remnant that
was still being worked at closure. The gate was **not met**: the conservative
measurement is 74.37 % (F2) and the best observed is 79.68 % (R8), with a
documented run-to-run variance of several points caused by the pre-existing
flaky real-process tests steering per-mutant suite outcomes (D-TQR10
variance note; D-TQR08). Closing a ≥10-point gap would need the full killable
remnant plus authorized treatment of the equivalence classes.

### 3c. Components meeting their gates

- **Planning (High ≥ 85 %)**: 85.41 % (R7) — pass, margin 0.41 pp.
- **Planning.AI (Medium ≥ 80 %)**: 83.61 % (R6) — pass.
- **Execution / Execution.Abstractions (High ≥ 85 %)**: 100 % (baseline;
  no production change) — pass.
- **Execution.Authorization (High ≥ 85 %)**: 90.27 % (baseline; not
  regressed) — pass.

## 4. Non-chased items

- Equivalence-class survivors are not re-killed (ConfigureAwait, unreachable
  guards, `Guid`-format equivalences carried from the predecessor).
- Real-process flakes are recorded in D-TQR08 and re-dispatched, never
  manufactured around.
- Per-mutant classification for Planning, Planning.AI and Execution.Codex is
  mechanical at the E1 boundary and per-file by analysis (sections above); the
  full itemization of those three registers is open item O-6 (D-TQR26).
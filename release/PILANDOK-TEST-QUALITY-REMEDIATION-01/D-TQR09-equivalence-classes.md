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
| Execution.Codex | R7 49388172082 | 867 | 214 | 75.32 % | 30 | ~110 | ~74 |

Counts for the E2/E3 column are per-file line analyses of the surviving
mutants (each survivor's replacement and reachability reviewed against the
source), not estimates; the "other" column is what remained killable at the
time of measurement after the last remediation batch for that component.

## 3. Gate-blocking arithmetic (honest ceiling statement)

- **Planning.Durable (Medium, ≥ 80 %)**: of 134 mutants, 25 are E1 and ~32 are
  E2. Even with every killable mutant killed the ceiling is
  (134 − 25 − 32) / 134 = **57.5 %**. The measured 57.46 % is at that ceiling.
  The 80 % gate is **not reachable by test-only remediation** for this
  component; closing it would require production restructuring of unreachable
  guards (making dead code live) or deleting `ConfigureAwait` arguments, both
  of which the commission's change discipline does not permit without owner
  authorization.
- **Execution.Codex (Critical, ≥ 90 %)**: 867 mutants; 214 survive. The
  survivor set is dominated by E1/E2 classes (adapter null-response paths,
  engine-first failure branches, boundary-equivalent summaries) plus ~74
  killable remnants that were still being worked at closure. The gate was not
  met; the component remains at its best measured 75.32 % (+ the final round
  in D-TQR12).
- **Planning (High, ≥ 85 %)** and **Planning.AI (Medium, ≥ 80 %)** both **meet
  their gates** at the measured rounds.

## 4. Non-chased items

- Equivalence-class survivors are not re-killed (ConfigureAwait, unreachable
  guards, `Guid`-format equivalences carried from the predecessor).
- Real-process flakes are recorded in D-TQR08 and re-dispatched, never
  manufactured around.
# MUTATION_SURVIVOR_REGISTER — PILANDOK-TEST-QUALITY-REMEDIATION-01

Policy artifact: tracked surviving mutants with classification and
disposition. Per-mutant data: `survivors/register-*.csv` (one per reconciled
round); classification scheme: `D-TQR09-equivalence-classes.md`.

## Classification legend

- **E1** — context-equivalent: `ConfigureAwait(false)` → `ConfigureAwait(true)`
  flips; the continuation is still pumped under the test synchronization
  context, so no observable contract changes. Disposition: **keep, do not
  re-kill** (killing requires a deadlock-trap test that asserts an
  implementation choice, which the commission prohibits).
- **E2** — unreachable through the public contract or the real collaborators
  (engine-throws-first branches, admission-failure branch under the host
  capability policy, fork-point fallbacks no compiled plan can reach,
  version-0/timestamp-tie paths, sentinel values, JSON-null outputs).
  Disposition: **keep; production restructuring would be required to make
  these live**, which needs owner authorization.
- **E3** — value-identical at every producible input (boundary-equivalent
  replacements). Disposition: **keep**.
- **K** — killable; disposition: remediation (this commission killed
  ~1 400 survivors across the four regressed components).

## Register inventory

| Round | Component | Run | Survivors |
|-------|-----------|-----|-----------|
| R1..R8 | Execution.Codex | 49173006351, 49191318031, 49205369409, 49284797271, 49388172082, 49416690651, 49430626371 | 359 → 177 → 223 → 228 |
| R1..R7 | Planning | 49205371756, 49284787460, 49311635903, 49324523936, 49379383595, 49392505406, 49400609680 | 614 → 160 |
| R1..R6 | Planning.AI | 49197822938, 49297892844, 49311640671, 49326571040, 49387045066, 49403649808 | 259 → 69 |
| R1..R4 | Planning.Durable | 49185046997, 49197820065, 49324516534, 49398359961 | 94 → 57 |
| baseline | Authorization | f3feb8e | 11 (preserved) |
| baseline | Execution / Abstractions | f3feb8e | 0 |
| F1-full | all 7 | 49420243227 | 525 (aggregate) |

## Fully classified component

`survivors/register-R4-durable-project-planning-durable-run-49398359961-classified.csv`
classifies all 57 Planning.Durable survivors per mutant with reasons
(E1=25, E2=31, E3=1, K=0). Itemization for the other regressed components is
open item O-6 (D-TQR26); their E1 sets are identified mechanically by source
line (`ConfigureAwait` arguments) and the remainder by the per-file analysis
in D-TQR09/D-TQR13.
# TEST_INVENTORY_LEDGER — PILANDOK-TEST-QUALITY-REMEDIATION-01

Policy artifact: complete test inventory by type, project, and coverage area.
Full narrative: `D-TQR06-test-inventory-ledger.md`.

## By type

| Type | Count | Where |
|------|-------|-------|
| Unit contract witnesses (guards, exact messages/tokens/orderings, boundaries) | ~220 | all `TqR2*` files listed in D-TQR06 |
| Integration witnesses (real sqlite engine, real filesystem catalog, real child processes) | ~90 | `TqR2DurableWitnessTests*`, `TqR2CodexProcessEnvWitnessTests`, `TqR2CodexEnvPolicyWitnessTests`, `TqR2PlanningLoopWitnessTests*` (real catalog) |
| Negative controls (deliberate defect injection, detection verified) | 7 (+14 carried predecessor controls) | `mutation/Invoke-NegativeControls-Remediation.ps1`, `mutation/Invoke-NegativeControls.ps1` |
| Verifier integrity witnesses (W1-W5: malformed report, foreign fingerprint, missing component, baseline arithmetic) | 5 | `mutation-ci.yml` `witnesses` job (script-only) |

## By project (ordinary suite totals at the final head)

| Project | Tests | Result |
|---------|-------|--------|
| Pilandok.Execution.Tests | 467 | green |
| Pilandok.Execution.Codex.Tests | 269 | green |
| Pilandok.Execution.Authorization.Tests | 55 | green |
| Pilandok.Planning.Tests | 221 | green |
| Pilandok.Planning.AI.Tests | 152 | green |
| Pilandok.Planning.Durable.Tests | 48 | green |

Both target frameworks (net8.0, net10.0) run in CI; per-project totals above
are the net10.0 figures.

## Coverage-area mapping

| Coverage area | Primary witness files |
|---------------|------------------------|
| Executable admission / launch refusals | `TqR2CodexWitnessTests` (TQR_ADM01-12) |
| Child environment allowlist | `TqR2CodexEnvPolicyWitnessTests`, `TQR_ENV*` |
| Workspace containment / identity | `TqR2CodexPathWitnessTests`, `TQR_PATH*`, `TQR_ID*` |
| Adapter run loop / lifecycle / I/O budgets | `TqR2CodexAdapterWitnessTests{,2,3}` (TQR_ADP01-33) |
| Real process spawn/kill/env | `TqR2CodexProcessEnvWitnessTests` (TQR_REAL*) |
| Durable host (engine, fork points, recovery, evidence) | `TqR2DurableWitnessTests{,2,4}` (TQR_DUR01-35) |
| Repository / catalog / canonical hashing | `TqR2PlanningWitnessTests{,2,3,5}`, `TqR2PlanningCatalogWitnessTests2` (TQR_PL*) |
| Planning loop / policy / budgets / checkpoints | `TqR2PlanningLoopWitnessTests{,2,3,4}` (TQR_LP*) |
| AI adapters (author, proposer, stage planner, decider) | `TqR2AiWitnessTests{,2,3,4,5,6}` (TQR_AI*) |
| Prompt packs (four builders, loaders) | `TqR2AiWitnessTests6`, `TqR2AiWitnessTests2` |
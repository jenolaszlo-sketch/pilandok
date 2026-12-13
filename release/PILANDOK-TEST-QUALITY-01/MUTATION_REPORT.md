# MUTATION_REPORT.md - PILANDOK-TEST-QUALITY-01

**Required by:** workstation test-quality policy (ANDIRIT-MCP-PROD-01-R1) · **Date:** 2026-12-13 (UTC) · **Engine:** Stryker.NET 5.2.0 (pinned, MTP runner) · **Commission record:** D-TQ10, D-TQ11, D-TQ17-D-TQ19

## Definitive Kill Ratio (DKR = Killed / (Killed + Survived))

Native campaigns on `ubuntu-latest`, SDK 11.0.100, `net10.0`, commit `f3feb8e` (baseline) and `a564685` (Authorization remediation).

| Component | Generated | Killed | Survived | Timeout | CompileError | Ignored | RuntimeError | DKR | Framework score | Tier target | Status |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|---|
| `Pilandok.Execution.Codex` (Critical) | 1 353 | 508 | 359 | 35 | 243 | 208 | 0 | 58.59 % | 60.20 % | >= 90 % | **NOT MET** |
| `Pilandok.Execution.Authorization` (Critical) | 162 | 102 | 11 | 0 | 26 | 23 | 0 | **90.27 %** | 90.27 % | >= 90 % | **MET** |
| `Pilandok.Execution` (High) | 3 548 | 2 888 | 0 | 4 | 152 | 504 | 0 | 100 % | 100 % | >= 85 % | MET |
| `Pilandok.Execution.Abstractions` (High) | 2 213 | 1 744 | 0 | 0 | 62 | 407 | 0 | 100 % | 100 % | >= 85 % | MET |
| `Pilandok.Planning` (High) | 1 421 | 486 | 614 | 12 | 81 | 227 | 1 | 44.18 % | 44.78 % | >= 85 % | **NOT MET** |
| `Pilandok.Planning.AI` (Medium) | 518 | 164 | 259 | 2 | 27 | 66 | 0 | 38.77 % | 39.06 % | >= 80 % | **NOT MET** |
| `Pilandok.Planning.Durable` (Medium) | 170 | 40 | 94 | 2 | 7 | 27 | 0 | 29.85 % | 30.88 % | >= 80 % | **NOT MET** |
| **Sum of components** | **9 385** | 5 932 | 1 337 | 55 | 598 | 1 462 | 1 | 81.60 % | 81.75 % | - | 3 of 7 met |

Population identities verified (D-TQ11): component sum 9 385 = full-mode population 9 385; CompileError 598 = full-mode 598. Unknown statuses: 0. Missing reports: 0. The rejected `full` campaign (9 385 generated / **0 executed**) is retained as evidence and excluded from every claim.

## Honest reading

- Codex and the three Planning components **fail their commissioned thresholds**. The overall objective ("Critical >= 90 %") is **not met at portfolio level**.
- Execution and Abstractions reach 100 % DKR with **zero surviving mutants**; the high `Ignored`/`CompileError` share (Abstractions: 469 of 2 213 mutants = 21.2 % never tested) means the score describes the tested population, not the whole codebase.
- Authorization's 90.27 % is the only threshold met through remediation: +25.67 pp from 26 behavioural tests, zero production changes (D-TQ17/D-TQ18).
- Framework score is reported alongside DKR because the engine counts `Timeout` as detected: `(Killed+Timeout)/(Killed+Timeout+Survived)` reproduces the engine's figure exactly (historical flag F1 confirmed in D-TQ11).

## Raw evidence

`release/PILANDOK-TEST-QUALITY-01/logs/mutation/baseline/<component>/` and `logs/mutation/remediation/security-authorization/` - native JSON + markdown reports, manifests, logs, and independent reconciliation output per campaign. Survivor detail: `survivors/register-<component>.csv` (D-TQ12).

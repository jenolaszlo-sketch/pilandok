# D-TQR12 — Mutation Report (final qualification)

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Metric: **DKR = killed / (killed + survived)**. Populations are frozen at the
baseline (D-TQR11); every round was reconciled with
`Verify-MutationResults.ps1 -Strict` (exit 0, unknown=0, missing=0) and
mirrored under `logs/mutation/rounds/`. Raw reports:
`logs/mutation/rounds/<mode>-<label>-run-<id>/reports-*/mutation-report.json`.

## 1. Per-component final measurements

| Component | Mode | Round / run | Commit | Executed | Killed | Survived | DKR | Tier gate | Result |
|-----------|------|-------------|--------|----------|--------|----------|-----|-----------|--------|
| Execution | project-execution | baseline f3feb8e | f3feb8e | 2 888 | 2 888 | 0 | 100 % | High ≥85 % | **pass** |
| Execution.Abstractions | project-execution-abstractions | baseline f3feb8e | f3feb8e | 1 744 | 1 744 | 0 | 100 % | High ≥85 % | **pass** |
| Execution.Authorization | security-authorization | baseline f3feb8e | f3feb8e | 113 | 102 | 11 | 90.27 % | High ≥85 % | **pass** (not regressed) |
| Planning | project-planning | R7 / 49400609680 | 2a2651ce | 1 097 | 937 | 160 | 85.41 % | High ≥85 % | **pass** |
| Planning.AI | project-planning-ai | R6 / 49403649808 | f8c2affb | 421 | 352 | 69 | 83.61 % | Medium ≥80 % | **pass** |
| Planning.Durable | project-planning-durable | R4 / 49398359961 | 7bed06d9 | 134 | 77 | 57 | 57.46 % | Medium ≥80 % | **fail** |
| Execution.Codex | security-codex | R8 / 49416690651 + F2 / 49430626371 | c8412443 / c89150ef | 871 / 870 | 694 / 647 | 177 / 223 | **74.37 %** (conservative; best observed 79.68 %) | Critical ≥90 % | **fail** |

Baseline (D-TQR03): Codex 58.59 %, Authorization 90.27 %, Execution 100 %,
Abstractions 100 %, Planning 44.18 %, Planning.AI 38.77 %, Durable 29.85 %.

## 2. Remediation trajectory (DKR by round)

| Component | Baseline | R1 | R2 | R3 | R4 | R5 | R6 | R7 | R8 |
|-----------|----------|----|----|----|----|----|----|----|----|
| Execution.Codex | 58.59 | 63.05 | — | 73.85 | — | 71.13* | — | 75.32 | 79.68 |
| Planning | 44.18 | 68.70 | 77.55 | 81.48 | 81.66 | 82.77 | 84.69 | 85.41 | — |
| Planning.AI | 38.77 | 48.34 | 59.24 | 67.30 | 71.73 | 75.30 | 83.61 | — | — |
| Planning.Durable | 29.85 | 42.54 | 49.25 | 52.24 | 57.46 | — | — | — | — |

\* R5-codex (49205369409 @ 6865ae1) measured 71.33 % after a flaky-kill
finding (D-TQR10) was recorded: R3→R5 lost 27 kills with only tests added, so
the later rounds are authoritative; R6 (49284797271) re-measured 71.13 %.

## 3. Full-campaign cells (F1)

| Cell | Run | Commit | Status |
|------|-----|--------|--------|
| F1 ubuntu-latest | 49420258868 | 934115ca | pending at document time |
| F1 windows-latest | 49420243227 | 934115ca | in progress at document time |
| F2 codex final head | 49430626371 | c89150ef | in progress at document time |

The F1 cells re-measure all seven components at one commit inside one run and
carry the ordinary-suite gate for both target frameworks (net8.0 + net10.0);
F2 re-measures Execution.Codex at the final head after the TQR_ID05
assertion correction (a test-only change that cannot move the mutant
population). Results are appended to D-TQR10 and summarized in D-TQR14/D-TQR15
when the cells complete.

## 4. Equivalent-mutant and unreachable classification

D-TQR09 classifies survivors (E1 ConfigureAwait-equivalent, E2 unreachable
through the public contract, E3 boundary-equivalent). No classification
excludes a survivor from any DKR above. The durable component is fully
classified per mutant (`survivors/register-R4-durable-...-classified.csv`).
# D-TQR10 - Mutation measurement rounds (running log)

**Date:** 2026-12-13/14 (UTC)

All campaigns run hosted (ubuntu-latest, net10.0) via `mutation-ci.yml` workflow_dispatch; local Stryker is infeasible on this VM (2.3-6 GB RAM), as recorded in D-TQR04. Every round is reconciled with `mutation/Verify-MutationResults.ps1 -Strict -ExpectedCommit <sha>` locally (pwsh 7) after `gh run download`; evidence mirrored under `logs/mutation/rounds/<mode>-r<N>-run-<id>/` plus survivor register under `survivors/`.

DKR = Killed / (Killed + Survived). Framework score = (K + T) / (K + T + S). Baseline (D-TQR03, commit f3feb8e, ubuntu/net10.0): codex 1353 mutants, K508/S359/T35/CE243/Ign208, DKR 58.59 %, framework 60.20 %.

## Rounds

| Round | GH run | Commit | Mode | Population | K | S | T | DKR | Framework | Delta vs baseline | Verifier |
|---|---|---|---|---|---|---|---|---|---|---|---|
| R1 | 49173006351 | a9f7723 | security-codex | 1353 | 546 | 320 | (per report) | 63.05 % | - | +38 kills, -39 survivors | RECONCILE-OK, exit 0, manifest commit = expected commit |
| R2-codex | 49185044677 | 0182141 | security-codex | - | - | - | - | - | - | NO measurement: engine SIGTERM'd (exit 143) by the runner at ~11.5 min; no report artifact. Re-dispatched as R3 at 9867b1e | n/a (campaign step failed before upload) |
| R3-codex | 49191318031 | 9867b1e | security-codex | 1353 | 644 | 228 | (per report) | 73.85 % | - | +98 kills vs R1, -92 survivors | RECONCILE-OK, exit 0, CI reconciliation + baseline check green |
| R2-durable | (pending) | 7fe67ba | project-planning-durable | (pending) | | | | | | Durable batch 2 (15 witnesses) measured | dispatched 2026-12-14, in progress |
| R4-codex | (pending) | (post-batch-5) | security-codex | (pending) | | | | | | batch 5 (process/env) measured | dispatched 2026-12-14, in progress |
| R1-durable | 49185046997 | 0182141 | project-planning-durable | 170 | 57 | 77 | 2 | 42.54 % | - | +17 kills, -17 survivors vs 29.85 % baseline | RECONCILE-OK, exit 0, manifest commit = 0182141, CI reconciliation + baseline check green |

Baseline (planning-durable): 170 mutants, K40/S94/T2/CE7/Ign27, DKR 29.85 %.

## R1 notes

- Run 49173006351 campaign step succeeded (engine + report upload OK); the CI "Independent reconciliation" step failed with exit 127 because the step ran pwsh syntax under the default `bash` shell - a workflow defect, fixed in commit 7d6e7d7 (`shell: pwsh`). Local re-verification of the downloaded artifacts: `components=1 killed=546 survived=320 DKR=63.05% unknown=0 missing=0`, `RECONCILE-OK`, exit 0, `manifestCommit = a9f7723...` = expected commit. Conclusion: measurement valid; the CI-step failure is a harness bug, not a result defect.
- Run 49179077236 (commit 2a2e6c7) produced NO measurement: the "Ordinary tests before mutation" step failed on ubuntu because two batch-3 tests were Windows-only-correct (TQR_PHYS03 final-target assertion platform-dependent; TQR_PHYS07 placed the "outside" directory inside the root). Fixed in 0182141 (dangling-link refusal asserted end-to-end via ResolveAndValidate; escape target made a genuine sibling of the root). Codex test project green locally 211/211 (net10.0) before push; push run 49184906639 validates the same on ubuntu.
- Survivor hotspots after R1 (register-r1-security-codex-run-49173006351.csv, 320 rows): CodexExecAdapter 162, WorkspacePathResolution 42, CodexEnvironmentPolicy 26, CodexProcess 24, WorkspaceAdmission 17, CodexExecOptions 16, ExecutableAdmission 15, WorkspaceIdentity 13, CodexJsonlEvent 5.
- Durable R1 evidence: `logs/mutation/rounds/project-planning-durable-r1-run-49185046997/` + `survivors/register-r1-project-planning-durable-run-49185046997.csv` (77 rows, all in ZhinuPlanningExecutionHost.cs; dominant mutators: Boolean x25, String x24, Statement x21 as at baseline).
- Runner note: run 49185044677 (codex at 0182141) was terminated by the runner (exit 143, ~11.5 min into the engine) with no report produced; treated as infrastructure loss, not a measurement, and re-dispatched. No evidence was manufactured from it.
- R3 survivor hotspots (register-r3-security-codex-run-49191318031.csv, 228 rows): CodexExecAdapter 108, CodexEnvironmentPolicy 25, CodexProcess 24, WorkspacePathResolution 23, WorkspaceAdmission 17, WorkspaceIdentity 13, ExecutableAdmission 11, CodexJsonlEvent 5, CodexExecOptions 2. Batch 5 targets the environment-policy and process clusters.

## Attribution rule

A survivor disappears only when a test kills it; the round-over-round delta is attributed to the test batches between the two commits (R1 measured batch 1 = TqR2CodexWitnessTests + the ExecutableAdmission production fix with failing-first witness TQR_ADM12). Population changes (none so far) are reconciled in D-TQR11, never silently absorbed.

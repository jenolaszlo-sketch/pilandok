# D-TQ10 — Native baseline campaign register (Phase E, G-TQ05)

**Date:** 2026-12-13 (UTC) · **Commit under test:** `f3feb8e7d8155649187c6dc4a1b8762883e69dfa` (`f3feb8e`) · **Evidence:** `logs/mutation/baseline/<mode>/`

## 1. What was executed

Eight independent hosted campaigns were dispatched through `.github/workflows/mutation-ci.yml` (`workflow_dispatch`, input `mode`), each on `ubuntu-latest`, using the pinned native engine **Stryker.NET 5.2.0** (`dotnet tool restore`, MTP runner), `target-framework: net10.0`, `Release`, `mutation-level: Standard`, `concurrency: 4`. No campaign was simulated, sampled, or reconstructed: every result below is the engine's own schema-v2 JSON report, downloaded with `gh run download` and retained byte-for-byte (HTML view omitted, it is a derived renderer of the same JSON).

Two environment facts are recorded because they are part of the result's identity, not incidental: the hosted runner's SDK was **11.0.100** and its OS **Ubuntu 26.04.1 LTS** (both written into each `manifest.json` by the runner). The projects under mutation target `net10.0`, so the campaign cell is "Ubuntu / SDK 11 host → net10.0 assembly". It is not a Windows campaign and must not be read as one.

## 2. Campaign register

| # | Mode (component population) | Run | Campaign job | Duration | Commit | Status counts (K/T/S/CE/Ign/RE*) | DKR |
|---|---|---|---|---|---|---|---|
| C1 | `security-codex` (Pilandok.Execution.Codex) | 49047260798 | success | 13.4 min | `f3feb8e` | 508 / 35 / 359 / 243 / 208 / 0 | **58.59 %** |
| C2 | `security-authorization` (Pilandok.Execution.Authorization) | 49047267474 | success | 2.1 min | `f3feb8e` | 73 / 0 / 40 / 26 / 23 / 0 | **64.60 %** |
| C3 | `project-execution` (Pilandok.Execution) | 49047273767 | success | 23.9 min | `f3feb8e` | 2 888 / 4 / 0 / 152 / 504 / 0 | **100.00 %** |
| C4 | `project-execution-abstractions` (Pilandok.Execution.Abstractions) | 49047280561 | success | 27.5 min | `f3feb8e` | 1 744 / 0 / 0 / 62 / 407 / 0 | **100.00 %** |
| C5 | `project-planning` (Pilandok.Planning) | 49047287311 | success | 8.2 min | `f3feb8e` | 486 / 12 / 614 / 81 / 227 / 1 | **44.18 %** |
| C6 | `project-planning-ai` (Pilandok.Planning.AI) | 49047294243 | success | 1.8 min | `f3feb8e` | 164 / 2 / 259 / 27 / 66 / 0 | **38.77 %** |
| C7 | `project-planning-durable` (Pilandok.Planning.Durable) | 49047301192 | success | 1.8 min | `f3feb8e` | 40 / 2 / 94 / 7 / 27 / 0 | **29.85 %** |
| C8 | `full` (all seven component configs, sequential) | 49047308308 | success | 3.1 min | `f3feb8e` | 0 / 0 / 0 / 598 / 8 787 / 0 | **invalid (0 executed)** |

\* K = Killed, T = Timeout, S = Survived, CE = CompileError, Ign = Ignored, RE = RuntimeError. Statuses are the engine's own tokens, preserved verbatim.

**Definitive Kill Ratio (DKR)** = `Killed / (Killed + Survived)`. It is the only score used for qualification in this commission; the Stryker "mutation score" shown in the engine's markdown view is reported separately in D-TQ11 because it includes `Timeout` in the tested denominator, and that difference is the root of the historical score-formula flag F1 (D-TQ03).

## 3. Verification of every campaign

Each downloaded artifact was reconciled **independently of the engine** by `mutation/Verify-MutationResults.ps1` with `-ExpectedCommit f3feb8e…` (source fingerprint) and `-ExpectedComponents <mode> -Strict` (completeness):

| Campaign | Verifier result |
|---|---|
| C1–C7 | `RECONCILE-OK`, exit 0 — counts recomputed from the raw JSON, report SHA-256 recomputed against the manifest, commit bound, component present |
| C8 `full` | **`RECONCILE-FAIL[1]`, exit 1** — "no executed population … mutants generated: 9 385, tested: 0" |

## 4. The invalid C8 campaign, and why it is retained as evidence

The first implementation of `full` used one solution-wide `mutate` filter (`src/**/*.cs`). Under Stryker.NET 5.2.0 that produced a report with **9 385 generated mutants and zero executed tests** (all `Ignored`/`CompileError`) — a result that an unwary reading of the score alone would have accepted as "0 % mutation score, no survivors". The independent verifier refused it (exit 1). The `full` mode was then reimplemented as **sequential execution of the seven component configs with per-component retention**, and the verifier gained a permanent guard: a report with zero executed mutants can never qualify as campaign evidence.

The invalid report is committed (`logs/mutation/baseline/full/`) precisely so the failure mode is auditable. C8 is **not** used as qualification evidence; C1–C7 are the component evidence and supersede it.

## 5. Run-level caveat (recorded, not hidden)

At `f3feb8e` the workflow's gate jobs (`smoke`, `witnesses`) were still wired to run on `workflow_dispatch`, so the seven successful campaigns belong to runs whose *workflow conclusion* is `failure` while their `campaign` job concluded `success`. The cause was diagnosed (gate jobs are push/PR-only by design), fixed in `674a4d9` (`if: github.event_name != 'workflow_dispatch'`), and the fixed workflow passed its push gate at `a43120d` (run 49048212565: W1–W4 all `OK`, smoke `RECONCILE-OK`). No `src/` file differs between `f3feb8e` and the fixed commits — the campaign populations are therefore the same populations the fixed workflow would produce; the remediation re-runs in Phase H are dispatched from fixed commits and are green end-to-end.

## 6. Result against the commissioned thresholds (immediate, before remediation)

| Tier (D-TQ06) | Component | Threshold | Measured DKR | Result |
|---|---|---|---|---|
| Critical | Codex | ≥ 90 % | 58.59 % | **FAIL (−31.41 pp)** |
| Critical | Authorization | ≥ 90 % | 64.60 % | **FAIL (−25.40 pp)** |
| High | Execution | ≥ 85 % | 100.00 % | PASS |
| High | Abstractions | ≥ 85 % | 100.00 % | PASS |
| High | Planning | ≥ 85 % | 44.18 % | **FAIL** |
| Medium | Planning.AI | ≥ 80 % | 38.77 % | **FAIL** |
| Medium | Planning.Durable | ≥ 80 % | 29.85 % | **FAIL** |

This is the honest baseline: the predecessor's "100 %" results for Execution and Abstractions reproduce exactly and natively; every other component is substantially below its commissioned threshold, and the two Critical components are the worst-positioned to be ignored because their survivors sit on the authority/attachment and process-admission boundaries.

## Verdict

G-TQ05 baseline: **COMPLETE and native**. Seven component populations executed, independently reconciled, bound to commit and report hashes. One invalid campaign detected and rejected by the verifier (guard now permanent). Baseline attainment: 2 of 7 components meet their tier threshold; remediation is required and is the subject of Phase G/H.

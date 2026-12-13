# D-TQ03 — Historical mutation evidence reconciliation (Phase B, G-TQ02)

**Date:** 2026-12-13 (UTC) · Sources: `integration/INTEGRATION-01/logs/mutation/` (9 native schemaVersion-2 JSON reports + logs + per-mutant CSV registers), `release/IDENTITY-01/logs/mutation/reports-smoke/`, `release/RELEASE-01/logs/mutation-registers/`, D-PI101–D-PI145. All numbers below were **recomputed from the preserved native artifacts**, not taken from the historical prose.

## 0. Historical toolchain (common facts, independently verified)
| Fact | Value | Evidence |
|---|---|---|
| Engine | Stryker.NET **5.2.0** (`dotnet-stryker`, pinned, rollForward:false) | every `stryker-*.log` header; `.config/dotnet-tools.json`; nuget.org provenance hash in D-TQ02 |
| Test runner | **MTP** (logged "testrunner is currently in preview") | logs |
| OS / SDK | **Windows 11** workstation, SDK 10.0.401, runtimes 8.0.31/9.0.20/10.0.12, net10.0 target | `projectRoot`/paths in reports; D-PI114/118 |
| Config | mutation-level **Standard**, coverage-analysis **off**, disable-bail, concurrency 4, Release, solution `Pilandok.slnx` | configs at `b169d5f` |
| Runs | baseline 2026-12-09 10:22–13:18 (+0100), post-remediation 19:13–19:39; evidence sealed `b169d5f6` | logs/sealing commit |
| Tested tree | `D:\temp\pilandok-g5\pilandok`; no commit SHA inside any report (revision claim rests on prose + `git diff`, flag F11) | reports |

**Known-invalid run (excluded, preserved):** the first VsTest-runner attempt (162 created, 47 tested, 0 killed/47 survived) — xUnit-v3/VsTest activation defect (stryker-net#3920; D-PI117 control). Not counted anywhere below.

## 1. Campaign-by-campaign native reconciliation

Statuses are verbatim native values. `Tested` = Total − CompileError − Ignored. Score formulas: Framework `(Killed+Timeout)/(Killed+Timeout+Survived)` (what Stryker actually reported — flag F1); Strict DKR `Killed/(Killed+Survived)`.

| Campaign (config at `b169d5f`) | Total | Killed | Survived | Timeout | CompileErr | Ignored | RuntimeErr | Tested | Score | Strict DKR |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| M1 smoke baseline | 162 | 32 | 15 | 0 | 26 | 89 | 0 | 47 | 68.09% | 68.09% |
| M2 security-hufu baseline | 162 | 63 | 50 | 0 | 26 | 23 | 0 | 113 | 55.75% | 55.75% |
| M2 security-codex baseline | 1,353 | 499 | 371 | 32 | 243 | 208 | 0 | 902 | 58.87% | **55.32%** |
| M3 project-qingniao | 3,548 | **2,892** | **0** | 0 | 152 | 504 | 0 | 2,892 | 100% | 100% |
| M3 project-abstractions | 2,213 | **1,744** | **0** | 0 | 62 | 407 | 0 | 1,744 | 100% | 100% |
| M3 project-guihua | 1,421 | 485 | 615 | 12 | 81 | 227 | 1 | 1,113 | 44.69% | **43.58%** |
| M1 smoke post-remediation | 162 | 38 | 9 | 0 | 26 | 89 | 0 | 47 | **80.85%** | 80.85% |
| M2 security-hufu post | 162 | 73 | 40 | 0 | 26 | 23 | 0 | 113 | **64.60%** | 64.60% |
| M2 security-codex post | 1,353 | 505 | 365 | 32 | 243 | 208 | 0 | 902 | 59.53% | **55.99%** |

Claimed table (commission §6) vs native: "M1 32/15" ✓, "hufu 63/50, DKR 55.75%" ✓, "codex 499/371, 32 timeouts" ✓, "qingniao 2892/0" ✓ — all four historical leads are **correct on killed/survived/timeout**; the misleading parts are the exclusions (below).

## 2. Per-campaign determination (commission's classification set)

| Campaign | Executed? | Revision | Engine | Population complete? | Arithmetic | Maps to current | Witnesses executed? | Remediation re-mutated? | Classification |
|---|---|---|---|---|---|---|---|---|---|
| M1 smoke | yes (native, MTP) | pre-rename tree (g5), sealed b169d5f6 | Stryker 5.2.0 Standard, WT+net10.0 | yes (JSON+CSV) | yes | Hufu file → `Pilandok.Execution.Authorization/HufuExecutionAttachment.cs` (identity-identical content) | W-layer manual defect control + MW-F7 tests | yes (32→38 / 15→9) | **Verified and comparable** (and *re-executed* post-rename at IDENTITY-01: 162/26/89/38/9 = 80.85%, identical) |
| M2 security-hufu | yes | same | same | yes | yes | → `Pilandok.Execution.Authorization` (config renamed `git mv`) | W7/W8 witnesses; MW-F7 tests added | yes (63→73 / 50→40) | **Verified and comparable**; post-rename score **not re-executed** (transferred) |
| M2 security-codex | yes | same | same | yes | yes | → `Pilandok.Execution.Codex` | W1–W6 witnesses; MW-F2/MW-F4 tests added | yes (499→505 / 371→365) | **Verified and comparable**; post-rename **not re-executed** (transferred) |
| M3 project-qingniao | yes | same | same | yes | yes (2892+152+504=3548) | → `Pilandok.Execution` (renamed config) | — | not needed (0 survivors) | **Verified but non-comparable as a 100% claim** — see §3; the executed-scope discrimination is verified |
| M3 project-abstractions | yes (direct invocation, no runner mode) | same | same | yes (1744+62+407=2213) | yes | → `Pilandok.Execution.Abstractions` | — | — | Same as qingniao |
| M3 project-guihua | yes | same | same | yes | yes (485+615+12+81+227+1=1421) | → `Pilandok.Planning` core only (Baize/Zhinu excluded then; now separate packages) | — | — | **Verified but non-comparable** (scope shrank; planning now split into 3 components) |
| W1–W8 semantic witnesses | yes (isolated clone) | candidate tree | — | n/a (defect-demonstration runs) | 8/8 detected, clean 8× exit 0 | n/a | n/a | MW-* tests added to candidate | **Verified** (isolated-clone defect demonstrations) |
| M4 full | **never executed** — `stryker.full.json` did not exist at `b169d5f` | — | — | — | — | — | — | — | **Unsupported (as a result)**; the promise is now fulfilled by this commission (config added at `faac8f8`, executed in D-TQ10) |
| M5 incremental | never executed | — | — | — | — | — | — | — | **Unavailable** |
| planning-ai / planning-durable scopes | **never executed by any campaign** | — | — | — | — | → `Pilandok.Planning.AI`, `Pilandok.Planning.Durable` | — | — | **Unavailable** (no historical evidence at all) |

## 3. The historical "100%" (commission Q9) — determination

The `2892/0/100%` (qingniao) and `1744/0/100%` (abstractions) results are **arithmetically correct and natively executed**:
- qingniao: 3,548 generated → **656 never executed** (152 CompileError + 504 Ignored "removed by block already covered filter") → 2,892 tested → 2,892 killed, 0 survived.
- abstractions: 2,213 generated → 469 never executed (62 CE + 407 Ignored) → 1,744 tested → 1,744 killed.

So 100% = `killed/tested` over **81.6% (qingniao) / 78.8% (abstractions)** of the generated population, under **Standard** operators only, coverage-analysis off, single project, Windows, net10.0. It is evidence of **genuine behavioural discrimination in the executed scope** (the same runner demonstrably reports survivors elsewhere: 50/371/615 survivors in hufu/codex/guihua — so 0 is not a reporting artifact), **not** evidence of defect-free or exhaustively mutated code. Correct classification for use in this commission: *verified but non-comparable at face value; comparable only when restated as executed-scope evidence with the CE/Ignored exclusions preserved.*

## 4. Historical claim errors found (carried to D-TQ04 supersession register)
1. **F1**: historical "conservative" score claim false — Stryker counted `Timeout` as detected; strict DKR for codex baseline is 55.32% (not 58.87) and post 55.99% (not 59.53).
2. **F2**: CompileErrors were folded into "Ignored" in the manifest rows for the 100% scopes (152 + 62 CE hidden).
3. **F3**: smoke manifest row wrong (created 47/CE 0/Ignored 0 vs native 162/26/89/47 tested).
4. **F4**: guihua created/tested wrong by 35 (1,386/1,098 claimed vs 1,421/1,113 native).
5. **F5**: CSV row-count paradox explained (quoted `Replacement` fields with embedded newlines; CSV parsing reconciles exactly) — no data error.
6. **F6**: "single-file smoke" mislabel — 3 files generated (2 mutating files wholly Ignored).
7. **F8**: two remediation kill-claims are **not supported** by the preserved registers (`HufuProviderStartAuthorizer.cs` ids 158/160 null-coalescing; `CodexEnvironmentPolicy.cs` ids 32/34/38/40 remain Survived post-run).
8. **F9**: equivalence-class counts don't close (≈355 claimed vs 421 security survivors; no per-mutant class assignment preserved).
9. **F10/F11/F12/F13/F14**: no preserved hash manifest for reports; no commit SHA in artifacts; stale receipt rows; D-PI115 scope claim wrong; MTP-preview caveat unrecorded.

## Verdict (Phase B gate)
Historical evidence is **substantially verified** natively; the four named leads are arithmetically correct; the 100% result is **genuine but scope-restricted**; a set of prose-level errors (superseded in D-TQ04) and two unsupported kill-claims must not be carried forward as facts. Every executed campaign maps onto a current Pilandok component; only the smoke scope has post-rename native evidence.
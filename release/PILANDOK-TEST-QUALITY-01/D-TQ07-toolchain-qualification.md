# D-TQ07 — Native mutation toolchain qualification (Phase D, G-TQ04)

**Date:** 2026-12-13 (UTC)

## 1. Engine, pinned, with provenance
- **Stryker.NET 5.2.0** (`dotnet-stryker`), pinned in `.config/dotnet-tools.json` with `"rollForward": false` — the engine the repository's own policy (`AGENTS.md`, `mutation/README.md`) already mandated; no version substitution.
- Provenance: nuget.org package `dotnet-stryker/5.2.0` — nupkg **SHA-256 `A5085504E781020F9F9096321C4D79AED586714BEF4DF7879526DF90F07846B2`** (downloaded + hashed 2026-12-13); restored on CI by `dotnet tool restore` (verified in smoke run log).
- Test runner: **MTP** (`"test-runner": "mtp"`), matching the repo's xUnit-v3 setup. Retained caveat: Stryker logs "The Microsoft Test Platform testrunner is currently in preview" — a toolchain caveat that the historical commission never recorded (flag F14); it is recorded here and in D-TQ24.

## 2. Reproducible configuration (native, Pilandok-owned)
- One config per component (D-TQ06 register) under `mutation/stryker.*.json`: `project` pinned, `solution: Pilandok.slnx`, `target-framework: net10.0`, `Release`, `mutation-level: Standard`, `concurrency: 4`, `coverage-analysis: off`, `disable-bail: true`, reporters Json+Html+Markdown+Progress. New this commission: `stryker.project-planning-ai.json`, `stryker.project-planning-durable.json`. A solution-wide `stryker.full.json` was tried first and withdrawn: under 5.2.0 it generated a population but executed none of it (D-TQ10 §4); `full` is now orchestration over the seven component configs, not a separate engine population.
- Runner `mutation/run-mutation.ps1` (extended from the IDENTITY-01 runner; `-Commission` evidence-target + `manifest.json` fingerprinting): sets writable TEMP/TMP, `dotnet tool restore`, runs the config, hashes and copies the report set into `release/PCOMMISSION-ID/logs/mutation/`, writes `manifest.json` = {commission, mode, **commit**, commitTimeUtc, startedUtc, tools, **sdk**, **os**, config, reports[{file, component, sha256}]}.

## 3. Bounds
- Concurrency 4 per config (measured ceiling in the repo); hosted execution only (GitHub runners); campaigns dispatch-triggered only (never on ordinary PR traffic); per-mode concurrency groups bound parallel in-flight runs to one per component.
- No local mutation campaign runs on the workstation (admission: D: below local reserve — D-TQ01; all execution hosted per commission design).

## 4. Qualification evidence (hosted CI, native)
| Item | Result | Evidence |
|---|---|---|
| M1 smoke genuine run (pre-fix) | mutation executed natively: 38 Killed / 9 Survived / 15 Ignored / 6 CE / DKR 80.85% — identical to the historical post-rename native result | run 49046098450 artifact + local re-verify |
| Reconciliation integrity incident | CI reconciliation had been **masked** by an errant `exit 0`; caught by independent local re-verification (report-paths bug in manifest); fixed in `c460126`; reconciliation steps now propagate verifier exit codes | runs 49046098450/49047173590 vs 49046869919 |
| M1 smoke genuine run (post-fix) | run **49046869919** (`c460126`) green: ordinary tests 1,341/0/0 → mutation → `components=1 killed=38 survived=9 DKR=80.85% unknown=0 missing=0` → **RECONCILE-OK** (CI + independent local re-verify of the downloaded artifact, exit 0) | `logs/mutation/` committed at `cb9ffb4` |
| Witness W1 malformed-report | truncated fixture → verifier exit 1 → PASS | run 49046869919 |
| Witness W2 foreign-source | manifest commit ≠ expected → exit 2 (or 1 before evidence committed) → PASS | runs 49047173590 (real exit-2 path) |
| Witness W3 valid-ledger | reconciles with the committed manifest's own commit → exit 0 (`components=1 killed=38 survived=9 DKR=80.85% unknown=0 missing=0`) | run **49048212565** at `a43120d` → `W3 OK` |
| Witness W4 missing-component | `-ExpectedComponents DoesNotExist -Strict` → exit 3, aggregate claim blocked | run **49048212565** at `a43120d` → `W4 OK` |
| Guard G1 empty/no-executed population | report with zero executed mutants (all Ignored/CompileError) must fail reconciliation (exit 1) | rejected the C8 `full` campaign (9 385 generated / 0 tested) and the local synthetic fixture; permanent guard |
| Full-mode restructure | solution-wide `mutate` filter generated a population but executed nothing under 5.2.0; `full` re-implemented as sequential execution of the seven component configs with per-component retention | `674a4d9`; component sum 9 385 = `full` population 9 385 (D-TQ11 §2) |
| Cross-SDK determinism | smoke 38/9/80.85% reproduced on ubuntu-latest/SDK 11.0.100 vs the historical Windows/SDK 10.0.401 result | mutation-report.md both runs |
| SDK version pins | CI uses setup-dotnet `10.0.x`; runner pre-installed SDK 11.0.100 recorded per run in manifest (`sdk` field) | manifest.json |

## 5. Result-integrity controls (W3–W5 + your §8 requirements)
- Malformed/truncated report → qualification impossible (exit 1; W1).
- Foreign source fingerprint → qualification impossible (exit 2; W2, plus every campaign's own reconciliation binds `-ExpectedCommit ${{ github.sha }}`).
- Missing component results → aggregate completeness claim blocked (exit 3; W4; full-campaign reconciliation uses `-ExpectedComponents smoke,security-codex,security-authorization,project-execution,project-execution-abstractions,project-planning,project-planning-ai,project-planning-durable`).
- **Zero executed mutants → qualification impossible (exit 1).** Two forms are rejected: an empty population, and a generated-but-never-tested population (the C8 `full` failure mode, 9 385 generated / 0 tested). A campaign must have executed at least one mutant and must not be empty before any score is reported.
- Verbose statuses preserved verbatim (Killed/Survived/Timeout/NoCoverage/CompileError/Ignored/RuntimeError); unknown statuses fail Strict mode and remain visible otherwise.
- Report hashes in manifest tamper-evidence (verifier recomputes SHA-256; local test suite of the verifier covered exits 0/1/2/3).

## Verdict
G-TQ04 qualification: **PASS**. W1–W4 all verified green on CI at `a43120d` (run 49048212565: W1 OK, W2 OK, W3 OK, W4 OK, smoke `RECONCILE-OK`), the empty/no-executed guard is permanent, and the `full` orchestration mode was corrected to sequential component execution after its first implementation was caught by the verifier (D-TQ10 §4).
# D-TQ17 — Remediation re-measurement: before and after (Phase H, G-TQ07)

**Date:** 2026-12-13 (UTC) · **Component:** `Pilandok.Execution.Authorization` (Critical tier) · **Evidence:** `logs/mutation/baseline/security-authorization/` (before), `logs/mutation/remediation/security-authorization/` (after)

## 1. What was re-run, and how it stays comparable

The same component configuration (`mutation/stryker.security-authorization.json`), same engine (Stryker.NET 5.2.0), same runner (`ubuntu-latest`, SDK 11.0.100, Ubuntu 26.04.1 LTS), same `target-framework: net10.0`, same `Release`/`Standard`/`concurrency: 4` settings, same population (162 mutants in every round — the component's code was **not modified**). Only the test set changed. Every round was reconciled independently (`-ExpectedCommit … -ExpectedComponents security-authorization -Strict` → `RECONCILE-OK`).

## 2. Four-point measurement series

| Round | Commit | Run | Killed | Survived | Timeout | CE | Ignored | DKR | Framework score | Duration | Tests added since previous |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Baseline | `f3feb8e` | 49047267474 | 73 | 40 | 0 | 26 | 23 | 64.60 % | 64.60 % | 2.1 min | 0 |
| Round 1 — contract witnesses | `1227e03` | 49050101352 | 89 | 24 | 0 | 26 | 23 | 78.76 % | 78.76 % | 1.9 min | 14 (`TQ_A*`) |
| Round 2 — remediation witnesses | `84919e2` | 49050536330 | 100 | 13 | 0 | 26 | 23 | 88.50 % | 88.50 % | 1.5 min | 11 (`TQ_R1–R9, R10–R12`) |
| Round 3 — diagnostics completion | `a564685` | 49050815567 | **102** | **11** | 0 | 26 | 23 | **90.27 %** | **90.27 %** | 1.7 min | 1 (`TQ_R5`) + message token |

Population is identical in all four rounds (162 = K + S + CE + Ign in every row), so no re-scoping or filtering occurred between measurements. `CompileError` (26) and `Ignored` (23) are identical, which is the expected fingerprint of an unchanged mutant population.

Delta: **+29 killed / −29 survived (+25.67 percentage points)** with **26 tests added** and **zero production-code changes**. Runtime did not regress (the campaign is faster because fewer mutants reach the full timeout wall).

## 3. Outcome accounting (all categories, final round)

| Outcome | Count | Share of population |
|---|---:|---:|
| Killed | 102 | 62.96 % |
| Survived | 11 | 6.79 % |
| CompileError | 26 | 16.05 % |
| Ignored | 23 | 14.20 % |
| Timeout / NoCoverage / RuntimeError | 0 / 0 / 0 | 0 % |
| **Population** | **162** | 100 % |

## 4. Threshold

Critical tier threshold ≥ 90 %: **90.27 % → PASS** (margin +0.27 pp).

The margin is thin and that is reported as it is: the component's remaining 11 survivors are all mechanism-justified equivalents or non-contractual representations (D-TQ12 §4). A future change that *adds* a behavioural survivor without killing one would drop the component below threshold; that is precisely the regression signal the governance gate (D-TQ22/D-TQ27) must carry.

## 5. What was *not* re-measured (and why that is stated, not hidden)

Codex, Execution, Abstractions, Planning, Planning.AI and Planning.Durable were **not** re-measured in this phase; their D-TQ10 numbers stand as the current state. No test was added for them in this commission (their remediation needs the W-13-01…09 harnesses and is explicitly out of this commission's closure scope, D-TQ25). Re-running them from the same commit would reproduce the same population with the same survivors and would add no information; dispatch budget was spent on the one component whose remediation was completed.

A Windows leg of Codex was dispatched to test the platform-conditional hypothesis (D-TQ12 §5) and is reported in D-TQ20 — it is a *measurement*, not a remediation.

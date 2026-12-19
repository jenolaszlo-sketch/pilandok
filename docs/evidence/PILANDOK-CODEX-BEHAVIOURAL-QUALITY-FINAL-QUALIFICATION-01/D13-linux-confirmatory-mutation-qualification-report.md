# D13 — Linux Confirmatory Mutation Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

**Status: COMPLETE — Campaign executed, reconciled, and gate assessed.**

---

## 1. Campaign Plan

| Property | Value |
|----------|-------|
| Run ID | 50489261216 |
| OS | ubuntu-latest |
| Mode | security-codex |
| Commit | `956cc061043ef09a1d9e3e193631cfb9e2bcc1cb` (advanced from `7e10a6b6` due to workflow fix) |
| Tests | 284 (Codex) / 1792 (full) |
| Engine elapsed | ~63 minutes |
| Engine exit code | 0 |

---

## 2. Expected vs Actual Results

| Metric | Predecessor (CDC1) | Actual (This Commission) | Gate |
|--------|-------------------|--------------------------|------|
| Killed | 641 | **635** | — |
| Survived | 230 | **234** | — |
| Timeout | 30 | **32** | — |
| Ignored | 209 | **209** | — |
| CompileError | 243 | **243** | — |
| Executed (K+S) | 871 | **869** | — |
| **Governing DKR** | **73.59%** | **73.07%** | **90%** |
| Engine raw score | 74.47% | 74.03% | — |
| Reconciliation | RECONCILE-OK | **RECONCILE-OK** | Required |

---

## 3. Campaign Results

| Field | Value |
|-------|-------|
| Run ID | 50489261216 |
| Started | 2026-12-19T13:34:29.7860152Z |
| Completed | 2026-12-19T14:43:29Z (approx) |
| Engine exit code | 0 |
| Engine elapsed | ~63 minutes |
| Total mutants | 1353 |
| Killed | 635 |
| Survived | 234 |
| Timeout | 32 |
| Ignored | 209 |
| CompileError | 243 |
| Executed | 869 |
| **DKR** | **73.07%** |
| Engine raw score | 74.03% |
| Reconciliation status | RECONCILE-OK (independent recount matches engine) |
| Independent reconciliation | RECONCILE-OK (`unknown=0`, `missing=0`, `complete=true`) |
| Baseline regression | Passed (ordinary tests before mutation: exit code 0) |
| Infrastructure fixes verified | `runner.temp` fix verified — "Ordinary tests before mutation" step passed on Linux for the first time in this commission |

---

## 4. Per-File Results

| File | Killed | Survived | Timeout | Ignored | CompileError | Total |
|------|--------|----------|---------|---------|--------------|-------|
| CodexEnvironmentPolicy.cs | 18 | 26 | 0 | 6 | 0 | 50 |
| CodexExecAdapter.cs | 281 | 102 | 26 | 92 | 101 | 602 |
| CodexExecOptions.cs | 51 | 3 | 0 | 14 | 0 | 68 |
| CodexJsonlEvent.cs | 48 | 5 | 0 | 1 | 23 | 77 |
| CodexProcess.cs | 83 | 23 | 4 | 28 | 7 | 145 |
| CodexSandboxMode.cs | 0 | 0 | 0 | 0 | 0 | 0 |
| CodexTerminationReport.cs | 0 | 0 | 0 | 0 | 0 | 0 |
| ExecutableAdmission.cs | 49 | 15 | 0 | 21 | 42 | 127 |
| WorkspaceAdmission.cs | 36 | 17 | 0 | 15 | 41 | 109 |
| WorkspaceIdentity.cs | 12 | 14 | 0 | 5 | 13 | 44 |
| WorkspacePathResolution.cs | 57 | 29 | 2 | 27 | 16 | 131 |

---

## 5. Reconciliation Evidence

| Artifact | Location |
|----------|----------|
| Engine log | `raw/security-codex-CDC2-run-50489261216/engine-logs/` |
| Mutation report | `raw/security-codex-CDC2-run-50489261216/reports-security-codex/reports/mutation-report.json` |
| Manifest | `raw/security-codex-CDC2-run-50489261216/manifest.json` |
| Mutation report SHA-256 | `A3A9DE36BBB762641AEC2E3B990F587014871680F23A4B6BC32ABD9C3D1C72DA` |

---

## 6. Gate Assessment

| Criterion | Status |
|-----------|--------|
| DKR ≥ 90% | **FAIL** — 73.07% (90% requires 783 kills; have 635; deficit 148) |
| Reconciliation RECONCILE-OK | **PASS** |
| No unknown/missing mutants | **PASS** (`unknown=0`, `missing=0`, `complete=true`) |
| Engine exit code 0 | **PASS** |
| Infrastructure fixes verified | **PASS** (Linux `runner.temp` fix unblocked campaign execution) |

---

## 7. Remediation Feasibility Assessment

Linux governing DKR is 73.07%, 16.93 points below the 90% gate. Closing the gap requires 148 additional kills out of 234 survivors.

**Even under the most optimistic witness-only scenario** (killing every survivor in the largest cluster, CodexExecAdapter.cs with 102 survivors):

- Best achievable: (635 + 102) / 869 = 84.8% — still **below 90%**.

To reach 90% (783 kills), 148 of 234 survivors must be killed (63% kill rate on remaining survivors). Witness-based remediation targets individual mutants and cannot realistically achieve this without production code changes, which are out of scope per D10 (no production changes) and the commission constraint against weakening tests or introducing exclusions.

**Linux does not meet the 90% governing DKR gate.**

---

*This report was completed after the Linux campaign (run 50489261216) was dispatched, executed, and independently reconciled from raw engine JSON.*

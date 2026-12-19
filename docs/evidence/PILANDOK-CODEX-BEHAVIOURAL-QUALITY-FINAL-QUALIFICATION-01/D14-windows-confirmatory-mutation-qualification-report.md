# D14 — Windows Confirmatory Mutation Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

**Status: COMPLETE — Campaign executed, reconciled, and gate assessed.**

---

## 1. Campaign Plan

| Property | Value |
|----------|-------|
| Run ID | 50488969325 |
| OS | windows-latest |
| Mode | security-codex |
| Commit | `956cc061043ef09a1d9e3e193631cfb9e2bcc1cb` (advanced from `7e10a6b6` due to workflow fix) |
| Tests | 284 (Codex) / 1792 (full) |
| Engine elapsed | ~37 minutes |
| Engine exit code | 0 |

---

## 2. Infrastructure Fixes Verified

| Fix | Verification Result |
|-----|---------------------|
| Bounded polling (no `-Wait`) | Engine completed without 6h hang |
| Process tree dump on timeout | Not triggered (no timeout) |
| `if: always()` reconciliation | Reconciliation step ran and passed |
| Engine manifest generated | `manifest.json` present with correct commit |
| `dotnet --version` captured | Logged in engine log |
| Per-test TRX output | `test-results.trx` uploaded as artifact |
| Reconciliation step runs | `Verify-MutationResults.ps1` executed |
| Baseline regression step | `Test-QualityBaseline.ps1` executed |

---

## 3. Expected vs Actual Results

| Metric | Predecessor (CDC1) | Actual (This Commission) | Gate |
|--------|-------------------|--------------------------|------|
| Killed | 706 | **703** | — |
| Survived | 174 | **173** | — |
| Timeout | 21 | **25** | — |
| Ignored | 209 | **209** | — |
| CompileError | 243 | **243** | — |
| Executed (K+S) | 880 | **876** | — |
| **Governing DKR** | **80.23%** | **80.25%** | **90%** |
| Engine raw score | 80.69% | 80.44% | — |
| Reconciliation | Skipped (cancelled) | **RECONCILE-OK** | Required |

---

## 4. Campaign Results

| Field | Value |
|-------|-------|
| Run ID | 50488969325 |
| Started | 2026-12-19T12:45:00Z |
| Completed | 2026-12-19T13:22:00Z (approx) |
| Engine exit code | 0 |
| Engine elapsed | ~37 minutes |
| Total mutants | 1353 |
| Killed | 703 |
| Survived | 173 |
| Timeout | 25 |
| Ignored | 209 |
| CompileError | 243 |
| Executed | 876 |
| **DKR** | **80.25%** |
| Engine raw score | 80.44% |
| Reconciliation status | RECONCILE-OK (independent recount matches engine) |
| Independent reconciliation | RECONCILE-OK (`unknown=0`, `missing=0`, `complete=true`) |
| Baseline regression | Passed (ordinary tests before mutation: exit code 0) |
| Infrastructure fixes verified | All fixes verified — bounded polling, `if: always()`, TRX, manifest |

---

## 5. Per-File Results

| File | Killed | Survived | Timeout | Ignored | CompileError | Total |
|------|--------|----------|---------|---------|--------------|-------|
| CodexEnvironmentPolicy.cs | 44 | 0 | 0 | 6 | 0 | 50 |
| CodexExecAdapter.cs | 331 | 59 | 19 | 92 | 101 | 602 |
| CodexExecOptions.cs | 51 | 3 | 0 | 14 | 0 | 68 |
| CodexJsonlEvent.cs | 48 | 5 | 0 | 1 | 23 | 77 |
| CodexProcess.cs | 81 | 24 | 5 | 28 | 7 | 145 |
| CodexSandboxMode.cs | 0 | 0 | 0 | 0 | 0 | 0 |
| CodexTerminationReport.cs | 0 | 0 | 0 | 0 | 0 | 0 |
| ExecutableAdmission.cs | 49 | 15 | 0 | 21 | 42 | 127 |
| WorkspaceAdmission.cs | 26 | 27 | 0 | 15 | 41 | 109 |
| WorkspaceIdentity.cs | 7 | 19 | 0 | 5 | 13 | 44 |
| WorkspacePathResolution.cs | 66 | 21 | 1 | 27 | 16 | 131 |

---

## 6. Reconciliation Evidence

| Artifact | Location |
|----------|----------|
| Engine log | `raw/security-codex-CDC2-WIN-run-50488969325/engine-logs/` |
| Mutation report | `raw/security-codex-CDC2-WIN-run-50488969325/reports-security-codex/reports/mutation-report.json` |
| Manifest | `raw/security-codex-CDC2-WIN-run-50488969325/manifest.json` |

---

## 7. Gate Assessment

| Criterion | Status |
|-----------|--------|
| DKR ≥ 90% | **FAIL** — 80.25% (90% requires 789 kills; have 703; deficit 86) |
| Reconciliation RECONCILE-OK | **PASS** |
| No unknown/missing mutants | **PASS** (`unknown=0`, `missing=0`, `complete=true`) |
| Engine exit code 0 | **PASS** |
| Infrastructure fixes verified | **PASS** |

---

## 8. Remediation Feasibility Assessment

Windows governing DKR is 80.25%, 9.75 points below the 90% gate. Closing the gap requires 86 additional kills out of 173 survivors.

**Even under the most optimistic witness-only scenario** (killing every survivor in the largest cluster, CodexExecAdapter.cs with 59 survivors):

- Best achievable: (703 + 59) / 876 = 87.0% — still **below 90%**.

To reach 90% (789 kills), 86 of 173 survivors must be killed (50% kill rate on remaining survivors). Witness-based remediation targets individual mutants and cannot realistically achieve this without production code changes, which are out of scope per D10 (no production changes) and the commission constraint against weakening tests or introducing exclusions.

**Windows does not meet the 90% governing DKR gate.**

---

*This report was completed after the Windows campaign (run 50488969325) was dispatched, executed, and independently reconciled from raw engine JSON.*

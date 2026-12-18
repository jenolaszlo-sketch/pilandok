# D14 — Windows Confirmatory Mutation Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

**Status: PENDING — Campaign not yet dispatched**

---

## 1. Campaign Plan

| Property | Value |
|----------|-------|
| Run ID | TBD |
| OS | windows-latest |
| Mode | security-codex |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Tests | 284 (Codex) / 1778 (full) |
| Expected runtime | ~30-40 minutes (engine ~37 min + overhead) |

---

## 2. Infrastructure Fixes to Verify

| Fix | Expected Behavior |
|-----|-------------------|
| Bounded polling (no `-Wait`) | Engine completes within 5h, returns exit code |
| Process tree dump on timeout | Logs child PIDs if engine exceeds 5h |
| `if: always()` reconciliation | Runs even if mutation step fails |
| Engine manifest generated | `manifest.json` with commit, tool, SDK, OS, report hashes |
| `dotnet --version` captured | Logged in engine log |
| Per-test TRX output | `test-results.trx` uploaded as artifact |
| Reconciliation step runs | `Verify-MutationResults.ps1` executes |
| Baseline regression step | `Test-QualityBaseline.ps1` executes |

---

## 3. Expected Results (Baseline Comparison)

| Metric | Predecessor (CDC1) | Expected | Gate |
|--------|-------------------|----------|------|
| Killed | 706 | ≥ 706 | — |
| Survived | 174 | ≤ 174 | — |
| Timeout | 21 | ≤ 21 | — |
| Executed | 880 | ≈ 880 | — |
| **DKR** | **80.23%** | **≥ 90%** | **90%** |
| Engine raw score | 80.69% | — | — |
| Reconciliation | **Skipped** (cancelled) | **RECONCILE-OK** | Required |

---

## 3. Campaign Results (To Be Filled)

| Field | Value |
|-------|-------|
| Run ID | — |
| Started | — |
| Completed | — |
| Engine exit code | — |
| Engine elapsed | — |
| Total mutants | — |
| Killed | — |
| Survived | — |
| Timeout | — |
| Ignored | — |
| CompileError | — |
| Executed | — |
| **DKR** | **—** |
| Engine raw score | — |
| Reconciliation status | — |
| Independent reconciliation | — |
| Baseline regression | — |
| Step timeout triggered | — |
| Process tree dumped | — |

---

## 4. Per-File Results (To Be Filled)

| File | Killed | Survived | Timeout | Ignored | CompileError | Total |
|------|--------|----------|---------|---------|--------------|-------|
| CodexEnvironmentPolicy.cs | — | — | — | — | — | 50 |
| CodexExecAdapter.cs | — | — | — | — | — | 602 |
| CodexExecOptions.cs | — | — | — | — | — | 68 |
| CodexJsonlEvent.cs | — | — | — | — | — | 77 |
| CodexProcess.cs | — | — | — | — | — | 145 |
| CodexSandboxMode.cs | — | — | — | — | — | 0 |
| CodexTerminationReport.cs | — | — | — | — | — | 0 |
| ExecutableAdmission.cs | — | — | — | — | — | 127 |
| WorkspaceAdmission.cs | — | — | — | — | — | 109 |
| WorkspaceIdentity.cs | — | — | — | — | — | 44 |
| WorkspacePathResolution.cs | — | — | — | — | — | 131 |

---

## 4. Reconciliation Evidence

| Artifact | Location |
|----------|----------|
| Engine log | `raw/security-codex-CDC2-WIN-run-<RUN_ID>/engine-logs/` |
| Mutation report | `raw/security-codex-CDC2-WIN-run-<RUN_ID>/reports-security-codex/reports/mutation-report.json` |
| Reconciliation JSON | `raw/security-codex-CDC2-WIN-run-<RUN_ID>/reconciliation.json` |
| Manifest | `raw/security-codex-CDC2-WIN-run-<RUN_ID>/manifest.json` |

---

## 5. Gate Assessment

| Criterion | Status |
|-----------|--------|
| DKR ≥ 90% | **Pending** |
| Reconciliation RECONCILE-OK | **Pending** |
| No unknown/missing mutants | **Pending** |
| Engine exit code 0 | **Pending** |
| Infrastructure fixes verified | **Pending** |

---

## 5. Infrastructure Validation

| Fix | Verification Method |
|-----|---------------------|
| Bounded polling | Engine completes without 6h hang |
| Process tree dump | Logged if timeout triggered |
| `if: always()` reconciliation | Step runs even on mutation failure |
| Engine manifest | `manifest.json` present with correct commit |
| `dotnet --version` | Logged in engine log |
| TRX test results | `test-results.trx` uploaded |
| Reconciliation step | Exit code 0, RECONCILE-OK |
| Baseline regression | Exit code 0 |

---

*This report will be completed after the Windows campaign is dispatched and reconciled.*
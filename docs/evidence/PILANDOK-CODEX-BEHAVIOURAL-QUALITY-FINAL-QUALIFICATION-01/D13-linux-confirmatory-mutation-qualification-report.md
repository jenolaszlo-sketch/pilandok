# D13 — Linux Confirmatory Mutation Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

**Status: PENDING — Campaign not yet dispatched**

---

## 1. Campaign Plan

| Property | Value |
|----------|-------|
| Run ID | TBD |
| OS | ubuntu-latest |
| Mode | security-codex |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Tests | 284 (Codex) / 1778 (full) |
| Expected runtime | ~15-20 minutes |

---

## 2. Expected Results (Baseline Comparison)

| Metric | Predecessor (CDC1) | Expected | Gate |
|--------|-------------------|----------|------|
| Killed | 641 | ≥ 641 | — |
| Survived | 230 | ≤ 230 | — |
| Timeout | 30 | ≤ 30 | — |
| Executed | 871 | ≈ 871 | — |
| **DKR** | **73.59%** | **≥ 90%** | **90%** |
| Reconciliation | RECONCILE-OK | RECONCILE-OK | Required |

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
| Engine log | `raw/security-codex-CDC2-run-<RUN_ID>/engine-logs/` |
| Mutation report | `raw/security-codex-CDC2-run-<RUN_ID>/reports-security-codex/reports/mutation-report.json` |
| Reconciliation JSON | `raw/security-codex-CDC2-run-<RUN_ID>/reconciliation.json` |
| Manifest | `raw/security-codex-CDC2-run-<RUN_ID>/manifest.json` |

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

*This report will be completed after the Linux campaign is dispatched and reconciled.*
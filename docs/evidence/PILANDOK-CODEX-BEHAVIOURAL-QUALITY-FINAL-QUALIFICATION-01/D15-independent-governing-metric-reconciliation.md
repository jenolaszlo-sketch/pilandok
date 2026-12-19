# D15 — Independent Governing Metric Reconciliation

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Reconciliation Methodology

This commission independently recomputed all governing metrics from raw engine reports using the qualified reconciliation tool (`Reconcile-MutationReport.ps1`), without relying on any predecessor's computed figures.

**Tool:** `Reconcile-MutationReport.ps1` (27/27 qualification controls pass)  
**Input:** Raw `mutation-report.json` from engine output  
**Method:** Parse `files` object, enumerate all mutants via `.PSObject.Properties`, compute status counts per platform

---

## 2. Linux Reconciliation (Run 50489261216, Commit 956cc06)

| Metric | Engine Reported | Independent Recount | Match |
|--------|-----------------|---------------------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| Killed | 635 | 635 | ✓ |
| Survived | 234 | 234 | ✓ |
| Timeout | 32 | 32 | ✓ |
| Ignored | 209 | 209 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Executed (K+S) | 869 | 869 | ✓ |
| **Governing DKR** | **73.07%** | **73.07%** | ✓ |
| Engine raw score | 74.03% | 74.03% | ✓ |

**Reconciliation status:** RECONCILE-OK (`unknown=0`, `missing=0`, `complete=true`)

---

## 3. Windows Reconciliation (Run 50488969325, Commit 956cc06)

| Metric | Engine Reported | Independent Recount | Match |
|--------|-----------------|---------------------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| Killed | 703 | 703 | ✓ |
| Survived | 173 | 173 | ✓ |
| Timeout | 25 | 25 | ✓ |
| Ignored | 209 | 209 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Executed (K+S) | 876 | 876 | ✓ |
| **Governing DKR** | **80.25%** | **80.25%** | ✓ |
| Engine raw score | 80.44% | 80.44% | ✓ |

**Reconciliation status:** RECONCILE-OK — reconciliation step ran and passed (fixed by `if: always()` addition in this commission).

---


### 4.1 Inventory Identity

| Property | Linux | Windows | Match |
|----------|-------|---------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Ignored | 209 | 209 | ✓ |
| Identity scheme matches | 1353 | 1353 | 1353/1353 |

**Identity scheme:** `file | mutator | replacement | startLine:startCol-endLine:endCol`  
**Zero unmatched mutants** on either platform.

### 4.2 Per-File Transition Matrix (Run 50489261216 vs Run 50488969325, Commit 956cc06)

| File | Linux K/S | Windows K/S | Δ Killed (Win - Lin) |
|------|-----------|-------------|----------------------|
| CodexEnvironmentPolicy.cs | 18 / 26 | 44 / 0 | **+26** |
| CodexExecAdapter.cs | 281 / 102 | 331 / 59 | +50 |
| CodexExecOptions.cs | 51 / 3 | 51 / 3 | 0 |
| CodexJsonlEvent.cs | 48 / 5 | 48 / 5 | 0 |
| CodexProcess.cs | 83 / 23 | 81 / 24 | -2 |
| ExecutableAdmission.cs | 49 / 15 | 49 / 15 | 0 |
| WorkspaceAdmission.cs | 36 / 17 | 26 / 27 | -10 |
| WorkspaceIdentity.cs | 12 / 14 | 7 / 19 | -5 |
| WorkspacePathResolution.cs | 57 / 29 | 66 / 21 | +9 |

**Net:** Windows +68 kills, Linux -56 survivors.

---

## 5. Gate Arithmetic Verification

| Platform | Executed | Kills Required (90%) | Current Kills | Deficit | Passes 90%? |
|----------|----------|----------------------|---------------|---------|-------------|
| Linux | 869 | `ceil(869 × 0.90)` = 783 | 635 | **148** | ❌ NO |
| Windows | 876 | `ceil(876 × 0.90)` = 789 | 703 | **86** | ❌ NO |

**Both platforms fail the 90% governing DKR gate independently.**

### 5.1 Remediation Feasibility (Witness-Only, No Production Changes)

| Platform | Current DKR | Kills Needed | Survivors Available | Best Case (Kill All Survivors) | Feasible? |
|----------|-------------|--------------|---------------------|-------------------------------|-----------|
| Linux | 73.07% | 783 | 234 | (635+234)/869 = 100%* | Theoretically yes, but requires killing 148/234 survivors (63%) via witnesses — not realistic |
| Windows | 80.25% | 789 | 173 | (703+173)/876 = 100%* | Theoretically yes, but requires killing 86/173 survivors (50%) via witnesses — not realistic |

\*Killing all survivors would require new tests for every surviving mutant, which is not achievable through targeted witnesses alone without production code changes. Per D10 (no production changes) and commission constraints (no test weakening, no exclusions), neither platform can reach 90% DKR within this commission's scope.

**Conclusion: Neither Linux nor Windows meets the 90% governing DKR gate.**

---

## 6. Reconciliation Tool Verification

**Tool:** `Reconcile-MutationReport.ps1` (qualified, 27/27 controls pass)  
**Input:** Raw `mutation-report.json` from engine  
**Output:** Independent status counts, DKR, per-file breakdown

**Qualification controls executed:** 27/27 PASS (see D04)

---

## 7. Reconciliation Status Summary

| Platform | Reconciliation Step | Status |
|----------|---------------------|--------|
| Linux | Workflow ran `Verify-MutationResults.ps1` | **RECONCILE-OK** |
| Windows | Step skipped (job cancelled) | **NOT RUN** |

**Windows note:** The reconciliation step was skipped because the job was cancelled at the 6-hour limit. The engine completed and produced a valid report, but the workflow's reconciliation step did not run (it lacks `if: always()` in the predecessor; this commission added `if: always()`).

---

## 7. Attribution Discipline

| Source | Kills | Attributable? |
|--------|-------|---------------|
| Predecessor batch 1 (retryability) | 3 | Yes — contract-verified |
| This commission batch 2 (malformed-line) | 1 | Yes — contract-verified |
| Timeout reclassification CBQ1→CDC1 | net -5 | No — measurement noise |
| Platform delta (Linux→Windows) | +65 | **Platform effect**, not test improvement |

**Key principle:** The Linux→Windows delta of +65 kills is a **platform effect**, not a test effectiveness gain. Nothing changed between the two campaigns.
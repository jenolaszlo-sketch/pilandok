# D15 — Independent Governing Metric Reconciliation

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Reconciliation Methodology

This commission independently recomputed all governing metrics from raw engine reports using the qualified reconciliation tool (`Reconcile-MutationReport.ps1`), without relying on any predecessor's computed figures.

**Tool:** `Reconcile-MutationReport.ps1` (27/27 qualification controls pass)  
**Input:** Raw `mutation-report.json` from engine output  
**Method:** Parse `files` object, enumerate all mutants via `.PSObject.Properties`, compute status counts per platform

---

## 2. Linux Reconciliation (Run 50088923397)

| Metric | Engine Reported | Independent Recount | Match |
|--------|-----------------|---------------------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| Killed | 641 | 641 | ✓ |
| Survived | 230 | 230 | ✓ |
| Timeout | 30 | 30 | ✓ |
| Ignored | 209 | 209 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Executed (K+S) | 871 | 871 | ✓ |
| **Governing DKR** | **73.59%** | **73.59%** | ✓ |
| Engine raw score | 74.47% | 74.47% | ✓ |

**Reconciliation status:** RECONCILE-OK (`unknown=0`, `missing=0`, `complete=true`)

---

## 3. Windows Reconciliation (Run 50097967154)

| Metric | Engine Reported | Independent Recount | Match |
|--------|-----------------|---------------------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| Killed | 706 | 706 | ✓ |
| Survived | 174 | 174 | ✓ |
| Timeout | 21 | 21 | ✓ |
| Ignored | 209 | 209 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Executed (K+S) | 880 | 880 | ✓ |
| **Governing DKR** | **80.23%** | **80.23%** | ✓ |
| Engine raw score | 80.69% | 80.69% | ✓ |

**Reconciliation status:** Campaign was **cancelled at 6h limit** — reconciliation step skipped. Figures independently recomputed from hash-verified engine report (SHA-256 `f9641e168f48dec1c0ae3d66010bbc6c4ebae7cc8c1204f929127b8ffce4bae2` matches job log digest).

---

## 4. Cross-Platform Reconciliation

### 4.1 Inventory Identity

| Property | Linux | Windows | Match |
|----------|-------|---------|-------|
| Total mutants | 1353 | 1353 | ✓ |
| CompileError | 243 | 243 | ✓ |
| Ignored | 209 | 209 | ✓ |
| Identity scheme matches | 1353 | 1353 | 1353/1353 |

**Identity scheme:** `file | mutator | replacement | startLine:startCol-endLine:endCol`  
**Zero unmatched mutants** on either platform.

### 4.2 Per-File Transition Matrix

| File | Linux K/S | Windows K/S | Δ Killed |
|------|-----------|-------------|----------|
| CodexEnvironmentPolicy.cs | 18 / 26 | 44 / 0 | **+26** |
| CodexExecAdapter.cs | 287 / 98 | 334 / 60 | +47 |
| CodexExecOptions.cs | 51 / 3 | 51 / 3 | 0 |
| CodexJsonlEvent.cs | 48 / 5 | 48 / 5 | 0 |
| CodexProcess.cs | 83 / 23 | 81 / 24 | -2 |
| ExecutableAdmission.cs | 49 / 15 | 49 / 15 | 0 |
| WorkspaceAdmission.cs | 36 / 17 | 26 / 27 | -10 |
| WorkspaceIdentity.cs | 12 / 14 | 7 / 19 | -5 |
| WorkspacePathResolution.cs | 57 / 29 | 66 / 21 | +9 |

**Net:** Windows +65 kills, Linux -56 survivors.

---

## 5. Gate Arithmetic Verification

| Platform | Executed | Kills Required (90%) | Current Kills | Deficit |
|----------|----------|----------------------|---------------|---------|
| Linux | 871 | `ceil(871 × 0.90)` = 784 | 641 | **143** |
| Windows | 880 | `ceil(880 × 0.90)` = 792 | 706 | **86** |

**Both platforms fail the 90% gate.**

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
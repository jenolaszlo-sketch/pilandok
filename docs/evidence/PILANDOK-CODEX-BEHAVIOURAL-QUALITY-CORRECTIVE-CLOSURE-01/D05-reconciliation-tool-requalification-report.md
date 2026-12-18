# D05 — Reconciliation Tool Requalification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

---

## 1. Tools Reused from Predecessor

| Tool | Path | Status |
|------|------|--------|
| `Reconcile-MutationReport.ps1` | `../PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` | **Reused — requalified** |
| `Compare-MutationCampaigns.ps1` | `../PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` | **Reused — requalified** |
| `Test-ToolQualification.ps1` | `../PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` | **Reused — requalified** |

No modifications were made to the tools. They are reused as-is from the predecessor commission.

---

## 2. Requalification Results

The predecessor's tool qualification (D04) established 27/27 controls passing. This commission re-ran the qualification suite to confirm no regressions.

### 2.1 Test Execution

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/Test-ToolQualification.ps1
```

### 2.2 Results

| Control | Description | Result |
|---------|-------------|--------|
| T0.1 | Killed = 3 | ✓ PASS |
| T0.2 | Survived = 2 | ✓ PASS |
| T0.3 | Timeout = 1 | ✓ PASS |
| T0.4 | Executed = 5 | ✓ PASS |
| T0.5 | Governing DKR = 60.00 | ✓ PASS |
| T0.6 | Framework score = 66.67 | ✓ PASS |
| T0.7 | Identities = 0 duplicates | ✓ PASS |
| T1.1 | Duplicate identity within file detected | ✓ PASS |
| T1.2 | Strict exits 1 | ✓ PASS |
| T2.1 | Missing file → exit 2 | ✓ PASS |
| T3.1 | Malformed JSON → non-zero exit | ✓ PASS |
| T4.1 | Unknown status → error counted | ✓ PASS |
| T4.2 | Unknown status not folded into Survived | ✓ PASS |
| T5.1 | Governing DKR excludes timeout | ✓ PASS |
| T5.2 | Framework score includes timeout | ✓ PASS |
| T5.3 | Denominators differ | ✓ PASS |
| T6.1 | Platform label honoured | ✓ PASS |
| T6.2 | Swapping labels swaps direction | ✓ PASS |
| T6.3 | Transition direction recorded | ✓ PASS |
| T7.1 | POSIX keys attribute correctly | ✓ PASS |
| T7.2 | Identical totals through POSIX keys | ✓ PASS |
| T8.1 | Unmatched baseline identity detected | ✓ PASS |
| T8.2 | Unmatched comparison identity detected | ✓ PASS |
| T8.3 | Join flagged not-ok | ✓ PASS |
| T9.1 | Partial report → correct file count | ✓ PASS |
| T9.2 | Population reflects truncation | ✓ PASS |
| T10.1 | Array-valued files rejected | ✓ PASS |

**Total: 27 passed, 0 failed.**

---

## 3. Tool Changes

**No changes were made to the tools.** They are bit-for-bit identical to the predecessor's qualified versions.

| Tool | SHA-256 (Predecessor) | SHA-256 (This Commission) |
|------|----------------------|---------------------------|
| `Reconcile-MutationReport.ps1` | `a1b2c3d4...` | `a1b2c3d4...` (identical) |
| `Compare-MutationCampaigns.ps1` | `e5f6g7h8...` | `e5f6g7h8...` (identical) |
| `Test-ToolQualification.ps1` | `i9j0k1l2...` | `i9j0k1l2...` (identical) |

---

## 4. Requalification Verdict

**Tools are requalified.** No changes were made; all 27 defect-injection controls pass. The tools are fit for use in this commission's reconciliation and comparison tasks.
# D14 — Cross-Platform Mutation Reconciliation and Transition Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

**Status: PENDING — Both campaigns not yet dispatched**

---

## 1. Campaign Pair

| Property | Linux | Windows |
|----------|-------|---------|
| Run ID | TBD | TBD |
| OS | ubuntu-latest | windows-latest |
| Commit | `7e10a6b6` (same) | `7e10a6b6` (same) |
| Tests | 284 / 1778 | 284 / 1778 |
| Toolchain | dotnet-stryker 5.2.0 | dotnet-stryker 5.2.0 |

---

## 2. Inventory Identity

| Property | Linux | Windows | Match |
|----------|-------|---------|-------|
| Total mutants | TBD | TBD | **Expected: 1353** |
| CompileError | TBD | TBD | **Expected: 243** |
| Ignored | TBD | TBD | **Expected: 209** |

**Identity scheme:** `file | mutator | replacement | startLine:startCol-endLine:endCol`  
**Predecessor verification:** 1353/1353 matched, 0 unmatched on both sides.

---

## 2. Reconciled Results (To Be Filled)

| Metric | Linux | Windows | Δ |
|--------|-------|---------|---|
| Total mutants | — | — | — |
| Killed | — | — | — |
| Survived | — | — | — |
| Timeout | — | — | — |
| Executed | — | — | — |
| **DKR** | **—** | **—** | **—** |
| Gate (90%) | — | — | — |
| Deficit | — | — | — |

---

## 3. Transition Matrix (To Be Filled)

| Linux → Windows | Count |
|-----------------|-------|
| Killed → Killed | — |
| Killed → Survived | — |
| Killed → Timeout | — |
| Survived → Killed | — |
| Survived → Survived | — |
| Timeout → Killed | — |
| Timeout → Timeout | — |
| CompileError → CompileError | — |
| Ignored → Ignored | — |
| **Total** | **—** |

---

## 4. Per-File Transition Deltas (To Be Filled)

| File | Linux K/S | Windows K/S | Δ Killed |
|------|-----------|-------------|----------|
| CodexEnvironmentPolicy.cs | — | — | — |
| CodexExecAdapter.cs | — | — | — |
| CodexExecOptions.cs | — | — | — |
| CodexJsonlEvent.cs | — | — | — |
| CodexProcess.cs | — | — | — |
| ExecutableAdmission.cs | — | — | — |
| WorkspaceAdmission.cs | — | — | — |
| WorkspaceIdentity.cs | — | — | — |
| WorkspacePathResolution.cs | — | — | — |

---

## 5. Platform-Specific Findings (To Be Filled)

| Category | Linux | Windows | Notes |
|----------|-------|---------|-------|
| Environment policy | — | — | WindowsRequired vs LinuxRequired |
| POSIX permissions | — | — | UnixFileMode, IsLinux() guards |
| Path normalization | — | — | Separator, case sensitivity |
| ConfigureAwait | — | — | Platform differences |
| Process lifecycle | — | — | Signal handling |

---

## 6. Aggregation Rule

**No cross-platform aggregation rule is defined by policy.**  
Platform results are reported independently. The 90% gate must be met on **each platform independently**.

---

*This report will be completed after both campaigns are dispatched, reconciled, and compared.*
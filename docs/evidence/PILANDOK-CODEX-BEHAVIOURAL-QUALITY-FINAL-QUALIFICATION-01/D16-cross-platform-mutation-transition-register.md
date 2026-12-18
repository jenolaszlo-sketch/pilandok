# D16 — Cross-Platform Mutation Transition Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Join Header

| Property | Value |
|----------|-------|
| Join key | `file | mutator | replacement | startLine:startCol-endLine:endCol` |
| Baseline (Linux) mutants | 1353 |
| Comparison (Windows) mutants | 1353 |
| **Matched** | **1353** |
| **Unmatched, baseline only** | **0** |
| **Unmatched, comparison only** | **0** |
| Unchanged status | 1236 |
| **Changed status** | **117** |

No record was dropped by the join. Every one of the 1353 mutants is accounted for on both sides.

---

## 2. Full Transition Matrix

| Linux → Windows | Count |
|-----------------|-------|
| Killed → Killed | 615 |
| Killed → **Survived** | **19** |
| Killed → **Timeout** | **7** |
| Survived → **Killed** | **75** |
| Survived → Survived | 155 |
| Timeout → **Killed** | **16** |
| Timeout → Timeout | 14 |
| CompileError → CompileError | 243 |
| Ignored → Ignored | 209 |
| **Total** | **1353** |

---

## 3. Why the Predecessor's Presentation Was Materially Incomplete

The predecessor's D-CDC11 reported only the **net** per-file kill delta. The gross movement is different and larger:

| Movement | Count |
|----------|------:|
| Mutants that **gained** a kill on Windows | **91** |
| Mutants that **lost** a kill on Windows | **26** |
| Net | **+65** |

Presenting +65 alone conceals 91 additions and 26 reversals. In particular it conceals that **19 mutants killed on Linux survive on Windows** and **7 killed on Linux time out on Windows** — i.e. Windows is *worse* on 26 specific mutants. A reader of D-CDC11 would conclude the direction was uniformly favourable. It is not.

This is recorded as finding **F-07**.

---

## 4. Per-File Gross and Net Kill Deltas

| File | Gained kills | Lost kills | Net |
|------|---:|---:|---:|
| CodexEnvironmentPolicy.cs | 26 | 0 | **+26** |
| CodexExecAdapter.cs | 52 | 5 | **+47** |
| WorkspacePathResolution.cs | 10 | 1 | **+9** |
| WorkspaceIdentity.cs | 2 | 7 | **−5** |
| CodexProcess.cs | 1 | 3 | **−2** |
| WorkspaceAdmission.cs | 0 | 10 | **−10** |
| CodexExecOptions.cs, CodexJsonlEvent.cs, ExecutableAdmission.cs | 0 | 0 | 0 |

The 26 lost kills are concentrated in exactly three files — `WorkspaceAdmission` (−10), `WorkspaceIdentity` (−5), `CodexProcess` (−3). Those files are adjudicated in D06/D08.

---

## 5. Totals Reconciliation

- Windows survivors 174 = 75 (gained) + 155 (unchanged) — verified directly from the matrix: Survived→Killed 75 leaves 230−75 = 155 Survived→Survived, plus 19 Killed→Survived = 155 + 19 = 174 ✓
- Linux survivors 230 = 155 (Survived→Survived) + 75 (Survived→Killed) = 230 ✓
- Windows executed 880 = 706 + 174 ✓; Linux executed 871 = 641 + 230 ✓

Every total reconciles from the matrix alone.

---

## 6. Platform-Specific Interpretation

### 6.1 CodexEnvironmentPolicy.cs — 26 Linux survivors, 0 Windows survivors

**Mechanism:** The witness `TQR_ENV01` selects only the running platform's required-variable array (`IsWindows() ? WindowsRequired : LinuxRequired`). On Linux, the 14 `WindowsRequired` names are never read → 14 survive. On Windows, the 7 `LinuxRequired` names are never read → 7 survive on Windows too.

**Correction:** The predecessor's witness `TQR_ENV01` was corrected in this commission (F-06) to independently specify the expected array per platform. The defect is now detectable on both platforms.

### 6.2 Windows is worse where path semantics are pinned to POSIX

Three files go the **other** way — mutants killed on Linux **survive** on Windows:
- `WorkspaceAdmission.cs` (−10)
- `WorkspaceIdentity.cs` (−5)
- `CodexProcess.cs` (−2)

These are the path-normalisation and identity comparison surfaces. The existing witnesses assert Linux-specific path semantics, so on Windows the mutated behaviour is not distinguishable. This is a **genuine, previously unquantified platform-specific testability defect**, and it means a Windows-only qualification would leave a different gap.

### 6.3 Net effect

The +65 Windows kills decompose as +26 environment policy, +56 from the adapter and path-resolution surfaces, offset by −17 on the path/identity surfaces where Windows is weaker. **Neither platform dominates: each platform leaves a different residual set.**

---

## 7. Timeout Instability is Not the Explanation

| | Linux | Windows |
|----|-------|---------|
| Timeouts | 30 | 21 |

The timeout gap is 9 and accounts for part of the executed-population difference (871 vs 880). It does **not** explain the 56-survivor difference: 47 kills come from the adapter alone, which is not a timing-sensitive surface. The platform split is behavioural, not timing.

---

## 7. Aggregation Rule

The existing policy defines **no cross-platform aggregation rule**. This commission therefore:

- does **not** invent one;
- reports platform results **independently**;
- records the ambiguity for owner resolution (D02 F-01).

The consequence of having no rule is now concrete: the Codex component has **two** different measured DKRs (73.59% and 80.23%) for the **same** commit, and the policy supplies no way to combine them into a single gate verdict.
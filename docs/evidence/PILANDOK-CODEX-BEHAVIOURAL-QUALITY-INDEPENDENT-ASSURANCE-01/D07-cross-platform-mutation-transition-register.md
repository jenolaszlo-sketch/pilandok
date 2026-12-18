# D07 — Cross-Platform Mutation Transition Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Produced by `tools/Compare-MutationCampaigns.ps1` joining on the identity scheme
of D03 §3. Machine-readable copy: `reconciliation/transition-register.json`.

## 1. Join header

| Property | Value |
|----------|-------|
| Join key | `file | mutator | replacement | start-line:col - end-line:col` |
| Baseline (Linux) mutants | 1353 |
| Comparison (Windows) mutants | 1353 |
| **Matched** | **1353** |
| **Unmatched, baseline only** | **0** |
| **Unmatched, comparison only** | **0** |
| Unchanged status | 1236 |
| **Changed status** | **117** |

No record was dropped by the join. Every one of the 1353 mutants is accounted
for on both sides.

## 2. Full transition matrix

| Linux → Windows | Count |
|---|---:|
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

## 3. Why the predecessor's presentation was materially incomplete

D-CDC11 reported only the **net** per-file kill delta. The gross movement is
different and larger:

| Movement | Count |
|----------|------:|
| Mutants that **gained** a kill on Windows | **91** |
| Mutants that **lost** a kill on Windows | **26** |
| Net | **+65** |

Presenting +65 alone conceals 91 additions and 26 reversals. In particular it
conceals that **19 mutants killed on Linux survive on Windows** and **7 killed on
Linux time out on Windows** — i.e. Windows is *worse* on 26 specific mutants. A
reader of D-CDC11 would conclude the direction was uniformly favourable. It is not.
This is recorded as finding **F-07**.

## 4. Per-file gross and net kill deltas

| File | Gained kills | Lost kills | Net |
|------|---:|---:|---:|
| CodexEnvironmentPolicy.cs | 26 | 0 | **+26** |
| CodexExecAdapter.cs | 52 | 5 | **+47** |
| WorkspacePathResolution.cs | 10 | 1 | **+9** |
| WorkspaceIdentity.cs | 2 | 7 | **−5** |
| CodexProcess.cs | 1 | 3 | **−2** |
| WorkspaceAdmission.cs | 0 | 10 | **−10** |
| CodexExecOptions.cs, CodexJsonlEvent.cs, ExecutableAdmission.cs | 0 | 0 | 0 |

The 26 lost kills are concentrated in exactly three files — `WorkspaceAdmission`
(−10), `WorkspaceIdentity` (−5) and `CodexProcess` (−3). Those files are
adjudicated in D08.

## 5. Reconciliation of the totals

- Windows survivors 174 = 75 (gained) + 155 (unchanged) − … verified directly
  from the matrix: Survived→Killed 75 leaves 230−75 = 155 Survived→Survived, plus
  19 Killed→Survived and 7 Killed→Timeout = 155 + 19 + 7 = 181? No — Killed→Survived
  moves a mutant *out of* the Linux-killed set *into* the Windows-survived set.
  Windows survivors = 155 (Survived→Survived) + 19 (Killed→Survived) = **174** ✓
- Linux survivors 230 = 155 (Survived→Survived) + 75 (Survived→Killed) = 230 ✓
- Windows executed 880 = 706 + 174 ✓; Linux executed 871 = 641 + 230 ✓

Every total reconciles from the matrix alone.
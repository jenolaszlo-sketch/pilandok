# D-TDS04 — Predecessor Open-Item Reconciliation

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Predecessor open items: D-TQR26 (O-1 … O-8). Each is dispositioned below
with the evidence produced by this commission.

| Item | Predecessor statement | Disposition | Evidence |
|-------|-----------------------|-------------|----------|
| O-1 | Execution.Codex below the Critical gate; killable remnant listed in D-TQR13 | **Open — actively worked** | The predecessor's "E1-dominated" framing is **corrected in the other direction**: an initial commission note claiming zero ConfigureAwait survivors was produced by a defective path mapping and is false (terminal-review finding B1); the corrected measurement is **23 ConfigureAwait survivors of 229** in Q4, so the predecessor's ~30 figure was approximately right. Phase F batch 9 added 8 contract witnesses (kill-verified). The gap to the 90 % gate is ~138 kills from the conservative Q4 level (642 to >=780), of which 23 are the E1 class that legitimate tests cannot kill. | D-TDS05, D-TDS06, phase-F batches |
| O-2 | Planning.Durable gate requires owner-authorized restructuring or a tier decision; test-only ceiling proven at 57.46 % | **Open — under independent architectural review** | Independent review commissioned (D-TDS10); per-survivor classification re-derived in D-TDS14/D-TDS15/D-TDS16 | D-TDS09, D-TDS14 |
| O-3 | Recurring hosted ordinary-test gate flakes | **Resolved (root cause)** | Cross-class env-var race + wall-clock bounds on long-lived real children; deterministic partition implemented; 15/15 local clean runs | D-TDS07 |
| O-4 | Windows full-mutation cell queued behind ubuntu (concurrency) | **Superseded / still open** | The Windows cell was dispatched and now fails on F-7 (a deterministic hosted-Windows symlink-type defect, now test-corrected); O-8 carries the residual | D-TDS07, D-TDS22 |
| O-5 | Baseline re-extension process for future commissions | **Preserved (no action)** | `quality/component-quality-baseline.json` untouched; the W5 gate and campaign regression check continue to run | D-TDS18 |
| O-6 | Full per-mutant itemization for Planning/Planning.AI/Codex registers | **Partially resolved** | Codex survivors now fully enumerated (223, classified by source line, D-TDS18); Durable fully classified in D-TDS14; Planning.AI itemization remains open | D-TDS14, D-TDS18 |
| O-7 | Independent-review corrections from the predecessor | **Closed** | All corrections were applied in the predecessor's final commits (D-TQR19) | D-TQR19 (sealed) |
| O-8 | Hosted-Windows full-mutation cell blocked by the predecessor `TQR_PHYS04` witness | **Open — root-caused, fix applied, cell pending** | The witness used a file-typed reparse point for a directory target; converted to directory-typed links. The Windows cell must be re-captured to close | D-TDS07 F-7, D-TDS22 |

## Reconciliation verdicts carried into the terminal review

- The predecessor's reported "Execution.Codex survivors dominated by E1/E2
  classes" is **approximately accurate** for E1: the corrected measurement
  (commission's own mirrored reports; review finding B1) is **23 of 229**
  boolean `ConfigureAwait(false)->true` survivors in Q4, 22 of 228 in Q2 and
  23 of 233 in the terminal F1 full run, so the predecessor's "~30
  ConfigureAwait-equivalent" estimate was about right. An early commission
  note that claimed zero such survivors was produced by a defective path
  mapping and is retracted here.
- The predecessor's Authorization tier misclassification (critical/90 %
  recorded as high/85 % in the narrative tables) is corrected in D-TDS03;
  the underlying measurement (90.27 %) clears the authoritative 90 % gate
  by 0.27 pp and is the portfolio's tightest margin.
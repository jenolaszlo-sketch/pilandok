# D-TQ25 - Residual risks and limitations (Phase L)

**Date:** 2026-12-13 (UTC) · **Rule:** every limitation is stated, none is argued away.

## 1. Quality thresholds unmet for 5 of 7 components

Codex 58.59 % (Critical, target 90), Planning 44.18 % (High, 85), Planning.AI 38.77 % (Medium, 80), Planning.Durable 29.85 % (Medium, 80). Only Authorization (90.27 %) and the two 100 % components meet their gates. The portfolio-level Critical objective is **not met** (D-TQ19 §3).

## 2. Two open S1 security-relevant weaknesses (unremediated)

Codex `ExecutableAdmission` substitution branches (`executable-identity-changed`, `-missing`, `-appeared`, `-unreadable`, `schema-missing`, `schema-identity-changed`, `schema-unreadable`) have no behavioural test, and the `CodexEnvironmentPolicy` default child-environment allowlist is unasserted (TQ13-01, TQ13-02, witness specs W-13-01/W-13-02). A build that silently stopped refusing a swapped CLI or leaked an ambient credential variable would pass CI today. This is the most important residual for a production decision.

## 3. Measurement limitations

- Mutation campaigns ran on **Linux / net10.0 only** (plus one Windows Codex attempt). Platform-conditional mutants (54) are measured on Linux; the Windows leg attempt 1 finished the engine run (framework score 61.97 %) but lost its per-mutant report to a runner defect before retention, and the job was cancelled at the 6-hour limit; attempt 2 was dispatched after the fix and is recorded when complete (D-TQ20 §3).
- `Pilandok.Execution.Abstractions` reaches 100 % DKR with **zero survivors out of 2 213 generated mutants, of which 469 (21.2 %) were CompileError/Ignored and never executed**. The score describes the executed population, not the whole 6 393 LOC.
- Engine semantics (D-TQ11): CompileError is excluded from scoring, Timeout counts as "detected" in the framework score, one mutant ended RuntimeError, and the MTP runner is a preview feature (F14). DKR is therefore reported alongside, never instead of, the framework score.
- Survivor classification for the Planning components is rule-based screening with a stated error bar; Authorization was adjudicated exactly; Codex at cluster level (D-TQ12).
- Negative controls exist only for Authorization (14 controls). Codex/Planning have none because their target behaviours are not yet asserted at all.

## 4. Historical reconciliation limits

The predecessors' numbers could not be fully reproduced from their artifacts: unsupported kill claims (F8), equivalence counts that do not reconcile (F9), reports not bound to commits/manifests (F10/F11), scope mislabels (F13). This commission's numbers are bound to commits, manifests and fingerprints, which is the fix; the historical deltas are recorded, not erased (D-TQ03/D-TQ04).

## 5. Environment limitations

- At dispatch, D: had 74.6 GiB free (< 80 GiB reserve), so no local mutation campaign was admissible; all campaigns ran on hosted runners. Local work was light only (D-TQ24).
- CI artifact retention on GitHub is finite; the durable evidence is the committed 16.8 MB under `release/PILANDOK-TEST-QUALITY-01/` plus the mirror and the integrity manifest.
- The Windows Codex campaign exceeds comfortable job duration (engine alone 31 min; attempt 1 hit the 6 h job limit). A successor should split the Codex population by file group rather than run one 6 h job.

## 6. What this commission does NOT claim

No claim of effectiveness from line coverage or test counts; no claim that surviving mutants are equivalent unless a mechanism is recorded; no claim that the Windows leg measured anything; no claim that the open S1 gaps are closed; no publication, no merge to main, no successor commission started.

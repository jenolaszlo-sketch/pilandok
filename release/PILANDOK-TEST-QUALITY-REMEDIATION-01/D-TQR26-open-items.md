# D-TQR26 — Open Items and Ownership

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Open items (in priority order)

| # | Item | Owner | Blocking |
|---|------|-------|----------|
| O-1 | Execution.Codex is below the Critical gate (≥ 90 %); remaining killable survivors are listed in the R8 register (D-TQR13). Remediation continued through batch 8 (75.32 % → 79.68 %). | Commission owner (test-quality track) | preview.8; final-gate claim 7/7 |
| O-2 | Planning.Durable is below the Medium gate (≥ 80 %) with a provable test-only ceiling of 57.5 % (25 ConfigureAwait E1 + ~32 unreachable-guard E2 of 134 mutants). Reaching the gate requires either owner-authorized production restructuring of unreachable guards or an owner-authorized tier decision. | Commission owner + code owner | preview.8; final-gate claim 7/7 |
| O-3 | Recurring ordinary-test gate flakes on the hosted single runner (real-process and interior-link tests, D-TQR08). No measurement was ever taken from a failed gate; each was re-dispatched. A runner-capacity or test-isolation decision (e.g. splitting the real-process tests into their own job) would remove the noise. | CI owner | campaign wall-clock time |
| O-4 | The windows full-campaign cell (D-TQR15) runs sequentially behind the ubuntu cell because the campaign concurrency group is per-mode; a parallel dispatch strategy would halve the wall clock. | CI owner | none (evidence complete either way) |
| O-5 | `quality/component-quality-baseline.json` records the baseline at f3feb8e; after any future remediation the baseline must be re-extended through the same governor process, never edited in place. | Commission owner | future commissions |
| O-6 | Full per-mutant E1/E2/E3 itemization for the Planning, Planning.AI and Execution.Codex survivor registers (the durable register is fully classified, D-TQR09/D-TQR13). | Commission owner | none (evidence complete; classification depth would improve auditability) |
| O-7 | Independent-review corrections applied: D-TQR10 Planning round mislabel (fixed), D-TQR06/D-TQR18 recreated, D-TQR09 durable ceiling itemized (fixed), flake register extended with the five predecessor-era events (fixed), tautological TQR_ID05 assertion replaced with a real identity contract (fixed). | — | none |
| O-8 | The hosted-Windows full-campaign cell is blocked by the predecessor-owned physical-filesystem witness `TQR_PHYS04`, which fails deterministically on the hosted Windows runner (`PhysicalWorkspaceFileSystem.GetFinalTarget` throws on a file-symlink → directory-symlink → directory chain; passes on the developer host). Options: harness the witness behind the existing `IWorkspaceFileSystem` seam for the hosted environment, or exclude physical-FS witnesses from the hosted-Windows gate with an explicit recorded rationale. | Code owner (Codex) | the Windows mutation cell of the 4-cell matrix |

## 2. Deliberately not opened

- No threshold or tier change was requested or made.
- No publication, merge, tag, or workflow activation action was taken.
- No worktree, clone, or side workspace was created.
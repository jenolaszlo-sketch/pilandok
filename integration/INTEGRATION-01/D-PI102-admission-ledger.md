# D-PI102 — Predecessor evidence admission ledger

All identities recomputed on 2026-12-09 in the candidate clone
(`D:\temp\pilandok-g5\pilandok`) after `git fetch origin --prune`.

## Git identities (verified by rev-parse / ls-remote)

| Item | Expected | Recomputed | Match |
| --- | --- | --- | --- |
| Canonical `main` | — | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` | remote `refs/heads/main` identical |
| SECURITY-01 seal | `366fe2d3de54fd617736c5b73855fd4b2d1469f8` | same | yes |
| SECURITY-02 code head | `d6f6f16353237b78185889869872af6f500efb1d` | same | yes |
| SECURITY-02 evidence commit | `be6f1a8c30674ad7095a5def43b6c4350e9d14af` (tree `48c086142c72806cb81454ee0ed9832e972947bc`) | same | yes |
| Remote `commission/pilandok-security-01` | `366fe2d…` | `366fe2d…` | yes |
| Remote `commission/pilandok-security-02` | `be6f1a8…` | `be6f1a8…` | yes |
| Remote `commission/pilandok-architecture-01` | — | `eb04cd90f288122130812de84cb14388574ddf0b` | recorded |

## Hosted CI

Run `48253779185` (head `d6f6f16…`): status `completed`, conclusion `success`
both `ubuntu-latest` and `windows-latest`, URL
`https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48253779185`.
Verified via GitHub API on admission.

## Pull requests

- PR #1: `commission/pilandok-security-01` → `main`, OPEN, draft — untouched.
- PR #2: `commission/pilandok-security-02` → `main`, OPEN, draft, head `be6f1a8…` — untouched.

## Durable evidence

- SECURITY-01 deliverables D-PS01–D-PS24: `D:\projects\pilandok\security\` (sealed; not modified).
- SECURITY-02 deliverables D-PS101–D-PS135 + 10 logs: mirrored at
  `D:\projects\pilandok\security\SECURITY-02\`, hash-bound in
  `D:\projects\pilandok\INTEGRITY-MANIFEST.md` (SECURITY-02 section, 45 file
  rows). Re-verified during admission: recomputed SHA-256 of all 45 mirrored
  files matched the manifest (0 mismatches).
- LIFECYCLE-01 / CONSOLIDATION-01 documents and backups: `D:\projects\pilandok\`
  (G0–G9, TERMINAL-REPORT, LIFECYCLE-01-*, backups/) — present, unmodified.

## Original findings and negative controls

- F1–F7 as registered in SECURITY-01 D-PS14, closed by SECURITY-02 D-PS127
  closure matrix (Disposition B accepted by owner).
- N1–N9 negative controls: executed against isolated baseline `366fe2d` during
  SECURITY-02 Phase B; log `baseline-controls.log` SHA-256
  `EA581FE21DF9EF156632E68498E7BB349B3FD0E44AC5B1A483E65601B8A2928A`
  (mirrored in `security/SECURITY-02/logs/`).

## Admission result

All mandatory predecessor evidence admitted and verified. No discrepancies in
commit identities, remote state, CI run, or manifest hashes.

# D-PS02 — Evidence admission and remote preservation (Phase A)

## Verified repository facts

| Item | Value | Verified by |
| --- | --- | --- |
| Canonical `main` (local) | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` | `git rev-parse main` |
| Canonical `main` (remote) | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` | `git ls-remote origin` |
| Architecture branch | `commission/pilandok-architecture-01` = `eb04cd90…`, pushed as-is | `git ls-remote` |
| Architecture tree | `17281e64a6f0080b64f141c5bc4a0b349e7f2f09`, parent `0303e55`, clean | `git cat-file` / `git status` |
| Tags | 8 tags, unchanged | `git ls-remote --tags` |
| Workflows | `ci.yml` active; `publish.yml.disabled` remains disabled | tree inspection |
| Repo visibility | public | `gh repo view` |
| Authenticated as | `jenolaszlo-sketch`, scopes `gist, read:org, repo, workflow` | `gh auth status` |

## Security candidate

- Branch `commission/pilandok-security-01` created at `eb04cd9`.
- Remediation commit: `b6768789361fdf2820b1fd7cccec99d070d3d2cf` (pushed).
- Draft PR #1 (`head b676878`, `base 0303e55`, `draft: true`) exists solely as
  the hosted-CI qualification vehicle; it must not be merged.

## Confidentiality scan before pushing evidence

The predecessor evidence tree was scanned for credentials, tokens, and user
paths before pushing. Result: no credentials or tokens found; the only
matches were benign disposable paths (`D:\temp\...`) in
`experiments/architecture-01/evidence/latest/report.md` and the synthetic
fixture string `sk-live-SECRET-TOKEN` used by the redaction scenario (S17).
Both are synthetic by construction. The push proceeded without sanitization.

## Machine-readable logs (mirrored at `D:\temp\pilandok-sec01\logs`)

| File | SHA-256 |
| --- | --- |
| qh02-repro.log (X1–X7 baseline) | `65D0BE576F1910554517874F0D5AC334B8A3D3E0B78182D961B5C7715C6A873E` |
| qh02-candidate.log | `8E6D4F33A7A23F2A6536A02D51B07AF618215085905404F9FBB2C6ACB84BD74B` |
| baseline.jsonl / candidate.jsonl / comparison.json | `5516411A…`, `351AA3C9…`, `097D2D3C…` (full hashes in D-PS16) |
| negative-control-wsl-ubuntu.log | `A24D590E8646B10B8488B6D4F6ECFB0DBB48784B71681A7D50354227A0D156AE` |
| codex-coverage.log | `48473B5CD91C4A27B5155B4435BA52E76A380A632F3522BC495FCB5E9CCD61B1` |
| codex-tests-wsl-ubuntu.log | `60A8A837F2816F7129C4DCC7E157C826CABB2D8C5671F07BDAF1436E5941D17B` |
| consumer-net8.log | `BC2C75D7953681D3BEF631BDD364C822CB3847BA6B48BF64E91E9FC4801FB216` |
| feasibility-candidate-win.log | `B0BDBAC6D2DABA6588849FB62A7E1E06801AE6872CD421FFB9408DF0C03DF6D6` |
| feasibility-candidate-wsl-ubuntu.log | `A1EE21118490532784E86E508C1CB02F4B7EA6313914E2CF649916DA7809B3C2` |
| format-verify.log (exit 0) | `D9912ACA305B67B32F78F49A4362C7C62F8E49E823AE9DBDB010B9FC15F9CE87` |
| pack.log (exit 0) | `E8EEF35FC74AB2DDA6175E03F1846E4D309B02435D1C05CFC5D7715ED594620C` |

## Environmental limitations (recorded, not hidden)

- The workstation toolkit `WorkspaceLifecycle.ps1` is unusable on this host:
  it requires PowerShell 7.6 (only Windows PowerShell 5.1 is installed) and
  script execution is policy-disabled. The commission therefore used the
  manual `D:\temp\<id>` disposable-directory convention with explicit
  ownership checks. Health/preflight/register/receipt-sealing automation was
  not available; sealing is done manually in D-PS24.
- Hosted Ubuntu CI cannot be triggered by `workflow_dispatch` without
  touching `main`; it is triggered through draft PR #1 instead.
- WSL2 (Ubuntu, .NET 10 SDK only) is used as supplementary local Ubuntu
  evidence; WSL2 file-system semantics (DrvFs `/mnt/d`) differ from native
  Linux, so hosted `ubuntu-latest` CI remains the authoritative Ubuntu gate.

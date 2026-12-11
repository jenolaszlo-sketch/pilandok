# D-ID143 — Readiness register (Phase H)

## Ready (evidence sealed under release/IDENTITY-01/)

- New identity fully migrated and machine-checked (D-ID115): 7 packages, 15
  projects, 0 residual old-identity tokens in migrated scope.
- Build 0/0, tests 1,341/0/0 (three green runs incl. fresh clone), API surface
  exactly equivalent under mapping (0/3,572 diff), consumers 24/24 per TFM,
  hosted CI green on both OS, mutation smoke reproduced (80.85%).
- Packages packed and inspected at `0.1.0-preview.7` into the isolated feed;
  publish workflow rewritten but **still disabled**.

## Owner decisions requested (none executed by this commission)

| # | Decision | Proposal | Where |
| --- | --- | --- | --- |
| 1 | Ratify version `0.1.0-preview.7` for the new `Pilandok.*` IDs | Ratify — all 7 IDs free on NuGet at that version (flatcontainer 404, D-ID106); continuity with the sealed RELEASE-01 line | D-ID110, D-ID144 |
| 2 | Merge draft PR #5 to `main` | Owner gate; CI green at `139a29f` (+ final head receipt in D-ID145) | D-ID137, D-ID145 |
| 3 | Apply proposed repo description/topics | Apply proposal (NOT applied here — withhold) | D-ID124 |
| 4 | Activate `publish.yml.disabled` (tag `v0.1.0-preview.7`) to publish the 7 new packages | Owner gate; workflow rewritten and dry-run-validated, stays disabled | D-ID126, D-ID129 |
| 5 | Activate `mutation.yml.disabled` | Owner gate; stays disabled | D-ID118 |
| 6 | Dispose PRs #1–#4 | Per D-ID142 proposals; no action taken | D-ID142 |
| 7 | Carry-forward qualifications | Guihua→Pilandok.Planning 44.69% mutation debt (12 timeouts), security-codex 59.53% (32 timeouts), Hufu non-MAC attachment, R1–R5/L1/L2/L5/L6 — unchanged, still not discharged | D-ID102, D-ID136 |

## Not ready / out of scope

- Publication to NuGet (withheld), workflow activation (withheld), repo
  metadata changes (withheld), any functional change (none made).

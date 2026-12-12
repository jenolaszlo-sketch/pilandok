# D-PUB144 — Terminal disposition (Phase H)

**Date:** 2026-12-12 (UTC)

## Disposition: **A — Complete**

The full evidence chain is established and verified end-to-end:

1. **Qualified source** — IDENTITY-01 candidate `50c0300`, merged into main as `4970c39` (tree-identical, no rewrite), plus docs/examples/metadata Phases C–D as PR #6 `947a2d4` (CI success 48868403262). Frozen release source `947a2d4` fully re-qualified: build 0/0, tests 1341/0/0, API diff 0/3572 vs sealed IDENTITY-01 pack, identity checker 285/0/0, consumers 24/24 ×2 TFM (D-PUB122–128).
2. **Reproducible packages** — clean pack at `947a2d4` → 14 artifacts sealed with SHA-256+SHA-512+size+nuspec-deps manifest, 14/14 hash-verified (D-PUB126).
3. **Public registry artifacts** — exactly one publication event: CI run 49014662547 (OIDC trusted publishing, `NUGET_USER` only, owner-authorized bounded activation of `publish.yml` at E1b `716ddd3`, reverted to `.disabled` at E2 `a9f8ec7`). All 7 `Pilandok.*` @ `0.1.0-preview.7` listed=true on nuget.org with snupkg; nuspec id/version/license/deps identical to the sealed manifest ×7; served public API identical (0/3572); byte deltas explained (CI commit/SDK/repo-signing) (D-PUB130–134).
4. **Independent consumer verification** — Windows (nuget.org-only, isolated cache): 24/24 on net8.0 + net10.0, exit 0, vuln audit clean; WSL2 Ubuntu (nuget.org-only): 24/24 net10.0 native + 24/24 net8.0 (roll-forward, recorded); negative controls NC-G1/NC-G2 fail with NU1102 exactly as designed, NC-POS passes (D-PUB135–137).
5. **Tag + pre-release** at the exact pack commit: `v0.1.0-preview.7` → `716ddd3`, GitHub pre-release published 2026-12-12T20:38:00Z (D-PUB138).
6. **Sealing** — evidence in-repo (`release/PUBLICATION-01/`, D-PUB101–145 + GATES.md), mirrored to `D:\projects\pilandok\release\PUBLICATION-01/`, hashed into `INTEGRITY-MANIFEST.md` and recompute-verified (D-PUB142); toolkit run registered/preflighted/sealed (D-PUB123).

Publication alone was not treated as success: every link above is independently verified. Stop conditions never triggered; no stop-path continuation record was needed. Remaining items are classified accepted debt/limitations (D-PUB140/143), not failures.

**Not done (out of scope, recorded):** PILANDOK-TEST-QUALITY-01 not started; `publish.yml.disabled` casing fix on main left as owner decision; azuresearch indexing lag.

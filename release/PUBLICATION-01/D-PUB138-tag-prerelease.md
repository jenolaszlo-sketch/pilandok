# D-PUB138 — Tag + GitHub pre-release at the exact release commit (Phase G)

**Date:** 2026-12-12 (UTC)

## Tag
- `v0.1.0-preview.7` (annotated) pushed; `refs/tags/v0.1.0-preview.7^{}` peels to **`716ddd39e71df4becacf9ae7ccb0198a917fdac0` (E1b)** — the exact commit CI packed and published from (run 49014662547). ls-remote verified.
- Tag push triggered publish.yml run **49019316928**, verified as designed no-op: feed check found all 7 IDs HTTP 200 → "already fully published; nothing to do"; pack/login/push skipped; 0 pushes (D-PUB133).

## GitHub release
- Created via `gh release create v0.1.0-preview.7 --prerelease --target 716ddd3…` → https://github.com/jenolaszlo-sketch/pilandok/releases/tag/v0.1.0-preview.7
- Verified: `tagName=v0.1.0-preview.7`, `isPrerelease=true`, `isDraft=false`, `publishedAt=2026-12-12T20:38:00Z`, `targetCommitish=716ddd39…`, name "Pilandok 0.1.0-preview.7 (first public pre-release)". Notes list the 7 packages, version, license, TFMs, the publishing run id, and point to `release/PUBLICATION-01/`.
- This is the **first and only** release on the repo (no stable release designated; pre-release only).

## Verdict
Tag + pre-release at the exact release commit PASS.

# D-PUB140 — Debt register + maintenance guidance (Phase H)

**Date:** 2026-12-12 (UTC)

## Debt register
| # | Item | Origin | Disposition |
|---|---|---|---|
| 1 | `publish.yml.disabled` on main still contains the Linux case-sensitivity bug in the integrity step (lowercase expected filenames). Fixed **only** in the publication branch E1b (`716ddd3`); main deliberately left unchanged (no unqualified changes). | D-PUB131 | Accepted debt — fix on main is a future owner decision (one commit, 7 lines). Until fixed, a future CI publish on Linux will fail at the integrity step before any push (safe). |
| 2 | nuget.org azuresearch still shows totalHits=0 for `Pilandok` prerelease queries at 2026-12-12 ~21:00 UTC (index lag after publish). Registration/flatcontainer/package-page all confirm listing (D-PUB137). | Phase G | Accepted observation — re-check later; not a listing defect (registration listed=true ×7). |
| 3 | WSL2 net8.0 consumer leg ran via `DOTNET_ROLL_FORWARD=LatestMajor` (distro ships only .NET 10 runtime). Windows leg covered genuine net8.0 (8.0.31). | D-PUB136 | Accepted limitation, recorded. |
| 4 | Served nupkg/snupkg bytes differ from the local sealed manifest hashes (CI pack at E1b with `CI=true` SourceLink commit + runner SDK 10.0.x + nuget.org repository signature). Public API identical (0/3572 diff); nuspec/deps identical. | D-PUB134 | Accepted, fully explained. Local sealed manifest (`publish-artifacts/PUBLICATION-MANIFEST.json`) remains the pre-publication anchor. |
| 5 | Examples use a local feed pre-publication and precomputed model values for Scriban's bare `TemplateContext` (no builtin `size`); durable host surface example is reflection-only. | D-PUB121 | Carried from Phase D; doc notes in README/examples. Future work. |
| 6 | IDENTITY-01 accepted debt carried forward: mutation smoke 80.85% overall with Planning 44.69% (accepted in IDENTITY-01 terminal report). PILANDOK-TEST-QUALITY-01 remains unstarted (out of scope here). | D-ID144 | Carried, not worsened (no product-code changes in Phases C–H). |

## Maintenance guidance
- Publish flow for future versions: fix debt #1 on main first; tag `vX.Y.Z[-...]` on the release commit → `publish.yml` runs (feed check short-circuits fully-published versions; `--skip-duplicate` guards partials); verify registry + consumers per this commission's Phase F/G pattern.
- Keep publish/mutation workflows `.disabled` unless explicitly authorized per release (this commission's withhold).
- Evidence pattern: docs under `release/<COMMISSION>/`, mirrored to `D:\projects\pilandok\release/<COMMISSION>/`, hashed into `INTEGRITY-MANIFEST.md`, recompute-verified.

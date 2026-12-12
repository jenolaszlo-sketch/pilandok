# D-PUB143 — Residual observations (Phase H)

**Date:** 2026-12-12 (UTC)

1. **azuresearch lag**: `q=Pilandok&prerelease=true` → totalHits=0 at 2026-12-12 ~20:30 and ~21:05 UTC. Authoritative listing proofs all pass: registration `listed=true` ×7, flatcontainer versions=[0.1.0-preview.7] ×7, package pages HTTP 200, direct downloads 14/14. Accepted as index lag (D-PUB140 #2).
2. **WSL net8.0 roll-forward** (D-PUB136): net8.0 leg on WSL used `DOTNET_ROLL_FORWARD=LatestMajor` onto runtime 10.0.14; genuine net8.0 covered on Windows (8.0.31).
3. **CI pack vs local pack bytes** differ (SourceLink commit E1b, runner SDK, repository signature) — contract-equivalent (D-PUB134).
4. **publish.yml.disabled on main** still has the pre-existing Linux casing bug (D-PUB140 #1); safe (fails before push).
5. **Toolkit health note at registration**: `unregistered: hold`, RAM below heavy-work admission — this run is class Ordinary and passed preflight with `allowed=true` (D-PUB123); no threshold was lowered.
6. Publish branch `commission/pilandok-publication-01-publish` retained (no branch deletion per WRLS); its HEAD has `publish.yml.disabled`; tag v0.1.0-preview.7 points into it (E1b) — the tag-triggered run 49019316928 is recorded as a designed no-op.

## Verdict
No blocking residuals; all observations classified and carried in D-PUB140.

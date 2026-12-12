# D-PUB133 — Publish run #3 ledger (the single successful publication) + run #4 no-op (Phase F)

**Date:** 2026-12-12 (UTC)

## Run #3 — 49014662547 (THE publication)
- Workflow `publish.yml` · event `workflow_dispatch` · ref `commission/pilandok-publication-01-publish` @ **`716ddd3` (E1b)** · https://github.com/jenolaszlo-sketch/pilandok/actions/runs/49014662547 · **conclusion: success**
- Pre-dispatch probe: all 7 IDs HTTP 404 (registry clean), anomalies=0.
- Steps: Checkout E1b → Setup .NET → Resolve version `0.1.0-preview.7` + feed check (all 404 → proceed) → Pack 7 csproj in dependency order → integrity (7 nupkg + 7 snupkg present, SHA-256 sums computed) → **NuGet/login OIDC success** (nuget.org trusted-publisher policy created owner-side; `NUGET_USER` secret; temp key never leaves the runner, masked in logs) → **Push packages: 14 × "Your package was pushed."** → success.
- Sanitized log: `phaseF-run49014662547-sanitized.log` (45 redaction passes; no credential material).
- Runs #1 (48907167309, pre-push failure, casing bug) and #2 (48912803838, pre-push failure, missing trust policy) are recorded in D-PUB131/D-PUB132 — **both published nothing**.

## Run #4 — 49019316928 (tag-push, designed no-op)
- Tag `v0.1.0-preview.7` pushed at E1b (`716ddd3`; peeled tag ref verified: `refs/tags/v0.1.0-preview.7^{}` = `716ddd3…`) → triggered the `on: push: tags` path → feed check found all 7 IDs HTTP 200 → **"Version 0.1.0-preview.7 is already fully published; nothing to do."** → pack/login/push **skipped**, 0 pushes. Conclusion: success (no-op).
- Sanitized log: `phaseF-run49019316928-sanitized.log`.

## Withhold restored
- Commit **E2 `a9f8ec7`** on the publish branch renames `publish.yml` → `publish.yml.disabled` (R100, only change); pushed and ls-remote-verified. Branch HEAD: `ci.yml`, `mutation.yml.disabled`, `publish.yml.disabled`.
- `main` was never touched by the enablement: `ci.yml`, `mutation.yml.disabled`, `publish.yml.disabled` throughout.

## Publish ledger (sanitized; order = workflow pack order)
1. Pilandok.Execution.Abstractions 0.1.0-preview.7 (+snupkg)
2. Pilandok.Execution 0.1.0-preview.7 (+snupkg)
3. Pilandok.Execution.Codex 0.1.0-preview.7 (+snupkg)
4. Pilandok.Execution.Authorization 0.1.0-preview.7 (+snupkg)
5. Pilandok.Planning 0.1.0-preview.7 (+snupkg)
6. Pilandok.Planning.AI 0.1.0-preview.7 (+snupkg)
7. Pilandok.Planning.Durable 0.1.0-preview.7 (+snupkg)

No partial failure occurred; nothing was unlisted (nothing needed unlisting); no pre-existing public package was touched.

## Verdict
G-PUB-06 publication leg complete: exactly one publication event (run #3), OIDC-only, bounded, reverted; tag at the exact pack commit; no-op tag run recorded.

# D-PUB134 — Public registry verification + provenance vs sealed manifest (Phase F, G-PUB-06)

**Date:** 2026-12-12 (UTC) · Registry: nuget.org public endpoints only.

## 1. Registry inventory (flatcontainer)
For each of the 7 IDs: `index.json` contains exactly `["0.1.0-preview.7"]`; `{id}.nuspec` → HTTP 200. All 7 `Pilandok.*` packages are **publicly listed** at `0.1.0-preview.7`.

## 2. Artifact retrieval (14/14)
- 7 `.nupkg` via `https://api.nuget.org/v3-flatcontainer/{id}/{ver}/{id}.{ver}.nupkg` (HTTP 200 each)
- 7 `.snupkg` via V2 `https://www.nuget.org/api/v2/symbolpackage/{id}/{ver}` (HTTP 200 each; snupkg is not on flatcontainer)
- Downloaded to `registry-download/`; served-side SHA-256 recorded per file (table below).

| File | Served size (B) | Served SHA-256 (16) | Sealed-manifest SHA-256 (16) | Byte-equal? |
|---|---|---|---|---|
| Pilandok.Execution.Abstractions .nupkg | 211,200 | d3942384dc62c593… | 569501d69822831b… | no |
| Pilandok.Execution .nupkg | 228,015 | 36959eddba35e6a2… | 0657b45514b5dc9c… | no |
| Pilandok.Execution.Codex .nupkg | 131,084 | b98060662b1217f8… | 13f476c41d2c9634… | no |
| Pilandok.Execution.Authorization .nupkg | 43,177 | 2e9e2899424d8324… | a633a44a2bf11edd… | no |
| Pilandok.Planning .nupkg | 196,282 | b9c12cee5d0563ab… | ed4f43fe7a5a7f1d… | no |
| Pilandok.Planning.AI .nupkg | 110,000 | c7b678728668c227… | cd6d384ededd62fe… | no |
| Pilandok.Planning.Durable .nupkg | 52,856 | a84596bf9c465f84… | 402cba591539f1ba… | no |
| 7 × `.snupkg` | 19,812–57,136 | (per-file in workspace) | (manifest) | no |

**Why bytes differ (accounted, expected):** the publication pack ran in CI at commit `716ddd3` with `CI=true` → `ContinuousIntegrationBuild` embeds the E1b commit id in SourceLink PDBs (local seal was packed at `947a2d4` with CI unset); the runner SDK is `10.0.x`-latest vs local `10.0.401`; and nuget.org applies its repository signature to served nupkgs. None of these change the package contract.

## 3. Contract equivalence (the actual gate)
- **nuspec**: id, version `0.1.0-preview.7`, license `Apache-2.0`, and full dependency lists **match the sealed manifest for all 7 packages** (DEPS-MATCH ×7).
- **Public API**: MetadataLoadContext dump of the served `lib/net10.0` DLLs (3,572 lines) vs the frozen-main local pack dump → **diff = 0 lines**. The published binaries are API-identical to the fully qualified `947a2d4` source (D-PUB127).
- DLL file hashes differ (IL metadata: SourceLink commit/SDK) — recorded, API-equal.

## 4. Provenance chain
`947a2d4` (qualified frozen source, tests 1341/0/0) → E1b `716ddd3` (diff vs 947a2d4 = workflow rename + 7-line casing fix only; src/tests/slnx/props diff = 0 lines, verified) → CI run 49014662547 packed at E1b → OIDC push → nuget.org (this verification). Tag `v0.1.0-preview.7` peels to `716ddd3`.

## Verdict
G-PUB-06 PASS — 7 packages + 7 symbol packages publicly listed; nuspec/deps/license identical to the sealed manifest; public API identical (0/3572); byte-level deltas fully explained (CI pack commit, runner SDK, repository signature).

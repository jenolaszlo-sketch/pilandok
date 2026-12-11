# D-PUB126 — Clean pack + immutable publication manifest (Phase E step E4)

**Date:** 2026-12-11 20:47 UTC · Source: `main` @ `947a2d440d5e909372f2fa8a1a86ab3c43a03da4` (tree `fef4af6d`), clean working tree (`dirty=False`).

## Pack receipt
- `dotnet pack Pilandok.slnx -c Release -o D:\temp\PILANDOK-PUBLICATION-01\publish-artifacts` → **exit 0**, 45.8 s, isolated cache `nuget-pack-cache`, `$TEMP` pointed at workspace scratch.
- **14 artifacts** produced: 7 `.nupkg` + 7 `.snupkg`, all version `0.1.0-preview.7`.

## Immutable manifest
- `publish-artifacts/PUBLICATION-MANIFEST.json` + `.md` — per artifact: file, packageId, version, kind, sizeBytes, **SHA-256, SHA-512**, nuspec dependency list; plus source commit/tree/branch, publish order, license, TFMs.
- Post-write verification: all 14 SHA-256 hashes re-computed from disk vs manifest → **0 mismatches / 14**.

## Artifact table (SHA-256 prefix; full values in manifest)
| File | Kind | Size (bytes) | SHA-256 (16) | Deps |
|---|---|---|---|---|
| Pilandok.Execution.Abstractions.0.1.0-preview.7.nupkg | package | 198,392 | 569501d69822831b… | — |
| Pilandok.Execution.0.1.0-preview.7.nupkg | package | 215,122 | 0657b45514b5dc9c… | Abstractions@0.1.0-preview.7 |
| Pilandok.Execution.Codex.0.1.0-preview.7.nupkg | package | 118,318 | 13f476c41d2c9634… | Abstractions@0.1.0-preview.7 |
| Pilandok.Execution.Authorization.0.1.0-preview.7.nupkg | package | 30,167 | a633a44a2bf11edd… | Abstractions, Execution, Penghou.Hufu@0.1.0-preview.10 |
| Pilandok.Planning.0.1.0-preview.7.nupkg | package | 183,180 | ed4f43fe7a5a7f1d… | Penghou.Fuwen@0.1.0-preview.11 |
| Pilandok.Planning.AI.0.1.0-preview.7.nupkg | package | 96,955 | cd6d384ededd62fe… | Planning, Baize×3@0.3.0-preview.6, Fuwen.Compiler@0.1.0-preview.11, Scriban@7.2.5 |
| Pilandok.Planning.Durable.0.1.0-preview.7.nupkg | package | 39,841 | 402cba591539f1ba… | Planning, Fuwen, Fuwen.Compiler, Fuwen.Zhinu@0.1.0-preview.11, Zhinu@0.1.0-preview.14 |
| 7 × `.snupkg` | symbols | 20,053–57,371 | (manifest) | — |

Publish order (dependency order): Abstractions → Execution → Codex → Authorization → Planning → Planning.AI → Planning.Durable (+ `.snupkg` after each `.nupkg`).

## Verdict
E4 PASS — reproducible pack from frozen source, sealed immutable manifest (14/14 hash-verified).

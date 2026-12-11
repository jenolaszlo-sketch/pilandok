# D-ID127 — Pack run into isolated feed (Phase F)

2026-12-11, branch `commission/pilandok-identity-01` @ Phase F head. All 7
packable projects packed at `PackageVersion=0.1.0-preview.7` in dependency
order into the isolated local feed `D:\temp\pilandok-id01\feed`
(NOT NuGet — no publication performed; withhold respected).

Result: **7 nupkg + 7 snupkg, all pack exit=0**:

| Artifact | SHA-256 (first 16) |
| --- | --- |
| Pilandok.Execution.Abstractions.0.1.0-preview.7.nupkg | E0B719E206685341 |
| Pilandok.Execution.0.1.0-preview.7.nupkg | 4BF1FD9E2651C9ED |
| Pilandok.Execution.Codex.0.1.0-preview.7.nupkg | 91F57CEE19C67744 |
| Pilandok.Execution.Authorization.0.1.0-preview.7.nupkg | 4BA3F3A6E9C1AA34 |
| Pilandok.Planning.0.1.0-preview.7.nupkg | C76145B885F20DB9 |
| Pilandok.Planning.AI.0.1.0-preview.7.nupkg | AC86FE90D22CB3E8 |
| Pilandok.Planning.Durable.0.1.0-preview.7.nupkg | 1BC27FD235082339 |

Full SHA-256 list (14 artifacts): `logs/feed-sha256-20261211.txt`.
Pack script: `D:\temp\pilandok-id01\run-pack-f.ps1`.

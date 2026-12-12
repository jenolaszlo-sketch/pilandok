# D-PUB135 — Independent public consumption, Windows leg (Phase G)

**Date:** 2026-12-12 (UTC) · Harness: sealed IDENTITY-01 24-check consumer (`D:\temp\pilandok-id01\consumers`), copied to `D:\temp\PILANDOK-PUBLICATION-01\consumers-pub-win`

## Isolation
- `NuGet.config`: `<clear />` + **nuget.org only** (`https://api.nuget.org/v3/index.json`) — verified via `dotnet nuget list source` (single enabled source).
- Isolated package cache `nuget-pub-win-cache` (fresh; nothing pre-seeded). No local feed anywhere in the leg.
- `project.assets.json` confirms all packages resolved from `https://api.nuget.org/v3/index.json`.

## Results
| TFM | PASS | FAIL | consumer-failures | exit |
|---|---|---|---|---|
| net8.0 | **24/24** | 0 | 0 | 0 |
| net10.0 | **24/24** | 0 | 0 | 0 |

Check matrix (24): 7 × assembly-loaded `version-Pilandok.* == 0.1.0-preview.7`; planning-type-usable; durable/ai assembly loads; executable/workspace identity binding; turn-succeeds; prompt-not-in-argv; stdin-sentinel; prompt-over-stdin; environment allowlist; canary-excluded; platform-path-present; malformed-json/wrong-type rejected; attachment v2 encoding; attachment resolves with binding; attachment refused for other delegation.

`dotnet list package --vulnerable` (nuget.org only): **no vulnerable packages**.

Logs: `phaseG-win-net80.log`, `phaseG-win-net100.log`.

## Verdict
Windows public consumption PASS — real nuget.org-only restore+run of all 7 published packages, 24/24 per TFM.

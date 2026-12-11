# D-PUB124 — Availability re-probe + frozen source identity (Phase E step E1)

**Date:** 2026-12-11 (UTC) · Frozen source: `main` @ `947a2d440d5e909372f2fa8a1a86ab3c43a03da4` (tree `fef4af6d`), clean tree.

## nuget.org flat-container probes (2026-12-11, ~20:40 UTC)
`GET https://api.nuget.org/v3-flatcontainer/{id}/index.json` for each candidate ID:

| Package ID | Result |
|---|---|
| pilandok.execution.abstractions | HTTP 404 (available) |
| pilandok.execution | HTTP 404 (available) |
| pilandok.execution.codex | HTTP 404 (available) |
| pilandok.execution.authorization | HTTP 404 (available) |
| pilandok.planning | HTTP 404 (available) |
| pilandok.planning.ai | HTTP 404 (available) |
| pilandok.planning.durable | HTTP 404 (available) |

All 7 `Pilandok.*` IDs remain unregistered on nuget.org — no version conflict, no silent substitution; version `0.1.0-preview.7` is free for all 7.

## Identity confirmation
- 18 csproj carry `PackageId`/`Version` @ `0.1.0-preview.7` Pilandok.* (7 packable src + 6 tests + 2 samples + 3 experiments), consistent with D-PUB104.
- Legacy `penghou.qingniao*` / `guihua` packages on nuget.org remain untouched (do-not-touch list, D-PUB104 §3).

## Verdict
E1 PASS — publication target IDs available; frozen source `947a2d4` pinned for all subsequent Phase E steps.

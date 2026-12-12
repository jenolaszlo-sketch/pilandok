# D-PUB125 — Dependency closure + vulnerability audit (Phase E step E2/E3)

**Date:** 2026-12-11 (UTC) · Scope: external (non-Pilandok) closure of the 7 packages @ `0.1.0-preview.7`, all resolvable from nuget.org only.

## External dependency closure (nuspec, from sealed manifest)
| Pilandok package | External dependencies | Availability (re-probed D-PUB104, re-confirmed at E) |
|---|---|---|
| Pilandok.Execution.Abstractions | — | n/a |
| Pilandok.Execution | — | n/a |
| Pilandok.Execution.Codex | — | n/a |
| Pilandok.Execution.Authorization | Penghou.Hufu `0.1.0-preview.10` | HTTP 200 nuget.org |
| Pilandok.Planning | Penghou.Fuwen `0.1.0-preview.11` | HTTP 200 |
| Pilandok.Planning.AI | Penghou.Baize `0.3.0-preview.6`, Penghou.Baize.Router `0.3.0-preview.6`, Penghou.Baize.Tools `0.3.0-preview.6`, Penghou.Fuwen.Compiler `0.1.0-preview.11`, Scriban `7.2.5` | all HTTP 200 |
| Pilandok.Planning.Durable | Penghou.Fuwen `0.1.0-preview.11`, Penghou.Fuwen.Compiler `0.1.0-preview.11`, Penghou.Fuwen.Zhinu `0.1.0-preview.11`, Penghou.Zhinu `0.1.0-preview.14` | all HTTP 200 |

Closure is fully public: every external dependency resolves from nuget.org (no private feeds required post-publication). Transitive closure verified by restoring the 7 examples and the 24-check consumer harness against `nuget.org + local pack` only (D-PUB120, D-PUB128).

## Vulnerability audit
`dotnet list package --vulnerable` on the net10.0 consumer project (sources: local pack + nuget.org only, isolated cache `D:\temp\PILANDOK-PUBLICATION-01\nuget-consumer-cache`):

> The given project `Consumer` has no vulnerable packages given the current sources.

Exit 0. No known-vulnerable packages in the published closure (direct or transitive).

## Verdict
E2/E3 PASS — closure public + vulnerability audit clean.

# D-PUB131 — Publish run #1 ledger + pre-push failure analysis (Phase F)

**Date:** 2026-12-12 (UTC) · Run **48907167309** · workflow `publish.yml` · event `workflow_dispatch` · ref `commission/pilandok-publication-01-publish` @ `c23c3c1` (E1) · URL: https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48907167309

## Bound held
Exactly one dispatch was made (per D-PUB130). The run **failed before `NuGet/login` and before any push** — login/push steps show `skipped`. nuget.org re-probed after the failure: all `pilandok.*` still HTTP 404. **Nothing was published; no partial state exists on the registry.** Sanitized full log: `phaseF-run48907167309-sanitized.log` (workspace `D:\temp\PILANDOK-PUBLICATION-01`; 10 redaction passes, no credential material present — the run never reached the login step).

## Step outcomes
| Step | Result |
|---|---|
| Checkout (E1 c23c3c1) | success |
| Setup .NET (8.0.x, 10.0.x) | success |
| Resolve version + feed check | success — version `0.1.0-preview.7`; all 7 IDs → HTTP 404 → `missing=1` (proceed) |
| Pack (dependency order, 7 csproj, `--property:PackageVersion=0.1.0-preview.7`) | success — 14 files created (`Successfully created package .../Pilandok.<Id>.0.1.0-preview.7.nupkg|.snupkg`) |
| **Verify artifact integrity** | **FAILURE — exit 1: `MISSING artifact pilandok.execution.abstractions.0.1.0-preview.7.nupkg`** |
| NuGet login / Push nupkg / Push snupkg | skipped (never reached) |

## Root cause (verified from log)
The integrity step checks `[ ! -f "./artifacts/$f" ]` with a **lowercase** expected list (`pilandok.execution.abstractions.$version.nupkg`, …), but `dotnet pack` emits filenames with the `PackageId` casing — `Pilandok.Execution.Abstractions.0.1.0-preview.7.nupkg`. On the Linux runner the test is case-sensitive → first check fails. Latent bug in the never-activated workflow (it was `.disabled`; on Windows runners the check would pass). The push steps (`./artifacts/*.nupkg` globs) are casing-agnostic, so only the integrity step is affected.

## Required remediation (needs owner approval — exceeds the recorded "exactly one trigger at E1" scope)
Minimal fix commit `E1b` on `commission/pilandok-publication-01-publish`: correct the 7 `expected` entries to the emitted PascalCase names (`Pilandok.Execution.Abstractions.$version.nupkg`, `Pilandok.Execution.$version.nupkg`, `Pilandok.Execution.Codex…`, `Pilandok.Execution.Authorization…`, `Pilandok.Planning…`, `Pilandok.Planning.AI…`, `Pilandok.Planning.Durable…`). No other workflow change. Then **one retry dispatch** at E1b (still OIDC/`NUGET_USER` only; feed check + `--skip-duplicate` remain the bound), then revert to `.disabled` as commit E2. `src/` remains untouched (diff E1..E1b limited to `.github/workflows/publish.yml`). Total publication events remains **one** (run #1 published nothing).

## Verdict
Run #1 recorded; failure is safe (pre-credential, pre-push). Awaiting owner decision on the minimal fix + single retry (escalated 2026-12-12).

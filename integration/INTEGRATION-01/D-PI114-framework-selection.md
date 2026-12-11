# D-PI114 — Mutation framework selection and compatibility report

## Selected framework: Stryker.NET (`dotnet-stryker`) **5.2.0**

Verified against the authoritative NuGet index on 2026-12-09: 5.2.0 is the
latest stable version (versions up to 5.2.0 published; no newer stable).

## Compatibility record

| Requirement | Environment | Result |
| --- | --- | --- |
| SDK | .NET SDK 10.0.401 (only SDK installed) | OK — tool targets `net10.0` (verified from the nupkg `tools/net10.0` layout) |
| Runtime | Microsoft.NETCore.App 10.0.12 (also 8.0.31, 9.0.20) | OK |
| Target frameworks under test | net8.0;net10.0 multi-targeted test projects | OK — runs pinned per config to `--target-framework net10.0` for bounded cost; net8.0 assemblies are runnable (runtime 8.0.31 present) and are exercised by ordinary CI on both TFMs |
| Test framework | xUnit.net (v3, `TestContext.Current.CancellationToken`) | OK — Stryker.NET supports xUnit |
| Solution structure | `Pilandok.slnx` (SDK-style `.slnx`), project references | OK — `solution` + `project` + `test-projects` per config |
| Licensing | MIT (Stryker.NET is MIT-licensed) | OK |
| Pinning | `.config/dotnet-tools.json` pins `dotnet-stryker 5.2.0` (`rollForward: false`) | OK — `dotnet tool restore` reproduces; no global tool dependency |
| Known limitations | coverage-analysis `perTest` is slow on this suite → configs use `off` (recorded as a limitation; scores are framework-standard killed/(total) with timeouts counted separately, see D-PI119); dashboard/baseline reporters not used (no external upload, per D.4); `--since`/incremental (M5) relies on git diff support and is marked experimental for partial scopes | recorded |
| Mutation operators | mutation-level `Standard` (statement/boolean/operator mutations) in all configs; `Basic`/`Advanced`/`Complete` available but not used to keep runs bounded | recorded |

## Reproducible installation

```
dotnet tool restore          # installs dotnet-stryker 5.2.0 from .config/dotnet-tools.json
dotnet dotnet-stryker -f mutation/stryker.smoke.json   # M1 smoke
```

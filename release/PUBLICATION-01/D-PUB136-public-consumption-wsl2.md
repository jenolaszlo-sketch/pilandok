# D-PUB136 — Independent public consumption, WSL2 Linux leg (Phase G)

**Date:** 2026-12-12 (UTC) · Distro: `Ubuntu` (WSL2) · dotnet SDK **10.0.114** (Linux-native, /usr/lib/dotnet), runtime Microsoft.NETCore.App **10.0.14**

## Isolation
- Harness copied to `/root/consumers-pub` (fresh `bin/obj` removed before run).
- `NuGet.config`: `<clear />` + **nuget.org only**.
- Isolated cache `NUGET_PACKAGES=/root/nuget-pub-wsl-cache` (fresh).
- `project.assets.json` confirms source = `https://api.nuget.org/v3/index.json`.

## Results
| TFM | Runtime | PASS | FAIL | consumer-failures | exit |
|---|---|---|---|---|---|
| net10.0 | native 10.0.14 | **24/24** | 0 | 0 | 0 |
| net8.0 | DOTNET_ROLL_FORWARD=LatestMajor onto 10.0.14 (no .NET 8 runtime installed in the distro) | **24/24** | 0 | 0 | 0 |

Same 24-check matrix as the Windows leg (D-PUB135). Logs: `phaseG-wsl-net100.log`, `phaseG-wsl-net80.log` (copied back to the workspace).

## Note
The net8.0 leg ran via roll-forward (recorded honestly; the WSL distro ships only the 10.0 runtime). The Windows leg ran net8.0 on the genuine 8.0.31 runtime (D-PUB135).

## Verdict
WSL2 Linux public consumption PASS — nuget.org-only restore+run, 24/24 on net10.0 native and net8.0 (roll-forward).

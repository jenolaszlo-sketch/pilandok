# D-ID114 — Post-restructure build + test (Phase C/D gate G-ID03)

Run 2026-12-11 in `D:\temp\pilandok-id01\pilandok` on branch
`commission/pilandok-identity-01`, after restructure + content replacement.

| Step | Command | Result | Log |
| --- | --- | --- | --- |
| Build | `dotnet build Pilandok.slnx -c Release` | **succeeded, 0 warnings, 0 errors**, 15 projects → `Pilandok.*.dll` for net8.0 + net10.0 | `D:\temp\pilandok-id01\logs-idbuild.log` |
| Test | `dotnet test Pilandok.slnx -c Release --no-build` | **1,341 passed / 0 failed / 0 skipped — exactly the RELEASE-01 baseline** | `D:\temp\pilandok-id01\logs-idtest.log` |

Per-assembly results (both TFMs where targeted):

| Assembly | net8.0 | net10.0 |
| --- | --- | --- |
| Pilandok.Execution.Tests | 467 | 467 |
| Pilandok.Execution.Codex.Tests | 134 | 134 |
| Pilandok.Execution.Authorization.Tests | 29 | 29 |
| Pilandok.Planning.Tests | — (net10.0 only) | 55 |
| Pilandok.Planning.AI.Tests | — (net10.0 only) | 20 |
| Pilandok.Planning.Durable.Tests | — (net10.0 only) | 6 |

Total 467×2 + 134×2 + 29×2 + 55 + 20 + 6 = **1,341** — identical distribution to the
sealed RELEASE-01 baseline (D-ID103). No test was modified other than the mechanical
namespace/project-name replacement recorded in D-ID113; no test was skipped, filtered,
or weakened.

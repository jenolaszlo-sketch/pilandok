# D-ID117 — Per-project identity verification

Verified 2026-12-11. Assembly names from the Release build log (`logs-idbuild.log`);
dominant namespace from the first `.cs` file of each project; PackageId read from
the csproj (also asserted by `tools/check-identity.ps1`, D-ID115).

| Project dir | csproj | PackageId | Assembly | Dominant namespace |
| --- | --- | --- | --- | --- |
| `src/Pilandok.Execution.Abstractions` | `Pilandok.Execution.Abstractions.csproj` | `Pilandok.Execution.Abstractions` | `Pilandok.Execution.Abstractions.dll` | `Pilandok.Execution` |
| `src/Pilandok.Execution` | `Pilandok.Execution.csproj` | `Pilandok.Execution` | `Pilandok.Execution.dll` | `Pilandok.Execution` |
| `src/Pilandok.Execution.Codex` | `Pilandok.Execution.Codex.csproj` | `Pilandok.Execution.Codex` | `Pilandok.Execution.Codex.dll` | `Pilandok.Execution.Codex` |
| `src/Pilandok.Execution.Authorization` | `Pilandok.Execution.Authorization.csproj` | `Pilandok.Execution.Authorization` | `Pilandok.Execution.Authorization.dll` | `Pilandok.Execution.Authorization` |
| `src/Pilandok.Planning` | `Pilandok.Planning.csproj` | `Pilandok.Planning` | `Pilandok.Planning.dll` | `Pilandok.Planning` |
| `src/Pilandok.Planning.AI` | `Pilandok.Planning.AI.csproj` | `Pilandok.Planning.AI` | `Pilandok.Planning.AI.dll` | `Pilandok.Planning.AI` |
| `src/Pilandok.Planning.Durable` | `Pilandok.Planning.Durable.csproj` | `Pilandok.Planning.Durable` | `Pilandok.Planning.Durable.dll` | `Pilandok.Planning.Durable` |
| `tests/Pilandok.Execution.Tests` | `Pilandok.Execution.Tests.csproj` | (not packable) | `Pilandok.Execution.Tests.dll` | `Pilandok.Execution.Tests` |
| `tests/Pilandok.Execution.Codex.Tests` | `Pilandok.Execution.Codex.Tests.csproj` | (not packable) | `Pilandok.Execution.Codex.Tests.dll` | `Pilandok.Execution.Codex.Tests` |
| `tests/Pilandok.Execution.Authorization.Tests` | `Pilandok.Execution.Authorization.Tests.csproj` | (not packable) | `Pilandok.Execution.Authorization.Tests.dll` | `Pilandok.Execution.Authorization.Tests` |
| `tests/Pilandok.Planning.Tests` | `Pilandok.Planning.Tests.csproj` | (not packable) | `Pilandok.Planning.Tests.dll` | `Pilandok.Planning.Tests` |
| `tests/Pilandok.Planning.AI.Tests` | `Pilandok.Planning.AI.Tests.csproj` | (not packable) | `Pilandok.Planning.AI.Tests.dll` | `Pilandok.Planning.AI.Tests` |
| `tests/Pilandok.Planning.Durable.Tests` | `Pilandok.Planning.Durable.Tests.csproj` | (not packable) | `Pilandok.Planning.Durable.Tests.dll` | `Pilandok.Planning.Durable.Tests` |
| `samples/Pilandok.Execution.Sample` | `Pilandok.Execution.Sample.csproj` | (not packable) | `Pilandok.Execution.Sample.dll` | `Pilandok.Execution.Sample` |
| `samples/Pilandok.Planning.Sample` | `Pilandok.Planning.Sample.csproj` | (not packable) | `Pilandok.Planning.Sample.dll` | `Pilandok.Planning.Sample` |

Notes:

- `Pilandok.Execution.Abstractions` intentionally keeps the root namespace
  `Pilandok.Execution` (the normative mapping renames the *project/package*
  `Penghou.Qingniao.Abstractions → Pilandok.Execution.Abstractions`; the namespace
  family `Penghou.Qingniao → Pilandok.Execution` applies to its types, exactly as
  in the predecessor). PublicAPI baselines were rewritten accordingly and the
  PublicApiAnalyzer build passed with 0 warnings.
- `InternalsVisibleTo` entries in the src csproj were rewritten to the new test
  assembly names (e.g. `Pilandok.Execution.Tests`) and compile — otherwise the
  build would fail; it did not.
- `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` in all 7 src projects were
  rewritten to the new namespaces (D-ID113 pass 2 — this was the file class dropped
  by the pass-1 dedup defect and corrected).
- Experiments (`experiments/architecture-01, qh02, security-01`) reference
  `..\..\..\src\Pilandok.*` and were content-rewritten; they are not in the slnx and
  are not packed (unchanged behavior).

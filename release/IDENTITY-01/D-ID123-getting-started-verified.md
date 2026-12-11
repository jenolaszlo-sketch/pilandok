# D-ID123 — Getting-started examples compile and run (Phase E)

The two runnable samples are the getting-started path and were executed against
the new identity on 2026-12-11 (after the Phase E metadata edits):

| Command | Exit | Output (tail) | Log |
| --- | --- | --- | --- |
| `dotnet build Pilandok.slnx -c Release` | 0 (0 warnings / 0 errors) | all 15 projects → `Pilandok.*.dll` | `logs/id-build-release-phaseE-20261211.log` |
| `dotnet run --project samples/Pilandok.Execution.Sample -c Release --no-build` | **0** | `terminal state: Completed`, `result: The provider completed the operation successfully.` | `logs/id-sample-execution-20261211.log` |
| `dotnet run --project samples/Pilandok.Planning.Sample -c Release --no-build` | **0** | fingerprints printed, `billing descriptor: 2`, `published contracts/billing@1`, `current payload: billing-v2` | `logs/id-sample-planning-20261211.log` |

Both samples compile against the new `Pilandok.Execution` / `Pilandok.Planning`
namespaces only (their sources were rewritten in Phase D; the planning sample's
temp directory label was also renamed `penghou-guihua-sample` →
`pilandok-planning-sample`). README quick start references exactly these
commands.

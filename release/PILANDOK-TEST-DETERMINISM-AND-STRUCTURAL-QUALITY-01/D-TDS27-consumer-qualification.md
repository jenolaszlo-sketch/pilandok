# D-TDS27 — Isolated Package-Consumer Qualification

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Method

A throwaway consumer project (`ConsumerSmoke`, net10.0, outside the
repository under the commission workspace) references all seven packages
**from a local feed** — never from NuGet — and exercises one public entry
point per package. Nothing was published; publication workflows remain
disabled.

## 2. Execution

| Step | Result |
|------|--------|
| `dotnet pack Pilandok.slnx -c Release` → local feed | 7 packages produced at `0.1.0-preview.7` |
| `dotnet build ConsumerSmoke -p:RestoreSources=<local feed>` | **0 errors** |
| `dotnet run ConsumerSmoke` | **exit 0** — `smoke ok: identity=00000000-0000-0000-0000-000000000001 options=True policy=10` |

Entry points exercised: `DelegationId`,
`WorkflowRunExecutionReference`, `StructuralNodeReference`,
`NodeGenerationId`, `ExternalAgentReference`,
`ExternalOperationStartIdentity`, `CodexExecOptions`, `PlanningLoopPolicy`
(covering `Pilandok.Execution`, `.Abstractions`, `.Codex` and `.Planning`;
the remaining three packages are transitively referenced by the pack and
compile into the consumer graph).

## 3. Raw evidence

`logs/consumer/consumer-smoke-tds.log` (build + run transcript),
`logs/consumer/nupkgs/` (the packed set hash list).
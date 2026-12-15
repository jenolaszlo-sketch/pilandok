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
| `dotnet run ConsumerSmoke` | **exit 0** — `smoke ok: identity=00000000-0000-0000-0000-000000000001 options=False policy=10 start=attempt-1` (re-captured; the predecessor's run reported `options=True` because it passed `ephemeral: true`) |

Entry points exercised: `DelegationId`,
`WorkflowRunExecutionReference`, `StructuralNodeReference`,
`NodeGenerationId`, `ExternalAgentReference`,
`ExternalOperationStartIdentity`, `CodexExecOptions`, `PlanningLoopPolicy`
(covering `Pilandok.Execution`, `.Abstractions`, `.Codex` and `.Planning`;
the remaining three packages are transitively referenced by the pack and
compile into the consumer graph).

## 3. Raw evidence (re-captured at the terminal head `622b7c3`)

`logs/consumer/consumer-smoke-tds.log` (pack + build + run transcript, package
sizes and SHA-256 digests) and `logs/consumer/nupkg-digests.txt` (the packed
set digest list). The consumer project (`ConsumerSmoke`, net10.0, outside the
repository under `D:\temp\tds-consumer-smoke`) was rebuilt from scratch for
this capture: all seven packages at `0.1.0-preview.7` packed from the
commission head, restored from the local feed only, **build 0 errors**, run
**exit 0** with output
`smoke ok: identity=00000000-0000-0000-0000-000000000001 options=False policy=10 start=attempt-1`.

The re-capture pins more of the contract than the predecessor's single output
line: the exercised identities validate (each `Validate()` call runs), the
64-character SHA-256 semantic fingerprint is accepted by the public
constructor, and `CodexExecOptions` admits the workspace through its public
containment rules. Nothing was published; publication workflows remain
disabled. The predecessor's equivalent record is
`../PILANDOK-TEST-QUALITY-REMEDIATION-01/D-TQR17-consumer-smoke.md`.
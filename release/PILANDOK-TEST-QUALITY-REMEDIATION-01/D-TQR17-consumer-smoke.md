# D-TQR17 — Consumer Smoke

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Method

1. All 7 packages were packed from the commission head:
   `dotnet pack Pilandok.slnx -c Release` into a local feed
   (`logs/consumer/consumer-smoke.log`).
   Produced: `Pilandok.Execution`, `Pilandok.Execution.Abstractions`,
   `Pilandok.Execution.Authorization`, `Pilandok.Execution.Codex`,
   `Pilandok.Planning`, `Pilandok.Planning.AI`, `Pilandok.Planning.Durable`
   — all at version `0.1.0-preview.7`.
2. A throwaway consumer project (`ConsumerSmoke`, net10.0, outside the
   repository) referenced all 7 packages from the local feed, exercised one
   public entry point per package (`DelegationId`,
   `WorkflowRunExecutionReference`, `StructuralNodeReference`,
   `NodeGenerationId`, `ExternalAgentReference`,
   `ExternalOperationStartIdentity`, `CodexExecOptions`,
   `PlanningLoopPolicy`), and ran to completion.

## 2. Result

- `dotnet build` on the consumer: **0 errors**.
- `dotnet run`: **exit 0**, output
  `smoke ok: identity=00000000-0000-0000-0000-000000000001 options=True policy=10`.
- The public surface consumed compiles and executes unchanged against the
  packages built from the commission head, matching the 14/14 ApiCompat result
  in D-TQR16.

## 3. Notes

- The consumer was executed on the local Windows host; the same package set is
  consumed by the hosted campaign gates (ordinary tests) on Linux.
- No package was published: the local feed lives only under the commission
  evidence tree (`logs/consumer/`), and publication workflows remain disabled.
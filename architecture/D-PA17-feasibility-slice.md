# D-PA17 — Executable feasibility slice

## What it is

`experiments/architecture-01/Pilandok.Architecture.Feasibility` — a net10.0
console program that composes the **real** Guihua plan model and validator with
a net-new execution coordinator and deterministic adapters.

It is not a production runtime. It exists to prove that the contracts in
D-PA08/D-PA11 are executable and that the failure paths are distinguishable.

## Reuse, not re-implementation

| Concern | Source |
| --- | --- |
| plan structure | `Penghou.Guihua.PlanningStagePlan` |
| admission | `Penghou.Guihua.PlanningStageValidator` |
| plan revision | `Penghou.Guihua.CanonicalJsonContentHash` |
| work-item state vocabulary | `Penghou.Qingniao.DelegationState` |
| durable record | new `ExecutionRecord` |
| adapters | new `IRuntimeAdapter` (two implementations) |

No alternative plan model is invented.

## Scenarios (21 executions)

| Id | Scenario | Result |
| --- | --- | --- |
| S01 | happy path, three dependent items | PASS |
| S02 | cyclic plan rejected, no durable state | PASS |
| S03 | unsupported capability rejected | PASS |
| S04 | authorization denied, zero starts | PASS |
| S05 | authorization unavailable, zero starts | PASS |
| S06 | approval gate halts then releases | PASS |
| S07 | stale-revision approval refused | PASS |
| S08 | untrusted approval grantor refused | PASS |
| S09 | idempotent replay + revision conflict | PASS |
| S10 | concurrent submission, one execution | PASS |
| S11 | runtime failure mid-plan | PASS |
| S12 | indeterminate outcome + reconciliation | PASS |
| S13a | crash before start, journal says NotStarted | PASS |
| S13b | crash after start, journal says InProgress | PASS |
| S13c | crash after start, journal says Succeeded | PASS |
| S14 | duplicate and late observations | PASS |
| S15 | cancellation replay and conflict | PASS |
| S16 | two adapters, capability routing | PASS |
| S17 | secret redaction before persistence | PASS |
| S18 | durability across restart + revision fencing | PASS |
| S19 | plan tampering rejected | PASS |

Total: 21/21 pass, exit code 0. `results.json` reports `AllPassed: true`.

## What the slice proves

1. A Guihua-admitted plan can be translated into executable work items without
   modifying Guihua.
2. Authorization and approval can be enforced **before** any adapter call.
3. The three crash windows are distinguishable using only (a) the durable
   dispatch record and (b) an external journal.
4. Recovery does not blindly replay: `NotStarted` replays, `InProgress`
   escalates, `Succeeded` is adopted.
5. Two independent adapter implementations satisfy the same contract.
6. Concurrency is safe at experiment scale via optimistic revisions.
7. Secrets can be scrubbed before evidence is persisted.

## What the slice does not prove

- Production durability (single-writer file store, no fsync protocol, no
  multi-host fencing).
- Ubuntu behaviour (Windows host only).
- Real provider behaviour (deterministic fakes; no Codex CLI process).
- Performance, throughput, or crash-consistency under power loss.
- That the coordinator and Qingniao's real coordinator can be swapped without
  mapping work; the slice mirrors the aggregate contract, it does not host the
  real `InMemoryDelegationCoordinator`.

## Reproduce

```powershell
$env:TEMP='D:\temp\pilandok-arch01\temp'; $env:TMP=$env:TEMP
cd experiments/architecture-01/Pilandok.Architecture.Feasibility
dotnet build -c Release
dotnet run -c Release --no-build
# evidence: experiments/architecture-01/evidence/latest/{results.json,report.md,Sxx/}
```

## Evidence layout

Each scenario retains:

- objective, hypothesis, inputs, expected, actual, assertions;
- its durable store (`store/*.json`);
- its runtime journal (`journal/*.json`) where applicable;
- negative controls as explicit assertions, including the ones that must fail.

## Key finding from the slice

The aggregate lifecycle needs explicit **re-entry** edges (`Running -> Ready`,
`Running -> AwaitingAuthorization`, `Running -> AwaitingApproval`). Without them
a multi-item plan cannot dispatch its second item. This was discovered by
running the slice, not by reading the design.

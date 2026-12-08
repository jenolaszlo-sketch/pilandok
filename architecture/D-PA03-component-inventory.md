# D-PA03 â€” Component inventory

Measured at baseline `0303e55` (before the two experiment projects were added).

## Size

| Metric | Value |
| --- | --- |
| C# source files | 156 |
| Non-build files (source, docs, tests, config) | 303 |
| `.csproj` files | 15 |
| Projects in `Pilandok.slnx` | 16 |
| Packable packages | 7 |
| Test projects | 6 (three multi-target) |

## Projects

| Project | Kind | TFM | Packable |
| --- | --- | --- | --- |
| `Penghou.Qingniao.Abstractions` | contracts | net8.0;net10.0 | yes |
| `Penghou.Qingniao` | in-memory execution engine | net8.0;net10.0 | yes |
| `Penghou.Qingniao.Codex` | Codex CLI adapter | net8.0;net10.0 | yes |
| `Penghou.Qingniao.Hufu` | authority anti-corruption adapter | net8.0;net10.0 | yes |
| `Penghou.Guihua` | planning kernel | net8.0;net10.0 | yes |
| `Penghou.Guihua.Baize` | inference adapter + prompt packs | net8.0;net10.0 | yes |
| `Penghou.Guihua.Zhinu` | durable-execution adapter | net8.0;net10.0 | yes |
| `Penghou.Guihua.Sample` | sample host | net10.0 | no |
| `Penghou.Qingniao.Sample` | sample host | net8.0;net10.0 | no |
| 6 test projects | tests | net8.0/net10.0 | no |

## State ownership

| State | Owner | Durable? |
| --- | --- | --- |
| Plan revision and artifact catalogue | Guihua (`PlanningArtifactCatalog`) | content-addressed files + mutable index |
| Planning loop progress and checkpoints | Guihua (`PlanningLoop`) | host-provided checkpoint store |
| Delegation lifecycle snapshot | Qingniao (`DelegationExecutionStore`) | process-local, 256 entries |
| Provider execution truth | provider (Codex/Zhinu) | provider-owned |
| Durable workflow state | Zhinu | yes (leases, generations, parked waits) |
| Authority grants and decisions | Hufu | yes (Hufu's store) |
| Approval of a resume | Qingniao coordinator checkpoint | delegated to host for durability |

## Observed capability vs demonstrated capability

| Capability | Declared | Demonstrated |
| --- | --- | --- |
| Plan admission and acyclicity | yes | yes (`PlanningStageValidator`) |
| Delegation lifecycle and revision fences | yes | yes (`DelegationLifecycle`, store) |
| Fail-closed provider start | yes | yes (mandatory authorizer) |
| Human approval of initial start | implied by prose | **no** (approval is checkpoint-scoped resume only) |
| Durable recovery across restart | referenced | **no** in Qingniao; yes in Zhinu |
| Transport/wire API | referenced | **no** ("deferred" in coordinator) |
| Supervision actions beyond Approve | declared enum | **no** (all others throw) |
| Environment sanitisation for child processes | none | **no** (inherits host environment) |

## Entry points

- Guihua: `PlanningLoop.RunSingleAsync` / `RunAsync` orchestrated by a host.
- Qingniao: `DelegationRuntime` faÃ§ade over `InMemoryDelegationCoordinator`.
- Codex: `CodexExecAdapter.StartAsync` / `ResumeAsync`.
- Hufu: `HufuDelegationAuthorityPreflight`, `HufuProviderStartAuthorizer`.

## Inventory conclusion

The repository contains a solid planning kernel and a solid bounded execution
engine, plus two provider adapters. It does not contain the composition layer
that binds a plan revision to a durable execution, and it does not contain a
durable Qingniao host. Those are the two real architectural gaps; everything
else is refinement.


# D-PA09 — Integration alternatives

Three architectures were evaluated. The decision is recorded in D-PA23.

## Alternative A — Merge everything into one package

Move Guihua, Qingniao and the adapters into a single `Pilandok` assembly and
one package.

| Criterion | Assessment |
| --- | --- |
| Coupling | high; planning would compile against execution |
| Migration risk | high; every consumer breaks |
| API breakage | guaranteed |
| Testability in isolation | lost |
| Dependency graph | becomes cyclic or forced |
| Verdict | **rejected** |

Why rejected: it violates P1/P12 and D-PA04's verified acyclicity, and it makes
the "no hidden planning/execution coupling" constraint impossible to enforce.

## Alternative B — Shared kernel package

Extract a new `Pilandok.Kernel` containing both plan and delegation contracts,
and have Guihua and Qingniao depend on it.

| Criterion | Assessment |
| --- | --- |
| Coupling | medium: both halves depend on a shared contract assembly |
| Migration risk | medium: package refactor, public API moves |
| API breakage | type forwarding required |
| Testability | good |
| Verdict | **rejected for now** |

Why rejected: it still couples release cadence and forces contract types into
one assembly. The benefit over C is small; the migration cost is real.

## Alternative C — Contract-only bridge (selected)

Keep Guihua and Qingniao independent. Add a **host-level translator** that:

1. consumes a `PlanningStagePlan` plus its revision;
2. validates it through `PlanningStageValidator` (no re-implementation);
3. produces immutable work items with capability, dependency and input bindings;
4. drives a Qingniao-compatible execution aggregate whose durability is supplied
   by a substrate behind an interface.

| Criterion | Assessment |
| --- | --- |
| Coupling | lowest: no new reference between the halves |
| Migration risk | lowest: additive only |
| API breakage | none |
| Testability | each half testable alone; bridge testable with fakes |
| Durability path | explicit: Zhinu adapter behind an interface |
| Verdict | **selected** |

## Decision matrix

| Criterion (weight) | A | B | C |
| --- | --- | --- | --- |
| Isolation (3) | 1 | 2 | 3 |
| Compatibility (3) | 1 | 2 | 3 |
| Durability clarity (2) | 2 | 2 | 3 |
| Delivery speed (1) | 1 | 2 | 3 |
| Weighted total | 11 | 20 | 30 |

## Why C is not "do nothing"

C still requires real work: the translator, the execution aggregate, the
capability/approval/authorization gates, recovery semantics, and a durable
adapter. The feasibility slice implements all of these at experiment scale and
proves they compose (D-PA17).

## Consequence for packages

No existing package is merged, split or renamed by this decision. The future
host is a **new** package (`Pilandok.Host` working name) that references
Guihua, Qingniao and an optional durable adapter. It is not implemented here.

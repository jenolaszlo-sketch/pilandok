# PILANDOK-ARCHITECTURE-01 — evidence tree

Status: commission evidence, not a release. Branch `commission/pilandok-architecture-01`.
Baseline: `0303e55` on `main`. Canonical main is unmodified.

This tree answers one question: **can the separate Guihua, Qingniao and Zhinu
components be composed into one plan-execution platform without merging them,
forking Mamag, weakening security, or claiming guarantees the code does not
provide?** The answer recorded here is: yes, at the contract level, with named
gaps that must be closed before a production runtime is claimed.

## Documents

| Id | Document | Purpose |
| --- | --- | --- |
| D-PA01 | [charter](D-PA01-charter.md) | Scope, constraints, non-goals |
| D-PA02 | [evidence ledger](D-PA02-evidence-ledger.md) | Every claim, its source, its verdict |
| D-PA03 | [component inventory](D-PA03-component-inventory.md) | Projects, packages, state ownership |
| D-PA04 | [dependency graph](D-PA04-dependency-graph.md) | Actual references and coupling rules |
| D-PA05 | [historical reconciliation](D-PA05-historical-reconciliation.md) | Prior claims vs current source |
| D-PA06 | [execution semantics](D-PA06-execution-semantics.md) | What each component actually guarantees |
| D-PA07 | [challenged principles](D-PA07-challenged-principles.md) | 14 principles, attacked and dispositioned |
| D-PA08 | [canonical plan model](D-PA08-canonical-plan-model.md) | Identity, versioning, approval, failure |
| D-PA09 | [integration alternatives](D-PA09-integration-alternatives.md) | Three architectures, one decision |
| D-PA10 | [target architecture](D-PA10-target-architecture.md) | Components, seams, ownership |
| D-PA11 | [lifecycle state machine](D-PA11-lifecycle-state-machine.md) | Every legal transition |
| D-PA12 | [QH-02 skip recovery](D-PA12-qh02-skip-recovery.md) | The skipped tests, exactly |
| D-PA13 | [QH-02 experiments](D-PA13-qh02-experiments.md) | Bounded filesystem evidence |
| D-PA14 | [QH-07/QH-08 assessment](D-PA14-qh07-qh08-assessment.md) | Durability audit and host handoff |
| D-PA15 | [Mamag strategy](D-PA15-mamag-strategy.md) | Read-only reuse, no fork |
| D-PA16 | [package and API convergence](D-PA16-package-api-convergence.md) | Packages, namespaces, compatibility |
| D-PA17 | [feasibility slice](D-PA17-feasibility-slice.md) | Executable proof and results |
| D-PA18 | [adversarial register](D-PA18-adversarial-register.md) | 15 hostile scenarios |
| D-PA19 | [roadmap](D-PA19-roadmap.md) | Staged plan and gate order |
| D-PA20 | [regression and compatibility](D-PA20-regression-compatibility.md) | What ran, what did not |
| D-PA21 | [limitations](D-PA21-limitations.md) | Explicit non-claims |
| D-PA22 | [evidence index](D-PA22-evidence-index.md) | Files, hashes, reproduction |
| D-PA23 | [decision log](D-PA23-decision-log.md) | Decisions and rejected options |
| D-PA24 | [closure receipt](D-PA24-closure-receipt.md) | Branch state and owner actions |

## Executable evidence

- `experiments/architecture-01/Pilandok.Architecture.Feasibility` — 21-scenario
  executable slice (happy path, failure paths, durability, two adapters).
- `experiments/architecture-01/evidence/latest` — generated `results.json` and
  `report.md`, plus per-scenario durable stores and journals.
- `experiments/qh02/Pilandok.Architecture.Qh02` — bounded junction/symlink
  experiment (X1–X7).

Neither experiment is part of `Pilandok.slnx`; the canonical solution build and
test surface are unchanged.

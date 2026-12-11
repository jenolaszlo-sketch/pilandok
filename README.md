# Pilandok

[![CI](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml/badge.svg)](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](LICENSE)

**Pilandok — adaptive AI agent planning, orchestration, delegated execution and supervision for .NET.**

> **Adaptive Agent Orchestration for .NET.**

## Product Vision

Pilandok is a unified .NET platform with two halves:

| Half | Packages | Responsibility |
|------|----------|----------------|
| **Planning** | `Pilandok.Planning*` | Planning and plan representation, workflow evolution, plan validation and revision, model-assisted planning, repair and adaptive decision-making |
| **Execution** | `Pilandok.Execution*` | Delegated execution, execution actor selection, supervision and intervention, lifecycle and budget management, recovery and reconnection, immutable execution outcomes and evidence |

### Conceptual Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        PILANDOK PLATFORM                         │
├──────────────────────────┬──────────────────────────────────────┤
│    PLANNING              │      EXECUTION                       │
├──────────────────────────┼──────────────────────────────────────┤
│  • Planning records      │  • Delegation lifecycle              │
│  • Workflow patches      │  • Provider selection                │
│  • Graph descriptions    │  • Supervision & intervention        │
│  • Artifact identity     │  • Budget management                 │
│  • Model-assisted author │  • Recovery & reconnection           │
│  • Repair loops          │  • Immutable evidence                │
└──────────────────────────┴──────────────────────────────────────┘
```

## Packages

### Planning (`src/Pilandok.Planning*`)

| Package | Description | Dependencies |
|---------|-------------|--------------|
| `Pilandok.Planning` | Pure planning records, validation, mutation, graph description, artifact identity, provenance, and planning state | `Penghou.Fuwen` |
| `Pilandok.Planning.AI` | Model-backed workflow authoring and decision implementations (Baize adapter), repair loops, and generic prompt packs | `Pilandok.Planning`, `Penghou.Fuwen.Compiler`, `Penghou.Baize*` |
| `Pilandok.Planning.Durable` | Durable execution integration for planning revisions over Zhinu workflows (Zhinu adapter) | `Pilandok.Planning`, `Penghou.Fuwen*`, `Penghou.Zhinu` |

### Execution (`src/Pilandok.Execution*`)

| Package | Description | Dependencies |
|---------|-------------|--------------|
| `Pilandok.Execution.Abstractions` | Stable identities, requests, lifecycle, budgets, capabilities, supervision, artifacts, evidence, and provider contracts | None (only PublicApiAnalyzers) |
| `Pilandok.Execution` | Validation, canonical semantic identity, provider resolution, in-memory execution proof, lifecycle policy, and supervision behavior | `Pilandok.Execution.Abstractions` |
| `Pilandok.Execution.Codex` | Process-isolated Codex CLI execution adapter | `Pilandok.Execution.Abstractions` |
| `Pilandok.Execution.Authorization` | Hufu-backed derived-authority preflight for delegations | `Pilandok.Execution.Abstractions`, `Pilandok.Execution`, `Penghou.Hufu` |

## Current Package Versions

All packages are **previews**. The current unified release line is
**`0.1.0-preview.7`** (all seven packages):

| Package | Version | Target Frameworks |
|---------|---------|-------------------|
| `Pilandok.Planning` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Planning.AI` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Planning.Durable` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Execution.Abstractions` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Execution` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Execution.Codex` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Pilandok.Execution.Authorization` | 0.1.0-preview.7 | net8.0, net10.0 |

> Identity note: Pilandok was previously published under the `Penghou.Qingniao*`
> and `Penghou.Guihua*` package IDs. Those legacy IDs remain on NuGet unchanged;
> the new `Pilandok.*` IDs are the canonical identity from `0.1.0-preview.7`
> onward. See [docs/migration/identity-01-pilandok-rename.md](docs/migration/identity-01-pilandok-rename.md)
> for the full old → new mapping.
>
> Licensing history: previously published Qingniao previews (`0.1.0-preview.1`–`.6`)
> were AGPL-3.0-only; from `0.1.0-preview.7` all packages are Apache-2.0 (see
> `docs/decisions/0022-licensing-unification-apache-2.0.md`). Guihua previews
> `.1`–`.2` were already Apache-2.0.

### Installation

```bash
# Planning packages
dotnet add package Pilandok.Planning --version 0.1.0-preview.7
dotnet add package Pilandok.Planning.AI --version 0.1.0-preview.7
dotnet add package Pilandok.Planning.Durable --version 0.1.0-preview.7

# Execution packages
dotnet add package Pilandok.Execution.Abstractions --version 0.1.0-preview.7
dotnet add package Pilandok.Execution --version 0.1.0-preview.7
dotnet add package Pilandok.Execution.Codex --version 0.1.0-preview.7
dotnet add package Pilandok.Execution.Authorization --version 0.1.0-preview.7
```

## Implemented Capabilities

### Planning
- ✅ Planning records, patches, preservation validation
- ✅ Stage definitions, graphs, artifact identity/provenance
- ✅ Bounded planning loops and decisions
- ✅ Model-backed workflow authoring (Scriban templates, Baize integration)
- ✅ Repair loops and generic prompt packs
- ✅ Durable planning-revision execution over Zhinu workflows

### Execution
- ✅ Delegation lifecycle: Queued → Running → Completed/Failed/Cancelled/BudgetExceeded/NeedsSupervisor/WaitingForSupervisor
- ✅ Caller idempotency via `RequestKey`
- ✅ Provider resolution by semantic capability
- ✅ In-memory reference coordinator (deterministic acceptance, execution, handle reconciliation, cancellation, waiting, resume)
- ✅ Bounded supervisor context with typed interventions
- ✅ Candidate publication, concurrent evaluation, bounded semantic correction
- ✅ Budget enforcement and terminal outcome matrix
- ✅ Codex CLI execution adapter (process-isolated, workspace containment, bounded output)
- ✅ Hufu authority preflight adapter (host-owned, derived authority)

## Qualification Boundaries

| Aspect | Status |
|--------|--------|
| **Build** | ✅ Release builds on net8.0 and net10.0 |
| **Format** | ✅ dotnet format verified |
| **Tests** | ✅ 1,341 tests pass (net8.0 + net10.0) |
| **Coverage** | ✅ Gates enforced in CI (Planning: 70/50/45%, Execution: 65–70% line/branch) |
| **Packaging** | ✅ Symbols included, deterministic builds |
| **API Validation** | ✅ PublicAPI.Shipped/Unshipped tracked on all seven packages; preview churn allowed |
| **Publication** | ⏸ Prepared (tag-triggered publish workflow); **disabled** pending owner gate (`publish.yml.disabled`) |

**Known Limitations:**
- Codex adapter: 4 workspace tests require Windows junction privileges (pass on Ubuntu CI)
- Preview packages — consumers should treat as pre-release

## Future Integrations (Planned, Not Implemented)

| Integration | Purpose | Status |
|-------------|---------|--------|
| **Mamag** | Typed workflows and durable execution | Separate development programme |
| **Baize** | Model inference | Boundary integration (`Pilandok.Planning.AI` consumes) |
| **Hufu** | Authority and authorization | `Pilandok.Execution.Authorization` adapter exists; deeper integration planned |
| **Marang** | Remote service and supervision interface | Sole preset graph owner (candidate/test/review) |
| **Guyabano** | Specialized engineering application | Planning consumer, execution consumer (planned) |

## Repository History

This repository is the result of the **PILANDOK-CONSOLIDATION-01** commission, which
consolidated the `penghou-guihua` and `penghou-qingniao` repositories (original commit
SHAs, parent relationships, author metadata, timestamps, tags, and divergent branches
preserved; no squashing or history rewriting), and of **PILANDOK-IDENTITY-01**, which
renamed the public identity to the `Pilandok.*` package/namespace family. The
guihua component's historical docs are preserved under `docs/history/guihua/`.

- **Canonical Repository**: https://github.com/jenolaszlo-sketch/pilandok (renamed from penghou-qingniao)
- **Secondary Repository**: penghou-guihua (preserved unchanged, recoverable)

## Quick Start

```bash
# Clone
git clone https://github.com/jenolaszlo-sketch/pilandok.git
cd pilandok

# Build all
dotnet build Pilandok.slnx --configuration Release

# Test all
dotnet test Pilandok.slnx --configuration Release --no-build

# Pack all
dotnet pack Pilandok.slnx --configuration Release --no-build --output artifacts

# Run the end-to-end samples (compile and run against the new public surface)
dotnet run --project samples/Pilandok.Execution.Sample -c Release
dotnet run --project samples/Pilandok.Planning.Sample -c Release
```

## License

This repository is licensed under the **Apache License, Version 2.0**.

See [LICENSE](LICENSE) for the full license text, and [NOTICE](NOTICE) for third-party attributions and historical licensing information.

All seven NuGet packages declare `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>`.

## Copyright

Copyright (c) 2026 Jenő Konrád László

## Related Repositories

- [penghou-fuwen](https://github.com/jenolaszlo-sketch/penghou-fuwen) - Workflow semantics and compilation
- [penghou-zhinu](https://github.com/jenolaszlo-sketch/penghou-zhinu) - Durable scheduling and execution
- [penghou-baize](https://github.com/jenolaszlo-sketch/penghou-baize) - Model inference
- [penghou-hufu](https://github.com/jenolaszlo-sketch/penghou-hufu) - Authority and authorization
- [penghou-mamag](https://github.com/jenolaszlo-sketch/penghou-mamag) - Typed workflows (separate programme)

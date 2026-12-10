# Pilandok

[![CI](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml/badge.svg)](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](LICENSE)

**Pilandok is a reusable .NET platform for adaptive agent planning, delegated execution, supervision, intervention and workflow evolution.**

> **Adaptive Agent Orchestration for .NET.**

## Product Vision

Pilandok consolidates two complementary Penghou components into a unified platform:

| Component | Repository | Responsibility |
|-----------|------------|----------------|
| **Guihua** | `components/guihua/` | Planning and plan representation, workflow evolution, plan validation and revision, model-assisted planning, repair and adaptive decision-making |
| **Qingniao** | (root) | Delegated execution, execution actor selection, supervision and intervention, lifecycle and budget management, recovery and reconnection, immutable execution outcomes and evidence |

### Conceptual Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        PILANDOK PLATFORM                         │
├──────────────────────────┬──────────────────────────────────────┤
│      GUIHUA (Planning)   │      QINGNIAO (Execution)            │
├──────────────────────────┼──────────────────────────────────────┤
│  • Planning records      │  • Delegation lifecycle              │
│  • Workflow patches      │  • Provider selection                │
│  • Graph descriptions    │  • Supervision & intervention        │
│  • Artifact identity     │  • Budget management                 │
│  • Model-assisted author │  • Recovery & reconnection           │
│  • Repair loops          │  • Immutable evidence                │
└──────────────────────────┴──────────────────────────────────────┘
```

## Components

### Guihua (`components/guihua/`)

**Reusable planning and workflow-evolution kernel for Fuwen workflows.**

| Package | Description | Dependencies |
|---------|-------------|--------------|
| `Penghou.Guihua` | Pure planning records, validation, mutation, graph description, artifact identity, provenance, and planning state | `Penghou.Fuwen` |
| `Penghou.Guihua.Baize` | Model-backed workflow authoring and decision implementations, repair loops, and generic prompt packs | `Penghou.Guihua`, `Penghou.Fuwen.Compiler`, `Penghou.Baize*` |
| `Penghou.Guihua.Zhinu` | Durable execution integration for planning revisions over Zhinu workflows | `Penghou.Guihua`, `Penghou.Fuwen*`, `Penghou.Zhinu` |

### Qingniao (root)

**Provider-neutral delegated-execution runtime for .NET.**

| Package | Description | Dependencies |
|---------|-------------|--------------|
| `Penghou.Qingniao.Abstractions` | Stable identities, requests, lifecycle, budgets, capabilities, supervision, artifacts, evidence, and provider contracts | None (only PublicApiAnalyzers) |
| `Penghou.Qingniao` | Validation, canonical semantic identity, provider resolution, in-memory execution proof, lifecycle policy, and supervision behavior | `Penghou.Qingniao.Abstractions` |
| `Penghou.Qingniao.Codex` | Process-isolated Codex CLI execution adapter | `Penghou.Qingniao.Abstractions` |
| `Penghou.Qingniao.Hufu` | Hufu-backed derived-authority preflight for delegations | `Penghou.Qingniao.Abstractions`, `Penghou.Qingniao`, `Penghou.Hufu` |

## Current Package Versions

All packages are **previews** on NuGet. The current unified release candidate is
**`0.1.0-preview.7`** (all seven packages):

| Package | Version | Target Frameworks |
|---------|---------|-------------------|
| `Penghou.Guihua` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Guihua.Baize` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Guihua.Zhinu` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Qingniao.Abstractions` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Qingniao` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Qingniao.Codex` | 0.1.0-preview.7 | net8.0, net10.0 |
| `Penghou.Qingniao.Hufu` | 0.1.0-preview.7 | net8.0, net10.0 |

> Note: previously published Qingniao previews (`0.1.0-preview.1`–`.6`) are licensed
> AGPL-3.0-only; from `0.1.0-preview.7` all packages are Apache-2.0 (see
> `docs/decisions/0022-licensing-unification-apache-2.0.md`). Guihua previews
> `.1`–`.2` were already Apache-2.0.

### Installation

```bash
# Guihua packages
dotnet add package Penghou.Guihua --version 0.1.0-preview.7
dotnet add package Penghou.Guihua.Baize --version 0.1.0-preview.7
dotnet add package Penghou.Guihua.Zhinu --version 0.1.0-preview.7

# Qingniao packages
dotnet add package Penghou.Qingniao.Abstractions --version 0.1.0-preview.7
dotnet add package Penghou.Qingniao --version 0.1.0-preview.7
dotnet add package Penghou.Qingniao.Codex --version 0.1.0-preview.7
dotnet add package Penghou.Qingniao.Hufu --version 0.1.0-preview.7
```

## Implemented Capabilities

### Guihua (Planning)
- ✅ Planning records, patches, preservation validation
- ✅ Stage definitions, graphs, artifact identity/provenance
- ✅ Bounded planning loops and decisions
- ✅ Model-backed workflow authoring (Scriban templates, Baize integration)
- ✅ Repair loops and generic prompt packs
- ✅ Durable planning-revision execution over Zhinu workflows

### Qingniao (Execution)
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
| **Coverage** | ✅ Gates enforced in CI (Qingniao: 65-70% line/branch) |
| **Packaging** | ✅ Symbols included, deterministic builds |
| **API Validation** | ✅ PublicAPI.Shipped/Unshipped tracked (Qingniao); preview churn (Guihua) |
| **Publication** | ⏸ Prepared (tag-triggered publish workflow); **disabled** pending owner gate (`publish.yml.disabled`) |

**Known Limitations:**
- Guihua: PublicApiAnalyzers suppressed during preview (RS0026, RS0027, CS1591)
- Qingniao Codex adapter: 4 workspace tests require Windows junction privileges (pass on Ubuntu CI)
- Both: Preview packages - consumers should treat as pre-release

## Future Integrations (Planned, Not Implemented)

| Integration | Purpose | Status |
|-------------|---------|--------|
| **Mamag** | Typed workflows and durable execution | Separate development programme |
| **Baize** | Model inference | Boundary integration (Guihua.Baize consumes) |
| **Hufu** | Authority and authorization | Qingniao.Hufu adapter exists; deeper integration planned |
| **Marang** | Remote service and supervision interface | Sole preset graph owner (candidate/test/review) |
| **Guyabano** | Specialized engineering application | Planning consumer (Guihua), execution consumer (planned) |

## Historical Preservation & Repository Migration

This repository is the result of **PILANDOK-CONSOLIDATION-01** commission, which consolidated:

1. **penghou-guihua** (https://github.com/jenolaszlo-sketch/penghou-guihua) → `components/guihua/`
2. **penghou-qingniao** (https://github.com/jenolaszlo-sketch/penghou-qingniao) → repository root

### Preservation Guarantees
- ✅ Original Git commit SHA identities unchanged
- ✅ Original commit parent relationships preserved
- ✅ Original author/committer metadata preserved
- ✅ Original commit timestamps preserved
- ✅ Historical tags preserved (with collision mapping: `guihua/v0.1.0-preview.*`)
- ✅ Divergent branches preserved (`codex/aaaw-m1-qingniao`)
- ✅ No squashing, rebasing, or history rewriting
- ✅ Backups archived offline in the workstation evidence store

### Repository Identity
- **Canonical Repository**: https://github.com/jenolaszlo-sketch/pilandok (renamed from penghou-qingniao)
- **Receiving Repository**: penghou-qingniao (retained GitHub identity, renamed)
- **Secondary Repository**: penghou-guihua (preserved unchanged, recoverable)

## Current Development & Publication Status

- **Development Branch**: `main` (Qingniao's original main, with Guihua imported)
- **Publication**: **DISABLED** during consolidation (publish.yml → publish.yml.disabled)
- **CI**: Active on both components (ci.yml in root and components/guihua/)
- **License**: Apache-2.0 (unified via PILANDOK-LIFECYCLE-01 Amendment 01)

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
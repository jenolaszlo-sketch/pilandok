# 1. Pilandok

[![CI](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml/badge.svg)](https://github.com/jenolaszlo-sketch/pilandok/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](LICENSE)
[![NuGet](https://img.shields.io/nuget/v/Pilandok.Execution.svg)](https://www.nuget.org/packages/Pilandok.Execution/)

**Pilandok — adaptive AI agent planning, orchestration, delegated execution and supervision for .NET.**

> **Adaptive Agent Orchestration for .NET.**

Pilandok is a unified .NET platform with two halves:

| Half | Packages | Responsibility |
|------|----------|----------------|
| **Planning** | `Pilandok.Planning*` | Planning and plan representation, workflow evolution, plan validation and revision, model-assisted planning, repair and adaptive decision-making |
| **Execution** | `Pilandok.Execution*` | Delegated execution, execution actor selection, supervision and intervention, lifecycle and budget management, recovery and reconnection, immutable execution outcomes and evidence |

# 2. Architecture

```mermaid
flowchart LR
    subgraph PLAN["Pilandok.Planning — plan half"]
        direction TB
        PD["PlanningDesign<br/>graph · steps · bindings"]
        PA["WorkflowPatchApplier<br/>fingerprint-pinned patches"]
        AC["PlanningArtifactCatalog<br/>content-addressed artifacts"]
        AI["Pilandok.Planning.AI<br/>prompt packs · Baize deciders"]
        DU["Pilandok.Planning.Durable<br/>Zhinu durable execution host"]
        PD --> PA --> AC
        AI --> PD
        AC --> DU
    end

    subgraph EXEC["Pilandok.Execution — execution half"]
        direction TB
        AB["Pilandok.Execution.Abstractions<br/>contracts: delegation · budget · supervision · evidence"]
        RT["DelegationRuntime<br/>acceptance · pump · terminal outcomes"]
        CX["Pilandok.Execution.Codex<br/>process-isolated Codex CLI adapter"]
        AZ["Pilandok.Execution.Authorization<br/>Hufu authority preflight (fail-closed)"]
        AB --> RT
        RT --> CX
        RT --> AZ
    end

    AC == "materialized input artifacts" ==> RT
```

Planning produces designs, patches, and content-addressed artifacts; execution consumes them through the delegation lifecycle. Transport, auth, and product policy live in the host — the packages supply contracts, validation, and deterministic in-memory behavior.

# 3. Packages

All seven packages are published on NuGet at **`0.1.0-preview.7`** (Apache-2.0, `net8.0` + `net10.0`, symbol packages included). Full catalogue with per-package entry points: [docs/packages.md](docs/packages.md).

| Package | NuGet | Description | Dependencies |
|---------|-------|-------------|--------------|
| `Pilandok.Execution.Abstractions` | [link](https://www.nuget.org/packages/Pilandok.Execution.Abstractions/) | Stable identities, requests, lifecycle, budgets, capabilities, supervision, artifacts, evidence, provider contracts | — |
| `Pilandok.Execution` | [link](https://www.nuget.org/packages/Pilandok.Execution/) | Validation, canonical semantic identity, provider resolution, in-memory execution proof, lifecycle policy, supervision behavior | Abstractions |
| `Pilandok.Execution.Codex` | [link](https://www.nuget.org/packages/Pilandok.Execution.Codex/) | Process-isolated Codex CLI execution adapter (workspace containment, bounded output) | Abstractions |
| `Pilandok.Execution.Authorization` | [link](https://www.nuget.org/packages/Pilandok.Execution.Authorization/) | Hufu-backed derived-authority preflight for delegations (fail-closed) | Abstractions, Execution, `Penghou.Hufu` |
| `Pilandok.Planning` | [link](https://www.nuget.org/packages/Pilandok.Planning/) | Planning records, validation, mutation, graph description, artifact identity/provenance, planning state | `Penghou.Fuwen` |
| `Pilandok.Planning.AI` | [link](https://www.nuget.org/packages/Pilandok.Planning.AI/) | Model-backed workflow authoring and decisions (Baize adapter), repair loops, prompt packs | Planning, `Penghou.Fuwen.Compiler`, `Penghou.Baize*`, Scriban |
| `Pilandok.Planning.Durable` | [link](https://www.nuget.org/packages/Pilandok.Planning.Durable/) | Durable execution of planning revisions over Zhinu workflows | Planning, `Penghou.Fuwen*`, `Penghou.Zhinu` |

# 4. Installation

```bash
# Execution half
dotnet add package Pilandok.Execution.Abstractions --version 0.1.0-preview.7
dotnet add package Pilandok.Execution            --version 0.1.0-preview.7
dotnet add package Pilandok.Execution.Codex      --version 0.1.0-preview.7
dotnet add package Pilandok.Execution.Authorization --version 0.1.0-preview.7

# Planning half
dotnet add package Pilandok.Planning         --version 0.1.0-preview.7
dotnet add package Pilandok.Planning.AI      --version 0.1.0-preview.7
dotnet add package Pilandok.Planning.Durable --version 0.1.0-preview.7
```

or via `PackageReference`:

```xml
<PackageReference Include="Pilandok.Execution" Version="0.1.0-preview.7" />
<PackageReference Include="Pilandok.Planning" Version="0.1.0-preview.7" />
```

All `Pilandok.*` dependencies (including `Penghou.Fuwen`, `Penghou.Hufu`, `Penghou.Baize*`, `Penghou.Zhinu`, Scriban) resolve automatically from nuget.org.

# 5. Quick start

Delegate one bounded unit of work through the deterministic in-memory runtime (see `examples/execution-delegate` for the full program):

```csharp
using Pilandok.Execution;

var providers = new InMemoryProviderRegistry();
providers.Register(new ProviderDescriptor("sample-provider", [new CapabilityDescriptor("agent.execute", 1)]));
var adapters = new InMemoryExternalOperationProviderCatalog();
adapters.Register(new ProviderDescriptor("sample-provider", [new CapabilityDescriptor("agent.execute", 1)]), new SampleProvider());

var runtime = new DelegationRuntime(
    new InMemoryDelegationAcceptanceRegistry(),
    admissionVerifier: null,
    providers,
    adapters,
    startAuthorizer: FailClosedProviderStartAuthorizer.Instance); // real hosts compose a real gate

var handle = await runtime.DelegateAsync(
    new DelegationCallerScope("sample-caller"),
    new DelegationRequest("run-1", "Do the delegated work", "sample-provider",
        new WorkspaceReference("local", "workspace", "revision"),
        ["Done"], [], new DelegationBudget(MaximumWorkerCalls: 8, MaximumRetries: 2)));

var snapshot = await runtime.GetAsync(handle.DelegationId);
while (!DelegationLifecycle.IsTerminal(snapshot.Progress.State))
    snapshot = await runtime.PumpAsync(handle.DelegationId, snapshot.Progress.Revision);

Console.WriteLine($"terminal: {snapshot.Progress.State}, result: {snapshot.Result?.Summary}");
```

Planning quick start (design → fingerprint → patch → artifact) lives in `examples/planning-design-patch`.

# 6. Examples

Runnable, package-reference-only examples live in [`examples/`](examples/) (each project references the published `Pilandok.*` NuGet packages — no project references):

| Example | Packages | Scenario |
|---------|----------|----------|
| `examples/execution-delegate` | Execution | Delegate → pump → terminal result with an in-memory provider |
| `examples/execution-fail-closed-authz` | Execution.Authorization | Hufu start gate denies unknown bindings; missing gate fails closed |
| `examples/codex-admission` | Execution.Codex | Workspace containment admission; out-of-root workspace refused |
| `examples/planning-design-patch` | Planning | Design fingerprint → pinned patch → deterministic reassembly → artifact catalog |
| `examples/planning-ai-prompts` | Planning.AI | Scriban prompt-template rendering from a prompt pack (no model call) |
| `examples/planning-durable-surface` | Planning.Durable | Zhinu durable host API surface smoke |
| `examples/composition-plan-then-delegate` | Planning + Execution | Plan a design, then delegate the top step |

```bash
dotnet run --project examples/execution-delegate
dotnet run --project examples/planning-design-patch
# ...
```

The in-repo `samples/` projects exercise the same scenarios via project references for CI.

# 7. Documentation

- [docs/packages.md](docs/packages.md) — package catalogue: entry points, dependencies, NuGet links
- [docs/architecture.md](docs/architecture.md) — architecture overview
- [docs/decisions/](docs/decisions/) — numbered design decisions (ADRs)
- [docs/migration/identity-01-pilandok-rename.md](docs/migration/identity-01-pilandok-rename.md) — old → new identity mapping
- [docs/roadmap.md](docs/roadmap.md), [docs/product-direction.md](docs/product-direction.md) — direction and roadmap
- [docs/history/guihua/](docs/history/guihua/) — preserved historical guihua docs
- Evidence for every commission (integration, security, release, identity, publication) is under `release/` and integrity-tracked in `INTEGRITY-MANIFEST.md`

# 8. Qualification status and known limitations

| Aspect | Status |
|--------|--------|
| Build | ✅ Release builds on net8.0 and net10.0, 0 warnings / 0 errors |
| Format | ✅ dotnet format verified |
| Tests | ✅ 1,341 tests pass (net8.0 + net10.0) |
| Coverage | ✅ Gates enforced in CI (Planning: 70/50/45%, Execution: 65–70% line/branch) |
| Packaging | ✅ Symbols included, deterministic builds, SourceLink |
| API validation | ✅ PublicAPI.Shipped/Unshipped tracked on all seven packages; preview churn allowed |
| Consumer verification | ✅ 24/24 checks per TFM against the published packages (Windows + Linux) |
| Publication | ✅ Published to NuGet at `0.1.0-preview.7` (manual one-time push; tag-triggered publish workflow remains disabled pending owner gate) |

**Known limitations:**
- Codex adapter: 4 workspace tests require Windows junction privileges (pass on Ubuntu CI)
- Preview packages — treat as pre-release; public API may churn between previews (tracked via PublicAPI files)
- Mutation-testing debt is documented in the release evidence (`release/IDENTITY-01/`, `release/RELEASE-01/`); Planning mutation score 44.69% is an accepted, documented preview qualification

# 9. Releases and publication

- Current unified preview line: **`0.1.0-preview.7`** (all seven packages), git tag `v0.1.0-preview.7`, GitHub **pre-release** on this repository.
- Packages were published by a manual one-time push in dependency order (Abstractions → Execution → Codex → Authorization → Planning → Planning.AI → Planning.Durable, symbols included). The tag-triggered `publish.yml` workflow exists but remains **disabled** (`publish.yml.disabled`) pending owner decision.
- Publication evidence, checksums (SHA-256/SHA-512), and consumer verification: `release/PUBLICATION-01/`.
- Earlier public previews exist under the legacy IDs `Penghou.Qingniao*` (≤ `0.1.0-preview.6`) and `Penghou.Guihua*` (≤ `0.1.0-preview.2`) and are left unchanged.

# 10. Identity and migration

Pilandok was previously published under the `Penghou.Qingniao*` and `Penghou.Guihua*` package IDs. The `Pilandok.*` IDs are the canonical identity from `0.1.0-preview.7` onward. See [docs/migration/identity-01-pilandok-rename.md](docs/migration/identity-01-pilandok-rename.md) for the full old → new mapping.

Contract strings are preserved for compatibility (they are wire/contract identifiers, not branding): `qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context`. Mixing legacy `Penghou.Qingniao*` packages with `Pilandok.*` at `0.1.0-preview.7` is not supported (NuGet resolution fails with NU1102 — documented negative control).

Licensing history: previously published Qingniao previews (`0.1.0-preview.1`–`.6`) were AGPL-3.0-only; from `0.1.0-preview.7` all packages are **Apache-2.0** (see `docs/decisions/0022-licensing-unification-apache-2.0.md`). Guihua previews `.1`–`.2` were already Apache-2.0.

# 11. Repository history

This repository is the result of the **PILANDOK-CONSOLIDATION-01** commission, which consolidated the `penghou-guihua` and `penghou-qingniao` repositories (original commit SHAs, parent relationships, author metadata, timestamps, tags, and divergent branches preserved; no squashing or history rewriting), and of **PILANDOK-IDENTITY-01**, which renamed the public identity to the `Pilandok.*` package/namespace family. The guihua component's historical docs are preserved under `docs/history/guihua/`.

- **Canonical Repository**: https://github.com/jenolaszlo-sketch/pilandok (renamed from penghou-qingniao)
- **Secondary Repository**: penghou-guihua (preserved unchanged, recoverable)

# 12. Security

See [SECURITY.md](SECURITY.md) for the vulnerability reporting policy. Execution adapters are designed fail-closed: missing authority gates deny/unavailable, workspace admission is containment-checked at admission and again before launch, and child processes never inherit ambient credential variables by default.

# 13. License, copyright and related repositories

Licensed under the **Apache License, Version 2.0** — see [LICENSE](LICENSE); third-party attributions in [NOTICE](NOTICE). All seven NuGet packages declare `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>`. Copyright (c) 2026 Jenő Konrád László.

Related repositories:

- [penghou-fuwen](https://github.com/jenolaszlo-sketch/penghou-fuwen) — workflow semantics and compilation
- [penghou-zhinu](https://github.com/jenolaszlo-sketch/penghou-zhinu) — durable scheduling and execution
- [penghou-baize](https://github.com/jenolaszlo-sketch/penghou-baize) — model inference
- [penghou-hufu](https://github.com/jenolaszlo-sketch/penghou-hufu) — authority and authorization
- [penghou-mamag](https://github.com/jenolaszlo-sketch/penghou-mamag) — typed workflows (separate programme)

## Build and test from source

```bash
git clone https://github.com/jenolaszlo-sketch/pilandok.git
cd pilandok
dotnet build Pilandok.slnx --configuration Release
dotnet test Pilandok.slnx --configuration Release --no-build
dotnet pack Pilandok.slnx --configuration Release --no-build --output artifacts
dotnet run --project samples/Pilandok.Execution.Sample -c Release
dotnet run --project samples/Pilandok.Planning.Sample -c Release
```

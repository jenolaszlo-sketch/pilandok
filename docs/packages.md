# Package catalogue

All packages: version `0.1.0-preview.7`, license **Apache-2.0**, target frameworks `net8.0` + `net10.0`, deterministic builds, SourceLink, embedded README, `.snupkg` symbol packages published alongside.

Publish order (dependency order): Abstractions → Execution → Codex → Authorization → Planning → Planning.AI → Planning.Durable.

## Pilandok.Execution.Abstractions

- NuGet: https://www.nuget.org/packages/Pilandok.Execution.Abstractions/0.1.0-preview.7/
- Dependencies: none
- Role: stable contracts — delegation requests/handles, lifecycle states, budgets, capabilities, supervision/intervention, artifact and evidence contracts, external-operation provider contracts.
- Entry points: `DelegationRequest`, `DelegationHandle`, `DelegationBudget`, `CapabilityDescriptor`, `IExternalOperationProvider`, `ExternalOperationHandle`, evidence records.

## Pilandok.Execution

- NuGet: https://www.nuget.org/packages/Pilandok.Execution/0.1.0-preview.7/
- Dependencies: `Pilandok.Execution.Abstractions`
- Role: validation, canonical semantic identity, provider resolution, deterministic in-memory execution proof, lifecycle policy, supervision behavior.
- Entry points: `DelegationRuntime`, `InMemoryProviderRegistry`, `InMemoryExternalOperationProviderCatalog`, `InMemoryDelegationAcceptanceRegistry`, `DelegationLifecycle`, `IProviderStartAuthorizer`, `FailClosedProviderStartAuthorizer`.

## Pilandok.Execution.Codex

- NuGet: https://www.nuget.org/packages/Pilandok.Execution.Codex/0.1.0-preview.7/
- Dependencies: `Pilandok.Execution.Abstractions`
- Role: process-isolated Codex CLI execution adapter — workspace containment admission (re-checked before launch), bounded output, no ambient credential inheritance by default, fail-closed completion (clean exit without turn evidence is not success).
- Entry points: `CodexExecAdapter` (`IExternalOperationProvider`), `CodexExecOptions`, `CodexSandboxMode`.

## Pilandok.Execution.Authorization

- NuGet: https://www.nuget.org/packages/Pilandok.Execution.Authorization/0.1.0-preview.7/
- Dependencies: `Pilandok.Execution.Abstractions`, `Pilandok.Execution`, `Penghou.Hufu` 0.1.0-preview.10
- Role: host-owned Hufu-backed derived-authority preflight for delegations and per-attempt provider-start authorization. Fail-closed: unknown bindings deny, workspace mismatch denies, authority unreachable = Unavailable; nothing is taken from provider-controlled labels.
- Entry points: `HufuDelegationAuthorityPreflight`, `HufuProviderStartAuthorizer`, `HufuExecutionAttachment`. Contract strings preserved: `qingniao.start-*`, `hufu-context-v2`, `penghou.hufu.authority-context`.

## Pilandok.Planning

- NuGet: https://www.nuget.org/packages/Pilandok.Planning/0.1.0-preview.7/
- Dependencies: `Penghou.Fuwen` 0.1.0-preview.11
- Role: pure planning kernel — planning records, validation, mutation, graph description, artifact identity/provenance, content-addressed artifact catalog, planning state.
- Entry points: `PlanningDesign`, `PlanningGraph`, `PlanningStep`, `PlanningBindings`, `PlanningDesignIdentity`, `WorkflowPatch`, `WorkflowPatchApplier`, `PlanningArtifactCatalog`, `FileSystemArtifactRepository`.

## Pilandok.Planning.AI

- NuGet: https://www.nuget.org/packages/Pilandok.Planning.AI/0.1.0-preview.7/
- Dependencies: `Pilandok.Planning`, `Penghou.Baize` / `Penghou.Baize.Router` / `Penghou.Baize.Tools` 0.3.0-preview.6, `Penghou.Fuwen.Compiler` 0.1.0-preview.11, `Scriban` 7.2.5
- Role: model-backed workflow authoring and decision implementations (Baize adapter), repair loops, prompt packs with template engines.
- Entry points: `WorkflowAuthor`, `WorkflowPatchProposer`, `LlmPlanningDecider`, `PlanningStagePlanProposer`, `ScribanPromptTemplateEngine`, `EmbeddedPromptLoader`, `FilePromptLoader`, `PromptTemplate`.

## Pilandok.Planning.Durable

- NuGet: https://www.nuget.org/packages/Pilandok.Planning.Durable/0.1.0-preview.7/
- Dependencies: `Pilandok.Planning`, `Penghou.Fuwen` 0.1.0-preview.11, `Penghou.Fuwen.Compiler` 0.1.0-preview.11, `Penghou.Fuwen.Zhinu` 0.1.0-preview.11, `Penghou.Zhinu` 0.1.0-preview.14
- Role: durable execution of planning revisions over Zhinu workflows — compiles/admits Fuwen revisions, registers versioned definitions, forks live runs at the earliest affected node, executes, reports evidence.
- Entry points: `ZhinuPlanningExecutionHost` (`IPlanningExecutionHost`: `EnsureWorkflowAsync`, `AdmitAsync`, `ObserveAsync`, …).

## External dependencies (all public on nuget.org)

`Penghou.Hufu` 0.1.0-preview.10 · `Penghou.Fuwen` 0.1.0-preview.11 · `Penghou.Fuwen.Compiler` 0.1.0-preview.11 · `Penghou.Fuwen.Zhinu` 0.1.0-preview.11 · `Penghou.Baize` + `.Router` + `.Tools` 0.3.0-preview.6 · `Penghou.Zhinu` 0.1.0-preview.14 · `Scriban` 7.2.5.

## Legacy identities (unchanged, do not mix)

`Penghou.Qingniao*` ≤ 0.1.0-preview.6, `Penghou.Guihua*` ≤ 0.1.0-preview.2 — see `docs/migration/identity-01-pilandok-rename.md`.

# D-TQ05 — Component and behavioural contract inventory (Phase C, G-TQ03)

**Date:** 2026-12-13 (UTC) · Baseline tree: `main` `9a628c9…` (tree `4619eada…`) — pinned; re-verified after every change commit. Post-rename identity assumed (`Pilandok.*`); experiment names checked individually.

## 1. Solution scope (`Pilandok.slnx`, 15 projects)
7 packable `src/` + 6 test `tests/` + 2 samples. **Outside the solution** (therefore outside every test/mutation run): 7 `examples/` (compile against **published packages** — the consumer-qualification harness), 3 `experiments/` (incl. the deliberate-defect `Pilandok.Security.NegativeControl` harness + `run-negative-control.ps1`), `integration/` (markdown evidence only).

## 2. Production components (all net8.0 + net10.0, Apache-2.0, SourceLink, package validation)

| Component | Files / LOC | Dedicated tests | Mutation config (baseline) | Public API entries (Unshipped) |
|---|---|---|---|---|
| `Pilandok.Execution.Abstractions` | 11 / **6,393** | **none** (transitive via Execution.Tests) | project-execution-abstractions | 65 (715 shipped) |
| `Pilandok.Execution` | 20 / **6,821** | Execution.Tests (294 F+T) | project-execution | 279 |
| `Pilandok.Execution.Codex` | 11 / **3,047** | Codex.Tests (133) | security-codex | 214 |
| `Pilandok.Execution.Authorization` | 3 / **439** | Authorization.Tests (29) | security-authorization + smoke | 15 |
| `Pilandok.Planning` | 36 / **3,421** | Planning.Tests (55) | project-planning | 861 |
| `Pilandok.Planning.AI` | 23 / **1,233** (+8 `.sbn`) | Planning.AI.Tests (20) | **none in baseline** (added: project-planning-ai) | 301 |
| `Pilandok.Planning.Durable` | 1 / **324** | Planning.Durable.Tests (6) | **none in baseline** (added: project-planning-durable) | 7 |
| **total** | **105 / 21,678** | 522 F + 15 T (537 methods; 1,341 executions) | 6/7 covered at baseline | |

## 3. Behavioural responsibilities (contract surface per component)

**Abstractions** — pure contract types: `ExternalOperation*` state machine (`IsTerminal/CanTransition/RequireKnownState/RequireFailureMatchesState`, observation-progression, handle-capture contract), `ExecutionIdentityRules` (generation/attempt/run identity continuity for retry vs semantic re-execution vs reopened work), `SupervisorAction` variants + context facets, budget definitions with constructor bounds (maximums for workers/calls/retries/duration), evidence/identity record equality rules, `DelegationExecutionAttachment` (opaque transport record).

**Execution** — runtime coordinator: `DelegationRuntime` façade (Delegate/Pump(expectedRevision)/Cancel/Resume/Checkpoint/Intervene), `DelegationLifecycle` transition table (terminal escape forbidden; progress/result validation incl. first-write-wins idempotent publication), `InMemoryDelegationCoordinator` (stateGate + acceptanceGate atomicity; `PumpAsync` stale-revision rejection; 256-entry bounded store; `CancellationSafetyCallLimit=8`; ambiguous cancel/observe reconciliation; durable-witness failing closed), admission + provider-start authorizers (`Unavailable` distinct from deny; `FailClosed*` defaults), fingerprint verification, intervention acceptance registries.

**Codex** — external process provider: launch with argv, prompt via stdin (never argv), environment allowlist (default excludes credential-bearing vars; `InheritFullEnvironment` is the explicit weaker profile), workspace containment + identity re-verification immediately pre-spawn (`workspace-admission-mismatch`, `workspace-identity-changed`), executable/schema pinning by identity **and** SHA-256 (`ExecutableRefusedException`), platform-conditional identity (Windows `GetFileInformationByHandle` vs Linux `stat`; unsupported ⇒ refuse), world-writable-root refusal (Linux), bounded line/transcript reading (deadlock-safe drain), single-flight idempotent starts (`codex.start-conflict` on same key/different semantics), JSONL event classification (`Unknown`/`Malformed` counted never interpreted), verified-completion requires completed turn, kill = best-effort with descendants always unconfirmed.

**Authorization** — Hufu authority seams: preflight maps store failures to `Unavailable`, keeps no grant cache; provider-start authorization with reason-token deny semantics (`qingniao.start-context-invalid/binding-unknown/workspace-mismatch/provider-invalid/authority-unavailable/denied…`), provider path must round-trip through `AuthorityValidation.NormalizePath`; attachment `hufu-context-v2` encoding (exactly 8 parts, version-pinned, binding-ordinal match; `TryResolve` returns false — never throws — for foreign/stale/malformed, and a false result must fail closed).

**Planning** — loop + durable artifacts: `PlanningLoop` status transitions (Running→Finished/Exhausted/Failed; iteration/model-call/depth budgets), duplicate-run guard, canonical-JSON v2 content hashing (v1 legacy compatibility, integrity exception on unknown version), `FileSystemArtifactRepository` atomic tmp+move + read-back + path confinement (`ResolvePath`, path-segment hashing), `PatchPreservationValidator` (only declared affected steps may change), fragment assembler (duplicate/missing/cyclic rejection), checkpoint schema (versioned JSON, enum-as-string).

**Planning.AI** — LLM seams: `maxAttempts` repair loops feeding previous failure, no-retry on prompt-template errors, failure truncation; model output never authority (compiler/admission/capability policy decide; canonical entry replaces model digest; derived-from-artifacts scope check), provenance stamped server-side (`ProducedBy llm:<model>`, ordered input revisions), prompt loading path-safety (rooted/`..` rejection, embedded-resource mapping), JSON parse failures become repair feedback.

**Planning.Durable** — Zhinu execution host: revision no-op detection via execution fingerprint (no fork when identical), fork-point = earliest surviving affected node (with region/phase order + structural fallback), prior-execution fingerprint reuse via ancestor walk, empty capability grants, process-local run tracking with documented post-restart degradation, evidence truncation, error surface all `InvalidOperationException` with fixed message prefixes.

## 4. Observed contract weaknesses (structure-level; candidates for Phase F confirmation)
1. Abstractions has **no dedicated test project** and the least-pinned public-API baseline (analyzer 3.3.4, implicit 715-entry baseline).
2. Planning/AI/Durable ship net8.0 but their tests are net10.0-only — **no net8.0 qualification** for those three components.
3. No cancellation-contract tests in Planning, Planning.AI (all entry points take `CancellationToken`); Planning.Durable likewise.
4. Unasserted contracts identified by grep: `PlanningCheckpoint` wire format, `IArtifactRepository` interface, `IDelegationService` (tested only via concrete class), `DelegationHandle` members, `CanonicalJsonContentHash.ComputeEnvelopeContent`, `CatalogueSummaryBuilder` (0 test references), `CodexExecOptions.Model/Sandbox/OutputSchemaPath/MaxOutputBytes/Ephemeral`.
5. Thin witness files: `ProviderObservationConformanceTests` (1), `ExternalOperationProviderExceptionTests` (2), `DurableHandleWitnessTests` (3).
6. `examples/`, `experiments/` (incl. the repo-mandated negative-control harness) are outside the solution and outside CI/mutation scope.

## Verdict
Component inventory complete and source-pinned; mutation scope register follows in D-TQ06. No component is excluded from the assurance inventory (the two previously unconfigured components receive configs in D-TQ07).
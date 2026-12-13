# D-TQ06 — Consequence classification and mutation scope register (Phase C, G-TQ03)

**Date:** 2026-12-13 (UTC)

## 1. Consequence classification (from component responsibilities in D-TQ05)

| Component | Class | Justification (actual responsibility) | Qualification objective (proposed, §14) |
|---|---|---|---|
| `Pilandok.Execution.Codex` | **Critical** | Spawns external processes with credential-adjacent environment; containment/identity decisions determine whether unprompted execution or credential leakage occurs; platform-conditional code | ≥ **90%** |
| `Pilandok.Execution.Authorization` | **Critical** | Fail-closed trust decisions; an inversion of `Deny→Permit` or `TryResolve→true` authorizes starts authority refused | ≥ **90%** |
| `Pilandok.Execution` | **High** | Central delegation runtime: lifecycle state machine, revision-gated pump, bounded store, cancellation safety; violations lose terminal evidence or admit double-execution | ≥ **85%** |
| `Pilandok.Execution.Abstractions` | **High** | Shared contract substrate (state-machine/identity/budget rules); 6,393 LOC with no dedicated tests — a silent weakening propagates to every component | ≥ **85%** |
| `Pilandok.Planning` | **High** | Durability integrity (content-addressed artifacts, canonical hashing, atomic writes) + patch-preservation invariants; hash-validation weakening admits tampered artifacts | ≥ **85%** |
| `Pilandok.Planning.AI` | **High** | Model-output→admission boundary; descriptor-canonicalization or scope-check regression admits model-authored content the host never approved | ≥ **85%** |
| `Pilandok.Planning.Durable` | **Medium** | 324 LOC single host class; fork-point/version authority is locally high-consequence but the surface is small and externally invoked | ≥ **80%** |

## 2. Mutation scope register (production files → tests → config → priority)

| Scope | Production files | Test project exercising | Config (current branch) | Engine scope | Priority |
|---|---|---|---|---|---|
| S1 Codex | `src/Pilandok.Execution.Codex/**` (11 files) | Codex.Tests | `stryker.security-codex.json` | full project | **Critical-1** |
| S2 Authorization | `src/Pilandok.Execution.Authorization/**` (3 files) | Authorization.Tests | `stryker.security-authorization.json` | full project | **Critical-1** |
| S3 Smoke witness | `HufuExecutionAttachment.cs` only | Authorization.Tests | `stryker.smoke.json` | single file (3 files generated) | gate |
| S4 Execution | `src/Pilandok.Execution/**` (20 files) | Execution.Tests (InternalsVisibleTo) | `stryker.project-execution.json` | full project | High-1 |
| S5 Abstractions | `src/Pilandok.Execution.Abstractions/**` (11 files) | (transitive) | `stryker.project-execution-abstractions.json` | full project | High-1 |
| S6 Planning | `src/Pilandok.Planning/**` (36 files) | Planning.Tests | `stryker.project-planning.json` | full project | High-1 |
| S7 Planning.AI | `src/Pilandok.Planning.AI/**` (23 files) | Planning.AI.Tests | `stryker.project-planning-ai.json` (**added** `faac8f8`) | full project | High-1 |
| S8 Planning.Durable | `src/Pilandok.Planning.Durable/**` (1 file) | Planning.Durable.Tests | `stryker.project-planning-durable.json` (**added** `faac8f8`) | full project | Medium-1 |
| S9 Full | all `src/**/*.cs` (105 files) | all six test projects | `stryker.full.json` (**added** `faac8f8`) | solution-wide | Tier-3 aggregate |

**Explicitly out of mutation scope** (declared, not hidden): `tests/**`, `samples/**` (assertion-free smoke binaries), `examples/**` (package-referencing consumer projects), `experiments/**` (negative-control harness; compiled but never in the solution), `integration/**`, docs/props/CI config. Rationale recorded: mutation of test or harness code would test the detector, not the product.

## 3. Assurance inventory closure
Before this commission: S1–S6 had configs; S7/S8 had **none** (mutation scope register now complete — every production component in the solution has a config); S9 (full) was promised in README but the artifact did not exist until `faac8f8`. Tier model (Phase J): Tier-1 ordinary CI (unchanged) + Tier-2 smoke + Tier-3 owner/schedule-triggered component + full campaigns.

## Verdict
Mutation scope explicit and justified; consequence classes grounded in behavioural responsibility; no production component absent from the register.
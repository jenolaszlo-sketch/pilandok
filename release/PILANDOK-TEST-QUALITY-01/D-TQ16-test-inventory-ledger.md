# D-TQ16 — Test inventory ledger (Phase G, G-TQ06)

**Date:** 2026-12-13 (UTC) · **Basis:** repository at the candidate commit; executed counts from CI run 49050895120 (Windows + Ubuntu, both frameworks) · **Policy role:** this is the `TEST_INVENTORY_LEDGER.md` required by the test-quality policy, in commission numbering.

## 1. Projects, files and attribute counts

Counts are of test attributes in source (`[Fact]`, `[Theory]`, `[InlineData]`), so they are reproducible from the tree without running anything.

| Test project | Files | `[Fact]` | `[Theory]` | `[InlineData]` | Target frameworks | Component(s) under test |
|---|---:|---:|---:|---:|---|---|
| `Pilandok.Execution.Tests` | 34 | 280 | 14 | 44 | `net8.0`, `net10.0` | `Pilandok.Execution` **and** `Pilandok.Execution.Abstractions` (no dedicated Abstractions project) |
| `Pilandok.Execution.Codex.Tests` | 6 | 132 | 1 | 2 | `net8.0`, `net10.0` | `Pilandok.Execution.Codex` (includes process-level integration tests with fake CLI binaries) |
| `Pilandok.Execution.Authorization.Tests` | 5 | 55 | 0 | 0 | `net8.0`, `net10.0` | `Pilandok.Execution.Authorization` |
| `Pilandok.Planning.Tests` | 7 | 55 | 0 | 0 | `net10.0` only | `Pilandok.Planning` |
| `Pilandok.Planning.AI.Tests` | 6 | 20 | 0 | 0 | `net10.0` only | `Pilandok.Planning.AI` |
| `Pilandok.Planning.Durable.Tests` | 1 | 6 | 0 | 0 | `net10.0` only | `Pilandok.Planning.Durable` |
| **Total** | **59** | **548** | **15** | **46** | — | 7 packable components |

## 2. Executed counts per CI cell (run 49050895120)

The CI workflow executes the solution per component with framework-specific runs, so executed cases exceed distinct source attributes.

| Run step | net8.0 | net10.0 |
|---|---:|---:|
| Planning core | — | 55 |
| Planning AI | — | 20 |
| Planning Durable | — | 6 |
| Execution (Abstractions filter) | 467 | 467 |
| Execution (runtime filter) | 467 | 467 |
| Execution Codex | 134 | 134 |
| Execution Authorization | 55 | 55 |
| **Total per cell** | | **1 393** |

Two cells (ubuntu-latest, windows-latest) → **2 786 test executions**, all passing. The Execution project is executed twice per framework because the workflow runs it under two coverage filters; that duplication is by design and is stated here rather than netted out silently.

**Reconciliation with the predecessor figure:** the predecessor's "1,341 tests" is exactly this matrix before the 26 new Authorization tests (1,393 − 2 × 26 = 1,341). The two counts describe the same matrix, which is a useful independent confirmation that the new tests were added without changing how anything else is executed.

## 3. Classification

| Class | Where | Notes |
|---|---|---|
| Unit | most of `Pilandok.Execution.Tests`, `Planning*.Tests` | No external process or network; in-process fakes. |
| Integration | `Pilandok.Execution.Codex.Tests` (process launch, drains, admission against real files), `Pilandok.Planning.Durable.Tests` (host-level orchestration) | Real child processes / real file system, host-owned fakes at the seam. |
| Contract witnesses (new) | `TqContractWitnessTests.cs` (14), `TqRemediationWitnessTests.cs` (12) | Assert operator/consumer-visible behaviour: statuses, reason tokens, bounded inputs, diagnostics. |
| Negative controls (new) | `mutation/Invoke-NegativeControls.ps1` (NC-01…NC-14) | Not part of the suite: run out-of-band locally and as a Tier‑1 CI job; each injects a defect and requires the witness to fail. |
| Mutation tests | `mutation/stryker.*.json` + `mutation-ci.yml` | Tier‑3 campaigns, per component (D-TQ08). |

## 4. Coverage-shape observations that matter for interpretation

- `Pilandok.Execution.Abstractions` (6,393 LOC, the largest component) has **no dedicated test project**; it is covered inside `Pilandok.Execution.Tests`. Mutation-wise it still achieves 100 % DKR (D-TQ10) because the majority of its mutants are compile errors or ignored, and the survivors are zero — a result that must be read with the population size (2,213) in view, not as a statement that 6,393 LOC are deeply exercised.
- `Pilandok.Planning*` tests are `net10.0`-only. The cross-platform matrix therefore exercises those components on **two OSes but one framework**. That is a real asymmetry, not an omission to be papered over; it is recorded in D-TQ20 §4 and D-TQ21.
- No test project asserts anything about the sealed-baseline or package surface; that is Phase I's job (D-TQ21), not the unit suite's.

## 5. Verdict

G-TQ06 test inventory: **COMPLETE.** 59 files, 548 facts / 15 theories / 46 inline data, 1,393 executions per OS cell, classified by type, with the two structural asymmetries (Abstractions has no own project; Planning tests are net10-only) named explicitly.

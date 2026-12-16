# D-CBQ15 — Implementation Plan and Batch Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

## 1. Plan

Batches are ordered by contract priority (D-CBQ07) and sized to be measurable
in one targeted campaign.

| Batch | Target | Contracts | Expected mutants | State |
|-------|--------|------------|------------------|-------|
| 1 | Retryability classification | C-08 | 12 | **implemented + kill-verified + committed `2b90f60`** |
| 2 | Required-variable array identity | C-15 / A-2 | 21 | planned — blocked on ambiguity A-2 (owner) and on establishing the K-4 cause |
| 3 | Transcript and receipt identity | C-05, C-09, C-10 | ~48 | planned |
| 4 | Workspace containment boundaries | C-02 | ~55 | planned |
| 5 | Cancellation / child ownership | C-04, C-12 | ~11 | planned |
| 6 | Slot publication and thread identity | C-13, C-14 | residue | planned |

## 2. Batch 1 — detail

**Deficiency admitted:** C-08 retryability classification carried
`retryable: false` at 19 source sites with **no witness asserting
`ExternalOperationFailure.Retryable`**. 12 mutants survived on those sites.

**Contract basis:** `ExternalOperationFailure.Retryable` is public API
(`PublicAPI.Shipped.txt`). The expected value `false` is derived from the type's
documented contract — a caller uses `Retryable` to decide whether re-issuing the
operation is meaningful — not from executing the production code and copying its
output.

**Tests added** (`tests/Pilandok.Execution.Codex.Tests/TqRCbqFailureClassificationWitnessTests.cs`):

| Test | Path exercised | Asserts |
|------|----------------|---------|
| `TQR_CBQ01_Pump_failure_is_not_retryable` | stdout drain fails after the thread started | Kind = Transport; `Retryable == false`; summary contains "pump failed" |
| `TQR_CBQ02_Spawn_failure_is_not_retryable` | factory throws at spawn | Kind = Transport; `Retryable == false`; code = `codex.spawn-failed` |
| `TQR_CBQ03_A_child_that_never_reports_a_thread_fails_not_retryable` | child emits no `thread.started` | `Retryable == false`; code ∈ {pump-failed, no-thread} — tolerant of the single-flight launch's scheduling, because the *classification* is the contract, not the ordering |

**Determinism:** scripted children only. No wall-clock dependence, no real
subprocess, no environment mutation, no CWD mutation — so no `CodexHostState`
membership is required and no determinism mechanism is weakened.

**Kill verification** (defect-injection rehearsal, hash-verified restore):

| Rehearsal | Injected defect | Result |
|-----------|-----------------|--------|
| R1 | `retryable: false` → `true` at the pump-failure site | `TQR_CBQ01` **FAILED** (1 of 3) |
| R2 | `retryable: false` → `true` at the spawn-failure site | `TQR_CBQ02` **FAILED** (1 of 3) |

Both restores verified by SHA-256.

**Ordinary-test qualification:** 3/3 pass; full codex suite 280/280 on both
TFMs; full solution suite exit 0.

## 3. Pre-existing flake discovered (recorded, not introduced)

During batch-1 verification the codex suite produced one failure in a run:

- `CodexWorkspaceTests.Relative_paths_survive_current_directory_change`

Isolation experiment, 8 runs each, net10.0:

| Population | Failures |
|------------|----------|
| Suite **excluding** batch-1 class | **1 of 8** |
| Full suite **including** batch-1 class | **0 of 8** |

The flake therefore **pre-exists** in the codex suite — it is a
current-directory-relative test whose outcome depends on execution order — and is
**not** caused by this commission's tests. It is recorded here as a finding
because it bears directly on the commission's determinism objective: the
predecessor's 0.50 pp spread was measured on a suite that contains this flake,
and a flaky ordinary test is a plausible contributor to measurement variance.

## 4. Traceability

Every test added is traceable to an admitted deficiency (D-CBQ10) and a contract
(D-CBQ06). No test was added for a mutant without a contract.
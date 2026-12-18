# D10 — Determinism Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Mandate Requirement

The governing standard requires **≥30 executions per platform** of the affected witness (`CodexWorkspaceTests.Relative_paths_survive_current_directory_change`) on the frozen candidate revision.

---

## 2. Predecessor State

| Platform | Executions | Failures | Rate |
|----------|------------|----------|------|
| Linux (local) | 12 | 0 | 0% |
| Windows | 0 | N/A | — |

**Predecessor finding (F-11):** 12/30 runs completed; 18 more needed per platform.

---

## 3. This Commission's Determinism Series

### 3.1 Execution Plan

| Run | Platform | Candidate | Status |
|-----|----------|-----------|--------|
| 1 | Linux | a3edfca8361d115bfa2c6dc6f2537f85b48c26d4 | Pending |
| 2 | Linux | a3edfca8361d115bfa2c6dc6f2537f85b48c26d4 | Pending |
| ... | ... | ... | ... |
| 30 | Linux | a3edfca8361d115bfa2c6dc6f2537f85b48c26d4 | Pending |
| 1 | Windows | a3edfca8361d115bfa2c6dc6f2537f85b48c26d4 | Pending |
| ... | ... | ... | ... |
| 30 | Windows | a3edfca8361d115bfa2c6dc6f2537f85b48c26d4 | Pending |

---

## 4. Determinism Contract

**Test:** `CodexWorkspaceTests.Relative_paths_survive_current_directory_change`

**Contract:** The test must produce identical outcomes (pass/fail) across all 30 executions on each platform. Any non-deterministic failure indicates a defect in the test or production code.

**Root cause (predecessor):** `CodexWorkspaceTests` mutated process-wide `Environment.CurrentDirectory` at three sites and was the only mutating Codex test class outside the `CodexHostState` collection — so it ran in parallel with the serialised host-state classes and raced them.

**Remediation applied:** One `[Collection("CodexHostState")]` attribute added to `CodexWorkspaceTests`.

---

## 3. Execution Protocol

For each run:
1. Clean build of solution
2. Execute `dotnet test` filtered to `CodexWorkspaceTests.Relative_paths_survive_current_directory_change`
3. Record outcome (Pass/Fail), duration, and any error output
4. Record `dotnet --version`, OS, runner identity
5. Preserve test execution receipt (TRX)

### Acceptance Criteria
- 30 consecutive passes on Linux
- 30 consecutive passes on Windows
- Zero failures across all 60 executions
- All runs on the exact frozen candidate revision

---

## 4. Execution Log (To Be Completed)

| Run | Platform | Outcome | Duration | Notes |
|-----|----------|---------|----------|-------|
| 1 | Linux | — | — | — |
| 2 | Linux | — | — | — |
| ... | ... | — | — | — |
| 30 | Linux | — | — | — |
| 1 | Windows | — | — | — |
| ... | ... | — | — | — |
| 30 | Windows | — | — | — |

---

## 5. Statistical Analysis

Upon completion of 30 runs per platform:

| Metric | Linux | Windows |
|--------|-------|---------|
| Total executions | 30 | 30 |
| Passes | — | — |
| Failures | — | — |
| Failure rate | — | — |
| 95% CI (Clopper-Pearson) | — | — |
| Consistent outcome? | — | — |

**Acceptance:** 0 failures in 30 executions → upper bound of failure rate at 95% confidence ≈ 9.5% (Clopper-Pearson exact).

---

## 5. Status

**Status:** NOT STARTED — pending commission execution.

The determinism series will be executed after infrastructure qualification (Phase B) and ConfigureAwait adjudication (Phase C) are complete, using the frozen candidate revision.
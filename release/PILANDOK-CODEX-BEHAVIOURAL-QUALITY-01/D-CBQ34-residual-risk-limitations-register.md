# D-CBQ34 â€” Residual Risks, Limitations and Owner Decisions

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

## 1. Residual quality gaps

| # | Gap | Quantified position |
|---|-----|---------------------|
| R-1 | Codex below the Critical 90 % gate | 73.74 % (646/876); gap âˆ’16.26 pp; 143 additional kills required |
| R-2 | Durable below the Medium 80 % gate | 56.92 % â€” inherited predecessor deficiency, not re-measured here |
| R-3 | Codex determinism series incomplete | 1 of the 3 minimum like-for-like campaigns |
| R-4 | Full-component Linux regression not re-measured | six components inherited |
| R-5 | Pre-existing codex suite flake | `CodexWorkspaceTests.Relative_paths_survive_current_directory_change`, 1 failure in 8 runs **without** this commission's tests |

## 2. Residual measurement risks

| # | Risk | Mitigation / status |
|---|------|---------------------|
| M-1 | `coverage-analysis: off` conflates executed and not-executed survivors | recorded; K-6 triage is the remedy |
| M-2 | Timing classification noise in DKR (7 of 10 kills were Timeoutâ†’Killed) | requires the 3-campaign series to separate |
| M-3 | Executed population varies 869â€“884 on identical source | disclosed in D-CBQ11; target recomputed per campaign |
| M-4 | One campaign was terminated by this commission's own double dispatch | disclosed in D-CBQ18; no figure taken from it |
| M-5 | 40 survivors remain uncertainly classified | recorded as uncertain, not claimed either way |

## 3. Assurance gaps

| # | Gap |
|---|-----|
| A-1 | **No independent closure review of this commission's own work.** The mandate requires one; it did not run. Declared. |
| A-2 | D-CBQ36 (evidence index) and D-CBQ37 (mirror + manifest extension) not completed |
| A-3 | Baseline provenance refresh deferred (D-CBQ28) |

## 4. Explicitly NOT proposed

No threshold reduction, no tier reclassification, no mutant exclusion, no operator
disabling, no assertion weakening, no publication, no merge to main, no workflow
activation, no successor commission.

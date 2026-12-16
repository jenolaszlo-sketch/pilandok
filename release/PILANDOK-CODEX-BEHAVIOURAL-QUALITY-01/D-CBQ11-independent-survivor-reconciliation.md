# D-CBQ11 — Independent Survivor-Population Reconciliation

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

Reconciliation of the survivor population across all admitted Codex campaigns,
so that any population change is attributed rather than assumed.

## 1. Campaign set

| Round | Run | Commit | K | S | Executed | DKR |
|-------|-----|--------|---|---|----------|-----|
| R8 (pre-fix) | 49416690651 | — | 694 | 177 | 871 | 79.68 % |
| F1 (pre-fix) | 49420243227 | — | 641 | 228 | 869 | 73.76 % |
| F2 (pre-fix) | 49430626371 | — | 647 | 223 | 870 | 74.37 % |
| Q1 | 49501750872 | `91c7f8d7` | 634 | 236 | 870 | 72.87 % |
| Q2 | 49512471135 | `34c07624` | 656 | 228 | 884 | 74.21 % |
| Q3 | 49516846796 | `e8286c6` | 644 | 228 | 872 | 73.85 % |
| Q4 | 49524318527 | `89e315b` | 642 | 229 | 871 | 73.71 % |
| **F1 terminal** | 49533562432 | `11c17c0` | 638 | 233 | 871 | **73.25 %** |
| **CBQ1** | 49899442706 / 49898189577 | `2b90f60` | *pending* | *pending* | *pending* | *pending* |

## 2. Executed-population variation

The executed population is **not fixed** across campaigns (869–884) even on
otherwise identical source. This is expected and must not be hidden: timeout and
compile-error classification shifts change which mutants enter the denominator.

| Observation | Variability |
|-------------|-------------|
| Executed | 869 – 884 (15 mutants, 1.7 %) |
| Timeout | 17 – 30 |
| CompileError | 243 (constant) |

**Consequence for qualification:** the 90 % target is a moving denominator. The
planning figure of 784 kills assumed 871 executed; if CBQ1 lands at a different
population the target moves with it and must be recomputed.

## 3. Outcome-transition analysis (Q4 → F1)

Diff keyed on `file | line | mutatorName | replacement`:

| Transition | Count |
|------------|-------|
| Killed → Survived | 4 |
| Survived → Killed | 0 |
| Mutants removed | 0 |
| Mutants added | 0 |
| Killed → Timeout | 2 |
| Timeout → Killed | 2 |

The net −4 kills (0.46 pp) is attributable to the `TQR_ADP31` test rewrite
between `89e315b` and `11c17c0`. The two timeout pairs cancel. This is why Q2/Q3/Q4
(0.50 pp) and Q2/Q3/Q4/F1 (0.96 pp) are reported as **different quantities** and
never averaged.

## 4. Population-stability requirement for CBQ1

Batch 1 adds **three tests** and no new scripted-process behaviour. It should not
change the mutant population. If CBQ1's executed population differs from 871, the
difference must be explained before any DKR is quoted.
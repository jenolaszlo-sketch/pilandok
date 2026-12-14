# D-TQR11 - Population reconciliation (production-code change vs test-driven kills)

**Date:** 2026-12-14 (UTC)

## Rule

Mutation populations must stay comparable across rounds so that DKR movement is attributable to tests, not to a changed codebase. Any production-code change requires an evidenced defect plus a failing-first witness; any resulting population delta is reconciled here explicitly and separately from test-driven kills (D-TQR13).

## Production change so far (1)

| Change | Commit | Defect evidence | Failing-first witness | Population effect |
|---|---|---|---|---|
| `ExecutableAdmission.VerifyBeforeLaunch` restructured so the schema check always runs for a bare unresolved CLI name (previously early-returned, skipping re-verification at launch) | a9f7723 | S1 finding TQ13-01/02 cluster: admission-time verification could be skipped at launch for a bare CLI name | `TQR_ADM12` in `TqR2CodexWitnessTests.cs` (failed before the fix, passes after) | **None.** Round R1 (run 49173006351, commit a9f7723, AFTER the fix) reports total mutants 1353 for security-codex - identical to the baseline population at f3feb8e (1353). The restructure changed control flow without adding or removing mutatable statements net. |

## Cross-checks

- Windows campaign 49152301586 (predecessor, reconciled in D-TQR02): engine-executed population 902 = Linux baseline executed population 902 (K+S+T); engine-aggregate DKR 57.90 % (Windows) vs 58.59 % (Linux) on the same 902-mutant executed subset - population identical, only platform-specific kill differences.
- R1 (a9f7723): total 1353, K+S = 866 executed (546+320), consistent with baseline executed 902 minus platform/timing variance in T (baseline T35; R1 report carries its own T in mutation-report.json). Total mutant count - the population that matters for comparability - is unchanged: 1353 = 1353.
- Future rounds must re-verify `total` per component against the baseline populations (codex 1353, authorization 162, execution 3548, abstractions 2213, planning 1421, planning-ai 518, planning-durable 170) and record any delta here with cause.

## Verdict

Population comparable at R1: 1353 = 1353 for security-codex; no unexplained drift. The single production change is defect-evidenced, witness-backed, and population-neutral.

# D-TQ27 - Gate matrix (Phase L)

**Date:** 2026-12-13 (UTC)

| Gate | Question | Result | Evidence |
|---|---|---|---|
| G-TQ01 | Commission admitted, run registered, preflight passed, branch created and preserved? | **PASS** | D-TQ01, D-TQ02; toolkit registration `state/PILANDOK-TEST-QUALITY-01.json`; remote ref verified by `ls-remote` at every push |
| G-TQ02 | Are the predecessor claims independently reconciled (not trusted)? | **PASS** (14 inconsistencies flagged F1-F14, arithmetic confirmed) | D-TQ03, D-TQ04, D-TQ11 |
| G-TQ03 | Is the component/contract inventory complete with consequence tiers? | **PASS** | D-TQ05, D-TQ06 |
| G-TQ04 | Is the execution architecture reproducible and guarded (verifier, witnesses, CI)? | **PASS** | D-TQ07 (run 49048212565: W1-W4 OK, smoke RECONCILE-OK), D-TQ08, D-TQ09 |
| G-TQ05 | Were native baseline campaigns executed and independently reconciled, with every outcome counted? | **PASS** (7 components, 9 385 population identities verified, rejected `full` retained, 0 unknown statuses) | D-TQ10, D-TQ11, MUTATION_REPORT.md |
| G-TQ06 | Were survivors classified, defects registered, behavioural witnesses added, implementation remediated? | **PASS for Authorization (exact); cluster/screening for others; 2 S1 findings left open and named** | D-TQ12, D-TQ13, D-TQ14, D-TQ15, D-TQ16 |
| G-TQ07 | Did remediation demonstrably raise measured quality, with attribution and negative controls? | **PASS for the remediated component (64.60 -> 90.27 %); portfolio objective NOT met** | D-TQ17, D-TQ18, D-TQ19, NEGATIVE_CONTROL_REPORT.md |
| G-TQ08 | Cross-platform matrix genuine + contracts preserved vs published release? | **PASS** (4 cells, runtimes recorded, ApiCompat 14/14, consumer smoke, feed untouched) | D-TQ20, D-TQ21 |
| G-TQ09 | Continuous governance in place, machine-readable, self-tested? | **PASS** | D-TQ22, quality/component-quality-baseline.json, W5, NC job, campaign regression gate |
| Phase K | Dormant publish-workflow defect fixed, still disabled? | **PASS** (maintenance, verified against live registry) | D-TQ23 |
| Phase L | Accounting, residuals, readiness, disposition, integrity, final report? | **PASS** | D-TQ24, D-TQ25, D-TQ26, D-TQ28, D-TQ29, D-TQ30 |

Overall: 9 of 9 commissioned gates executed and answered; the **quality objective itself** (Critical >= 90 % across the portfolio) is answered **NO**, which is a result, not a gate failure.

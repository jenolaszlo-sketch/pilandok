# D-TDS13 — Execution.Codex Repeated-Measurement Evidence

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Protocol

Registered execution plan: identical source, identical engine configuration
(`mutation/stryker.security-codex.json`: Stryker.NET 5.2.0, mtp runner,
net10.0, mutation level Standard, concurrency 4, `coverage-analysis: off`,
`disable-bail: true`), hosted ubuntu-latest runner, each sample dispatched
and reconciled independently (`Verify-MutationResults.ps1 -Strict`, exit 0,
unknown=0, missing=0). Samples must be taken at one fixed commit to be
comparable.

## 2. Pre-remediation baseline (identical source, pre-fix tests)

| Sample | Run | Commit | K | S | DKR |
|---|---|---|---|---|---|
| R8 | 49416690651 | c8412443 | 694 | 177 | 79.68 % |
| F1-codex | 49420243227 | 934115ca | 641 | 228 | 73.76 % |
| F2 | 49430626371 | c89150ef | 647 | 223 | 74.37 % |

These three are the variance the commission set out to explain (D-TDS05/
D-TDS06). Note their commits differ only in evidence/test-assertion commits;
`src/**` was byte-identical (verified by `git diff`).

## 3. Post-determinism samples

| Sample | Run | Commit | K | S | DKR | Reconcile |
|---|---|---|---|---|---|---|
| Q1 | 49501750872 | 91c7f8d7 | 634 | 236 | 72.87 % | RECONCILE-OK (exit 0, unknown=0, missing=0) |
| Q2 | 49512471135 | 34c07624 | - | - | pending | in progress |
| Q3 | - | 34c07624 | - | - | pending | to dispatch |

Note: Q1 was measured at the determinism-infrastructure commit; Q2/Q3 are
measured at the phase-F batch-9 commit (34c07624), so Q1 is not strictly
comparable to Q2/Q3 and is reported as the first post-infrastructure
measurement.

## 4. Interpretation rules

- Determinism is claimed only when three comparable samples agree within a
  pre-registered tolerance; residual variance must be explained at the
  individual mutant level (the register format of D-TDS06).
- Conservative reporting: the lowest comparable measurement is used for gate
  evaluation; no "best observed" value is used to claim a gate.
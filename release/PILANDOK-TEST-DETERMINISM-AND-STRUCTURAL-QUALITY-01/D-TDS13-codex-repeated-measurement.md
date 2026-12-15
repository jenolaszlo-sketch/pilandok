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
| Q2 | 49512471135 | 34c07624 | 656 | 228 | 74.21 % | RECONCILE-OK |
| Q3 | 49516846796 | e8286c6 | 644 | 228 | 73.85 % | RECONCILE-OK |
| Q4 | 49524318527 | 89e315b | pending | pending | pending | pending |

Q1 was measured at the determinism-infrastructure commit (before the phase-F
witnesses); Q2/Q3/Q4 share the phase-F test suite and are therefore the
comparable determinism set.

## 3a. Determinism verdict

| Set | Samples | DKR spread |
|-----|---------|------------|
| Pre-remediation (identical source, pre-fix tests) | R8, F1, F2 | **5.92 pp** (79.68 / 74.37 / 73.76) |
| Post-remediation (identical source, fixed tests) | Q2, Q3 | **0.36 pp** (74.21 / 73.85) |

The deterministic partition collapsed the spread by a factor of ~16. Q4
completes the three-sample set. Residual variance is now at the level of
individual-mutant flips in the real-process partition (register format
maintained in `survivors/variance-register-*`), which is documented rather
than tolerated silently.

## 4. Interpretation rules

- Determinism is claimed only when three comparable samples agree within a
  pre-registered tolerance; residual variance must be explained at the
  individual mutant level (the register format of D-TDS06).
- Conservative reporting: the lowest comparable measurement is used for gate
  evaluation; no "best observed" value is used to claim a gate.
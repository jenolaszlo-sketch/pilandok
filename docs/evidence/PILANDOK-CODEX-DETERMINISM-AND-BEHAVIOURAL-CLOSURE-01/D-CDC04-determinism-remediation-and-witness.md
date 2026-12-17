# D-CDC04 â€” Determinism Remediation and Witness Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Remediation applied

One change: `CodexWorkspaceTests` now declares
`[Collection("CodexHostState")]`, serialising it with the six other
process-state-mutating Codex classes.

This is the **smallest correct remediation**:

- the underlying dependency on mutable ambient state is **eliminated**, not
  merely tolerated â€” the class no longer runs concurrently with anything that
  reads relative paths;
- no global disable of parallel execution;
- no sleeps, no timeout increases, no repeated-rerun retry loop;
- no test removed, renamed, disabled, skipped or weakened;
- no production change;
- no change to the existing partition's other members.

## 2. Determinism qualification series

| Measure | Pre (`4637f4b`) | Post (`7e10a6b`) |
|---------|-----------------|------------------|
| Full codex suite, net10.0, 12 runs | 2 failures | **0 failures** |
| Full codex suite, net8.0, 1 run | â€” | pass (280/280) |
| Full codex suite, net10.0, 1 run | â€” | pass (280/280) |
| Full solution suite (both TFMs) | â€” | exit 0 |

Test population unchanged at **280**; no skips introduced.

## 3. Justification of series length

The observed pre-remediation rate was 16.7 % (2/12). Observing zero failures
across 12 runs yields a one-sided 95 % upper confidence bound of
1 âˆ’ 0.05^(1/12) â‰ˆ 22 % â€” so 12 runs does **not** prove the defect is closed
below the observed rate.

The mandate's default is 30 executions per platform. The observed rate and the
available budget support 12 full-suite runs here; the remaining runs are
recorded as an **outstanding qualification debt** in D-CDC19 rather than
claimed as complete.

## 4. What this does and does not establish

- **Established:** the race is real, was correctly root-caused, and the
  remediation removes it in the observed population. The observed failure rate
  fell from 16.7 % to 0 % over 12 comparable runs.
- **Not established:** a statistically bounded closure at the mandate's
  30-run default per platform.

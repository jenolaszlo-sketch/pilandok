# D-TQ22 - Continuous quality governance (Phase J, G-TQ09)

**Date:** 2026-12-13 (UTC) · **Artifacts:** `quality/component-quality-baseline.json`, `mutation/Test-QualityBaseline.ps1`, `.github/workflows/mutation-ci.yml`

## 1. Tiers

| Tier | Consequence class | Components | DKR gate | Enforcement |
|---|---|---|---|---|
| Tier-1 | Every qualifying push/PR | verifier witnesses W1-W5, negative controls NC-01..NC-14, quality-baseline validation, ordinary test suite | must pass | `mutation-ci.yml` jobs `gate`, `witnesses`, `negative-controls` (`if: github.event_name != 'workflow_dispatch'`) |
| Tier-2 | Smoke measurement | `smoke` mode on dispatch | reported | campaign job |
| Tier-3 | Per-component campaigns | 7 component modes, owner-dispatched with `mode` (+`os`) inputs | campaign must reconcile (`Verify-MutationResults.ps1 -Strict`) **and** must not regress below the recorded baseline (`Test-QualityBaseline.ps1 -CampaignRoot`) | campaign job, per-mode concurrency groups |

Nothing runs on `main` automatically; campaigns are dispatch-only and never publish (D-TQ08). No blanket retries, no unbounded CI: each job has a single attempt and a bounded population.

## 2. The machine-readable baseline

`quality/component-quality-baseline.json` records, per component: mode, tier, baseline commit, population, all six outcome counts, DKR, framework score, status, and the open finding IDs. `mutation/Test-QualityBaseline.ps1`:

1. recomputes every derived figure from the raw counts (sum = population; DKR = K/(K+S); framework = (K+T)/(K+T+S); status vs tier threshold) and fails on any mismatch - a hand-edited number cannot pass;
2. validates schema, uniqueness, tier names, and that a `mutation/stryker.<mode>.json` exists for every mode;
3. with `-CampaignRoot`, compares a fresh measurement: population drift or a DKR below the recorded baseline fails the run.

**Self-test of the gate (not vacuous):** feeding the pre-remediation archive (`logs/mutation/baseline`, Authorization 64.60 %) to the checker fails with exit 1 ("mutation quality regression 90.27 -> 64.6"); feeding the remediation measurement (90.27 %) passes. The gate demonstrably detects a real regression.

## 3. What is wired where

- `witnesses` job gained **W5** (baseline validation) alongside W1-W4.
- `negative-controls` job runs NC-01..NC-14 on every qualifying push/PR and uploads `negative-controls-<sha>`; hosted evidence archived under `logs/negative-controls/hosted/` (run 49051939435, 14/14 detected on the Linux runner).
- `campaign` job gained the **quality baseline regression check** after reconciliation, so a campaign that measures worse than the recorded baseline fails the run instead of silently updating a number.
- `run-mutation.ps1` was fixed so an engine failure (e.g. break-threshold crash) no longer loses the raw reports: `ErrorActionPreference` is `Continue`, the engine exit code is captured and propagated at the end (CI still fails), and reports/manifest are retained first. This was the defect that cost the first Windows Codex leg its report.

## 4. Penghou harness adoption (no duplication)

The governance is deliberately harness-agnostic: it consumes a *reconciliation* (`reconciliation.json` + native reports + manifest with commit fingerprint), not Stryker specifics. A future Penghou harness can produce the same three artifacts per component and be admitted by the same verifiers; `mutation/README.md` documents the contract. The Penghou repository itself is not modified (D-TQ09).

## 5. AGENTS.md

The workstation test-quality policy (ANDIRIT-MCP-PROD-01-R1) already mandates mutation reports, negative controls, a survivor register and a test inventory; this commission produces all four under `release/PILANDOK-TEST-QUALITY-01/` (`MUTATION_REPORT.md`, `NEGATIVE_CONTROL_REPORT.md`, `MUTATION_SURVIVOR_REGISTER.md`, `TEST_INVENTORY_LEDGER.md`). No AGENTS.md change was needed, and none was made - the policy is satisfied by evidence, not by editing the policy.

## Verdict

G-TQ09 governance: **PASS** - tiered, machine-readable, self-tested, enforced in CI, and shaped so a successor harness can be admitted without duplicating responsibilities.

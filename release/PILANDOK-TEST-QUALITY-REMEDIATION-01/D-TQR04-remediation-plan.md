# D-TQR04 - Prioritized remediation plan (Phase A output)

**Date:** 2026-12-13 (UTC)

Priority order = contractual criticality × severity of open defects × gate deficit × dependency leverage (Codex/Authorization are consumed by Planning.Durable's host; Planning core is consumed by Planning.AI/Durable).

## Sequence

1. **Codex (critical, ≥90 %, from 58.59 %)** — first: two S1 findings (TQ13-01/02) live here; biggest absolute deficit (≥273 kills). Witness backlog W-13-01..W-13-04 already specified in D-TQ13. Sub-batches:
   - B1.1 CodexEnvironmentPolicy allowlist (34 survivors) - W-13-02.
   - B1.2 ExecutableAdmission substitution matrix (31) - W-13-01.
   - B1.3 WorkspacePathResolution containment matrix (46) - W-13-04.
   - B1.4 CodexExecAdapter launch-argument contract (170) - W-13-03 plus string/argument mutants.
   - B1.5 CodexProcess (25), WorkspaceAdmission (17), CodexExecOptions (16), WorkspaceIdentity (15), CodexJsonlEvent (5).
   - Bounded hosted mutation round after each batch (ubuntu-latest, net10.0; `mutation-ci.yml` campaign job, mode `security-codex`); population must stay 1 353 (test-only changes) so the baseline regression gate stays meaningful.
2. **Planning.Durable (medium, ≥80 %, from 29.85 %)** — smallest population, single file (94 survivors in `ZhinuPlanningExecutionHost`); highest kills-per-test leverage; W-13-09.
3. **Planning.AI (medium, ≥80 %, from 38.77 %)** — prompt/parsing golden-vector tests (W-13-08); mostly string mutants, well suited to exact-output assertions with a stubbed LLM decider.
4. **Planning (high, ≥85 %, from 44.18 %)** — largest deficit (≥528 kills); start with W-13-06 canonical-JSON vectors (46) and the loop invariants (158), then repository/catalog/patch-applier clusters.
5. **Authorization guard** — re-run `security-authorization` in every final campaign; must stay 90.27 % on the identical 162 population; NC-01..NC-14 must stay 14/14 detected.

## Rules for every batch (from the commission + predecessor policy)

- Tests assert observable contract behavior (statuses, reason tokens, argument vectors, canonical bytes, file effects), not private implementation; deterministic; no simulated execution; real components where economic.
- Population comparability: production code changes only with an evidenced defect + failing-first witness; any population change is reconciled explicitly (D-TQR11) and distinguished from test-driven kills (D-TQR13).
- Every round records: commit, mode, engine+version, OS/runner, TFM, population, all outcome counts, DKR + framework score, delta vs previous round, attribution.
- Negative controls extended per component where critical contracts exist (D-TQR09), executed in CI, not just described.
- No threshold lowering, no tier reclassification, no survivor exclusion, no population reduction, no aggregate-for-individual substitution.
- Commits + push + ls-remote verification at each checkpoint; evidence under `release/PILANDOK-TEST-QUALITY-REMEDIATION-01/`.

## Execution environment

- Local: 2.3–6 GB RAM VM - ordinary `dotnet test` per project only; **no local Stryker** (documented limitation, unchanged from predecessor).
- Mutation campaigns: hosted CI via `mutation-ci.yml` `workflow_dispatch` (ubuntu-latest first; windows-latest for the Phase D/E cross-platform legs), artifacts preserved under the run workspace and reconciled with `Verify-MutationResults.ps1 -Strict`.
- Disk: D: 143.6 GB free at admission (≥ 10 GiB budget); campaigns' scratch lives on runners, not D:.

## Verdict

Plan: sequential Codex → Planning.Durable → Planning.AI → Planning, with bounded measured rounds and a final full 7-component campaign; Authorization/Execution/Abstractions guarded against regression throughout.

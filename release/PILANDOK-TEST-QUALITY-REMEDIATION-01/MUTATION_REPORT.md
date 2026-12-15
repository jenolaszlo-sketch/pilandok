# MUTATION_REPORT — PILANDOK-TEST-QUALITY-REMEDIATION-01

Policy artifact (Stryker.NET results, surviving-mutant analysis, remediation
plan). Full narrative: `D-TQR12-mutation-report.md`; round-by-round data:
`D-TQR10-mutation-rounds.md`; classification: `D-TQR09-equivalence-classes.md`.

## Configuration

- Tool: dotnet-stryker 5.2.0 (hosted GitHub Actions runner, ubuntu-latest and
  windows-latest cells), one campaign per component mode
  (`security-codex`, `security-authorization`, `project-execution`,
  `project-execution-abstractions`, `project-planning`,
  `project-planning-ai`, `project-planning-durable`, `full`).
- Every campaign ran the ordinary-suite gate before mutation, uploaded its raw
  reports as workflow artifacts, and was reconciled locally with
  `mutation/Verify-MutationResults.ps1 -Strict` (exit 0, unknown=0, missing=0),
  then mirrored under `logs/mutation/rounds/`.
- Metric: DKR = killed/(killed+survived). Populations frozen at the admitted
  baseline (`quality/component-quality-baseline.json`, D-TQR03/D-TQR11).

## Final results (final head)

| Component | Tier | Gate | Executed | Killed | Survived | DKR | Gate |
|-----------|------|------|----------|--------|----------|-----|------|
| Execution | High | ≥85 % | 2 890 | 2 890 | 0 | 100 % | pass |
| Execution.Abstractions | High | ≥85 % | 1 744 | 1 744 | 0 | 100 % | pass |
| Execution.Authorization | High | ≥85 % | 113 | 102 | 11 | 90.27 % | pass |
| Planning | High | ≥85 % | 1 097 | 937 | 160 | 85.41 % | pass |
| Planning.AI | Medium | ≥80 % | 421 | 352 | 69 | 83.61 % | pass |
| Planning.Durable | Medium | ≥80 % | 134 | 77 | 57 | 57.46 % | **fail** |
| Execution.Codex | Critical | ≥90 % | 869 | 641 | 228 | 73.76 % conservative (samples 79.68/74.37/73.76) | **fail** |

Aggregate across the F1 full run: 6 743 killed / 525 survived = 92.78 %.

## Surviving-mutant analysis

- Surivivors are classified E1/E2/E3 (D-TQR09) and are **never excluded** from
  the DKR arithmetic.
- Planning.Durable: 25 E1 + 31 E2 + 1 E3, **0 killable** — the component is at
  its provable test-only ceiling (57.46 %).
- Execution.Codex: domination by E1/E2 classes (null-response adapter paths,
  engine-first failure branches, boundary-equivalent summary fragments) plus a
  killable remnant; run-to-run variance of several points caused by
  pre-existing flaky real-process tests steering per-mutant outcomes
  (D-TQR10 variance note).
- Per-file concentration: D-TQR13.

## Remediation plan (executed and residual)

- Executed: 174 contract witnesses (27 files), 7 negative controls, 9
  reconciled rounds; trajectory Codex 58.59→73.76-79.68 %, Planning
  44.18→85.41 %, Planning.AI 38.77→83.61 %, Durable 29.85→57.46 %.
- Residual: D-TQR26 open items O-1 (codex killable remnant), O-2 (durable
  ceiling requires owner-authorized production restructuring or tier
  decision), O-6 (per-mutant itemization for the three regressed components).
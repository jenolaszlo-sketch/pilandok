# D-TDS22 — Hosted Linux Full-Campaign Qualification

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Cell

| Property | Value |
|----------|-------|
| Run | **49533562432** (workflow `mutation-ci.yml`, mode `full`, os `ubuntu-latest`) |
| Branch / commit | `commission/pilandok-test-determinism-and-structural-quality-01` @ `11c17c01ffbfde6c38e9dfa335bf8e29e26122c8` |
| Window | started 2026-12-15T11:51:48Z, completed 2026-12-15T18:48:00Z |
| Conclusion | **success** |
| Agent | `Ubuntu 26.04.1 LTS`, .NET SDK `11.0.100`, `dotnet-stryker 5.2.0` |
| Config | `mutation/stryker.full.json`, `coverage-analysis: off`, `mutate: **/*.cs` |

## 2. Gate sequence (all steps green)

| # | Step | Conclusion |
|---|------|------------|
| 6 | Ordinary tests before mutation | success |
| 7 | Mutation campaign (full) | success |
| 8 | Upload raw mutation reports | success |
| 9 | Upload engine scratch fallback | success |
| 10 | Independent reconciliation | success |
| 11 | Quality baseline regression check | success |

This is the **first fully green hosted full campaign of the commission**. Every
previous Linux full cell failed its ordinary-test gate or its campaign (see
D-TDS07 for the flake register and D-TDS25 for the reconciliation history), so
this run is the qualification record rather than an incremental one.

## 3. Reconciliation

`Verify-MutationResults.ps1 -LogDir <artifact> -ExpectedCommit 11c17c0 -Strict`:

- `complete = true`
- `missingComponents = []`
- `unknownStatuses = []`
- `manifestCommit == expectedCommit == 11c17c01ffbfde6c38e9dfa335bf8e29e26122c8`
- Portfolio DKR 92.72 % across 7 267 executed mutants (6 738 killed, 529
  survived)

The artifact also embeds the cumulative per-round tree (the predecessor's and
this commission's component rounds); those nested rounds are retained under the
artifact and are not re-quoted here — the per-round reconciliations were
recorded when each round was taken (D-TDS25).

## 4. Measurements

| Project | Killed | Survived | Executed | DKR | Gate | Verdict |
|---------|--------|-----------|----------|-----|------|---------|
| project-execution | 2 891 | 0 | 2 891 | 100.00 % | 85 | PASS |
| project-execution-abstractions | 1 744 | 0 | 1 744 | 100.00 % | 85 | PASS |
| security-authorization | 102 | 11 | 113 | 90.27 % | 90 | PASS |
| security-codex | 638 | 233 | 871 | 73.25 % | 90 | FAIL |
| project-planning | 937 | 160 | 1 097 | 85.41 % | 85 | PASS |
| project-planning-ai | 352 | 69 | 421 | 83.61 % | 80 | PASS |
| project-planning-durable | 74 | 56 | 130 | 56.92 % | 80 | FAIL |

Full derivation in D-TDS33 and `acceptance-matrix.json`.

## 5. Determinism reading

Codex post-remediation comparable samples: 74.21 (Q2), 73.85 (Q3), 73.71 (Q4),
73.25 (this run). The three single-component rounds sit inside a 0.50 pp band at a
fixed software state. Including the whole-suite terminal run the band is 0.96 pp across four software states: the intervening TQR_ADP31 rewrite moves exactly 4 mutants from Killed to Survived, which is the whole 0.46 pp delta. The like-for-like determinism figure is 0.50 pp; see D-TDS13. The pre-remediation set was
79.68 / 74.37 / 73.76 — 5.92 pp on byte-identical source. The variance defect is
therefore resolved to the commission's stated tolerance, and the remaining gap
to the 90 % gate is a **test-coverage** gap, not a measurement gap.

## 6. Evidence

`logs/mutation/rounds/full-F1-linux-run-49533562432/` — `manifest.json`,
`reconciliation.json`, `stryker-full-*.log` (engine log), and
`<component>/reports/mutation-report.{json,md}` for all seven components, each
retained with the digests recorded in the round manifest.

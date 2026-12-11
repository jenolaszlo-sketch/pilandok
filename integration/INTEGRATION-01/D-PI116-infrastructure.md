# D-PI116 — Reproducible mutation-testing infrastructure

## Version-controlled artifacts (branch `commission/pilandok-integration-01`)

| File | Purpose |
| --- | --- |
| `.config/dotnet-tools.json` | pins `dotnet-stryker` 5.2.0 (`rollForward: false`) |
| `mutation/stryker.smoke.json` | **M1** smoke: single file `HufuExecutionAttachment.cs`, Hufu tests, net10.0 |
| `mutation/stryker.security-codex.json` | **M2** security scope: all Codex sources, Codex tests, net10.0, break-at 85 |
| `mutation/stryker.security-hufu.json` | **M2** security scope: all Hufu sources, Hufu tests, net10.0, break-at 85 |
| `mutation/stryker.project-qingniao.json` | **M3** runtime+Abstractions scope, Qingniao tests, net10.0, break-at 70 |
| `mutation/stryker.project-guihua.json` | **M3** Guihua core scope, Guihua tests, net10.0, break-at 70 |
| `mutation/run-mutation.ps1` | runner: `dotnet tool restore` + per-mode invocation + report hashing into `mutation-reports/` |
| `mutation/README.md` | usage: M1 smoke, M2 security, M3 project, M4 full (solution-wide), M5 incremental (`--since`) |

All configs use `mutation-level: Standard`, `coverage-analysis: off`
(recorded limitation, D-PI114), `disable-bail: true` (no early abort so the
survivor inventory is complete), reporters `Json, Html, Markdown, Progress`,
`output: mutation-reports/<mode>` so raw reports are retained and hashed.

## Execution modes

- **M1 smoke**: `dotnet dotnet-stryker -f mutation/stryker.smoke.json`
- **M2 security**: the two `stryker.security-*.json` configs
- **M3 project**: the two `stryker.project-*.json` configs
- **M4 full**: solution-wide run across all seven production projects (see
  `mutation/README.md`); **not executed in this bounded session** — recorded
  as an executed-scope limitation in D-PI119/D-PI144, with the M2/M3 scopes
  executed instead (GP-01: not reported as executed).
- **M5 incremental**: `dotnet dotnet-stryker -f <config> --since:HEAD~1` —
  supported by the tool; results always labelled incremental, never as full
  qualification.

## Evidence collection (D.4)

Each run writes `mutation-report.json` (machine-readable, includes per-mutant
status, duration, and killing test where available), `report.html`, and
`report.md` under `mutation-reports/<mode>/`. The runner hashes every report
file (SHA-256) into the run log; reports contain no credentials or environment
secrets (mutant diffs are source-only). Reports are committed under
`integration/INTEGRATION-01/logs/mutation/` at sealing and mirrored (D-PI145);
no external dashboard upload (no API key configured, none authorized).

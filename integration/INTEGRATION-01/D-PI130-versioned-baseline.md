# D-PI130 — Versioned mutation baseline (sealed reference set)

Reference set = the mutation reports that the terminal disposition is judged
against. Files (SHA-256 recorded in D-PI145 manifest), mirrored under
`integration/INTEGRATION-01/logs/mutation/`:

| Scope | Report | Role |
| --- | --- | --- |
| smoke (M1) | `mutation-report-smoke.json` | toolchain validation |
| security-hufu (M2) | `mutation-report-security-hufu.json` | pre-remediation baseline |
| security-codex (M2) | `mutation-report-security-codex.json` | pre-remediation baseline |
| project-qingniao (M3) | `mutation-report-project-qingniao.json` | 100% scope |
| project-abstractions (M3) | `mutation-report-project-abstractions.json` | 100% scope |
| project-guihua (M3) | `mutation-report-project-guihua.json` | below-target scope |
| post-remediation smoke / security-hufu / security-codex | `mutation-report-post-*.json` (written by run-post campaign, D-PI127) | final security numbers |

Tested source revision for all runs: integration branch working tree at Phase
D–F state; the production source is byte-identical to remote head
`1ce8d29..be6f1a8` lineage (only tests/docs/mutation-infra added on top —
verified by `git diff be6f1a8 -- src/ components/*/src/` showing no production
changes after SECURITY-02; see D-PI106/D-PI119).

Post-remediation reports are copied here at sealing time with hashes (D-PI145).

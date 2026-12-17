# D-CDC02 â€” Repository and Provenance Reconstruction

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Toolchain and configuration

| Item | Value |
|------|-------|
| Mutation engine | `dotnet-stryker 5.2.0` |
| Test platform | Microsoft Testing Platform (`test-runner: mtp`) |
| Codex target framework | `net10.0` |
| Codex config | `mutation/stryker.security-codex.json` |
| `mutation-level` | `Standard` |
| `coverage-analysis` | `off` |
| `concurrency` | 4 |
| `disable-bail` | true |
| Workflow | `mutation-ci.yml`, modes `security-codex` / `full`, os `ubuntu-latest` / `windows-latest` |

All seven `stryker.*.json` and `mutation/Test-QualityBaseline.ps1` are
**unchanged** across `ceddaf3`..HEAD.

## 2. Policies

| Item | Value | Status |
|------|-------|--------|
| Codex tier / gate | critical / 90 % | unchanged |
| Consequence tiers | critical 90 / high 85 / medium 80 | unchanged |
| Metric | `killed / (killed + survived)` | unchanged |
| `quality/component-quality-baseline.json` | amended once, by the **predecessor** (`8c3859e`), not by this commission (`git diff 8c3859e HEAD -- quality` is empty) | verified |

## 3. Contract and survivor evidence inherited

| Item | Source | Status |
|------|--------|--------|
| 18 behavioural contracts `C-01`â€“`C-18` | D-CBQ06 | recovered |
| 233-classified survivor register | D-CBQ10 | recovered |
| Platform findings (14 unreachable, 7 unresolved) | D-CBQ10, D-CBQ11 | recovered |
| Defect-injection rehearsal evidence | D-CBQ10 Â§4 | recovered |
| Baseline provenance issue | D-CBQ28 | recovered; refresh authorized |

## 4. Assurance obligations outstanding

- Independent closure review of `PILANDOK-CODEX-BEHAVIOUR-QUALITY-01`
  â€” **outstanding**, declared by that commission.
- Windows mutation qualification â€” **outstanding**.
- Codex determinism series â€” was 1 of 3; now re-based on the corrected suite.

## 5. Resource admission

Hosted runner admission confirmed by precedent (single-component â‰ˆ1 h, full â‰ˆ7 h).
A single dispatch was in flight at all times; **no duplicate dispatch** â€” the
process error recorded in D-CBQ18 was explicitly avoided.

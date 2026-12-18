# D02 — Evidence Inventory and Provenance Manifest

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Every artifact is classified into one of five evidentiary states. An artifact
that cannot be read is **not** verified.

## 1. Windows run `50097967154` — verified item by item

| Item | State | Evidence |
|------|-------|----------|
| Run exists, `mutation-ci.yml`, `workflow_dispatch`, mode `security-codex`, os `windows-latest` | **directly verified** | Actions API |
| Checked out `7e10a6b6` | **directly verified** | job log `git checkout --force -B … 7e10a6b66…` |
| Ordinary-test gate passed (280 tests) | **directly verified** | step `Ordinary tests before mutation -> success` |
| Engine started 16:15:50Z, finished 16:53:00Z, elapsed `00:37:09` | **directly verified** | `…engine.out` |
| Engine produced 1353 mutants, 243 CompileError, 209 Ignored, 901 to test | **directly verified** | engine log |
| Engine reported Killed 706 / Survived 174 / Timeout 21, score 80.69 % | **directly verified** | engine log + report |
| Report files completely written | **directly verified** | 3 files in artifact; JSON parses to 1353 mutants with 0 unparsed |
| Artifact `mutation-campaign-scratch-50097967154` SHA-256 | **directly verified** | `f9641e16…bae2`, recomputed locally, equals the digest printed in the job log |
| Runner never cancelled the *engine* | **directly verified** | engine completed and wrote reports 5 h before cancellation |
| Step `Mutation campaign (security-codex)` conclusion | **directly verified** | `cancelled` |
| **Cause of the five-hour post-engine hang** | **NOT ESTABLISHED** | evidence is consistent with a handle-inheritance block, but that is a hypothesis — see D10 |
| Steps `Independent reconciliation`, `Quality baseline regression check` | **directly verified** | both `skipped`; they did not run |
| Engine-issued `manifest.json` (commit binding, report hash, SDK, OS) | **MISSING** | `run-mutation.ps1` hung before its manifest block; a commission-authored manifest was substituted |
| Windows stability / repeat measurement | **MISSING** | one campaign only |

## 2. Linux run `50088923397` — verified item by item

| Item | State |
|------|-------|
| Run exists, same mode, `ubuntu-latest`, `7e10a6b6` | **directly verified** |
| Engine manifest (engine-issued) with commit, tool, SDK, OS, per-report SHA-256 | **directly verified** |
| Report SHA-256 `09FC1665…284F` matches the manifest binding | **directly verified** (reconciled) |
| Independent reconciliation step | **directly verified — ran, RECONCILE-OK** |
| Quality baseline regression check | **directly verified — ran** |
| Manifest `sdk` field (`11.0.101`) vs job log SDK (`10.0.405`) | **CONTRADICTED** — see D12 F-09 |

## 3. Historical claims

| Claim | Source | State |
|-------|--------|-------|
| Predecessor baseline `646/876 = 73.74 %` | D-CBQ03/D-CBQ35 | **derived** — recomputable from CBQ1 raw report |
| 233 baseline survivors with 11 classes | D-CBQ10 + `codex-survivor-classified.txt` | register is real; **two classes are contradicted** (see D12 F-05, F-06) |
| "First like-for-like cross-platform pair" | D-CDC20 §6 | **partly contradicted** — see D06 |
| "Independent review performed" (both commissions) | D-CBQ35, D-CDC16/17 | **CONTRADICTED** — no artifact exists (D11) |
| "No Windows cell has ever completed the mutation phase" | D-CDC20 §6 | **CONTRADICTED for this run** — the mutation *phase* did complete; what failed was post-processing. Corrected by the commission itself in its own erratum. |
| Commit `74274c92` tag, `4637f4b` predecessor | D-CDC01 | **directly verified** |

## 4. Asymmetric provenance — the material asymmetry

| | Linux | Windows |
|---|---|---|
| Manifest issuer | `run-mutation.ps1` (engine pipeline) | **this assurance commission's predecessor, by hand** |
| Report bound to a commit by | engine manifest `reports[].sha256` + `commit` | commission-authored `reportJsonSha256` |
| Report integrity independently re-checkable | yes | yes, but only via the artifact ZIP digest in the job log |
| Workflow reconciliation | ran | **skipped** |
| Baseline regression check | ran | **skipped** |
| Retained engine logs | yes (`.log`, `.engine.out`) | yes |

**Consequence:** the Linux figure has *both* engine-issued provenance *and* an
independent workflow reconciliation. The Windows figure has neither. Its
provenance rests on (a) the artifact ZIP digest printed in a log line and
(b) arithmetic this commission reproduced independently. That is materially
weaker, and no Windows qualification may rest on it as it stands.

## 5. Toolchain comparison of the paired campaigns

| Property | Linux | Windows |
|----------|-------|---------|
| Runner OS | Ubuntu 26.04.1 LTS | Windows Server 2025 |
| Runner image | `20261214.36.1` | `20261213.340.1` |
| Runner agent | `2.338.2` | `2.338.2` |
| .NET SDK installed | `10.0.405` | `10.0.405` |
| .NET runtime | `10.0.16` | `10.0.16` |
| dotnet-stryker | `5.2.0` | `5.2.0` |
| Test runner | `mtp` | `mtp` |
| Target framework | `net10.0` | `net10.0` |
| `dotnet --version` (the value stored in the manifest) | `11.0.101` | **not recorded** |

The only unchecked difference is the *default* SDK the toolchain resolved to.
That is a residual comparability limit, not a disqualifier.
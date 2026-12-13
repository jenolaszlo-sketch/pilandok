# D-TQ24 - Storage, resource and time accounting (Phase L, operational)

**Date:** 2026-12-13 (UTC) · **Run registration:** `D:\workstation-ops\workstation-toolkit\state\PILANDOK-TEST-QUALITY-01.json` (state `Registered`, class `Ordinary`, budget: peak D: 10 GiB, commit 1 GiB, peak C: 2 GiB, 12 processes, 7200 s timeout, 1 worker)

## 1. Local footprint (measured)

| Path | Size |
|---|---:|
| `D:\temp\pilandok-pub01-clone` (canonical checkout incl. committed evidence) | 265.8 MB |
| `release/PILANDOK-TEST-QUALITY-01` inside it (all committed evidence) | 16.8 MB |
| `.../logs/mutation` (raw native reports + manifests + reconciliation) | 16.3 MB |
| `D:\temp\PILANDOK-TEST-QUALITY-01` (run workspace: campaigns, analysis, packages, api-compat, ci log) | 160.3 MB |
| **Total local** | **~426 MB**, far below the 10 GiB D: budget |

D: free space sampled now: **135.07 GB free / 496.59 GB used**. At dispatch time D: was below the 80 GiB reserve (74.6 GiB), which is why heavyweight mutation execution was ruled inadmissible locally and all campaigns were executed on hosted CI runners; only light build/test/verification ran locally (single-project builds, the Authorization test project, negative controls, ApiCompat, consumer smoke). No admission threshold was lowered to change that decision.

## 2. Hosted CI cost (observed, not estimated)

| Artifact (run) | Size |
|---|---:|
| `mutation-campaign-security-authorization-49050815567` | ~0.3 MB (reports + logs) |
| `mutation-campaign-security-codex-49050538965` (aborted Windows attempt) | 1.74 MB |
| `mutation-smoke-49051939435` | 1.91 MB |
| `nuget-packages-{ubuntu,windows}-latest` (run 49050895120) | 1.13 MB / 1.13 MB |
| `coverage-results-{ubuntu,windows}-latest` | 254 KB each |
| `negative-controls-b2c5bac...` | 15 KB |

Runner time: Authorization campaigns 1.5-2.1 min each; baseline component campaigns minutes each; Codex on Linux ~tens of minutes; Codex on Windows attempt 1: engine 31 min then job cancelled at the 6 h limit (runner defect, fixed in D-TQ22 §3); attempt 2 in progress. No blanket retries were used; each campaign was a single dispatch with a per-mode concurrency group.

## 3. Governance constraints respected

- One canonical checkout (`D:\temp\pilandok-pub01-clone`, registered id `pilandok`); **no worktree, no second clone** was created at any point.
- No destructive Git operation (`clean`, `reset --hard`, `worktree prune/remove`, `gc`, reflog expire, branch deletion) was run. The only `git checkout -- <file>` uses were to revert my own temporary in-session edits (the smoke config probe and the first draft of the publish fix), each verified by hash/status afterwards.
- No automated disposal; workspace and artifacts are retained. CI artifacts have finite GitHub retention - the durable copies are the committed evidence under `release/PILANDOK-TEST-QUALITY-01/` (16.8 MB) plus the mirror.
- No credentials or tokens are present in any committed evidence; the toolkit `token` field in the registration is the toolkit's own, not a feed credential. `publish.yml.disabled` was never activated.

## Verdict

Operational accounting: **within budget, no threshold reclassified, no extra workspace, no destructive operation, evidence durable in-repo.**

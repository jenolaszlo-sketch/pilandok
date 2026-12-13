# D-TQ20a - Windows mutation leg: status at seal (addendum to D-TQ20 §3)

**Date:** 2026-12-13 (UTC, closure)

Attempt 2 (run **49152301586**, `windows-latest`, commit `3070baf`, mode `security-codex`, dispatched after the runner fix in D-TQ22 §3) was **still in progress at seal** (campaign step running since 19:20:36Z; the engine phase alone took 31 min in attempt 1, and the job is subject to the 6-hour Actions limit).

What is established regardless of the final artifact:

- The runner defect that lost attempt 1's report is fixed and committed (`mutation/run-mutation.ps1` now retains reports/manifest before propagating the engine exit code); the fix is exercised by every subsequent campaign leg, including the green Tier-1 push runs.
- Attempt 1's engine phase completed on Windows with a final framework score of **61.97 %** vs **60.20 %** on Linux for the same population - directionally consistent with a small number of Windows-only branches not being killable on Linux, but **not** used as evidence anywhere in this commission because no per-mutant report survived.
- If attempt 2 completes, its raw artifact is `mutation-campaign-security-codex-49152301586`; reconcile it with `mutation/Verify-MutationResults.ps1 -LogDir <dir> -ExpectedCommit 3070baf... -ExpectedComponents security-codex -Strict` and compare against `quality/component-quality-baseline.json` with `mutation/Test-QualityBaseline.ps1 -CampaignRoot <dir>`. No claim in D-TQ10-D-TQ30 depends on this leg.

No other open measurement depends on it; the commissioned matrix (D-TQ20 §1) is complete without it.

# D-PR101 — Commission charter and release methodology (PILANDOK-RELEASE-01)

## Authority

Owner decision 2026-12-10: **PILANDOK-INTEGRATION-01 Disposition B accepted** (D-PI145),
discharging the RELEASE-01 entry gate. This commission authorizes **release preparation and
qualification only**. Explicitly NOT authorized (require separate owner decisions, H.5):
canonical promotion, contract-freeze execution, NuGet publication, release tags, GitHub
releases, publication/mutation workflow activation, PR merge/close/promote, deployment,
visibility or branch-protection changes, history rewrites, evidence disposal.

## Objective

Establish whether Pilandok is ready for its first unified public preview release
(`0.1.0-preview.7`, all seven packages), and stop at the Phase H owner gate with one
terminal disposition plus FRZ/PUB/MUT sub-dispositions and an owner decision package.

## Method

1. Independently verify every expected identity (never trust the prompt): remote heads,
   PR states, tags, releases, workflows, visibility, license, NuGet state, evidence hashes.
2. Branch `commission/pilandok-release-01` created at the verified INTEGRATION-01 sealed
   head `6628216` (done, clean tree).
3. Admit predecessor evidence by reference; verify integrity by recomputation.
4. Focused new execution only where required (release-version pack, consumers, CI, recovery);
   no rerun of the complete mutation programme (scope discipline §6).
5. Seal: commit branch, mirror to `D:\projects\pilandok\release\RELEASE-01\`, extend
   `INTEGRITY-MANIFEST.md`, recompute-verify, stop at Phase H.

## Workstation governance

Workstation toolkit policy ANDIRIT-MCP-PROD-01-R1 applies (test-quality gates, evidence
artifacts). Scratch: `D:\temp\pilandok-rel01\tmp` for TEMP/TMP; sequential dotnet only;
concurrency 4 where applicable. No security controls weakened.

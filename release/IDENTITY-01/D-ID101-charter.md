# D-ID101 — Commission charter (PILANDOK-IDENTITY-01)

## Authority

Owner-issued commission 2026-12-10: normalize Pilandok's public product identity (package
IDs, assembly names, namespaces, project/directory structure, developer-facing docs) per
the normative mapping in §3 of the commission. Starting candidate: sealed RELEASE-01 head
`1ac6addc71313426cecff26a0882c48d459cb1cf` on `commission/pilandok-release-01`
(CI run `48618747267`, success). This commission is an identity migration only — not a
functional expansion, publication, or workflow-activation commission.

## Hard withholds (all verified at seal, D-ID145)

No modification of the sealed RELEASE-01 branch; no merge to `main`; no publish/tags/
GitHub releases; no workflow activation (`publish.yml.disabled`, `mutation.yml.disabled`
stay disabled); no repo visibility/branch-protection changes; no closing/promoting PRs
#1–#4 (a new draft PR is allowed as qualification vehicle); no changes to external
Penghou repos (Fuwen/Baize/Zhinu/Hufu); no evidence disposal; no history rewrite; stop at
the Phase H owner gate.

## Workstation governance

Toolkit `WorkspaceLifecycle.ps1` requires PowerShell 7.6, which is not installed on this
workstation (only Windows PowerShell 5.1) — the same condition as the INTEGRATION-01 and
RELEASE-01 commissions, which proceeded with manual registration. Manual registration:
disposable workspace `D:\temp\pilandok-id01\` (clone, feed, consumers, TEMP/TMP scratch),
durable evidence under `D:\projects\pilandok\release\IDENTITY-01\`, sequential dotnet
execution (no concurrent builds), ≤8 processes, peak D: ≲ 4 GiB, no C: growth beyond
ordinary dev. AGENTS.md test-quality policy ANDIRIT-MCP-PROD-01-R1 applies; no security
controls weakened.

## Method

1. Verify predecessor evidence + sealed candidate identity (done: 280/280 manifest rows,
   head + CI receipt verified).
2. Branch `commission/pilandok-identity-01` at the exact sealed head (done).
3. Phase B: NuGet availability + occurrence inventory + compatibility classification
   (done; see D-ID106–110).
4. Phases C–D: history-preserving `git mv` restructure + mechanical identity replacement
   with an explicit allowlist for observable contract strings (`qingniao.*`, `codex.*`
   codes, protocol versions) and external dependency names (`Penghou.Hufu/Fuwen/Zhinu/
   Baize`).
5. Phases E–F: docs/metadata + packaging/workflow normalization (still disabled).
6. Phase G: full requalification (build/test both TFMs, API equivalence, package-only
   consumers + negative controls, security equivalence, mutation smoke + continuity,
   hosted CI, reproducibility).
7. Phase H: seal under `release/IDENTITY-01/`, mirror, extend manifest, verify, stop.

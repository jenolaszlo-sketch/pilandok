# D-PUB145 — Terminal report, PILANDOK-PUBLICATION-01 (20 items)

**Date:** 2026-12-12 (UTC) · **Disposition: A — Complete** (D-PUB144) · Classification: **VI** = verified implementation (repo, CI-verified) · **VP** = verified package (public registry + independent consumers) · **AL** = accepted limitation · **UI** = unimplemented (out of scope)

| # | Item | Class | Evidence |
|---|---|---|---|
| 1 | Qualified IDENTITY-01 candidate integrated into main, no history rewrite | VI | D-PUB106/109/122 (4970c39 tree == 50c0300; ancestry checks at every merge) |
| 2 | PRs #1–#4 reconciled (closed superseded, branches kept); PR #5 merged; PR #6 docs merged; PRs #7/#8 evidence merged | VI | D-PUB110, D-PUB122, D-PUB139 |
| 3 | Docs/discoverability: README 13 sections + Mermaid, docs/packages.md, repo metadata (description/topics/homepage), 7 executable examples (all exit 0) | VI | D-PUB111–121 |
| 4 | Frozen source 947a2d4 re-qualified: build 0/0, tests 1341/0/0, API diff 0/3572, identity checker 285/0/0 | VI | D-PUB122/127/128 |
| 5 | Workstation governance (WRLS v1.0.0): run registered+preflighted, canonical repo registered, 2 recorded exceptions, no worktrees/destructive ops | VI | D-PUB123 |
| 6 | Availability + dependency closure + vuln audit clean; all 7 IDs free pre-publish | VI | D-PUB124/125 |
| 7 | Reproducible pack: 14 artifacts sealed with SHA-256+SHA-512 manifest from frozen 947a2d4 | VI | D-PUB126 |
| 8 | Publication mechanism: owner-authorized bounded one-time CI OIDC trusted publish (option A); nuget.org trusted-publisher policy created owner-side | VI | D-PUB129/130/132 |
| 9 | Exactly one publication event (run 49014662547); runs #1/#2 failed pre-push safely; tag-run #4 verified no-op; workflow reverted to .disabled; main untouched | VI | D-PUB131/133 |
| 10 | 7 `Pilandok.*` packages listed on nuget.org @ 0.1.0-preview.7, listed=true, published 19:13Z, snupkg present | VP | D-PUB134/137 |
| 11 | Registry provenance: nuspec id/version/license/deps match sealed manifest ×7; served public API diff 0/3572; byte deltas explained (CI commit/SDK/repo-signing) | VP | D-PUB134 |
| 12 | Independent consumption Windows: nuget.org-only isolated cache, 24/24 net8.0 + 24/24 net10.0, exit 0, vuln audit clean | VP | D-PUB135 |
| 13 | Independent consumption WSL2 Ubuntu: 24/24 net10.0 native + 24/24 net8.0 (roll-forward, recorded) | VP | D-PUB136 |
| 14 | Negative controls: NC-G1/NC-G2 fail NU1102 exit 1 (no silent substitution, mixed identity explicit), NC-POS exit 0 | VP | D-PUB137 |
| 15 | Tag v0.1.0-preview.7 at exact pack commit 716ddd3 + GitHub pre-release (published 20:38Z, prerelease=true, only release) | VI | D-PUB138 |
| 16 | Withholds re-verified: workflows .disabled on main, predecessor branches untouched, contract strings intact, nothing unlisted, no credentials disclosed, no stable release | VI | D-PUB141 |
| 17 | Evidence sealed in-repo + mirrored to D:\projects\pilandok\release\PUBLICATION-01 + hashed into INTEGRITY-MANIFEST.md, recompute-verified 0 mismatches; toolkit run sealed/reconciled | VI | D-PUB142 + manifest §PUBLICATION-01 + receipt |
| 18 | azuresearch index lag for new pre-release packages (registration/flatcontainer/page authoritative) | AL | D-PUB137/140 #2/143 |
| 19 | WSL net8.0 via roll-forward (no .NET 8 runtime in distro); publish.yml.disabled casing bug on main unfixed (safe-fail before push); served bytes ≠ local sealed bytes (explained) | AL | D-PUB136/140/143 |
| 20 | PILANDOK-TEST-QUALITY-01 (mutation/negative-control policy ANDIRIT-MCP-PROD-01-R1) — not started, by scope | UI | D-PUB144 |

## One-line summary
Qualified source → integrated main (`947a2d4`, re-verified) → sealed reproducible pack → **single authorized OIDC CI publication** → 7 `Pilandok.*@0.1.0-preview.7` live and listed on nuget.org with symbols → independently consumed from nuget.org only on Windows (24/24 ×2 TFM) and WSL2 (24/24 ×2) → negative controls behave as designed → tag+pre-release at the exact pack commit → all withholds intact → evidence sealed, mirrored, hash-verified → **disposition A**.

**Stop at owner review.**

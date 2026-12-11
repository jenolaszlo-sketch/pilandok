# GATES.md — Gate register, PILANDOK-PUBLICATION-01

| Gate | Phase | Criterion | Status 2026-12-11 |
|---|---|---|---|
| G-PUB-01 | A | Admission complete: predecessor refs/CI/PRs/tags/releases/workflows re-verified, integrity 357/0, release inventory + availability probes recorded, recoverable start state sealed | **PASS** (D-PUB101–D-PUB105) |
| G-PUB-02 | B | PR #5 merged into main as merge commit 4970c39 (tree 62f12c97 == 50c0300, diff empty, no rewrite); PRs #1-#4 closed superseded (branches kept); main-tree verification + hosted CI 48784268337 success | **PASS** (D-PUB106-D-PUB110) |
| G-PUB-03 | C | Discoverability: README (13 sections + Mermaid), package catalogue, doc coverage matrix, repo metadata change record, package metadata verification | pending |
| G-PUB-04 | D | Examples: scenario inventory, executable examples area using package refs only (no new production functionality), traceability matrix, build/run receipts, DX report | pending |
| G-PUB-05 | E | **Mandatory pre-publication gate**: availability re-check, dependency closure + vulnerability audit, frozen source identity, clean pack → immutable manifest (SHA-256+SHA-512), full qualification vs baseline, hosted CI, pre-pub authorization checklist incl. **credential availability** | pending |
| G-PUB-06 | F | Publish ledger in dependency order (sanitized receipts), registry inventory, provenance/equivalence vs sealed manifest (registry re-signing accounted), exception register | pending |
| G-PUB-07 | G | Independent public consumption: isolated Windows + WSL2 consumers using only nuget.org + isolated caches, 24-check matrix per TFM, negative controls, package-page/GitHub inspection, tag `v0.1.0-preview.7` + pre-release at exact release commit | pending |
| G-PUB-08 | H | Seal: debt register, maintenance guidance, final state, gate/withhold register, disposition, 20-item final report, evidence mirrored + manifest extended and re-verified | pending |

Withholds verified at admission and to be re-verified at G-PUB-08: publish/mutation workflows remain `.disabled`; sealed predecessor branches unmodified; no releases before the authorized tag; PRs #1–#5 open drafts until Phase B disposition.

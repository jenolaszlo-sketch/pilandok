# D-PR145 — Terminal report: PILANDOK-RELEASE-01 (2026-12-10)

**Commission**: PILANDOK-RELEASE-01 · **Branch**: `commission/pilandok-release-01` ·
**Candidate version**: `0.1.0-preview.7` (all 7 packages) · **Overall disposition: B**
(FRZ-B · PUB-B · MUT-B). Stopped at the Phase H owner gate; all withholds held.

## Findings (38)

1. Entry gate discharged: INTEGRATION-01 Disposition B accepted by owner (D-PI145); RELEASE-01 authorized for preparation/qualification only.
2. Remote baseline independently re-verified: main `0303e55e`; sec01 `366fe2d`; sec02 `be6f1a8`; integration `6628216`; architecture `eb04cd9`; PRs #1–#3 open drafts; tags `v0.1.0-preview.1–6` + `guihua/*`; no GitHub releases; repo public, Apache-2.0, default main (D-PR103).
3. INTEGRATION-01 evidence mirror re-verified: 138/138 SHA-256 matches, 0 mismatches (D-PR102).
4. Workflows: only `ci.yml` active; `publish.yml.disabled` + `mutation.yml.disabled` inactive; legacy guihua workflows disabled (D-PR103, D-PR117).
5. NuGet inventory: Qingniao family preview.1–6, Codex .3–6, Hufu .4–6, Guihua family .1–2; `0.1.0-preview.7` free on all 7 IDs (D-PR118).
6. Branch `commission/pilandok-release-01` created at sealed head `6628216`; clean tree (D-PR103).
7. Consolidated architecture: 7 packages, no dependency cycles, Guihua⊥Qingniao at package level; historical docs identified as research (D-PR105–106).
8. Execution/orchestration contracts consolidated; consistent with PublicAPI baselines and SEC/QH tests (D-PR107).
9. S1 is the only qualified security profile; weaker compatibility configs (bare-name CliPath, InheritFullEnvironment, sticky temp roots) explicitly do NOT inherit S1 claims (D-PR108).
10. Hufu attachment = structural validation + delegation/generation binding, **not a MAC**; v1 refused; untrusted attachment profile unsupported until keyed F7 (D-PR109).
11. No stale contradictions found; FRZ-B recommended (freeze not executed) (D-PR110).
12. Mutation toolchain valid: Stryker 5.2.0 pinned, MTP runner, controls exclude the xUnit-v3/VsTest zero-kill defect; NaN/zero-mutant runs rejected (D-PR111).
13. Scores reconciled from per-mutant registers: smoke 80.85%, hufu 64.60%, codex 59.53% framework (55.99% strict), qingniao 100%, abstractions 100%, guihua 44.69%; 44 timeouts (32 codex + 12 guihua), none on deny-guards (D-PR112).
14. P0 security survivors = 0, independently re-verified at guard locations (D-PR113).
15. 100% scopes valid and scoped to their projects, Windows/net10.0; no repo-wide claim (D-PR114).
16. Guihua survivors classified; medium test debt in hash/repository files; not release-blocking (planning is not a security/execution boundary) (D-PR115).
17. MUT-B proposed with explicit debt register; 90/85 targets preserved (D-PR116).
18. Governance artifacts all present on branch (AGENTS.md, policy, mutation configs, disabled workflows) (D-PR117).
19. API diff vs published: Abstractions/Qingniao/Guihua/Zhinu unchanged; Codex +61 additive; Baize +5 additive; Hufu v1→v2 breaking on attachment API only; behavioral hardening documented (D-PR120).
20. Unified version `0.1.0-preview.7` proposed and free on all 7 IDs (D-PR118–119).
21. Dependency closure verified; publication order defined (D-PR121).
22. Metadata/licensing: Apache-2.0 everywhere in candidate; **published Qingniao previews are AGPL-3.0-only** — license change disclosed (D-PR122, D-PR136).
23. Version applied on branch (root + guihua props → `0.1.0-preview.7`); guihua repo URL corrected to pilandok; CHANGELOG/README updated; local path leak removed from packed README (D-PR123).
24. 7 nupkg + 7 snupkg sealed at `0.1.0-preview.7` with pinned SHA-256 (D-PR124).
25. Content inspection: correct IDs/versions/licenses/TFMs/deps; canary scan clean (D-PR125).
26. Reproducibility: independent rebuild → all inner files byte-identical; container bytes differ only by zip timestamps (D-PR126).
27. Full regression on branch: 1,341 passed / 0 failed (net8.0+net10.0, Windows) (D-PR128).
28. Hosted CI on the pushed heads: run `48610218222` @ `771227e` and run `48615558430` @ final sealed head — both **success on ubuntu-latest + windows-latest** (fresh hosted clones, i.e. recovery-grade build+test+pack at the sealed head) (D-PR129).
29. Package-only consumers (net8.0 + net10.0) against the isolated feed with source mapping: 23/23 checks pass each; all 7 served only by the local feed, isolated cache (D-PR130).
30. Mixed-version probes: published set still restores; mixed Hufu .6 + core .7 unifies and fails closed on v1; no insecure mixed resolution (D-PR131).
31. Doc samples compile and run package-only at `0.1.0-preview.7` (D-PR132).
32. Branch pushed; draft PR #4 open; PRs #1–#3 untouched (D-PR133).
33. Fresh-clone recovery: local fresh clone at `771227e` — head == remote, versions correct, workflows disabled, build+test green (1,341) (D-PR134); the sealed final head is additionally proven by hosted CI run `48615558430` (fresh runner clones).
34. Release docs/notes/migration prepared; publish workflow reviewed — **scope gap: packs/checks only 4 of 7 packages; must be fixed before activation**; publication procedure + partial-failure plan + post-publish verification plan prepared, none executed (D-PR135–141).
35. Roadmap carries all owner-acknowledged qualifications as open debt (D-PR142).
36. Sealed: commit + push + mirror + manifest extension + recompute-verify (D-PR143, this file's seal section).
37. Withhold verification: no merge, no publish, no tags/releases, no workflow activation, no PR #1–#3 changes, no deployment, no visibility/protection changes, no force-push, no evidence disposal, no freeze execution, no successor commission, no other Penghou repos touched (verified at seal, below).
38. Stop condition reached: Phase H owner gate. Awaiting the 17 decisions in D-PR144.

## Table 1 — Package readiness (all at 0.1.0-preview.7)

| Package | Build | Pack (hash sealed) | Canary | Consumer net8/net10 | API vs published | Status |
| --- | --- | --- | --- | --- | --- | --- |
| Penghou.Qingniao.Abstractions | ✅ | ✅ | clean | ✅ 23/23 | unchanged | ready |
| Penghou.Qingniao | ✅ | ✅ | clean | ✅ 23/23 | unchanged (behavioral only) | ready |
| Penghou.Qingniao.Codex | ✅ | ✅ | clean | ✅ 23/23 | +61 additive; stricter behavior | ready |
| Penghou.Qingniao.Hufu | ✅ | ✅ | clean | ✅ 23/23 | v1→v2 breaking (attachment API) | ready (documented break) |
| Penghou.Guihua | ✅ | ✅ | clean | ✅ 23/23 | unchanged | ready |
| Penghou.Guihua.Zhinu | ✅ | ✅ | clean | ✅ 23/23 | unchanged | ready |
| Penghou.Guihua.Baize | ✅ | ✅ | clean | ✅ 23/23 | +5 additive | ready |

## Table 2 — Mutation qualification (adjudicated, not re-run)

| Scope | Framework | Strict killed | P0 survivors | Timeouts | Verdict |
| --- | ---:| ---:| ---:| ---:| --- |
| smoke (post) | 80.85% | 80.85% | 0 | 0 | qualified |
| security-hufu (post) | 64.60% | 64.60% | 0 (D-PR113) | 0 | qualified w/ L6 exception |
| security-codex (post) | 59.53% | 55.99% | 0 (D-PR113) | 32 (pump/IO, non-guard) | qualified w/ L6 exception |
| project-qingniao | 100% | 100% | 0 | 0 | qualified (scoped) |
| project-abstractions | 100% | 100% | 0 | 0 | qualified (scoped) |
| project-guihua | 44.69% | 43.58% | n/a (no security boundary) | 12 | preview-acceptable debt (D-PR115) |

## Table 3 — Security qualification

| Invariant | Evidence | Status |
| --- | --- | --- |
| Executable admission + pre-spawn re-verify (SC-1) | SEC tests; W1–W6 8/8 detected; guard mutants killed | ✅ qualified |
| Child env allowlist default (SC-2) | consumer canary check PASS; MW-F2 killed | ✅ |
| Stdin prompt transport (SC-3) | consumer check PASS | ✅ |
| Fail-closed JSONL (SC-4) | consumer checks PASS | ✅ |
| Kill = request, termination unconfirmed (SC-5) | SEC35–37 | ✅ |
| Deadline bound (SC-6) | SEC tests | ✅ |
| Hufu v2 binding, ordinal workspace compare, v1 refused (SC-7/F7) | W8; consumer checks; not-a-MAC test | ✅ (untrusted profile unsupported — deferred R5) |
| No OS-sandbox / exactly-once / MAC claims | doc audit D-PR110 | ✅ honest |

## Table 4 — Release blockers

| Blocker | State |
| --- | --- |
| P0 security mutants | none (0) |
| Failed tests / CI | none (1,341 local + CI both OSes green) |
| Version collision on NuGet | none (preview.7 free on all 7) |
| Publish workflow scope gap (4/7 packages) | **open — must fix before activation** (D-PR139); does not block qualification |
| Owner authorizations (merge/tag/release/publish/freeze) | **pending — by design (withheld)** |

## Table 5 — Owner decisions

17 items listed in D-PR144 (dispositions A/B/C/D acceptance, L6 ratification, merge/tag/release/freeze/publish authorizations, license disclosure, debt acknowledgment, timeout adjudication, compat determination, mutation-CI, next checkpoint). None self-executed.

## Withhold verification at seal

main = `0303e55e…` (unchanged) · PRs #1/#2/#3 open drafts at 366fe2d/be6f1a8/6628216 (unchanged); #4 is the new draft vehicle · tags unchanged; no GitHub releases · workflows: only ci.yml active · repo public/default-main unchanged · no deployment, no force-push, no evidence disposal, no contract-freeze execution, no successor commission, no other Penghou repos modified · evidence mirrored + hash-verified under `D:\projects\pilandok\release\RELEASE-01\`.

**End of RELEASE-01. Awaiting owner review (Phase H gate).**

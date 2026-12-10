# D-PR102 — Predecessor evidence admission ledger

All identities independently re-verified 2026-12-10 (not assumed from prompts):

| Evidence | Identity | Integrity | Admissibility |
| --- | --- | --- | --- |
| Canonical main | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` (remote = local expectation) | git object verified via ls-remote | admitted |
| SECURITY-01 branch | `366fe2d3de54fd617736c5b73855fd4b2d1469f8` | matches expected | admitted |
| SECURITY-02 branch | `be6f1a8c30674ad7095a5def43b6c4350e9d14af` | matches expected | admitted |
| INTEGRATION-01 sealed head | `66282161e016574aea03ec1eff35abdb014fa616` | matches expected; CI-qualified head `b169d5f` | admitted; RELEASE-01 branched from it |
| PR #1/#2/#3 | open drafts at 366fe2d / be6f1a8 / 6628216 | gh api verified | admitted; untouched |
| Tags | `v0.1.0-preview.1..6`, `guihua/v0.1.0-preview.1..2` | ls-remote | admitted; unchanged |
| GitHub releases | none | gh api | n/a |
| Hosted CI | 48253779185 (SECURITY-02, success), 48389638811 + 48393588831 (INTEGRATION-01 @b169d5f/6628216, success, ubuntu+windows) | gh api | admitted |
| INTEGRATION-01 mirror | `D:\projects\pilandok\integration\INTEGRATION-01\` — **138 files, recompute-verified 138/138 SHA-256 match, 0 mismatches** (verify-manifest output `INTEGRITY-VERIFY-OK`) | recomputed 2026-12-10 | admitted |
| INTEGRITY-MANIFEST.md | contains LIFECYCLE/SECURITY/INTEGRATION sections | re-read | admitted |
| Repo state | public, default `main`, license Apache-2.0, only `ci.yml` active (`publish.yml.disabled`, `mutation.yml.disabled` inactive) | gh api | admitted |
| LIFECYCLE-01 / ARCHITECTURE-01 / SECURITY-01/02 evidence | `D:\projects\pilandok\` root docs + `security/`, `architecture/` | carried, not modified | admitted by reference |
| Mutation evidence | D-PI119–128 + reports/CSVs mirrored under INTEGRATION-01 | hashes verified | admitted (adjudicated in Phase C) |
| N1–N9, W1–W8 | D-PI113, D-PI125/126 + logs | hashes verified | admitted (reused in Phase F.2) |

Qualifications NOT discharged by admission (per owner acceptance §1.1): R1–R5, L1, L2,
L5 (44 timeouts), L6 (security scopes below 90/85), Guihua 44.69%. These are carried into
Phase C adjudication, not treated as resolved.

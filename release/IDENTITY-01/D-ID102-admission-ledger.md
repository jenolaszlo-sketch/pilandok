# D-ID102 — Predecessor evidence admission ledger

Re-verified 2026-12-10 at commission start (not assumed):

| Evidence | Identity | Verification | Result |
| --- | --- | --- | --- |
| INTEGRITY-MANIFEST.md rows (consolidation/lifecycle/architecture/security/INTEGRATION-01/RELEASE-01) | 280 rows | recomputed SHA-256 over `D:\projects\pilandok` mirrors | **280/280 match, 0 mismatches** |
| RELEASE-01 sealed branch | `commission/pilandok-release-01` @ `1ac6addc71313426cecff26a0882c48d459cb1cf` | `git ls-remote` | exact match |
| RELEASE-01 hosted CI | run `48618747267` | GitHub API | completed/success at `1ac6add` on the release branch |
| RELEASE-01 evidence mirror | `D:\projects\pilandok\release\RELEASE-01\` (97 files) | manifest rows | verified above |
| RELEASE-01 disposition | Overall-B (FRZ-B/PUB-B/MUT-B), 17 owner decisions pending | D-PR144/D-PR145 | admitted; qualifications NOT discharged |
| main / PRs / tags / workflows | main `0303e55e`; PR #1–#4 open drafts; tags v0.1.0-preview.1–6 + guihua/*; only ci.yml active; no releases | GitHub API | unchanged, recorded in D-ID103 |
| Baseline build+test on new branch | `commission/pilandok-identity-01` @ `1ac6add` | `dotnet build`/`dotnet test` Pilandok.slnx Release | build 0 errors; **1,341 passed / 0 failed** (matches RELEASE-01 baseline exactly) |

Admitted qualifications carried forward unchanged: R1–R5, L1, L2, L5 (44 timeouts), L6,
Guihua 44.69% mutation debt, Hufu non-MAC attachment, no OS-sandbox/exactly-once claims.

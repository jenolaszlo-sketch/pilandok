# D-PUB102 — Predecessor admission (recomputed 2026-12-11)

All admission expectations recomputed live against origin and sealed evidence; every value matched.

## 1. Remote refs (`git ls-remote origin`, 2026-12-11)

| Ref | Expected | Observed | Match |
|---|---|---|---|
| `refs/heads/main` | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` | same | ✓ |
| `refs/heads/commission/pilandok-release-01` | `1ac6addc71313426cecff26a0882c48d459cb1cf` | same | ✓ |
| `refs/heads/commission/pilandok-identity-01` | `50c03004f0dcbc36d0056e22fbe1c097cd3cc4ad` | same | ✓ |
| other commission branches | security-01 `366fe2d`, security-02 `be6f1a8`, integration-01 `6628216`, architecture-01 `eb04cd9`, codex/aaaw-m1-qingniao `f08971d`, guihua/main `d956e05` | same | ✓ |
| tags | `v0.1.0-preview.1`–`v0.1.0-preview.6`, `guihua/v0.1.0-preview.1`–`.2` | exactly these 8 | ✓ |
| releases | none | `gh api releases` → empty | ✓ |

## 2. Pull requests (all open drafts, base `main`)

| PR | Head branch | Head SHA | State |
|---|---|---|---|
| #1 | commission/pilandok-security-01 | `366fe2d` | open draft |
| #2 | commission/pilandok-security-02 | `be6f1a8` | open draft |
| #3 | commission/pilandok-integration-01 | `6628216` | open draft |
| #4 | commission/pilandok-release-01 | `1ac6add` | open draft |
| #5 | commission/pilandok-identity-01 | `50c0300` | open draft |

## 3. Hosted CI on the qualified candidate (IDENTITY-01 branch)

| Run | Head | Conclusion |
|---|---|---|
| 48738365191 | `92fb979` | success |
| 48738938443 | `139a29f` | success |
| 48739932758 | `af5f14b` | success |
| 48741912502 (seal head) | `50c0300` | success |

4 successful runs (ubuntu + windows legs), matching the sealed predecessor expectation.

## 4. Repository state

- Workflows on `main`: `ci.yml` (active), `publish.yml.disabled` — publish workflow remains disabled; no other workflow files on main.
- Metadata: visibility `public`, license `Apache-2.0`, description present ("Pilandok is a reusable .NET platform for adaptive agent planning, delegated execution, supervision, intervention and workflow evolution."), `topics` **empty** (metadata change authorized in Phase C), homepage empty.
- Version at `50c0300`: `Directory.Build.props` `<Version>0.1.0-preview.7</Version>`, `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>`, SourceLink + `PublishRepositoryUrl` enabled.

## 5. Predecessor dispositions (sealed, owner-accepted)

| Predecessor | Sealed evidence | Terminal disposition |
|---|---|---|
| PILANDOK-RELEASE-01 | `release/RELEASE-01/D-PR144-dispositions-decisions.md`, `D-PR145-terminal-report.md` (mirror `D:\projects\pilandok\release\RELEASE-01\`) | **B** (FRZ-B · PUB-B · MUT-B) — qualified for release at `0.1.0-preview.7`; owner-accepted 2026-12-11 |
| PILANDOK-IDENTITY-01 | `release/IDENTITY-01/D-ID144-terminal-report.md`, `D-ID145-seal.md` (mirror `D:\projects\pilandok\release\IDENTITY-01\`) | **B** — migration complete and fully qualified; publication/workflow-activation/metadata/PR-dispositions were withheld at that owner gate, and are now authorized for PUBLICATION-01; owner-accepted 2026-12-11 |

## 6. Baseline qualification metrics (from sealed predecessor evidence, re-stated for comparison in Phase E)

- Build: 0 warnings / 0 errors · Tests: **1,341 passed / 0 failed / 0 skipped** (467×2, 134×2, 29×2, 55+20+6)
- Public API equivalence old↔new identity: **0 diffs / 3,572 public members**
- Consumer harness: **24/24 checks per TFM** (net8.0, net10.0)
- Identity checker: **285 files / 0 residuals / 15 projects**
- Mutation smoke: **80.85%** (Planning 44.69% accepted as documented preview qualification, inherited debt)
- Integrity manifest: **357 prefixed rows / 0 mismatches** (see D-PUB103)

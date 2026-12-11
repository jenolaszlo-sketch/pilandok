# D-PR135 — Release documentation set (prepared on the branch)

| Doc | Location | State |
| --- | --- | --- |
| README (quick start, install, versions, qualification boundaries, license note) | `README.md` | updated for `0.1.0-preview.7`; publication honestly marked disabled; AGPL→Apache note added (D-PR132) |
| CHANGELOG | `CHANGELOG.md` | `## 0.1.0-preview.7 (release candidate; NOT yet published)` section with the SECURITY-02 change summary |
| SECURITY.md | `SECURITY.md` | unchanged; consistent with D-PR108 (pre-release, host responsibilities, private reporting) |
| Architecture/spec consolidation | `release/RELEASE-01/D-PR105–110` | this evidence set |
| Security model + supported profiles | `release/RELEASE-01/D-PR108–109` + `security/` (D-PS01–20) | consolidated, no overclaim |
| Migration guide | `release/RELEASE-01/D-PR137` | v1→v2 attachment, env allowlist default, behavioral hardening, license change |
| Release notes | `release/RELEASE-01/D-PR136` | owner-reviewable draft for the GitHub release (NOT created) |

All docs verified to contain no claim of OS sandbox, exactly-once execution, or
authenticated attachment integrity (D-PR110 re-check).

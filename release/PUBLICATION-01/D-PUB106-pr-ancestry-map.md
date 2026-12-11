# D-PUB106 — PR ancestry map (computed 2026-12-11, before integration)

All PR heads vs `origin/main` (`0303e55e`) and vs the qualified candidate `50c0300`:

| PR | Head | Ancestor of `50c0300`? | Merge-base with main | Commits ahead of main | Diff vs main |
|---|---|---|---|---|---|
| #1 security-01 | `366fe2d` | **YES** | `0303e55` | 4 | 128 files, +11482/−103 |
| #2 security-02 | `be6f1a8` | **YES** | `0303e55` | 15 | 178 files, +15734/−197 |
| #3 integration-01 | `6628216` | **YES** | `0303e55` | 18 | 329 files, +25645/−197 |
| #4 release-01 | `1ac6add` | **YES** | `0303e55` | 22 | 429 files, +34589/−221 |
| #5 identity-01 | `50c0300` | (is the candidate) | `0303e55` | 29 | 721 files, +43004/−4074 |

**Conclusion:** every commit of PRs #1–#4 is contained in PR #5 (`git merge-base --is-ancestor` = true for each). PR #5 is the smallest correct integration: merging it incorporates 100% of the accepted predecessor work. No unique unincorporated changes exist in PRs #1–#4 → safe to close them as superseded.

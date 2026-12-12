# D-PUB139 — Final repository & registry state (Phase H)

**Date:** 2026-12-12 (UTC)

## Git (github.com/jenolaszlo-sketch/pilandok), ls-remote verified 2026-12-12
- `main` = **`947a2d440d5e909372f2fa8a1a86ab3c43a03da4`** (PR #5 merge 4970c39 + PR #6 merge 947a2d4; no rewrite — ancestry verified at each merge). Hosted CI on main: 48784268337, **48868403262 — success**.
- `commission/pilandok-publication-01` = `88d3edf…` (this evidence; D-PUB101–145).
- `commission/pilandok-publication-01-publish` = `a9f8ec7` (E2 — publish.yml reverted to `.disabled`; E1 c23c3c1 enable + E1b 716ddd3 casing fix retained in history).
- Predecessor branches **unmodified** at admission SHAs: identity-01 `50c0300`, release-01 `1ac6add`, security-01 `366fe2d`, security-02 `be6f1a8`, integration-01 `6628216`, architecture-01 `eb04cd9`, codex/aaaw-m1-qingniao `f08971d`, guihua/main `d956e05`.
- Tags: `v0.1.0-preview.1`–`v0.1.0-preview.6` + `guihua/*` (pre-existing) + **`v0.1.0-preview.7` → peels to `716ddd3` (E1b, the exact pack/publish commit)**.
- Releases: exactly one — **`v0.1.0-preview.7`, prerelease=true, draft=false, published 2026-12-12T20:38:00Z, target 716ddd3** (D-PUB138). No stable release.
- PRs #1–#6 all closed (#5, #6 merged; #1–#4 closed superseded; branches kept).
- Workflows on main: `ci.yml`, `mutation.yml.disabled`, `publish.yml.disabled` — withholds intact.

## nuget.org
- 7 × `Pilandok.*` @ `0.1.0-preview.7`, listed=true, published 2026-12-12T19:13:08–11Z (run 49014662547), each with snupkg (D-PUB134/137).
- Legacy `penghou.qingniao*` untouched (still preview.1–6 — NC-G1); `guihua` untouched. Nothing unlisted/deprecated.

## Workstation governance
- Run `PILANDOK-PUBLICATION-01` registered + preflight allowed (D-PUB123); canonical repo `pilandok` = `D:\temp\pilandok-pub01-clone`; exceptions EX-195e43dd / EX-26df72b2 for the two sealed predecessor checkouts; receipt dir `state\receipts\PILANDOK-PUBLICATION-01`. No worktrees, no destructive git ops, no disposal.

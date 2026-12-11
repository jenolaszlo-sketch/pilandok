# D-PUB107 — Integration plan

**Strategy:** merge PR #5 (head `50c0300`, based on sealed RELEASE-01 `1ac6add`) into `main` as a regular merge commit — the smallest correct integration (D-PUB106). No squash, no rebase, no force-push, no history rewrite.

**Steps:**
1. `gh pr ready 5` — undraft PR #5 (prerequisite for merging the authorized vehicle; metadata-only change on PR #5).
2. `gh pr merge 5 --merge` — merge commit onto `main`.
3. Verify: post-merge `origin/main` tree == `50c0300` tree (`git rev-parse 'main^{tree}'` equality; `git diff main 50c0300` empty); old main `0303e55e` remains an ancestor (no rewrite); PR #5 closed/merged.
4. Verify withholds on new main: `.github/workflows/` = `ci.yml` + `mutation.yml.disabled` + `publish.yml.disabled`; no releases; tags unchanged.
5. Close PRs #1–#4 with supersession comments; branches retained (no deletion).
6. Merge `origin/main` into `commission/pilandok-publication-01` (regular merge) and continue Phases C–D on that branch; hosted CI on the post-merge main push recorded.

**Rollback (if verification fails):** no force-push is ever used; recovery = re-verify from `origin/main` before the merge (`0303e55e`) — recorded in D-PUB105.

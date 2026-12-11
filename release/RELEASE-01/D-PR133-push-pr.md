# D-PR133 — Release branch push and draft PR (qualification vehicle)

- `commission/pilandok-release-01` pushed at `771227e`; `git ls-remote` confirms
  remote == local (`771227e442052921ec1d3fb7503a31efa978a906`).
- **Draft PR #4** opened: "RELEASE-01 qualification: unified preview 0.1.0-preview.7
  (DRAFT - do not merge)", head `commission/pilandok-release-01`, base `main`,
  `draft=true` (verified via API). PRs #1/#2/#3 untouched (still open drafts at
  366fe2d / be6f1a8 / 6628216).
- PR-synchronize fired hosted CI on the branch head: run `48610218222` — success,
  ubuntu-latest + windows-latest (D-PR129).
- Withholds verified: no merge to main, no PR close/promote/modify of #1–#3, no tags,
  no GitHub releases, no workflow activation, no visibility/branch-protection change
  (repo still public, default main; only ci.yml active).

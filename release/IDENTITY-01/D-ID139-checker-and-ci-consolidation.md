# D-ID139 — Identity checker re-run + CI consolidation (Phase G)

- `tools/check-identity.ps1` run **three times** on this commission: in the
  working clone after Phase D (`logs/check-identity-20261211.log`, PASS), at
  Phase G head in the working clone, and on the **fresh clone of the pushed
  branch** (`logs-fresh-checker.log`, PASS: 285 files, 0 residuals, 0 bad
  dirs, 15/15 projects). All runs exit 0.
- Hosted CI receipts consolidated in D-ID137: run 48738365191 (success) with
  per-OS check-runs 149824242023 / 149824242595 (success) at head `92fb979`.
- Sealed RELEASE-01 CI receipt remains `48618747267` at `1ac6add` (unchanged;
  verified in D-ID102 and not touched by this commission).
- Withhold check so far: sealed branch unmodified (ls-remote still `1ac6add`),
  no merge to main, no tags/releases, `publish.yml.disabled` +
  `mutation.yml.disabled` still disabled, PRs #1–#4 untouched, no external
  repo changes, no history rewrite (all moves are `git mv` renames on a new
  branch).

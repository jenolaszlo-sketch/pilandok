# D-ID137 — Hosted CI on the pushed branch + draft PR #5 (Phase G)

- Branch `commission/pilandok-identity-01` pushed at `92fb979549350e7f4701017580520e1986807597`
  (verified via `git ls-remote`).
- **Draft PR #5** created: https://github.com/jenolaszlo-sketch/pilandok/pull/5
  (state OPEN, draft; base `main`, head `commission/pilandok-identity-01`).
  PRs #1–#4 untouched (withhold).
- Hosted CI (ci.yml fires on draft PR synchronize):

| Run / check-run | Scope | Status | Conclusion |
| --- | --- | --- | --- |
| workflow run **48738365191** @ `92fb979` | CI | completed | **success** |
| check-run **149824242023** | build-test-pack (ubuntu-latest) | completed | **success** |
| check-run **149824242595** | build-test-pack (windows-latest) | completed | **success** |

Both OS legs ran build + `dotnet format --verify-no-changes` + all 7
coverage-gated test steps (new `tests/Pilandok.*` paths, new
`[Pilandok.*]` Include filters, new coverage dir names) + pack. No failed
check was suppressed; no workflow was activated beyond the already-active
ci.yml.

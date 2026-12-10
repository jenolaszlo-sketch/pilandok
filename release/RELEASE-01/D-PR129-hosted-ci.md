# D-PR129 — Hosted CI on the release head (both OSes)

Pushing `commission/pilandok-release-01` + draft PR #4 fired `ci.yml`
(pull_request synchronize fires for draft PRs — proven pattern from INTEGRATION-01):

- **Run `48610218222`**, head `771227e` on `commission/pilandok-release-01`:
  status completed, **conclusion success**;
  jobs `build-test-pack (ubuntu-latest)` and `build-test-pack (windows-latest)` both
  **success**.
  Evidence: `logs/rel01-ci-run-48610218222.json`
  (https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48610218222).

This is the non-publishing CI only (`ci.yml`); no publish/mutation workflow ran.
Windows local regression: D-PR128. Ubuntu coverage: this run. No Linux mutation
qualification is claimed (L2 stands).

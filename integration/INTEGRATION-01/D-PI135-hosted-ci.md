# D-PI135 — Hosted CI receipts for the integration candidate

CI workflow `ci.yml` (build-test-pack on ubuntu-latest + windows-latest,
.NET 8.0.x + 10.0.x) is triggered on `pull_request` and push to `main` only —
never on commission branches, and `publish.yml.disabled` /
`mutation.yml.disabled` remain disabled (publication suppression preserved,
G4 convention from LIFECYCLE-01).

Hosted run for the exact sealed integration head: **run 48389638811**
(`pull_request` event on PR #3, head `b169d5f6bdd03277dfdcadb93584adbae7585d2a`),
**conclusion success — both `build-test-pack (ubuntu-latest)` and
`build-test-pack (windows-latest)` jobs green**
(<https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48389638811>).
ci.yml has no `workflow_dispatch` trigger, so the PR synchronize event on the
qualification vehicle PR #3 (draft) provided the receipt; PR #3 was never
marked ready-for-review, merged, or closed. Local equivalent:
`logs/integ-full-solution-f.log` (exit 0, net8.0 + net10.0).

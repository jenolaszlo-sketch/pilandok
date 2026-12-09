# D-PI135 — Hosted CI receipts for the integration candidate

CI workflow `ci.yml` (build-test-pack on ubuntu-latest + windows-latest,
.NET 8.0.x + 10.0.x) is triggered on `pull_request` and push to `main` only —
never on commission branches, and `publish.yml.disabled` /
`mutation.yml.disabled` remain disabled (publication suppression preserved,
G4 convention from LIFECYCLE-01).

Hosted run for the exact sealed integration commit is triggered explicitly via
`gh workflow run ci.yml --ref commission/pilandok-integration-01` after the
evidence push (run id recorded at sealing; both OS jobs must be green).

Result: PENDING at draft time — filled with run id, conclusion, and per-OS job
logs at sealing (D-PI145). Local equivalent: `logs/integ-full-solution-f.log`
(exit 0, both TFMs).

# D-PI101 — Commission charter and authorization boundaries (PILANDOK-INTEGRATION-01)

## Authorization

Owner accepted the terminal Disposition B of PILANDOK-SECURITY-02 (including its
documented prerequisites, residuals and deferred obligations) and authorized
PILANDOK-INTEGRATION-01: evidence admission, controlled integration into a
dedicated candidate branch, security contract consolidation, Stryker.NET
mutation testing, targeted test-quality remediation, permanent test-quality
governance, and release-candidate qualification of the seven Pilandok packages.

## Explicit withholds (remain enforced)

- No publication to NuGet, no production deployment, no release tags.
- No merge into canonical `main`; no closing, promoting or modifying PR #1 or PR #2.
- No activation of `publish.yml.disabled` or of new scheduled mutation workflows.
- No change to mandatory branch protections.
- No disposal of sealed predecessor evidence (SECURITY-01, SECURITY-02, LIFECYCLE-01).
- No modification of other Penghou repositories; no successor commission.
- Stop at owner review with exactly one terminal disposition.

## Governing principles

GP-01 evidence before assertion; GP-02 preserve accepted history; GP-03 security
limitations are contractual; GP-04 test the tests; GP-05 fail closed; GP-06 no
metric manipulation; GP-07 bounded execution; GP-08 controlled integration.

## Deliverable map

Phases A–I produce D-PI101–D-PI145 in `integration/INTEGRATION-01/`, mirrored to
the durable evidence tree with a SHA-256 manifest (D-PI145).

## Working locations

- Candidate clone: `D:\temp\pilandok-g5\pilandok` (disposable working clone).
- Branch: `commission/pilandok-integration-01` (pushed; draft PR #3 is the
  qualification vehicle only).
- Disposable scratch/logs: `D:\temp\pilandok-int01\`.
- Durable evidence mirror: `D:\projects\pilandok\integration\INTEGRATION-01\`.

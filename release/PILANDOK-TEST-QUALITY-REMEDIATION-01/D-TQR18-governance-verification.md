# D-TQR18 — Governance Verification

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Repository and run registration

- Canonical checkout: `D:\temp\pilandok-pub01-clone` (registered in the
  workstation toolkit); workspace: `D:\temp\PILANDOK-TEST-QUALITY-REMEDIATION-01`.
- Run record: `workstation-toolkit/state/PILANDOK-TEST-QUALITY-REMEDIATION-01.json`
  (status Registered, Ordinary budget, preflight allowed=true).
- No git worktrees were created and no convenience clones were made by this
  commission; existing worktrees were not touched.

## 2. Git safety

- Branch: `commission/pilandok-test-quality-remediation-01`; every evidence
  commit was pushed and verified with `git ls-remote` (head and remote ref
  identical at each checkpoint).
- No merge into `main`; no force-push; no history rewrite; no tag was created,
  moved, or deleted; `v0.1.0-preview.7` unchanged.
- Only `.github/workflows/mutation-ci.yml` was modified among workflows, and
  only for the `shell: pwsh` campaign fix (D-TQR05 P-02). No publication or
  activation workflow was created or enabled.

## 3. Evidence integrity

- Every mutation round was downloaded as a workflow artifact, reconciled
  locally with `mutation/Verify-MutationResults.ps1 -LogDir <dir>
  -ExpectedCommit <sha> -Strict` (exit 0, RECONCILE-OK, unknown=0, missing=0),
  and mirrored into `release/PILANDOK-TEST-QUALITY-REMEDIATION-01/logs/mutation/rounds/`
  plus a per-round survivor register CSV.
- The verifier's own witness job (W1-W5) runs on every push through
  `mutation-ci.yml`, independently proving malformed reports, foreign source
  fingerprints, missing components, and baseline arithmetic are each rejected.
- Negative controls (NC-R01..NC-R07, D-TQR07) restore every injected file and
  re-verify its SHA-256; the independent review re-verified all seven restored
  hashes against the live source tree (7/7 match).

## 4. Quality-baseline enforcement

- `mutation/Test-QualityBaseline.ps1` (W5) validates the recorded baseline
  arithmetic on every push; each campaign run additionally executes
  `Test-QualityBaseline.ps1 -CampaignRoot <dir>` so a campaign that measures
  below the baseline or drifts the population fails the run.
- The baseline file `quality/component-quality-baseline.json` (commit f3feb8e,
  ubuntu/net10.0) was not modified by this commission; the remediation is
  measured against it.

## 5. Manifest and mirror (closure step)

- `INTEGRITY-MANIFEST.md` is extended append-only with the commission's
  evidence entries and the digest of the mirrored tree, then recomputed and
  re-verified:
  - extend `D:\projects\pilandok\INTEGRITY-MANIFEST.md` (append-only),
  - mirror `release/PILANDOK-TEST-QUALITY-REMEDIATION-01/**` to
    `D:\projects\pilandok\release/PILANDOK-TEST-QUALITY-REMEDIATION-01`,
  - recompute and re-verify the manifest digests.
- Closure receipt: `workstation-toolkit/state/receipts/` entry for this run.

## 6. Preservation statement

- main, the tag, and the publish workflow are untouched; the branch preserves
  all predecessor artifacts (the predecessor evidence tree
  `release/PILANDOK-TEST-QUALITY-01` is inherited unchanged and remains the
  W2/W3 fixture set for the verifier witnesses).
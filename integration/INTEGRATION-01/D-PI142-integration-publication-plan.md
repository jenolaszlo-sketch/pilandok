# D-PI142 — Controlled integration and publication plan (described, not executed)

## Current PR topology

- PR #1 `commission/pilandok-security-01 → main` (draft) — untouched by this commission.
- PR #2 `commission/pilandok-security-02 → main` (draft) — untouched.
- PR #3 `commission/pilandok-integration-01 → main` (draft) — created by this
  commission as the qualification vehicle only; it cannot trigger publication
  (`ci.yml` has no publish path; `publish.yml.disabled` and
  `mutation.yml.disabled` stay disabled).

## Proposed treatment (owner decision required; nothing executed)

1. Merge PR #1 then PR #2 in order (they are linear: security-01 is an
   ancestor of security-02), or merge PR #3 which already contains both
   histories plus integration evidence and mutation governance.
2. Recommended: merge PR #3 (single coherent candidate), then close PR #1 and
   PR #2 as superseded — owner decision, not executed here.
3. Merge strategy: squash or merge-commit per owner preference; the branch is
   linear so no conflict resolution is expected.
4. Final release version assignment: `0.1.0-preview.7` for all seven packages
   per D-PI134 (owner to confirm; versions not reserved externally).
5. Publication sequence (future commission): activate `publish.yml.disabled`
   → rename to `publish.yml`, push tag `v0.1.0-preview.7`, verify packages on
   NuGet, then create the GitHub release.
6. Package verification after publication: download from NuGet, re-hash,
   compare with D-PI137 manifest, run package-only consumers against the
   published feed.
7. Rollback: unlist/delete the preview versions (owner action on NuGet),
   revert the merge commit on `main`, re-run hosted CI on the revert; sealed
   evidence branches remain for forensics.

## Explicit non-actions in this commission

No merge, no PR close/promote, no tag, no publish, no workflow activation, no
branch-protection change, no deployment.

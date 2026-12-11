# D-PS134 — Retention, ownership, and cleanup

## What is retained

| Artifact | Location | Rationale |
| --- | --- | --- |
| Evidence documents D-PS101–D-PS135 | `security/SECURITY-02/` in the candidate branch, and the durable mirror `D:\projects\pilandok\security\SECURITY-02\` | Durable, reviewable, outside disposable scratch |
| Integrity manifest | `D:\projects\pilandok\INTEGRITY-MANIFEST.md` (mirror) | Hash-binds the evidence |
| Key logs (baseline controls, full solution, coverage, consumers, fresh clone) | `D:\temp\pilandok-sec02\logs\` and copied into the durable mirror's `logs/` | Observation trail; hashes recorded in D-PS125 |
| Package artifacts | `D:\temp\pilandok-sec02\artifacts\` | Local qualification only; not published; hashes in D-PS120 |
| Consumer projects | `D:\temp\pilandok-sec02\consumers\` | Reproducible qualification harness; not shipped |

## What is removed

- The detached baseline worktree at `D:\temp\pilandok-sec02\baseline-366fe2d`
  is disposable. It is removed with `git worktree remove --force` after the
  evidence is admitted, because the baseline commit is reachable from `main`
  and the remote and the observations are recorded in D-PS115.
- Intermediate failed-run artifacts (partial five-package pack, abandoned
  baseline run) are not cited and may be discarded.

## Ownership

- The candidate branch, commits, and draft PR #2 belong to the commissioning
  owner; this execution does not merge, promote, tag, or publish them.
- The baseline worktree and all `D:\temp\pilandok-sec02` content are
  execution-owned disposable working state, recorded here so retention is
  explicit rather than accidental.
- The durable mirror under `D:\projects\pilandok` is owner-visible evidence and
  must not be disposed of as part of this commission.

## No automated disposal

No automated cleanup was invoked. Removal of the worktree is a manual,
recorded act after evidence admission, consistent with the workstation
withhold against automated disposal.

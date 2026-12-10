# D-PR138 — Promotion plan (prepared; NOT executed — withheld)

Owner decision H.5 #1–#3, #9. Steps to execute **only after explicit owner authorization**:

1. Owner reviews this evidence set (D-PR101–145) and the decision package (D-PR144).
2. Owner merges draft PR #4 (or promotes the branch) to `main` — at that point
   `main` carries version `0.1.0-preview.7` and the release docs.
3. Owner creates tag `v0.1.0-preview.7` on the promoted `main` head
   (convention of existing tags `v0.1.0-preview.1–.6`).
4. Owner renames `.github/workflows/publish.yml.disabled` → `publish.yml`
   **after** applying the readiness fixes of D-PR139 (7 projects, 7 IDs).
5. Tag push fires the publish workflow (OIDC → NuGet, `--skip-duplicate`); the
   workflow's own availability check short-circuits if the version is already fully
   published (symbol-pair safety comment in the workflow).
6. GitHub release created from the D-PR136 notes text.
7. Post-publish verification per D-PR141.

None of steps 2–7 has been performed. Current state verified at seal (D-PR145):
`main` = `0303e55e`, PRs #1–#4 open drafts, no new tags/releases, workflows unchanged.

# D-PR139 — Publish-workflow readiness review (workflow stays DISABLED)

Reviewed `.github/workflows/publish.yml.disabled` (80 lines) as-is on the branch:

| Aspect | Finding | Action before activation |
| --- | --- | --- |
| Trigger | `push` tags `v*` + `workflow_dispatch`; permissions `contents: read` + `id-token: write` | OK; activation itself is withheld (owner gate) |
| Version resolution | tag `vX` → strip `v`; else `Version` from `src/Penghou.Qingniao/Penghou.Qingniao.csproj` | OK for unified version (root props now `0.1.0-preview.7`; guihua props agree — D-PR123) |
| **Scope gap** | Packs **only the 4 Qingniao csproj**; availability check loops **only the 4 Qingniao IDs** | **Must add** `components/guihua/src/Penghou.Guihua{,.Zhinu,.Baize}/*.csproj` and the 3 guihua IDs, else the unified release would publish only 4 of 7 packages |
| Duplicate/symbol safety | short-circuits if all IDs already at version; symbols pushed after nupkgs with `--skip-duplicate`; documented same-version symbol-pair rule | OK; keep |
| Auth | `NuGet/login@v1` OIDC → temp API key, `secrets.NUGET_USER`; push to nuget.org v3 | OK; secret presence not verifiable from repo — owner-side check at activation |
| Post-publish verification | **none in workflow** | covered by D-PR141 procedure (external) |
| Legacy guihua workflows | `components/guihua/.github/workflows/ci.yml.disabled`, `publish.yml.disabled` | stay disabled; do not activate (separate legacy repo workflows) |

Verdict: **PUB-ready after the scope-gap fix (D-PR139 table row 3)**; activation is a
separate withheld owner decision. Not activated, not modified — the `.disabled` file
is untouched on this branch.

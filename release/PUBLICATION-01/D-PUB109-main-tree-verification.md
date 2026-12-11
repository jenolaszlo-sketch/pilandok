# D-PUB109 — Main-tree verification (post-integration, `main` @ `4970c39`)

Verified against `4970c39860ab2d151241dc099cc96654857ceb75`:

- **Tree identity with qualified candidate:** `main^{tree}` = `62f12c972977de334dbc412ccf11679df309fcbd` = `50c0300^{tree}`; `git diff` empty (D-PUB108).
- **Workflows:** `.github/workflows/` contains exactly `ci.yml` (active), `mutation.yml.disabled`, `publish.yml.disabled` — publish/mutation workflows remain disabled on integrated main.
- **Version/license:** `Directory.Build.props` `<Version>0.1.0-preview.7</Version>`, `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>`.
- **Evidence now tracked on main:** `release/RELEASE-01`, `release/IDENTITY-01` present in the tree.
- **Hosted CI on the integrated main push:** run **48784268337** (CI, head `4970c39`) = **success** (both OS legs). Prior main runs: 47955120226 success @ `0303e55`.
- **Tags/releases unchanged:** `v0.1.0-preview.1–6` + `guihua/*`; releases list still empty.
- **Contract strings preserved** in the integrated tree (spot-verified during IDENTITY-01; re-verified by the identity checker in Phase E): `qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context`.

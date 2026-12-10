# D-PR127 — Branch qualification state and identities

| Identity | Commit | Meaning |
| --- | --- | --- |
| Qualified code head (INTEGRATION-01) | `1ce8d29` | code after remediation |
| CI-qualified head | `b169d5f` | INTEGRATION-01 head with CI receipt |
| Evidence-sealed INTEGRATION-01 head | `6628216` | branch point of RELEASE-01 |
| RELEASE-01 Phase A–E head | `771227e` | + version `0.1.0-preview.7`, README/CHANGELOG/guihaus-props prep, D-PR101–126, pack/test/consumer/CI evidence; pushed; draft PR #4 |

Branch: `commission/pilandok-release-01` (pushed; remote == local verified by ls-remote in
D-PR134). `main` untouched (`0303e55e`); PRs #1/#2/#3 untouched; no tags/releases created;
workflows unchanged (`publish.yml.disabled`, `mutation.yml.disabled` stay disabled).

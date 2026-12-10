# D-PR128 — Full regression on the release branch (Windows, local)

`dotnet test Pilandok.slnx -c Release` on `commission/pilandok-release-01` @ `771227e`
(log `logs/rel01-test-full.log`): **exit 0, 0 failed**.

| Suite | net8.0 | net10.0 |
| --- | ---:| ---:|
| Penghou.Qingniao.Tests | 467 | 467 |
| Penghou.Qingniao.Codex.Tests | 134 | 134 |
| Penghou.Qingniao.Hufu.Tests | 29 | 29 |
| Penghou.Guihua.Tests | — | 55 |
| Penghou.Guihua.Baize.Tests | — | 20 |
| Penghou.Guihua.Zhinu.Tests | — | 6 |

Total **1,341 passed, 0 failed, 0 skipped** — identical counts to the INTEGRATION-01
qualified run (D-PI135), confirming the version/metadata/docs changes introduced no
behavioural delta.

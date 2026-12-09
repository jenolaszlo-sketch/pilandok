# TEST_INVENTORY_LEDGER — PILANDOK-INTEGRATION-01 (receipt artifact, ANDIRIT-MCP-PROD-01-R1)

Full-suite execution on the candidate after Phase F test additions
(`../logs/integ-full-solution-f.log`, exit 0, both TFMs where multi-targeted):

| Test assembly | net8.0 | net10.0 | Class |
| --- | ---:| ---:| --- |
| Penghou.Qingniao.Tests | 467 | 467 | unit + integration (runtime contracts) |
| Penghou.Qingniao.Codex.Tests | 134 | 134 | unit + SEC21–SEC42 security corpus + MW-F2/MW-F4 witnesses |
| Penghou.Qingniao.Hufu.Tests | 29 | 29 | F7 unit tests + MW-F7 witnesses (7) |
| Penghou.Guihua.Tests | — | 55 | unit |
| Penghou.Guihua.Zhinu.Tests | — | 6 | unit |
| Penghou.Guihua.Baize.Tests | — | 20 | unit |

Totals: 0 failed, 0 skipped. Pre-Phase-F baseline: 1,313 executions, 0 failed
(D-PI108). Classification: unit tests are isolated (fakes for process/authority
boundaries); integration tests use real child processes where the invariant is
OS-level (SEC27r/SEC28r/SEC31r); negative controls are the manual defect, N1–N9
baseline re-execution, and W1–W8 isolated-clone witnesses; mutation tests are
the Stryker scopes in D-PI119/D-PI127.

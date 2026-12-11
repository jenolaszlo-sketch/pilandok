# D-ID132 — Full test requalification, both TFMs (Phase G)

2026-12-11 at Phase G head (`5098433`, branch `commission/pilandok-identity-01`):

- `dotnet build Pilandok.slnx -c Release` → **0 warnings / 0 errors**
  (`logs/g-build-release-20261211.log`).
- `dotnet test Pilandok.slnx -c Release --no-build` →
  **1,341 passed / 0 failed / 0 skipped** (`logs/g-test-release-20261211.log`),
  identical per-assembly distribution to the sealed RELEASE-01 baseline:

| Assembly | net8.0 | net10.0 |
| --- | --- | --- |
| Pilandok.Execution.Tests | 467 | 467 |
| Pilandok.Execution.Codex.Tests | 134 | 134 |
| Pilandok.Execution.Authorization.Tests | 29 | 29 |
| Pilandok.Planning.Tests | — | 55 |
| Pilandok.Planning.AI.Tests | — | 20 |
| Pilandok.Planning.Durable.Tests | — | 6 |

No test was added, removed, skipped, or weakened by this commission; the only
test-source changes are the mechanical namespace/assembly-name replacements
(D-ID113). Third run of the same 1,341 (after D-ID114 post-restructure run).

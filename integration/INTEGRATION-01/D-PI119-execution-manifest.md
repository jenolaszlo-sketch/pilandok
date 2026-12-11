# D-PI119 — Mutation campaign execution manifest

Campaign executed 2026-12-09 on the integration candidate (branch
`commission/pilandok-integration-01`, working tree at Phase D–F state), Windows 11,
.NET SDK 10, Stryker.NET 5.2.0 (pinned `.config/dotnet-tools.json`), MTP runner,
concurrency 4, `TEMP`/`TMP` = `D:\temp\pilandok-int01\tmp`, strictly sequential
(no concurrent dotnet processes — NETSDK1064 guard).

Driver: `mutation/run-mutation.ps1` (committed); campaign driver script kept in
`D:\temp\pilandok-int01\run-campaign*.ps1`; full logs in
`integration/INTEGRATION-01/logs/mutation/` (hashed in D-PI145).

| Mode | Config | Mutants created | CompileError | Ignored | Tested | Killed | Survived | Timeout | RuntimeError | Score | Exit | Wall | Report dir (`StrykerOutput/…`) |
| --- | --- | ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| --- |
| M1 smoke | `stryker.smoke.json` | 47 | 0 | 0 | 47 | 32 | 15 | 0 | 0 | 68.09% | 0 | ~60 s | `2026-12-09.10-49-58` |
| M2 security-hufu | `stryker.security-hufu.json` | 162 | 26 | 23 | 113 | 63 | 50 | 0 | 0 | 55.75% | 2 | 34 s | `2026-12-09.10-55-21` |
| M2 security-codex | `stryker.security-codex.json` | 1,353 | 243 | 208 | 902 | 499 | 371 | 32 | 0 | 58.87% | 2 | ~24 min | `2026-12-09.10-55-55` |
| M3 qingniao | `stryker.project-qingniao.json` | 3,548 | — | 656 | 2,892 | 2,892 | 0 | 0 | 0 | 100.00% | 0 | 23 min | `2026-12-09.11-52-27` |
| M3 abstractions | `stryker.project-abstractions.json` | 2,213 | — | 469 | 1,744 | 1,744 | 0 | 0 | 0 | 100.00% | 0 | 49 min | `2026-12-09.12-15-54` |
| M3 guihua | `stryker.project-guihua.json` | 1,386 | 81 | 227 | 1,098 | 485 | 615 | 12 | 1 | 44.69% | 2 | 14 min | `2026-12-09.13-04-40` |
| M4 full | `stryker.project-*.json` combined | **NOT EXECUTED** | | | | | | | | | | bounded session (D-PI118); scheduled-runner obligation L1 |
| M5 incremental | — | **NOT EXECUTED** (no post-baseline diff at campaign time) | | | | | | | | | | | |

Notes:
- Exit 2 = score below configured `break` threshold (fail-closed control, D-PI117 #6).
- "Tested" = created − CompileError − Ignored; score = killed / (killed+survived+timeout+runtimeError)
  over tested mutants. Timeout and RuntimeError count as not-killed (conservative).
- NaN-score runs (mutate filter matching nothing) are invalid evidence and were
  excluded (D-PI117 #7).
- First smoke attempts with the VsTest runner under xUnit v3 produced 0 kills
  (mutant activation not propagated — known stryker-net issue); all reported runs
  use MTP (D-PI114/D-PI117).

# D-PI118 — Execution cost and resource-management report

## Measured runs (Windows 11 workstation, .NET 10, concurrency fixed at 4)

| Mode | Mutants created | Tested | Killed | Survived | Timeout | Wall time | Notes |
| --- | ---:| ---:| ---:| ---:| ---:| ---: | --- |
| M1 smoke (Hufu attachment file) | 162 | 47 | 32 | 15 | 0 | ~60 s | toolchain validation |
| M2 security-hufu | 162 | 113 | 63 | 50 | 0 | 34 s | exit 2 (below break 85) |
| M2 security-codex | 1,353 | 902 | 499 | 371 | 32 | ~24 min | largest scope |
| M3 project-qingniao | 3,548 | 2,892 | 2,892 | 0 | 0 | ~23 min | runtime suite is highly effective |
| M3 project-abstractions | recorded at run | | | | | | |
| M3 project-guihua | recorded at run | | | | | | |

## Resource management (GP-07)

- Concurrency pinned to 4 in every config (measured ceiling: higher values
  starved the deadline watchdog in CI-like conditions during SECURITY-02 and
  caused NETSDK1064 when dotnet commands ran concurrently; all runs here were
  strictly sequential).
- `TEMP`/`TMP` redirected to a dedicated scratch dir (`D:\temp\pilandok-int01\tmp`);
  Stryker's VsTest/MTP temp unpacking stayed there.
- No orphaned processes: runs completed with exit codes; process table checked
  after the campaign (0 leftover dotnet/stryker/testhost processes).
- No memory blow-up observed; MTP runner keeps one test host alive per session
  instead of spawning vstest per mutant (the reason MTP was selected after the
  VsTest/xUnit-v3 activation defect, D-PI117).
- Reports retained under `StrykerOutput/<timestamp>/reports/` and copied+hashed
  into `integration/INTEGRATION-01/logs/mutation/` at sealing (D-PI145).
- Full M4 repository campaign was **not** executed in this bounded session
  (recorded as not executed; M2+M3 scopes executed instead, D-PI119).

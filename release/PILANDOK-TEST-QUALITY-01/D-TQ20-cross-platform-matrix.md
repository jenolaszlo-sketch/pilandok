# D-TQ20 - Cross-platform qualification matrix (Phase I, G-TQ08)

**Date:** 2026-12-13 (UTC) · **Candidate commit:** `92b3880` for the CI matrix, `b2c5bac`/`3070baf` for later legs · **Requirement:** Windows x64 + Linux x64 x .NET 8 + .NET 10, all genuine; mutation campaigns documented separately.

## 1. The four cells, executed

CI run **49050895120** (dispatched `workflow_dispatch` on `ci.yml` at `92b3880`) ran `build-test-pack` on both runner images with `setup-dotnet` installing `8.0.x` and `10.0.x`:

| Cell | Runner image | SDKs installed | Runtimes present (recorded by the new toolchain step) | Build | Tests | Pack |
|---|---|---|---|---|---:|---|
| Windows x64 / .NET 8 + 10 | `windows-latest` | 8.0.428, 10.0.405, 11.0.100 | `Microsoft.NETCore.App 8.0.34`, `10.0.16`, `11.0.0` | pass | 1 393 executions, 0 failed | 7 nupkg |
| Linux x64 / .NET 8 + 10 | `ubuntu-latest` | 8.0.428, 10.0.405, 11.0.100 | `Microsoft.NETCore.App 8.0.34`, `10.0.16`, `11.0.0` | pass | 1 393 executions, 0 failed | 7 nupkg |

Raw log: `D:\temp\PILANDOK-TEST-QUALITY-01\ci\ci-49050895120.log` (455 KB, retained outside the repo as working evidence; per-cell summaries below are extracted from it).

## 2. Why the Linux .NET 8 leg is genuine (not roll-forward)

Roll-forward would only occur if the exact runtime family were missing. The recorded toolchain shows **both** `Microsoft.NETCore.App 8.0.34` and `10.0.16` natively installed on the Ubuntu image, so a `net8.0` test host binds to 8.0.34 directly; no `DOTNET_ROLL_FORWARD` was set anywhere (the workflow sets only `TEMP`/`TMP`). The `net8.0` test DLLs ran and passed (467 + 134 + 55 executions per cell), which requires a real 8.x runtime. The same holds on Windows.

## 3. Mutation campaigns - documented separately, as required

| Campaign | Runner | Commit | Result |
|---|---|---|---|
| 7 component campaigns + rejected `full` | `ubuntu-latest`, SDK 11.0.100, `net10.0` | `f3feb8e` | D-TQ10; all reconciled `RECONCILE-OK` |
| Authorization remediation series (4 rounds) | `ubuntu-latest` | `1227e03`, `84919e2`, `a564685` | D-TQ17; 90.27 % DKR |
| Codex on `windows-latest` (attempt 1, run 49050538965) | Windows x64 | `84919e2` | Engine completed in 31 min, final framework score **61.97 %** (Linux: 60.20 %), but the run hit the configured break threshold (85 %), wrote its crash notice to stderr, and the runner then aborted before report retention; the job was cancelled at the 6-hour limit. **No per-mutant report exists for this attempt** - recorded as an infrastructure finding, and the runner was fixed (exit code now propagated, reports retained on engine failure). |
| Codex on `windows-latest` (attempt 2, run 49152301586) | Windows x64 | `3070baf` | Dispatched after the runner fix; result recorded in the campaign register when it completes. |

The mutation matrix is therefore **Linux x net10.0 for all components**, plus one Windows leg for Codex in progress. No claim is made that the other cells were mutation-tested. The platform-conditional survivor class (P, 54 mutants across components) remains measured on Linux only; attempt 1's aggregate score (61.97 % vs 60.20 % on Linux) is consistent with "a few Windows-only branches are not killable on Linux" but is **not** used as evidence, because no per-mutant report survived.

## 4. Known asymmetry

`Pilandok.Planning*` test projects target `net10.0` only, so Planning components are qualified on 2 OS x 1 framework. Execution/Codex/Authorization are qualified on 2 OS x 2 frameworks. This is a property of the test projects, not of this commission, and is recorded in D-TQ16 §4.

## Verdict

G-TQ08 matrix: **PASS for build/test/pack on all four cells (genuine runtimes recorded); mutation campaigns Linux-only with the Windows attempt documented, not extrapolated.**

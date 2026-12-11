# D-PA20 — Regression and compatibility evidence

## Windows build

Command: `dotnet build Pilandok.slnx -c Release` (TEMP redirected to a writable
disposable directory).

Result: **succeeded, 0 warnings, 0 errors** (`logs/baseline-build.log`).
Warnings are errors in this repository (`TreatWarningsAsErrors=true`), so a clean
build is a meaningful gate.

## Windows test run

Command: `dotnet test Pilandok.slnx -c Release --no-build`
(`logs/baseline-test.log`).

| Suite | TFM | Passed | Skipped | Total |
| --- | --- | ---: | ---: | ---: |
| `Penghou.Guihua.Tests` | net10.0 | 55 | 0 | 55 |
| `Penghou.Guihua.Baize.Tests` | net10.0 | 20 | 0 | 20 |
| `Penghou.Guihua.Zhinu.Tests` | net10.0 | 6 | 0 | 6 |
| `Penghou.Qingniao.Tests` | net8.0 | 467 | 0 | 467 |
| `Penghou.Qingniao.Tests` | net10.0 | 467 | 0 | 467 |
| `Penghou.Qingniao.Codex.Tests` | net8.0 | 69 | 3 | 72 |
| `Penghou.Qingniao.Codex.Tests` | net10.0 | 69 | 3 | 72 |
| `Penghou.Qingniao.Hufu.Tests` | net8.0 | 16 | 0 | 16 |
| `Penghou.Qingniao.Hufu.Tests` | net10.0 | 16 | 0 | 16 |
| **Total executions** | | **1,185** | **6** | **1,191** |

## Count reconciliation

The lifecycle terminal report says "1,119 tests, 4 skipped". Both figures are
arithmetically explainable:

- `467 + 467 + 72 + 16 + 16 + 55 + 20 + 6 = 1,119` — Codex counted **once**,
  not per target framework.
- "4 skipped" is the **Linux** skip set (the two junction tests skip on
  non-Windows). This host skips 3 per Codex TFM.

Neither figure is wrong; they answer different questions. This document uses
"distinct methods = 636" and "executions = 1,191" explicitly.

## The skips remain visible

`dotnet test` prints each skip. On this host:

1. `CodexWorkspaceTests.Validate_before_launch_refuses_swapped_link`
2. `CodexWorkspaceTests.Real_escaping_symlink_rejected_or_skipped`
3. `CodexExecAdapterTests.StartAsync_refuses_workspace_that_escaped_after_admission`

They were not hidden, renamed, or converted into passes. D-PA12 explains each.

## Package build

Command: `dotnet pack Pilandok.slnx -c Release -o <disposable>`
(`logs/pack.log`).

| Package | Version | Artifact |
| --- | --- | --- |
| `Penghou.Guihua` | 0.1.0-preview.2 | nupkg + snupkg |
| `Penghou.Guihua.Baize` | 0.1.0-preview.2 | nupkg + snupkg |
| `Penghou.Guihua.Zhinu` | 0.1.0-preview.2 | nupkg + snupkg |
| `Penghou.Qingniao.Abstractions` | 0.1.0-preview.6 | nupkg + snupkg |
| `Penghou.Qingniao` | 0.1.0-preview.6 | nupkg + snupkg |
| `Penghou.Qingniao.Codex` | 0.1.0-preview.6 | nupkg + snupkg |
| `Penghou.Qingniao.Hufu` | 0.1.0-preview.6 | nupkg + snupkg |

7 packages, 7 symbol packages, all built into a disposable output directory.
**Nothing was pushed.**

## API compatibility

- `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` analyzers are enabled on
  packable projects; the build would fail on an undeclared public API change.
- `EnablePackageValidation` is on; packing succeeded.
- This commission changes **no** file under `src/` or `components/`; the only
  additions are `architecture/` and `experiments/`, both outside the solution.
  Therefore the package API surface is unchanged.

## Publication suppression

- Active workflows: `ci.yml` only.
- `publish.yml.disabled` remains disabled.
- No tag, release, feed push or registry write was performed.
- `git tag --list` still returns the baseline tag set (8).

## Ubuntu

The unified CI workflow defines a Windows/Ubuntu matrix. Ubuntu was **not**
executed in this session; the host is Windows-only. Therefore:

- Ubuntu regression status: **unverified**.
- The expected Linux skip set is 4 per Codex TFM (D-PA12); this is a prediction
  from source and skip conditions, not an executed result.

This is recorded as a limitation, not papered over.

## Experiments

Both experiment projects build clean and run green:

- feasibility: 21/21 scenarios, exit 0;
- QH-02: 7/7 experiments matched, exit 0.

They are not part of `Pilandok.slnx`, so they cannot affect the canonical
regression result above.

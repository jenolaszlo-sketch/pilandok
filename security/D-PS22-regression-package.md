# D-PS22 — Full regression, package, and consumer results (Phase J)

## Windows local regression (candidate `b676878`)

`dotnet test Pilandok.slnx -c Release`:

| Suite | net8.0 | net10.0 |
| --- | --- | --- |
| Penghou.Qingniao.Codex.Tests | 93 passed / 0 failed / 0 skipped | 93 / 0 / 0 |
| Penghou.Qingniao.Hufu.Tests | 16 / 0 / 0 | 16 / 0 / 0 |
| Penghou.Qingniao.Tests | 467 / 0 / 0 | 467 / 0 / 0 |
| Penghou.Guihua.Tests (net10.0 only) | — | 55 / 0 / 0 |
| Penghou.Guihua.Baize.Tests (net10.0) | — | 20 / 0 / 0 |
| Penghou.Guihua.Zhinu.Tests (net10.0) | — | 6 / 0 / 0 |

Total 1,233 test executions, 0 failed, 0 skipped. Baseline was 1,191
executions / 1,185 passed / 6 skipped; the delta is +42 = 6 restored skip
sites × 2 TFMs + 21 SEC tests × 2 TFMs, with the 6 baseline skips now
executing and passing.

- Codex coverage (CI thresholds): line **89.96%**, branch **80.73%** vs
  threshold 70 (`codex-coverage.log`).
- `dotnet format Pilandok.slnx --verify-no-changes --no-restore`: exit 0
  (`format-verify.log`).

## Hosted CI (both OSes)

Run `48041883665` on PR #1: **success** on `ubuntu-latest` and
`windows-latest` — build, format verify, all per-project coverage gates,
and `dotnet pack` with `PackageVersion=0.0.0-ci.<run_id>` (artifacts only,
never published). See D-PS21.

## Package compatibility

- Local pack exit 0, 7 nupkgs at `0.0.0-sec01.local`, hashes in D-PS13;
  `EnablePackageValidation` green; PublicAPI change additive-only (one
  property). No feed push; `publish.yml.disabled` untouched.
- Bounded net8.0 consumer app against the packed nupkg: `CONSUMER-OK`, exit 0
  (`consumer-net8.log`) — pre-existing API behaves identically, additive
  member present.

## Ubuntu regression

Hosted ubuntu-latest CI: all suites green incl. Codex 93/93 per TFM with
0 skips. WSL2 local: Codex net10.0 93/93/0; feasibility 21/21.

## QH-02 and feasibility re-runs on the candidate

- QH-02 X1–X7: X4/X6 refused (vulnerability closed), rest matched — D-PS03.
- Feasibility S01–S19: 21/21 PASS on Windows and on WSL2 Ubuntu.

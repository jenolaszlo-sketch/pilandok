# D-PS21 — Cross-platform feasibility (Phase I)

## Windows (local workstation, this commission)

- Full solution `dotnet test Pilandok.slnx -c Release`: all green, 0 failed,
  0 skipped (Codex 93/93 per TFM net8.0+net10.0; Hufu 16×2; Qingniao
  467×2; Guihua 55+20+6).
- Negative-control harness: 7/7 candidate scenarios refused, 0 spawns;
  baseline spawns in 4/5 substitution classes (D-PS04).
- Feasibility slice: 21/21 PASS (`feasibility-candidate-win.log`).
- `dotnet format --verify-no-changes`: exit 0.

## Ubuntu

Two independent executions:

1. **Hosted CI (authoritative)**: draft PR #1, run `48041883665`,
   conclusion **success** — `build-test-pack (ubuntu-latest)` and
   `build-test-pack (windows-latest)` both green: build, format verify,
   Codex tests 93/93/0-skipped per TFM on both OSes (net8.0+net10.0 on
   Ubuntu too), all coverage thresholds met, pack succeeded. Log mirrored at
   `D:\temp\pilandok-sec01\logs\ci-run-48041883665.log`.
2. **Local supplementary (WSL2 Ubuntu 24.04, .NET 10 SDK)**: Codex tests
   net10.0 93/93/0-skipped (`codex-tests-wsl-ubuntu.log`); negative-control
   harness 7/7 refused with 0 spawns, baseline spawns 4/5
   (`negative-control-wsl-ubuntu.log`); feasibility slice 21/21 PASS
   (`feasibility-candidate-wsl-ubuntu.log`).

WSL2 caveat (recorded): `/mnt/d` is DrvFs, not native Linux; WSL2 is
supplementary only. The hosted `ubuntu-latest` run is the authoritative
Ubuntu qualification and it passed, closing the predecessor's incomplete
Ubuntu gate.

## Per-platform selection (from D-PS08)

Both platforms run the same Alternative E code path; only the identity
source differs (Windows volume-serial+file-index; Linux dev+ino). Windows
uses junctions as the link vector, Linux symlinks; both verified
deterministically by the harness.

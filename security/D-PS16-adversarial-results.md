# D-PS16 — Adversarial results (Phase G)

## SEC-01…SEC-20 in the test suite

Windows, `dotnet test tests/Penghou.Qingniao.Codex.Tests -c Release`:
**93 passed, 0 failed, 0 skipped, per TFM** (net8.0 and net10.0) — up from
72 total with 3 skips per TFM on the baseline. The 21 new SEC tests plus the
6 restored historical tests all execute; no skip remains in the Codex suite.

WSL2 Ubuntu (net10.0): **93 passed, 0 failed, 0 skipped**
(log `codex-tests-wsl-ubuntu.log`). This exercises the Linux `stat` identity
path, including S-TARGET-style inode-change detection.

## Negative control (harness vs `eb04cd9`), full hashes

- `baseline.jsonl` SHA-256 `5516411A91220818AD9F98CBEC9F2446FB08F06AA44B361906797A0C321491A2`
- `candidate.jsonl` SHA-256 `351AA3C97F4181F1FE04569FB16E96BB943CA6FCA0922048F4A77B984985B244`
- `comparison.json` SHA-256 `097D2D3C88BDCB02989ECFC89D9B25E3C2C21DABDE16C8A922117FEA9F3BDDAE`
- Ubuntu: `negative-control-wsl-ubuntu.log` SHA-256 `A24D590E8646B10B8488B6D4F6ECFB0DBB48784B71681A7D50354227A0D156AE`

Results table: D-PS04. Summary: baseline spawns in 4/5 substitution classes
and leaks a raw `UnauthorizedAccessException` in the fifth; candidate refuses
5/5 with zero spawns on Windows **and** Ubuntu; admission-time guards match
on both builds (non-vacuity).

## QH-02 harness re-run on candidate

X4 and X6 hypotheses falsified (refused); see D-PS03.

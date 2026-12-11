# D-PI117 — Mutation framework positive and negative control evidence

All controls executed on this machine, 2026-12-09, integration branch head.

## Runner-selection control (tool qualification finding)

- First smoke runs used the default VsTest runner with xUnit v3:
  **0 killed / 47 survived** although the same defect applied manually fails
  tests (below). Root cause class: xUnit v3 + VsTest does not propagate the
  mutant-activation switch to the test host (known issue pattern,
  stryker-net#3920). Recorded as a tool limitation, not a test-quality pass.
- Switching to `"test-runner": "mtp"` (Stryker.NET 5.2.0 MTP runner) fixed it:
  smoke run killed 32/47 mutants. All commission configs therefore use MTP.

## D.5 control matrix

| # | Control | Result | Evidence |
| --- | --- | --- | --- |
| 1 | Correct code passes ordinary tests | pass — 1,313/1,313 (D-PI108) | `integ-full-solution.log` |
| 2 | Deliberate behavioral defect fails a test | pass — patched `parts.Length != 8` → `!= 7` in `HufuExecutionAttachment.Decode`; Hufu suite: **3 failed / 19 passed**, exit 1; restored → 22/22, exit 0 | `witness-manual-1.log`, `witness-manual-0.log` |
| 3 | Generated mutant is detected and reported | pass — M1 smoke (MTP): 32 killed, 15 survived, score 68.09% | `stryker-smoke-mtp.log`, `StrykerOutput/2026-12-09.10-50-*/reports/mutation-report.json` |
| 4 | Weak test arrangement lets a mutant survive | pass — 15 survivors in smoke scope; each classified in D-PI122 | same report |
| 5 | Strengthening the assertion kills the mutant | pass — MW-F7 witness tests (D-PI124) assert the version-prefix and control-character guards; post-remediation smoke re-run killed 38/47 = 80.85% (was 32/47 = 68.09%), specifically killing the previously surviving mutants at `HufuExecutionAttachment.cs:98` (logical) and `:164` (logical + Any→All) | `logs/mutation/stryker-post-smoke.log`, `mutation-report-post-smoke.json` |
| 6 | Failing threshold produces non-zero exit | pass — security-hufu run scored 55.75% < break 85 → **exit code 2** with "below threshold break" | `stryker-security-hufu.log` |
| 7 | Missing/empty/invalid report is not success | pass by policy + observation — a mis-scoped run (mutate filter matching nothing) produced "unable to calculate a mutation score" (NaN) and was **not** counted as qualification; policy: any run with 0 tested mutants or NaN score is invalid evidence, exit codes alone are insufficient (break=0 still exits 0) | `stryker-smoke.log` (first attempts) |

## Experimental-isolation rule

Control 2's patch was applied to the working tree, executed, and **restored in
the same command**; `git status` afterwards showed no modification to
`HufuExecutionAttachment.cs`. Semantic witnesses in Phase F follow the same
isolated-scope rule (D-PI126).

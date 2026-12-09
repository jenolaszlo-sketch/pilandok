# D-PS114 — Phase B negative controls: design

## Purpose

Prove that each F1–F7 finding is a real defect in the admitted SECURITY-01
baseline, not a hypothetical, by executing the control against the historical
commit and observing the bad behaviour. Candidate-only tests cannot show that
the baseline was vulnerable.

## Method

- A detached worktree at the admitted predecessor commit:
  `git worktree add --detach D:\temp\pilandok-sec02\baseline-366fe2d 366fe2d`.
- Baseline HEAD verified as `366fe2d3de54fd617736c5b73855fd4b2d1469f8`.
- A small console harness at
  `tests/Sec02BaselineControls/` with `ProjectReference`s to the baseline Codex
  and Hufu projects (no candidate code is referenced).
- Each control prints machine-readable observations and a one-line
  interpretation, then the harness exits.
- Environment: `SEC02_BASELINE_COMMIT` recorded in the output;
  `TEMP=TMP=D:\temp\pilandok-sec02\tmp`.

## Controls

| ID | Finding | Baseline behaviour under test |
| --- | --- | --- |
| N1 | F1 | A bare name admitted while `PATH` points at shim A, then `PATH` switched to shim B before spawn: which program actually runs? |
| N2 | F1 | Any caller-supplied executable path reaches the spawn seam unmodified |
| N3 | F2 | Real child environment contains ambient secrets (synthetic canary) |
| N4 | F2 | Whether the baseline invocation even has an environment property to filter |
| N5 | F4 | Malformed JSON record parsed as an ignorable `Unknown`, operation still succeeds |
| N5b | F4 | Wrong field type (`{"type":42}`) throws out of the parser |
| N6 | F5 | Non-exit-race kill failure escapes as an unclassified exception, operation still `Running` |
| N7 | F6 | No run-deadline option; a hung child stays `Running` until external cancel |
| N8 | F7 | Workspace mismatch permitted; authority decides a different workspace than announced |
| N9 | F7 | Any correctly shaped attachment resolves, with no delegation/generation binding |

## Honest limits of the harness

- It runs on Windows only and uses synthetic children/paths; it demonstrates
  the class of defect, not every platform variant.
- It references baseline source, not the baseline packages, so it exercises the
  exact admitted code without depending on package availability.
- The harness is disposable and is not part of the candidate test suite; the
  observations are the evidence.
- One initial run stalled because a synthetic pump used an unbounded
  `Task.Delay` that a kill could not release. The harness was corrected to
  release on kill (bounded pumps) and re-run to completion; the abandoned run
  was discarded, not cited.

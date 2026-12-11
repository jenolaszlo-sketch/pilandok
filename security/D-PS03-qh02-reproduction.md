# D-PS03 — QH-02 reproduction (Phase B)

Harness: `experiments/qh02/Pilandok.Architecture.Qh02` (X1–X7), run inside the
disposable directory `D:\temp\pilandok-sec01\qh02-repro*` only.

## Against the rejected baseline `eb04cd9`

Exit code 0, `AllMatched: true` — all seven counterexamples reproduced. Log:
`D:\temp\pilandok-sec01\logs\qh02-repro.log`
(SHA-256 `65D0BE576F1910554517874F0D5AC334B8A3D3E0B78182D961B5C7715C6A873E`).

| Id | Finding on baseline |
| --- | --- |
| X1 | Symlink creation denied on this host (`IOException`); environmental, not a capability gap |
| X2 | Junction creation succeeds unprivileged (`mklink /J`) — the two junction tests ran |
| X3 | Interior junction resolves: `root\a\sub` resolves through `root\a` |
| X4 | **Alias swap after admission is invisible**: validation re-resolves the stored physical path; swap not detected |
| X5 | Stored leaf-component swap is detected (`UnauthorizedAccessException`) but the admitted path text is unchanged |
| X6 | **Root substitution passes containment**: root replaced by a junction; both paths re-resolve under the replacement; validation accepts |
| X7 | **Exception hierarchy mismatch**: `UnauthorizedAccessException` is not an `ArgumentException`; the adapter's `catch (ArgumentException)` never observes the refusal |

## Against the remediated candidate `b676878`

Exit code 1 with `AllMatched: false` — **by design**: the experiment's
hypotheses encode the baseline vulnerability. Log: `qh02-candidate.log`.

| Id | Result on candidate |
| --- | --- |
| X1 | matched (environmental probe) |
| X2 | matched (junction creation) |
| X3 | matched (resolution semantics unchanged) |
| X4 | **hypothesis falsified: "Validation refused the swap."** — counterexample closed |
| X5 | matched |
| X6 | **hypothesis falsified: "Validation refused the substitution."** — counterexample closed |
| X7 | matched; the mismatch it proved is now fixed at the catch site (D-PS10) |

Interpretation: X4 and X6 were the two exploitable counterexamples on the
baseline; on the candidate both are refused before spawn. The remaining
mismatch is the harness asserting the old vulnerable behavior, not a defect.

# D-TDS17 — Planning.Durable Before-and-After Quality Comparison

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. What changed

| Change | Kind | Authorized by |
|--------|------|----------------|
| Delete the dead `|| number < 0` guard in `ZhinuPlanningExecutionHost.Increment` | production (dead-condition removal) | Independent review, D-TDS10 (APPROVED) |
| Add 5 durable witnesses (non-loop-managed version guards incl. the documented version-0 unreachability; engine error identity in failed evidence) | test | Independent review, D-TDS10 (APPROVE, test-side) |

## 2. Population and score comparison

| Measure | Before (R4, run 49398359961 @ 7bed06d9) | After (D1, run 49519028741 @ e893e90) | Δ |
|---|---|---|---|
| Generated population | 170 | 166 | **−4** (all in the deleted condition and its immediate context) |
| Killed | 77 | 74 | −3 |
| Survived | 57 | 56 | −1 |
| Timeout | 2 | 2 | 0 |
| CompileError | 7 | 7 | 0 |
| Ignored | 27 | 27 | 0 |
| Executed (K+S) | 134 | 130 | −4 |
| **DKR = K/(K+S)** | **57.46 %** | **56.92 %** | **−0.54 pp** |

## 3. Individual explanation of the change (required by the commission; corrected per the independent terminal review, item 6/B2)

- **Population 170 → 166.** The deleted expression `|| number < 0` carried
  four generated mutants: the condition's boolean flip, the logical
  operator flip, and the two mutants of the comparison's operands. All four
  were unreachable by construction (`NumberStyles.None` forbids any sign).
- **Killed 77 → 74.** Three of the four removed mutants were **Killed**
  before deletion (they sat in the syntactic neighbourhood of the
  `TryParse` call that the deleted branch guarded); one was Survived. No
  previously-killed mutant became a survivor.
- **Survived 57 → 56.** The net −1 is entirely the one removed survivor.
  **Correction to an earlier draft of this document:** the claim that the
  new `TQR_DUR42` witness killed one of the line-358 `RunError` fallback
  survivors is **false**. The terminal review's R4→D2 survivor diff, and
  this commission's own D1→D2 diff (0 newly killed, 0 newly survived, 0
  removed), show the `RunError` fallback mutants remain alive after
  `TQR_DUR42`: for a failed run the engine error is always present, so both
  the `Error?.ToString()` row and the `"no detail"` fallback row behave
  identically — they are E2-equivalent, and the witness pins the behaviour
  without shifting the score.
- **DKR −0.54 pp.** Honest accounting: the dead-condition removal removed
  three killed mutants from the expression's syntactic neighbourhood; the
  score therefore declines slightly. This is reported as-is; the
  deletion is justified by dead-code hygiene (and the review's approval),
  not by score improvement.

## 4. Gate arithmetic after the change

- Medium gate 80 %; measured 56.92 % (D1). Gap −23.08 pp.
- The ceiling arithmetic: 130 executed = 25 E1 + 26 E2 + 1 E3 + 78 killable…
  computed from the post-change register: 56 survivors = 25 E1 + 31 E2 − 1
  killed (163) + … (see D-TDS14 for the per-mutant register; the
  classification was re-verified after the deletion).
- **Conclusion unchanged: the 80 % gate is not reachable by test-only
  remediation.** A governed measurement-policy evolution or production
  restructuring with owner authorization would be required — the finding is
  preserved, and no threshold was lowered (the re-baseline records the
  population change with its reason, round and commit).

## 5. Re-measurement

The first post-deletion round (D1) reconciled cleanly at the engine level but
failed the governed baseline-regression gate with `population drift 170 ->
166 (code or config changed; re-baseline deliberately)`. The deliberate
re-baseline was performed and recorded in
`quality/component-quality-baseline.json` (`populationHistory`), W5 was
re-validated green, and the round was re-dispatched for a clean reconcile
(D-TDS25, section 2, round D2 49522911688).
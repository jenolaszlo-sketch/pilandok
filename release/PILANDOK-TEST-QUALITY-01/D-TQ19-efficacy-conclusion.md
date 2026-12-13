# D-TQ19 — Behavioural efficacy conclusion (Phase H, G-TQ07)

**Date:** 2026-12-13 (UTC)

## 1. Does the added assurance actually detect the defect class it targets?

The question is not "did the score rise" but "would a regression of this class now fail". For the Authorization component the answer is demonstrated, not asserted, by three observations:

1. **Before/after on the same population.** 162 mutants in every round; 29 Survivors became Killed; none regressed; CE and Ignored are byte-identical. A denominator change cannot explain the result (D-TQ17 §2).
2. **Negative controls** (NC-01…NC-12, D-TQ14 §3) deliberately inject the defect the witness is supposed to catch (a removed case-sensitivity check, a removed refusal, a reason code replaced by its default, a message replaced by its default) and verify the test fails. A test that cannot fail is not evidence.
3. **Cross-framework, cross-OS execution.** The 26 new tests pass on net8.0 and net10.0 locally and on the hosted Windows CI cell; the mutation kills are not a Linux-only artefact.

## 2. Was any implementation defect found?

Yes — in the test suite, not the product. The only first-run failures were our own two mis-aimed tests, and both were *corrected against the contract* rather than by weakening the assertion (D-TQ15). No production behaviour required change; no public contract was modified (D-TQ21 records the API surface comparison).

This is an important, non-trivial result: the Authorization implementation's fail-closed behaviour was already correct; what was missing was the evidence that it is correct and stays correct. That is precisely the gap a mutation qualification is supposed to expose.

## 3. Threshold attainment

| Tier component | Threshold | Baseline | Final | Status |
|---|---:|---:|---:|---|
| Codex | 90 % | 58.59 % | 58.59 % (not re-measured; no tests added) | **NOT MET** |
| Authorization | 90 % | 64.60 % | **90.27 %** | **MET** |

The commission's overall quality objective ("Critical ≥ 90 %") is therefore **NOT met at portfolio level**, because Codex remains at 58.59 %. Reporting the Authorization success without that sentence would be a false claim about the repository. The disposition (D-TQ29) reflects this.

## 4. Where the method itself succeeded

- The measurement was reproducible: four independent campaigns produced the same population and a monotone kill curve from test additions alone.
- The engine's equivalence classes were verified rather than assumed (`Guid.ToString("")`), which avoided both false credit and wasted effort.
- The verifier caught an invalid campaign (`full`, 9 385 generated / 0 executed) before it could be reported — the control that the predecessor evidence lacked (D-TQ03 F10/F11).
- The witness set is maintenance-shaped: it asserts tokens and refusals that host operators consume, so it survives refactoring of the implementation.

## 5. Where the method did **not** reach

Codex's two S1 clusters (admission substitution, environment allowlist) and the Planning clusters are *identified and specified* but not remediated. The commission does not claim them as done; D-TQ13's witness backlog is the hand-off, and D-TQ25 states the residual risk in production terms.

## Verdict

G-TQ07 efficacy: **PASS for the remediated component; FAIL at portfolio level for the commissioned Critical threshold.** The next commission's success criterion is measurable without re-deriving anything: kill W-13-01/W-13-02 (Codex S1) and re-measure the same population.

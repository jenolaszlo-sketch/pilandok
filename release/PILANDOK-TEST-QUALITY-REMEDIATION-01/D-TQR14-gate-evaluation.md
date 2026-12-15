# D-TQR14 — Gate Evaluation

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Tier gates (unchanged from the admitted baseline, D-TQR03): Critical ≥ 90 %,
High ≥ 85 %, Medium ≥ 80 % DKR. Numbers from D-TQR12.

## 1. Per-component verdicts

| Component | Tier | Gate | Final DKR | Verdict | Margin |
|-----------|------|------|-----------|---------|--------|
| Execution | High | 85 % | 100 % | **PASS** | +15.00 pp |
| Execution.Abstractions | High | 85 % | 100 % | **PASS** | +15.00 pp |
| Execution.Authorization | High | 85 % | 90.27 % | **PASS** | +5.27 pp |
| Planning | High | 85 % | 85.41 % | **PASS** | +0.41 pp |
| Planning.AI | Medium | 80 % | 83.61 % | **PASS** | +3.61 pp |
| Planning.Durable | Medium | 80 % | 57.46 % | **FAIL** | −22.54 pp |
| Execution.Codex | Critical | 90 % | 73.76 % (conservative of three samples: 79.68 %, 74.37 %, 73.76 %) | **FAIL** | −16.24 pp conservative |

## 2. Portfolio verdict

**5 of 7 components meet their gates; 2 do not.** The commission's objective
of 7/7 is therefore **not met**, and this is reported rather than worked
around: no threshold was lowered, no tier reclassified, no survivor excluded.

## 3. Why the two failures cannot be closed test-only

- **Planning.Durable**: fully classified per mutant (D-TQR09 §3a). Of 134
  mutants, 25 are context-equivalent `ConfigureAwait` flips, 31 are
  unreachable through the public contract or the real collaborators, and 1 is
  boundary-equivalent. Killable remainder: **0**. Ceiling 57.46 % = measured.
  Closing the gap requires production restructuring of unreachable guards or
  removal of `ConfigureAwait` arguments — both need owner authorization.
- **Execution.Codex**: 177 survivors at R8, dominated by the same equivalence
  classes (the `response is null` adapter paths the Baize streaming extension
  cannot produce, engine-first failure branches, boundary-equivalent summary
  fragments) plus a killable remnant that was still being worked. The gate
  needs ≥ 121 further kills against that remnant.

## 4. Non-regression statement

No component measured below its admitted baseline at any round:
Codex 58.59 → 79.68, Planning 44.18 → 85.41, Planning.AI 38.77 → 83.61,
Durable 29.85 → 57.46, Authorization 90.27 preserved, Execution and
Abstractions preserved at 100 %.
# D05 — Independently Reconciled Mutation Results

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Produced by the qualified tool (D04) from the raw engine reports, **not** by
reusing any predecessor calculation.

## 1. Reported figures vs independently reconciled figures

| Metric | Reported Linux | **Reconciled Linux** | Reported Windows | **Reconciled Windows** |
|---|---:|---:|---:|---:|
| Total mutants | 1353 | **1353** ✓ | 1353 | **1353** ✓ |
| Killed | 641 | **641** ✓ | 706 | **706** ✓ |
| Survived | 230 | **230** ✓ | 174 | **174** ✓ |
| Timeout | 30 | **30** ✓ | 21 | **21** ✓ |
| Ignored | 209 | **209** ✓ | 209 | **209** ✓ |
| CompileError | 243 | **243** ✓ | 243 | **243** ✓ |
| RuntimeError | 0 | **0** ✓ | 0 | **0** ✓ |
| NoCoverage | 0 | **0** ✓ | 0 | **0** ✓ |
| Executed | 871 | **871** ✓ | 880 | **880** ✓ |
| Governing DKR | 73.59 % | **73.59 %** ✓ | 80.23 % | **80.23 %** ✓ |
| Engine framework score | 74.47 % | **74.47 %** ✓ | 80.69 % | **80.69 %** ✓ |

**Every reported figure reproduces exactly from the raw per-mutant records.**

## 2. Independent consistency checks

| Check | Linux | Windows |
|-------|-------|---------|
| Status sum equals parsed count (1353) | ✓ | ✓ |
| Per-file sums equal campaign totals | ✓ | ✓ |
| Duplicate identities | 0 | 0 |
| Unrecognised statuses | 0 | 0 |
| Unknown/missing components | 0 / 0 | 0 / 0 |
| Engine's own raw score reproduced from my recount | **74.47 %** | **80.69 %** |
| Manifest SHA-256 binds the report | ✓ (engine manifest) | ✗ **no engine manifest exists** |

The engine-score cross-check is a *consistency* check on the arithmetic, not
proof of any classification — see §5.

## 3. Gate arithmetic — the reported deficits of 143 and 86

| | Linux | Windows |
|---|---:|---:|
| Executed denominator | 871 | 880 |
| Kills required at 90 % | `ceil(871 × 0.90)` = **784** | `ceil(880 × 0.90)` = **792** |
| Kills achieved | 641 | 706 |
| **Deficit** | **143** ✓ | **86** ✓ |
| Margin below gate | −16.41 pp | −9.77 pp |
| Gate met? | **No** | **No** |

Both reported deficits are **correct**.

## 4. Per-file reconciliation (recomputed)

| File | Linux K/S | Windows K/S | Δ Killed |
|------|-----------|-------------|---:|
| CodexEnvironmentPolicy.cs | 18 / 26 | 44 / 0 | +26 |
| CodexExecAdapter.cs | 287 / 98 | 334 / 60 | +47 |
| CodexExecOptions.cs | 51 / 3 | 51 / 3 | 0 |
| CodexJsonlEvent.cs | 48 / 5 | 48 / 5 | 0 |
| CodexProcess.cs | 83 / 23 | 81 / 24 | −2 |
| ExecutableAdmission.cs | 49 / 15 | 49 / 15 | 0 |
| WorkspaceAdmission.cs | 36 / 17 | 26 / 27 | −10 |
| WorkspaceIdentity.cs | 12 / 14 | 7 / 19 | −5 |
| WorkspacePathResolution.cs | 57 / 29 | 66 / 21 | +9 |
| **Total** | **641 / 230** | **706 / 174** | **+65** |

Net +65 = 706 − 641 ✓. These net deltas **agree** with the predecessor's D-CDC11.

## 5. What agreement with the engine score does and does not prove

It proves my **arithmetic** is correct — I read the same per-mutant records and
reproduce the engine's own totals.

It does **not** prove that:

- the engine's classification of each mutant is correct;
- the mutants are semantically what their names suggest;
- a "Killed" mutant was killed by a *meaningful* behavioural witness rather than
  by a crash, a timeout or a coincidental assertion;
- a "Survived" mutant is or is not equivalent.

Those questions are adjudicated in D08 and D09 on evidence, not inferred from
the score.
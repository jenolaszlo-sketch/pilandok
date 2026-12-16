# D-TDS24 — Seven-Component Requalification Record

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

The commission required all seven components requalified against their
governing tier gates. This document records the final state, per component,
with the substitute evidence for every requirement the mutation score alone
does not cover.

## 1. Gate authority

Tiers and thresholds come from `quality/component-quality-baseline.json`
(machine-readable, authoritative): critical 90 %, high 85 %, medium 80 %.
Authorization is **critical / 90 %** — the predecessor's narrative tables
labelled it High/85 %, a reporting defect reconciled in D-TDS03 (finding C-1).
The stricter 90 % was retained and applied. No gate, tier, threshold or the DKR
definition was changed by this commission (`Test-QualityBaseline.ps1` is
unchanged and still fails on population drift).

## 2. Component record

| Component | Tier | Gate | DKR (terminal run) | Verdict | Basis |
|-----------|------|------|--------------------|---------|-------|
| Pilandok.Execution | high | 85 | 100.00 % (2 891 / 2 891) | **PASS** | F1 Linux 49533562432 |
| Pilandok.Execution.Abstractions | high | 85 | 100.00 % (1 744 / 1 744) | **PASS** | F1 Linux 49533562432 |
| Pilandok.Execution.Authorization | critical | 90 | 90.27 % (102 / 113) | **PASS** (+0.27 pp — tightest in the portfolio) | F1 Linux 49533562432 |
| Pilandok.Planning | high | 85 | 85.41 % (937 / 1 097) | **PASS** (+0.41 pp) | F1 Linux 49533562432 |
| Pilandok.Planning.AI | medium | 80 | 83.61 % (352 / 421) | **PASS** (+3.61 pp) | F1 Linux 49533562432 |
| Pilandok.Planning.Durable | medium | 80 | 56.92 % (74 / 130) | **FAIL** (−23.08 pp) | F1 Linux 49533562432 |
| Pilandok.Execution.Codex | critical | 90 | 73.25 % (638 / 871) | **FAIL** (−16.75 pp) | F1 Linux 49533562432 |

## 3. Beyond the score

| Component | Ordinary tests | ApiCompat | Consumer | Negative controls |
|-----------|----------------|-----------|----------|-------------------|
| Execution | 467 + 467 green (net8.0/net10.0) | 14/14 | exercised | NC-T01..T05 target the Codex/Planning path |
| Execution.Abstractions | 467 green (net8.0) | 14/14 | exercised | — |
| Execution.Authorization | 55 + 55 green | 14/14 | transitively consumed | — |
| Execution.Codex | 277 + 277 green; determinism spread 0.50 pp like-for-like (0.96 pp across four software states, D-TDS22 §5) | 14/14 | exercised | NC-T01/T02/T03/T08 |
| Planning | 221 + 221 green | 14/14 | exercised | NC-T04 |
| Planning.AI | 152 green | 14/14 | transitively consumed | — |
| Planning.Durable | 53 + 53 green | 14/14 | transitively consumed | NC-T05 (+ NC-T06 population gate) |

## 4. The two failing components

### 4.1 Execution.Codex (critical, 90 %, measured 73.25 %)

The gap is a coverage gap, not a measurement gap: identical source across the
post-remediation samples moved 73.25-74.21 %. Of 233 survivors in the terminal
run, **23 are `ConfigureAwait(false)` to `true` boolean flips** (18 in
`CodexExecAdapter.cs`, 5 in `CodexProcess.cs`) that legitimate tests cannot
distinguish - the library-convention equivalence class the independent review
retained (D-TDS08, D-TDS15). The remaining ~210 survivors are genuine work
concentrated in the timer/deadline witnesses, launch fences, cancellation
message variants and the `CodexProcess` construction guards; D-TDS18 lists the
top clusters. Closing the gap needs 146 further kills (638 to 784 of 871 executed; 784 / 871 = 90.01 %), which is a continuation commission, not a threshold decision.

### 4.2 Planning.Durable (medium, 80 %, measured 56.92 %)

The ceiling is structural and independently verified with live probes (D-TDS10,
D-TDS14, D-TDS15, D-TDS16) and is fully reconciled in D-TDS14 section 5:
25 ConfigureAwait E1 survivors, 30 E2 unreachable guards retained fail-closed
(the register carries 31 pre-deletion rows; one was the deleted line-273
boundary mutant), and 1 E3 boundary-equivalent expression. The dead condition
was deleted with the review's approval.

The worst-case achievable score after every legitimate kill, on the
post-deletion population, is (130 - 25 - 25 - 1) / 130 = **60.77 %**, still
short of the gate. On the pre-deletion population the same reasoning gives
(134 - 25 - 26 - 1) / 134 = 61.19 %; the two figures differ only in population
identity, and D-TDS14 section 5.4 states both. An earlier draft of this
document reported 60.00 %, which incorrectly combined the post-deletion
denominator with the pre-deletion retained-E2 count; the corrected
post-deletion figure is 60.77 % and the conclusion is unchanged.

The only routes to 80 % are production restructuring the review rejected as
deadlock regression or defensive-deletion harm (D-TDS09), a
measurement-policy evolution (D-TDS29), or an explicit owner tier decision.
No threshold change is proposed here.
here.

## 5. Disposition

**5 of 7 at gate; 2 below gate with the shortfall quantified and the cause
classified.** The commission's own objective (requalify all seven) is
therefore **not met**, and that is reported as the outcome rather than managed
away. The owner decision is recorded in D-TDS34.

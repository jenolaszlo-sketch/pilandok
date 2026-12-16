# D-TDS32 — Residual Risk and Owner-Decision Register

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Residual quality gaps

| # | Gap | Quantified position | Owner decision required |
|---|-----|---------------------|-------------------------|
| # | Gap | Quantified position | Owner decision required |
|---|-----|---------------------|-------------------------|
| R-1 | Execution.Codex below the Critical 90 % gate | terminal full-run 73.25 % (638/871; samples 74.21/73.85/73.71/73.25); gap -16.75 pp; 146 further kills needed to reach 784/871 = 90.01 %; of the 233 survivors, 23 are the ConfigureAwait E1 equivalence class that legitimate tests cannot kill, leaving ~210 in genuine remediation work across the adapter's timer/deadline witnesses, launch fences, cancellation message variants, `CodexProcess` construction guards and the workspace case-probe edges | Authorize a continuation commission for the killable remnant, or accept the gap explicitly. No threshold change is proposed. |
| R-2 | Planning.Durable below the Medium 80 % gate | 56.92 % (74/130) on the post-deletion population of 166 (130 executed, 36 excluded); 56 survivors = 25 E1 + 30 E2 + 1 E3, **0 unclassified**; of the 30 E2, 5 are killable by an admission-failure fixture alone (remediation item E-DUR-A) with no production change; 51 remain structurally constrained. Best achievable ceiling (130 - 25 - 25 - 1)/130 = **60.77 %**, reconciled in D-TDS14 section 5 | Authorize production restructuring of unreachable guards (the review found none warranted), a governed measurement-policy evolution (D-TDS29), or an explicit tier decision. |
| R-3 | Real-process throughput witness inside the mutation suite | residual 0.50 pp spread across Q2/Q3/Q4 at a fixed test state (0.96 pp across four states including the terminal full run) | Accept, or authorize a demonstrated-equivalence exclusion / seam re-platforming (options in D-TDS19 section 4) |
| R-4 | Hosted Windows mutation qualification not established | ordinary-test gate passed (run 49661890042, `windows-latest`); the mutation campaign was terminated after ~6 h without a conclusion, so no Windows DKR exists and cross-platform mutation variance is **unbounded by measurement**. Not re-dispatched: re-dispatch is permitted for gate flakes, not for measurement that was never produced | Accept the Linux cell as the single authoritative qualification, or authorize a longer job timeout / larger-budget runner in a tooling change (out of this commission's scope) |

## 2. Residual measurement risks

| # | Risk | Mitigation |
|---|------|------------|
| M-1 | `coverage-analysis: off` conflates executed/not-executed survivors | recorded; upstream proposal D-TDS29; unreachability claims verified by live probe |
| M-2 | One predecessor report row was internally inconsistent (durable 162/163) | corrected at the terminal review; the R4-to-D2 diff keyed on file/mutator/replacement is now the authoritative account (4 removed, 0 added, 0 changed; 3 killed, 1 survived) |
| M-3 | Re-baselined durable population could be misread as score management | `populationHistory` in the machine-readable baseline records reason, round, commit; D-TRS17 documents the per-mutant deltas |

## 3. Explicitly NOT proposed

- No threshold reduction, no tier reclassification, no mutant exclusion, no
  operator disabling, no assertion weakening, no publication/merge/activation.
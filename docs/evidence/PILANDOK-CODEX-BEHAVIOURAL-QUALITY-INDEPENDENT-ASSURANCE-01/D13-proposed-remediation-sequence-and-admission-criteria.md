# D13 — Proposed Remediation Sequence and Admission Criteria

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

**This commission does not recommend a forecast survivor conversion rate or a
projected mutation score.** No such figure is offered, and none is derivable from
the evidence now on record: the survivor population is itself partly
mis-classified (F-05, F-06), and neither platform has a second campaign.

## 1. Admission principle

Remediation is admissible only when the thing being remediated is *known to be
real*. On present evidence, several remediation targets are sizeable but their
classification is defective, so implementing them first would spend effort
against an unknown. The sequence below therefore begins by **repairing the
measurement**, and only then changes tests.

## 2. Proposed sequence

| # | Action | Closes | Admission criterion | Evidence basis |
|---|--------|--------|---------------------|----------------|
| 1 | Add `if: always()` to the reconciliation and baseline-regression steps | F-02 | the workflow diff is reviewed and a deliberately failing campaign still reconciles | D10 §5 |
| 2 | Replace `Start-Process -Wait` in `Invoke-Engine` with bounded polling or direct invocation; add step timeout and process-tree dump on hang | F-03, F-04 | a Windows campaign reaches reconciliation | D10 §§3, 6 |
| 3 | Capture `dotnet --version` and per-test outcome manifests in both campaigns | F-08, F-09, F-12 | both recorded on both platforms | D06 §5, D02 §5 |
| 4 | Issue erratum IA-E1 superseding CDC errata E-3 | F-10 | erratum committed; originals untouched | D11 §4, D12 |
| 5 | Complete the per-mutant ConfigureAwait adjudication — decide, per mutant, whether `ConfigureAwait(false)`→`(true)` is distinguishable on the test path | F-05 | every one of the 17 open mutants carries a defensible equivalence argument or is reclassified as a gap | D09 §5 |
| 6 | Add a cross-platform environment-policy witness asserting **both** arrays unconditionally | F-06 | the witness fails under the existing rehearsal (`"SystemRoot"` → `""`) on **both** platforms | D08 §1.2 — the defect is already known detectable |
| 7 | Complete the 30-run-per-platform determinism series | F-11 | 30 runs recorded per platform | D01 §5 |
| 8 | Re-run a paired like-for-like campaign on both platforms **after** 1–3, with engine manifests and reconciliation | F-01, F-08 | two campaigns per platform, all reconciled | D02 §4 |
| 9 | Complete the K-6/K-11 triage and the remaining survivor classification | F-05 | register re-derived and reproducible from raw reports | D09, D08 |
| 10 | Commission the independent review | F-13 | reviewer record exists with findings | D11 §3, D14 |
| 11 | **Only then** implement behavioural witnesses for the mutation survivors that survive 5–6 and 9 | — | per batch: kill-verified by defect injection with hash-verified restore, as the predecessor's batch 2 was | — |

## 3. Explicitly not admitted

| Action | Why not |
|--------|---------|
| Changing thresholds, tiers, the metric definition, or the stryker config | prohibited by the commission and unnecessary — the gate is a measurement, not the defect |
| Excluding, disabling or filtering any mutant | the correct response to an equivalence class is to *adjudicate* it, not to remove it |
| Changing production code to make the platforms symmetric | the Windows-unreachable mutants are a Windows gap; symmetrising would destroy existing Linux coverage (D08 §5) |
| Forecasting a DKR or a conversion rate | no empirical support exists (D13 §0) |
| Claiming qualification on the Windows number | F-01 |

## 4. Minimum viable admission gate for any future Codex qualification claim

A Codex DKR may be offered to an owner only when **all** hold:

1. an engine-issued manifest binds report, commit, tool, SDK and OS;
2. the workflow's independent reconciliation ran and passed strictly
   (`unknown=0`, `missing=0`);
3. at least two like-for-like campaigns per platform exist, with gross and net
   deltas reported;
4. per-test outcome manifests exist for both platforms;
5. every survivor classified as equivalent carries an individual-mutant argument;
6. an independent reviewer's record exists with findings resolved or explicitly
   accepted.
# D-TDS03 — Component Tier and Threshold Authority Matrix

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Authoritative thresholds

Source: `quality/component-quality-baseline.json` (admitted, machine-readable,
validated on every push by `mutation/Test-QualityBaseline.ps1` as verifier
witness W5):

| Consequence tier | Threshold |
|---|---|
| critical | 90 |
| high | 85 |
| medium | 80 |

## 2. Component-to-tier-to-threshold matrix (verified)

| Component | Mode | **Tier (authoritative)** | **Threshold** | Tier rationale (D-TQ06) | Baseline DKR | Baseline status |
|---|---|---|---|---|---:|---|
| Pilandok.Execution.Codex | security-codex | **critical** | **90** | Spawns external processes with credential-adjacent environment; containment/identity decisions determine unprompted execution | 58.59 | below |
| Pilandok.Execution.Authorization | security-authorization | **critical** | **90** | Fail-closed trust decisions; an inversion authorizes starts authority refused | 90.27 | meets |
| Pilandok.Execution | project-execution | high | 85 | Delegation orchestration correctness | 100 | meets |
| Pilandok.Execution.Abstractions | project-execution-abstractions | high | 85 | Cross-component contract surfaces | 100 | meets |
| Pilandok.Planning | project-planning | high | 85 | Plan/patch/preservation correctness | 44.18 | below |
| Pilandok.Planning.AI | project-planning-ai | medium | 80 | Model-facing proposal classification | 38.77 | below |
| Pilandok.Planning.Durable | project-planning-durable | medium | 80 | Durable execution/recovery correctness | 29.85 | below |

## 3. The Authorization threshold discrepancy — resolved

**Finding: reporting defect in the predecessor remediation deliverables.**

Authority chain, in order:

1. `quality/component-quality-baseline.json` (A-4):
   `Pilandok.Execution.Authorization` → `tier: "critical"`, and
   `consequenceTiers.critical = 90`. This is the machine-enforced authority:
   `mutation/Test-QualityBaseline.ps1` validates tier/threshold consistency on
   every push (W5), and the campaign step additionally runs
   `Test-QualityBaseline.ps1 -CampaignRoot` so a campaign cannot drift it.
2. D-TQ06 (A-5): Authorization is listed **Critical** with the fail-closed
   rationale.
3. D-TQ29 (original terminal disposition): "the commission's own quality
   objective ('Critical components at >= 90 % DKR') is met for 1 of 2 Critical
   components" — Authorization was counted Critical at 90 % when it was
   remediated from 64.60 % to 90.27 %.
4. D-TQR03 (predecessor remediation, admitted baseline restatement):
   "critical, ≥ 90 %" — correct.
5. **D-TQR14, D-TQR20, D-TQR23 and D-TQR24 (predecessor remediation
   deliverables, tables): "High, 85 %" — incorrect.**

Classification of the discrepancy per the commission's enumerated options:

- **Not** a reporting defect in the *baseline* (the baseline is correct).
- **Not** a tier classification change (no authority changed the tier).
- **Not** an authorized policy amendment (none exists).
- **Not** an unauthorized threshold reduction in measurement (all campaigns
  were measured against the same DKR definition; the 90.27 % result was
  obtained and preserved).
- It **is** a reporting defect: the predecessor remediation's narrative tables
  misclassified Authorization from critical/90 % to high/85 %. The stricter
  90 % requirement is therefore retained (as instructed pending
  reconciliation, and now reconciled).

**Consequence for this commission:** Authorization's governing gate is
**critical 90 %**, and its measured 90.27 % clears it by **0.27 pp**. This is
the tightest margin in the portfolio: any population change from this
commission's test additions must be watched for regression below 90 %.

## 3a. Verdicts under the authoritative matrix

| Component | Tier | Gate | Predecessor final DKR | Verdict under authority |
|---|---|---|---:|---|
| Execution.Codex | critical | 90 | 73.76 conservative / 79.68 best | **fail** |
| Authorization | critical | 90 | 90.27 | **pass (+0.27 pp)** |
| Execution | high | 85 | 100 | pass |
| Abstractions | high | 85 | 100 | pass |
| Planning | high | 85 | 85.41 | pass (+0.41 pp) |
| Planning.AI | medium | 80 | 83.61 | pass |
| Planning.Durable | medium | 80 | 57.46 | **fail** |
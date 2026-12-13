# D-TQ29 - Terminal disposition (Phase L)

**Date:** 2026-12-13 (UTC) · **Exactly one terminal disposition is assigned: C**

## 1. Scale used (house convention, restated so the letter is unambiguous)

- **A** - all commissioned objectives met, evidence complete, nothing open.
- **B** - objectives met for the critical scope with residual debt explicitly registered and accepted.
- **C** - objectives **partially** met: the measurement, governance and preservation axes are complete and sound, the quality thresholds are not, and a concrete, specified remediation path exists. No regression against the published baseline.
- **D** - evidence invalid, or a regression against the published baseline, or objectives failed without a path.

## 2. Sub-dispositions (one per axis)

| Axis | Sub-disposition | Basis |
|---|---|---|
| Historical reconciliation | **A** | 9 native reports + CSVs + logs independently reconciled; 14 inconsistencies flagged and arithmetic-confirmed; nothing trusted from predecessors (D-TQ03/D-TQ04/D-TQ11) |
| Native execution | **A** | 7 component campaigns + rejected `full`, bound to commits/manifests/fingerprints, 0 unknown statuses, 0 missing, population identities verified, raw artifacts preserved (D-TQ10/D-TQ11) |
| Behavioural effectiveness | **C** | Authorization remediated 64.60 -> 90.27 % with 26 witnesses, 14/14 negative controls, 4-round reproducible series; **Codex 58.59 % and Planning 29.85-44.18 % remain below their gates**; portfolio Critical objective NOT met (D-TQ14, D-TQ17-D-TQ19) |
| Implementation correctness | **B** | zero production changes needed; 3 test-side defects found and corrected against the contract; two S1 weaknesses in Codex found, registered and left open with witness specs (D-TQ13, D-TQ15) |
| Cross-platform | **A-** | 4 cells genuinely qualified (runtimes recorded, 1 393 executions/cell, packages on both cells); mutation campaigns Linux-only with the Windows attempt documented honestly (D-TQ20) |
| Contract preservation | **A** | ApiCompat 14/14 vs published preview.7, identity checker PASS, no src diff, feed and main untouched, consumer smoke green (D-TQ21) |
| Continuous governance | **A** | tiered CI, W1-W5, NC-01..NC-14, machine-readable baseline with regression gate, self-tested gate, Penghou-admissible contract (D-TQ22) |
| Operational closure | **A** | registration, budget respected, no extra workspace, no destructive ops, evidence sealed + mirrored + manifest-extended, remote verified, receipt written (D-TQ24, D-TQ28, closure receipt) |

## 3. Terminal disposition: **C**

Rationale: the commission's own quality objective ("Critical components at >= 90 % DKR") is met for 1 of 2 Critical components and **not** met at portfolio level; 5 of 7 components are below their tier gates; two security-relevant Codex behaviours are unasserted. Everything else - measurement integrity, reconciliation, preservation, governance, cross-platform build/test/pack, packaging - is complete and verified. There is no regression against the published release (identical API, all tests green, nothing published or merged), and the remediation path is specified to the test level (W-13-01..W-13-09). That is precisely the definition of **C** above. Assigning B would misrepresent the unmet thresholds as accepted debt; assigning A would be false; D does not apply because the evidence is valid and there is no regression.

**What C authorises:** the candidate branch stays as the evidence + governance carrier; `main` remains canonical at `9a628c9`; the published `0.1.0-preview.7` remains the public contract; a successor commission may start from W-13-01..W-13-09 without re-deriving anything.
**What C does not authorise:** publication, release creation, workflow activation, merge to main, or any claim that the mutation thresholds are met.

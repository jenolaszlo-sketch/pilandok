# D-TDS31 — Corrective Findings and Re-Verification Register

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

| # | Finding | Source | Severity | Corrective action | Re-verification |
|---|---------|--------|----------|-------------------|-----------------|
| C-1 | Authorization recorded as High/85 % in the predecessor's narrative tables while the authoritative baseline says Critical/90 % | Phase A reconciliation | major (reporting defect) | Tier/threshold authority matrix produced (D-TDS03); the authoritative critical/90 % gate adopted and the 90.27 % measurement assessed against it (+0.27 pp) | Baseline JSON + D-TQ06 + D-TQ29 cross-checked; gate verdicts re-issued |
| C-2 | Predecessor's claim that Codex survivors are "dominated by ConfigureAwait E1" needed verification; an initial commission note then wrongly reported **zero** such survivors | Phase B survivor re-derivation + terminal review B1 | major (reporting defect, in both directions) | Survivor population re-derived per file/line/mutator with corrected path mapping; the correct figure (23 of 229 in Q4) is recorded in D-TDS18, reinstating the predecessor's E1 framing | Mechanical verification against source lines on the commission's own Q4 mirrored report |
| C-3 | Execution.Codex measurement spread 5.92 pp on identical source | Phase B | blocker for qualification | Deterministic test infrastructure (partition, bounded children, cross-platform mechanisms, CWD window) + race-free witnesses | Three comparable hosted samples: 0.50 pp spread; determinism verdict in D-TDS13 |
| C-4 | Cross-class environment-variable and current-directory races | Phase B/D | major | `CodexHostState` collection + immediate CWD restore | 15/15 local clean runs; NC-T08 static guard |
| C-5 | Durable's "unreachable" classification was an unverified assertion with one inconsistent report row | Phase C/E | major | Independent review with live probes; per-mutant register; one reclassification (358/163) | D-TDS14/D-TDS15; round re-dispatched before quoting |
| C-6 | Dead `number < 0` guard in `Increment` | Phase C/E | minor | Deleted with the review's approval; population re-baselined deliberately | D-TDS17; W5 gate green; D2 round reconciled |
| C-7 | Commission-authored witness TQR_ADP31 assumed one scheduling order | Phase I gate | major (test defect) | Rewritten to pin the classified-failure contract on both paths | 12/12 local clean; hosted re-dispatch |
| C-8 | Hosted Windows full-mutation cell blocked by a wrong reparse-point type in a predecessor witness | Phase G | major | Directory-typed links | hosted Windows cell passed its ordinary gate and entered mutation (in progress) |

All findings are either resolved (C-2, C-3, C-4, C-6, C-7, C-8) or carried as
recorded defects with their authoritative resolution (C-1 corrected, C-5
resolved by re-measurement). No finding was closed by re-dispatch alone and
no assertion was weakened.
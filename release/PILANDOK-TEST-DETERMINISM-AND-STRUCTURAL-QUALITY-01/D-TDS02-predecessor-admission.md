# D-TQR-style admission record — D-TDS02 — Predecessor Admission and Evidence Reconciliation

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Reconstruction

| Claim | Verification method | Result |
|---|---|---|
| Candidate `ceddaf3` on `commission/pilandok-test-quality-remediation-01` | `git rev-parse HEAD` + `git ls-remote` | **verified** (local HEAD == remote ref == ceddaf3) |
| Canonical main `9a628c9` | `git ls-remote origin refs/heads/main` | **verified** |
| Tag `v0.1.0-preview.7` | `git ls-remote origin refs/tags/v0.1.0-preview.7` → 74274c92; peels to 716ddd3 | **verified** |
| Evidence tree `release/PILANDOK-TEST-QUALITY-REMEDIATION-01/` | present in-tree, inherited unchanged | **verified** |
| Integrity manifest: 797 rows, 0 mismatches | Independent recompute of every `INTEGRITY-MANIFEST.md` row against `D:\projects\pilandok` | **verified: 797 checked, 0 mismatches, 0 missing** |
| Production/test changes vs preview.7 | `git diff v0.1.0-preview.7..ceddaf3 --stat -- src` (2 files) | **verified** — only `ExecutableAdmission.cs` and `mutation-ci.yml` |
| Component quality figures | re-derived from the mirrored reports | **verified** (see D-TDS24) |
| Negative-control evidence | `logs/negative-controls/negative-controls-remediation.json` (7/7 detected) | **verified** |
| ApiCompat 14/14 | `logs/apicompat/apicompat.json` re-computation | **verified** (0 removals, 0 additions) |
| Open items O-1..O-8 | D-TQR26 | **verified present; dispositioned in D-TDS04** |
| Authorization threshold authority | baseline JSON + D-TQ06 + D-TQ29 | **reconciled in D-TDS03 (reporting defect found in the predecessor narrative tables)** |

## 2. Predecessor artifacts preserved

- The entire `release/PILANDOK-TEST-QUALITY-REMEDIATION-01/` tree and the
  sealed predecessor's `release/PILANDOK-TEST-QUALITY-01/` tree are
  inherited unchanged; this commission's evidence lands in a new
  `release/PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01/` tree.
- Toolkit run record for the predecessor remains; a new one was registered
  for this commission.

## 3. Discrepancies found at admission (all carried, none silently fixed)

1. **Authorization tier misclassification** in the predecessor's narrative
   tables (High/85 % vs the authoritative critical/90 %) — D-TDS03.
2. **Codex survivor mischaracterization** ("dominated by ConfigureAwait E1") — corrected in both directions by this commission: an early commission note wrongly claimed the codex component had zero ConfigureAwait survivors, and the corrected measurement against the commission's own mirrored reports is **23 of 229** boolean `ConfigureAwait(false)->true` survivors in Q4 (22 of 228 in Q2; 23 of 233 in the terminal F1 full run). The predecessor's "~30 ConfigureAwait-equivalent" figure was therefore approximately right — D-TDS04 / D-TDS18 / D-TDS30 (review finding B1).
3. **Planning.Durable ceiling circularity** in the predecessor's derivation
   (the E2 count was the arithmetic complement) — re-derived per mutant in
   D-TDS14.
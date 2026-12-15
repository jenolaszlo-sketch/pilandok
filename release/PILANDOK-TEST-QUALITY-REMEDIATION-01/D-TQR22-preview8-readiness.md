# D-TQR22 — preview.8 Readiness

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Status: NOT READY — blocked by two open gate findings

A preview.8 publication is defined by this commission as requiring all seven
components at or above their tier gates (Critical ≥ 90 %, High ≥ 85 %,
Medium ≥ 80 % DKR). At closure:

| Component | Tier | Gate | Final DKR | Status |
|-----------|------|------|-----------|--------|
| Execution | High | 85 % | 100 % | pass |
| Execution.Abstractions | High | 85 % | 100 % | pass |
| Execution.Authorization | High | 85 % | 90.11 % | pass |
| Planning | High | 85 % | see D-TQR12 (R7: 85.41 %) | pass |
| Planning.AI | Medium | 80 % | see D-TQR12 (R6: 83.61 %) | pass |
| Planning.Durable | Medium | 80 % | see D-TQR12 (R4: 57.46 %) | **fail** |
| Execution.Codex | Critical | 90 % | see D-TQR12 (R8: 79.68 %) | **fail** |

Publication is additionally out of scope for this commission by instruction:
no merge to main, no publication, no workflow activation.

## 2. What preview.8 would additionally require beyond the gates

- A new commission with owner authorization for the two failing components
  (either extended remediation or an authorized tier decision).
- The full campaign re-run on the resulting head for both OS cells, plus the
  ApiCompat and consumer smoke (already green at this head, D-TQR16/D-TQR17).
- Publication workflow activation and a version bump — explicitly outside
  this commission's mandate.

## 3. Deliberately not done

- No threshold change, no tier reclassification, no survivor exclusion, no
  baseline edit (`quality/component-quality-baseline.json` untouched).
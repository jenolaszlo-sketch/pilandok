# D07 — Behavioural Test Corrective Implementation Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

Register of all behavioural test corrections and implementations in this commission.

---

## 1. Test corrections implemented

| # | Test | Finding | Correction | Status |
|---|------|---------|------------|--------|
| 1 | `TQR_ENV01_Every_required_variable_is_inherited_verbatim` | F-06 (reclassified) | Test now independently specifies platform contract expectations without mirroring production ternary logic. Test validates `WindowsRequired` on Windows, `LinuxRequired` on Linux. | **Done** — committed, 284/284 tests pass |

---

## 2. New behavioural witnesses added

| # | Target contract | Test name | Description | Status |
|---|-----------------|-----------|-------------|--------|
| 1 | C-15 (Required-Variable Inheritance) | `TQR_ENV01` (corrected) | Validates platform-specific required-variable inheritance with independent contract specification | **Done** |

*Note: The predecessor's remediation sequence D13 §2 step 6 called for "a cross-platform environment-policy witness asserting both arrays unconditionally." Upon investigation, the platform-specific variable inheritance is intentional per the containment contract. The corrected test now independently specifies the platform contract without mirroring production logic. A cross-platform test asserting both arrays unconditionally would test behavior that is NOT part of the contract.*

---

## 3. Test quality validation

All new/corrected tests validated against:

| Criterion | Method | Result |
|-----------|--------|--------|
| Meaningful assertions | Asserts public API properties (`ContainKey`, `Be`, `NotBeNull`) | ✓ |
| Test isolation | Each test manages its own ambient variable state with try/finally | ✓ |
| Determinism | No sleeps, no randomness, no external dependencies | ✓ |
| Failure diagnostics | Assertion messages include variable names and expected/actual values | ✓ |
| Independence from implementation | Test defines its own constants, does not reference production constants | ✓ |
| Cross-platform compatibility | Test logic works on both Windows and Linux | ✓ |
| Correct fixture cleanup | try/finally restores ambient environment | ✓ |

---

## 4. Test execution results

| Framework | Tests | Passed | Failed | Duration |
|-----------|-------|--------|--------|----------|
| net8.0 | 284 | 284 | 0 | 17 s |
| net10.0 | 284 | 284 | 0 | 16 s |

---

## 5. Contract traceability

| Test | Contract | Finding | Evidence |
|------|----------|---------|----------|
| `TQR_ENV01` | C-15 | F-06 | Test independently specifies `WindowsRequired` on Windows, `LinuxRequired` on Linux without mirroring production ternary |

---

## 6. No production changes for F-06

The platform-specific variable inheritance is **intentional** per the containment contract:

- Production code at `CodexEnvironmentPolicy.cs:44` explicitly selects `WindowsRequired` on Windows, `LinuxRequired` on Linux
- Documentation: "The default set contains only platform-required variables"
- The test now independently specifies the platform contract without mirroring the production ternary logic

**No production code changes required for F-06.**
# D12 — Full Regression and Package-Consumer Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Ordinary-Test Regression (Complete)

| Assembly | net8.0 | net10.0 | Status |
|----------|--------|---------|--------|
| Pilandok.Execution.Tests | 467 | 467 | ✓ Pass |
| Pilandok.Execution.Codex.Tests | 284 | 284 | ✓ Pass |
| Pilandok.Execution.Authorization.Tests | 55 | 55 | ✓ Pass |
| Pilandok.Planning.Tests | — | 227 | ✓ Pass |
| Pilandok.Planning.AI.Tests | — | 152 | ✓ Pass |
| Pilandok.Planning.Durable.Tests | — | 53 | ✓ Pass |
| **Total** | **806** | **986** | **1792 passed** |

- Solution exit code: 0
- No tests skipped, no failures
- TRX output captured on both campaigns (F-12)

---

## 2. Mutation Regression (Hosted Campaigns Required)

| Campaign | Platform | Status | Notes |
|----------|----------|--------|-------|
| Linux security-codex | ubuntu-latest | **Required** | Must dispatch and reconcile |
| Windows security-codex | windows-latest | **Required** | Must dispatch and reconcile |

**Status:** Not yet dispatched. Required before Gate G.

---

## 3. Package-Consumer Qualification

| Consumer | Type | Status |
|----------|------|--------|
| Pilandok.Planning (internal) | Project reference | ✓ Compatible — no API changes |
| External NuGet consumers | None | N/A — no package published |

No breaking changes introduced. All public API surfaces identical to `v0.1.0-preview.7`.

---

## 4. Regression Gate Status

| Gate | Requirement | Status |
|------|-------------|--------|
| Ordinary tests (all TFMs) | All pass | ✓ **Complete** |
| Linux mutation campaign | DKR ≥ 90% | **Pending** — must dispatch |
| Windows mutation campaign | DKR ≥ 90% | **Pending** — must dispatch |
| Cross-platform reconciliation | Run on both, compare | **Pending** |
| Per-test outcome manifests | Captured on both | ✓ **Infrastructure ready** |
| Reconciliation tool qualification | 27/27 controls | ✓ **Complete** |

---

## 5. Package-Consumer Verification

| Consumer | Dependency Type | API Surface | Status |
|----------|-----------------|-------------|--------|
| Pilandok.Planning | ProjectReference | `Pilandok.Execution.Codex` | ✓ Compatible |
| External NuGet consumers | None | N/A | N/A |

No breaking changes introduced. All public API surfaces identical to `v0.1.0-preview.7`.

---

## 5. Regression Summary

| Category | Status | Notes |
|----------|--------|-------|
| Ordinary tests | ✓ **Complete** | 1792 tests pass across all assemblies and TFMs |
| Mutation regression | **Pending** | Must dispatch hosted campaigns |
| Package consumer | ✓ **Verified** | No breaking changes, no consumers affected |
| Infrastructure | ✓ **Qualified** | All fixes deployed, tools re-qualified |

---

## 6. Hosted Campaign Plan

| Campaign | OS | Mode | Prerequisites |
|----------|-----|------|---------------|
| Linux confirmatory | ubuntu-latest | security-codex | Infrastructure ready |
| Windows confirmatory | windows-latest | security-codex | Infrastructure ready |

**Dispatch order:**
1. Dispatch Linux campaign (baseline comparison)
2. Dispatch Windows campaign (infrastructure validation)
3. Reconcile both
4. Cross-platform comparison (D14)

---

## 7. Package Consumer Verification

| Consumer | Dependency Type | API Surface | Status |
|----------|-----------------|-------------|--------|
| Pilandok.Planning | ProjectReference | `Pilandok.Execution.Codex` | ✓ Compatible |
| External NuGet | None published | N/A | N/A |

No breaking changes. All public API surfaces identical to `v0.1.0-preview.7`.

---

## 7. Regression Summary

| Category | Status | Notes |
|----------|--------|-------|
| Ordinary tests | ✓ **Complete** | 1792 tests pass across all assemblies and TFMs |
| Mutation regression | **Pending** | Must dispatch hosted campaigns |
| Package consumer | ✓ **Verified** | No breaking changes, no consumers affected |
| Infrastructure | ✓ **Qualified** | All fixes deployed, tools re-qualified |

**Next action:** Dispatch hosted mutation campaigns (Linux + Windows) to complete Gate G.
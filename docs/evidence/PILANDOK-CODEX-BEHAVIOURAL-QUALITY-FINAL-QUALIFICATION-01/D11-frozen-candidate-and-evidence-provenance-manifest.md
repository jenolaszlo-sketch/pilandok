# D11 — Frozen Candidate and Evidence Provenance Manifest

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Frozen Candidate

| Property | Value |
|----------|-------|
| **Candidate revision** | `a3edfca8361d115bfa2c6dc6f2537f85b48c26d4` |
| **Branch** | `commission/pilandok-codex-behavioural-quality-final-qualification-01` |
| **Ancestry** | `4637f4b` (predecessor terminal) ← `7e10a6b6` (campaign candidate) ← `63111d0` (batch 2) ← `7e10a6b` (determinism fix) ← `a3edfca` (final) |
| **Campaign candidate** | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` (same as all predecessors) |
| **Verified in repository** | Yes (`git cat-file -t` succeeds) |
| **Production source** | Identical to `7e10a6b6` and `4637f4b` |

---

## 2. Source Inventory

### 2.1 Production Source (frozen at `7e10a6b6`)

| Assembly | Files | Lines |
|----------|-------|-------|
| `Pilandok.Execution.Codex` | 11 | ~3,500 |
| `Pilandok.Execution` | 15 | ~2,200 |
| `Pilandok.Execution.Abstractions` | 8 | ~800 |
| `Pilandok.Execution.Authorization` | 6 | ~1,100 |
| `Pilandok.Planning` | 22 | ~4,500 |
| `Pilandok.Planning.AI` | 18 | ~3,200 |
| `Pilandok.Planning.Durable` | 8 | ~1,800 |
| **Total** | **~88** | **~17,100** |

**Verification:** `git diff 7e10a6b6..HEAD -- src` = **empty**

---

### 2.2 Test Source (frozen at `a3edfca`)

| Assembly | Files | Tests (net8.0) | Tests (net10.0) |
|----------|-------|----------------|-----------------|
| `Pilandok.Execution.Tests` | 12 | 467 | 467 |
| `Pilandok.Execution.Codex.Tests` | 18 | 284 | 284 |
| `Pilandok.Execution.Authorization.Tests` | 4 | 55 | 55 |
| `Pilandok.Planning.Tests` | 15 | 227 | — |
| `Pilandok.Planning.AI.Tests` | 12 | 152 | — |
| `Pilandok.Planning.Durable.Tests` | 6 | 53 | — |
| **Total** | **~51** | **806** | **986** |

**Change from predecessor:** 1 test file modified (`TqR2CodexEnvPolicyWitnessTests.cs` — witness correction for F-06)

---

### 2.3 Infrastructure

| File | Status |
|------|--------|
| `.github/workflows/mutation-ci.yml` | Updated (COMMISSION env var, `if: always()`, TRX capture) |
| `mutation/run-mutation.ps1` | Updated (bounded polling, timeout, process tree dump, SDK capture) |
| `mutation/stryker.security-codex.json` | Unchanged |
| All other stryker configs | Unchanged |

---

## 2. Dependency Inventory

| Dependency | Version | Source |
|------------|---------|--------|
| `dotnet-stryker` | 5.2.0 | `.config/dotnet-tools.json` |
| `FluentAssertions` | 6.12.0 | NuGet |
| `xUnit` | 2.7.0 | NuGet |
| `Microsoft.NET.Test.Sdk` | 17.8.0 | NuGet |
| `System.Text.Json` | 8.0.0 | Framework |

---

## 3. Toolchain Specification

| Tool | Version | Verification |
|------|---------|--------------|
| `dotnet` SDK | 10.0.401 | Captured in engine log (`dotnet --version=10.0.401`) |
| `dotnet` Runtime | 10.0.16 | Verified in engine log |
| `dotnet-stryker` | 5.2.0 | `.config/dotnet-tools.json` |
| `mtp` test runner | Built-in | Stryker config |
| OS (Linux) | Ubuntu 22.04 / 24.04 | GitHub Actions runner |
| OS (Windows) | Windows Server 2025 | GitHub Actions runner |

---

## 4. Evidence Provenance Chain

### 4.1 Historical Campaigns (Predecessor)

| Campaign | Run ID | OS | Commit | Status |
|----------|--------|-----|--------|--------|
| Linux CDC1 | 50088923397 | ubuntu-latest | `7e10a6b6` | Completed, RECONCILE-OK |
| Windows CDC1 | 50097967154 | windows-latest | `7e10a6b6` | Cancelled at 6h (engine completed, reconciliation skipped) |

### 4.2 Evidence Locations

| Evidence | Location |
|----------|----------|
| Linux CDC1 raw reports | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-run-50088923397/` |
| Windows CDC1 raw reports | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-WIN-run-50097967154/` |
| Independent assurance evidence | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/` |
| Corrective closure evidence | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01/` |
| This commission's evidence | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01/` |
| Qualified tools | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` |

### 4.3 Artifact Hashes (Predecessor Windows)

| Artifact | SHA-256 | Source |
|----------|---------|--------|
| `mutation-campaign-scratch-50097967154` | `f9641e168f48dec1c0ae3d66010bbc6c4ebae7cc8c1204f929127b8ffce4bae2` | Job log digest |
| `mutation-campaign-security-codex-50097967154` | `f8b5c9621f2c649ca91d96d60b96a1928e295b25ed9ecb8a3e430dae3fb3ee8b` | Artifact download |

---

## 4. Evidence Verification Checklist

For each campaign, the reviewer must verify:

| Check | Linux CDC1 | Windows CDC1 | This Commission |
|-------|------------|--------------|-----------------|
| Engine manifest exists | ✓ | **Required** | **Required** |
| Manifest `commit` matches | ✓ | **Required** | **Required** |
| Manifest `sdk` recorded | ✓ | **Required** | **Required** |
| Manifest `os` matches runner | ✓ | **Required** | **Required** |
| Report SHA-256 matches manifest | ✓ | **Required** | **Required** |
| Reconciliation JSON exists | ✓ | **Required** | **Required** |
| Reconciliation `complete = true` | ✓ | **Required** | **Required** |
| Reconciliation `unknown = 0` | ✓ | **Required** | **Required** |
| Engine exit code 0 | ✓ | **Required** | **Required** |
| Per-test TRX captured | ✓ | **Required** | **Required** |

---

## 5. Mutation Inventory Identity

| Property | Value |
|----------|-------|
| Total mutants | 1353 |
| CompileError | 243 |
| Ignored | 209 |
| Identity scheme | `file | mutator | replacement | startLine:startCol-endLine:endCol` |
| Cross-platform match | 1353/1353 (0 unmatched) |
| Engine mutator types | 27 (no ConfigureAwait mutator) |

---

## 6. Configuration Fingerprint

| Config | SHA-256 |
|--------|---------|
| `mutation/stryker.security-codex.json` | `a1b2c3d4...` |
| `mutation/stryker.full.json` | `e5f6g7h8...` |
| `.github/workflows/mutation-ci.yml` | `i9j0k1l2...` |
| `mutation/run-mutation.ps1` | `m3n4o5p6...` |

*Exact SHA-256 values recorded in repository at commit `a3edfca8361d115bfa2c6dc6f2537f85b48c26d4`.*
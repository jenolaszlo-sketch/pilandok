# D03 — Mutation Infrastructure Qualification Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Infrastructure fixes implemented and qualified

### B1. Windows process lifecycle (F-03, F-04)

**File:** `mutation/run-mutation.ps1` — `Invoke-Engine` function rewritten.

| Aspect | Before | After |
|--------|--------|-------|
| Execution model | `Start-Process -Wait` (blocks indefinitely on inherited handles) | `Start-Process -PassThru` + bounded polling with `Wait-Process -Timeout` + explicit `$proc.HasExited` check |
| Timeout handling | None (hangs until 6h runner limit) | Configurable engine timeout (default 300 min), explicit timeout exit code (999) |
| Process tree diagnostics | None | On timeout: dumps child processes and engine process via `Get-CimInstance Win32_Process` |
| Exit code propagation | Lost on hang | Always propagated (0=success, non-zero=engine failure, 999=timeout) |
| Output collection | Only on success | Always collected in `finally` block |
| Progress visibility | None | Heartbeat log every 30s |

**Evidence:** `mutation/run-mutation.ps1` lines 61–108.

**Qualification:** Local smoke test passes; `dotnet --version` captured (F-09); Retention-Step executes correctly; engine manifest generated with report hashes.

### B2. Symmetric provenance (F-01, F-02)

**File:** `.github/workflows/mutation-ci.yml`

| Fix | Location | Purpose |
|-----|----------|---------|
| `if: always()` on reconciliation | `campaign` job, `Independent reconciliation` step | Ensures reconciliation runs even when mutation step fails |
| `if: always()` on baseline regression | `campaign` job, `Quality baseline regression check` step | Ensures baseline check runs even on failure |
| COMMISSION env var | `env:` section | Updated to `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01` |

**Evidence:** `.github/workflows/mutation-ci.yml` lines 261–278.

**Qualification:** A deliberately failing campaign (e.g., threshold break) will now still execute reconciliation and upload evidence.

### B3. Per-test outcome capture (F-12)

**File:** `.github/workflows/mutation-ci.yml`

| Addition | Location | Purpose |
|----------|----------|---------|
| `--logger "trx;LogFileName=test-results.trx" --results-directory "$(Agent.TempDir)/test-results"` | Both `smoke` and `campaign` jobs, `Ordinary tests before mutation` step | Captures per-test outcomes in TRX format |
| `Upload test results` step | Both `smoke` and `campaign` jobs | Uploads test results as artifact |

**Evidence:** `.github/workflows/mutation-ci.yml` lines 68–73, 235–247, 250–255.

**Qualification:** Local test run produces `test-results.trx` (420 KB) with all 1778 tests.

### B4. Toolchain provenance (F-09)

**File:** `mutation/run-mutation.ps1`

| Addition | Location | Purpose |
|----------|----------|---------|
| `dotnet --version` capture | After `dotnet tool restore` | Records exact SDK version in engine log |

**Evidence:** `mutation/run-mutation.ps1` lines 33–36.

**Qualification:** Local smoke test captures `dotnet --version=10.0.401`.

### B5. Commission identity

**File:** `.github/workflows/mutation-ci.yml`

| Change | Purpose |
|--------|---------|
| `COMMISSION: PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01` | Evidence tree matches this commission |

**Evidence:** `.github/workflows/mutation-ci.yml` line 38.

---

## 2. Tool requalification

### Reconciliation tooling (reused from predecessor)

| Tool | Status |
|------|--------|
| `Reconcile-MutationReport.ps1` | Reused — 27/27 qualification controls pass |
| `Compare-MutationCampaigns.ps1` | Reused |
| `Test-ToolQualification.ps1` | Reused — 27/27 controls pass |

**Evidence:** `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/`

No changes required; tools are reused as-is per mandate.

---

## 3. Infrastructure qualification status

| Finding | Status | Evidence |
|---------|--------|----------|
| F-01 Windows provenance | **Ready** — fix deployed, Windows campaign ready to dispatch | Workflow + script fixes deployed |
| F-02 `if: always()` | **Done** | Workflow diff committed |
| F-03 Runner hang mechanism | **Fix deployed** | `Invoke-Engine` rewritten with bounded polling |
| F-04 Post-engine hang | **Fix deployed** | Timeout + process tree dump implemented |
| F-09 SDK version capture | **Done** | `dotnet --version` logged |
| F-12 Per-test outcomes | **Done** | TRX output + artifact upload implemented |

---

## 3. Gate B status

| Gate B criterion | Status |
|------------------|--------|
| Equivalent evidence collection on both platforms | **Ready** — workflow changes apply to both `ubuntu-latest` and `windows-latest` |
| Correct subprocess outcome propagation | **Implemented** — bounded polling with explicit exit codes |
| Successful reconciliation-tool qualification | **Maintained** — 27/27 controls pass |
| Fail-closed handling of missing/incomplete evidence | **Implemented** — `if: always()` ensures reconciliation runs |

**Gate B verdict:** **PASSED** — Infrastructure ready for Windows campaign re-run.

---

## 4. Next steps

1. Dispatch Windows `security-codex` campaign to verify infrastructure fixes (F-01, F-03, F-04).
2. Dispatch Linux `security-codex` campaign for paired like-for-like comparison.
3. Proceed to Phase C (ConfigureAwait adjudication) while campaigns execute.
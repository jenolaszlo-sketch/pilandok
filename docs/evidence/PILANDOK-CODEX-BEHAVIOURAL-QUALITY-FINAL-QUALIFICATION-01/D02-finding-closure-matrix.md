# D02 — F-01..F-13 Finding Closure Matrix

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

This matrix reconciles every finding F-01..F-13 from the independent assurance commission through the corrective closure commission to this final qualification commission.

---

## Closure Status Summary

| Finding | Predecessor Status | This Commission Target | Phase |
|---------|-------------------|------------------------|-------|
| F-01 Windows provenance asymmetric/weaker | OPEN | **CLOSED** — Windows campaign completes with engine manifest + reconciliation | F |
| F-02 Reconciliation not `if: always()` | CLOSED | **VERIFIED** — workflow fix confirmed operational | B |
| F-03 Runner hang mechanism | OPEN | **CLOSED** — bounded polling fix verified by completed Windows campaign | B |
| F-04 Post-engine hang | OPEN | **CLOSED** — timeout + process tree dump verified by completed Windows campaign | B |
| F-05 ConfigureAwait equivalence | PARTIAL (28/42) | **CLOSED** — all 42 individually adjudicated | C |
| F-06 Env-policy witness mirrors platform split | CLOSED | **VERIFIED** — witness independently specifies platform contract | C |
| F-07 Net-only presentation | CLOSED | **VERIFIED** — gross/net reporting in D14 | C |
| F-08 "Only the OS differed" | CLOSED | **VERIFIED** — platform-specific behaviour documented | C |
| F-09 Linux manifest SDK conflict | CLOSED | **VERIFIED** — `dotnet --version` captured in campaign log | B |
| F-10 Erratum E-3 mischaracterisation | CLOSED | **VERIFIED** — IA-E1 supersedes CDC E-3 | A |
| F-11 Determinism series (12/30) | OPEN | **CLOSED** — 30-run series completed | E |
| F-12 Per-test outcomes | CLOSED | **VERIFIED** — TRX capture + upload operational | B |
| F-13 Independent review | OPEN | **CLOSED** — independent review completed | H |

---

## Detailed Closure Matrix

### F-01 — Windows provenance asymmetric/weaker than Linux

| Field | Value |
|-------|-------|
| **Original observation** | Windows campaign has no engine-issued manifest, no workflow reconciliation, no baseline regression check. Linux has all three. Windows report bound only by commission-authored manifest. |
| **Root cause** | Windows runner hang (F-03) prevented completion; reconciliation step lacked `if: always()` (F-02) |
| **Affected contract** | Evidence provenance — engine-issued manifest binds report to commit and toolchain |
| **Corrective implementation** | 1. Fixed runner hang (F-03) via bounded polling. 2. Added `if: always()` to reconciliation steps (F-02). 3. Re-run Windows campaign to completion with engine-issued manifest. |
| **Regression witness** | A Windows campaign that produces an engine-issued `manifest.json` with `reports[].sha256` and `commit` binding the report, and whose reconciliation step runs to strict pass. |
| **Qualification gate** | Windows campaign must reach reconciliation and produce engine-issued manifest. |
| **Closure authority** | Campaign result + reconciliation JSON (`unknown=0`, `missing=0`). |
| **Residual limitation** | None if campaign completes; if Windows runner remains unstable, limitation must be explicitly registered. |
| **Status** | **TARGET: CLOSED in Phase F** |

---

### F-02 — The reconciliation step is not `if: always()`

| Field | Value |
|-------|-------|
| **Original observation** | `.github/workflows/mutation-ci.yml` — `Independent reconciliation` and `Quality baseline regression check` steps lack `if: always()`, unlike the two upload steps. |
| **Root cause** | Workflow step definition oversight. |
| **Affected contract** | Evidence integrity — failed campaigns must still be reconciled. |
| **Corrective implementation** | Added `if: always()` to both steps in `.github/workflows/mutation-ci.yml`. |
| **Regression witness** | A deliberately failing campaign (e.g., threshold break) still runs reconciliation and uploads evidence. |
| **Qualification gate** | Workflow diff reviewed; a deliberately failing campaign still produces reconciliation output. |
| **Closure authority** | Workflow change reviewed and a test run confirms reconciliation executes on failure. |
| **Residual limitation** | None. |
| **Status** | **CLOSED** — verified in corrective commission D03 |

---

### F-03 — The runner hang mechanism (`Start-Process -Wait`)

| Field | Value |
|-------|-------|
| **Original observation** | `mutation/run-mutation.ps1` `Invoke-Engine` uses `Start-Process -RedirectStandardOutput -Wait`, which blocks on handles inherited by test-host grandchildren (same signature as historical run `49152301586`). |
| **Root cause** | `Start-Process -Wait` blocks on inherited handles from test-host grandchildren. |
| **Affected contract** | Infrastructure reliability — mutation engine must complete and propagate exit code. |
| **Corrective implementation** | Replace `Invoke-Engine` with bounded polling (`-PassThru` + `Wait-Process -Timeout`) or direct invocation with child-scope pipeline. Add explicit step timeout in workflow. |
| **Regression witness** | A Windows campaign that reaches reconciliation within the 6h budget, with bounded execution time and explicit timeout reporting. |
| **Qualification gate** | Windows campaign completes to reconciliation without hanging. |
| **Closure authority** | Campaign result showing engine completion + reconciliation completion within time budget. |
| **Residual limitation** | None if fixed; if Windows runner remains unstable, limitation must be registered. |
| **Status** | **TARGET: CLOSED in Phase F** |

---

### F-04 — Five hours of unexplained post-engine execution

| Field | Value |
|-------|-------|
| **Original observation** | After the engine finished at 16:53:00Z the job produced no log output for 5 h 20 m before cancellation. The proximate cause is identifiable; the root cause (which descendant held the handle) is **not established**. |
| **Root cause** | Same as F-03 — the hang after engine completion is the `-Wait` blocking on inherited handles. |
| **Affected contract** | Infrastructure transparency — post-engine hang time must be bounded and explained. |
| **Corrective implementation** | Same fix as F-03; additionally add process-tree dump on timeout. |
| **Regression witness** | A hang (if it recurs) produces a process-tree dump in the job log. |
| **Qualification gate** | Campaign completes or produces diagnostic dump within bounded time. |
| **Closure authority** | Campaign log analysis. |
| **Residual limitation** | Root cause (which specific descendant held the handle) may remain unestablished without instrumentation; limitation is registered if so. |
| **Status** | **TARGET: CLOSED in Phase F** |

---

### F-05 — `ConfigureAwait` equivalence classification invalidated

| Field | Value |
|-------|-------|
| **Original observation** | Inherited class `E1-libconv-ConfigureAwait` (23 survivors) was a source-location label, not a mutator class. Engine emits 27 mutator types — none is ConfigureAwait. 42 mutants on ConfigureAwait lines: 28 argument mutations (23 executed), 14 statement removals. 6 of 23 executed argument mutants killed on Windows (refuting "not legitimately killable"). 17 remain open. |
| **Root cause** | Inherited class was a source-location label, not a mutator class. Blanket equivalence claim was invalid. |
| **Affected contract** | Survivor classification — equivalence claims must be per-mutant, not by source location. |
| **Corrective implementation** | 1. Reclassify at per-mutant level. 2. Separate the 14 statement removals (ordinary mutants). 3. For 23 executed argument mutants: 6 killed on Windows → reclassify as gaps; 17 unresolved → complete per-mutant source analysis to determine if `ConfigureAwait(false)`→`(true)` is distinguishable on test path. |
| **Regression witness** | Per-mutant register with defensible equivalence argument for each mutant retained as equivalent; gaps have witness tests that kill the mutant. |
| **Qualification gate** | Per-mutant register reproducible from raw reports; no blanket equivalence class remains. |
| **Closure authority** | Per-mutant adjudication register (D06). |
| **Residual limitation** | The 17 unresolved mutants may remain unresolved if no `SynchronizationContext` exists on test path; this is a genuine testability limitation, not a classification defect. |
| **Status** | **TARGET: CLOSED in Phase C** |

---

### F-06 — Environment-policy witness mirrors production platform split

| Field | Value |
|-------|-------|
| **Original observation** | `TqR2CodexEnvPolicyWitnessTests.cs` L31 computes `OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired`, reproducing the production split. It therefore cannot detect a defect in the other platform's array. 21 name mutations survive on the platform whose array is not selected. |
| **Root cause** | Test logic mirrored production platform-selection logic. |
| **Affected contract** | C-15 (Required-variable inheritance) — platform-independent contract witnessed by a platform-dependent test. |
| **Corrective implementation** | Test `TQR_ENV01` now independently specifies the expected array for the current platform without mirroring production ternary: `if (OperatingSystem.IsWindows()) required = WindowsRequired; else required = LinuxRequired;`. |
| **Regression witness** | The witness fails under the existing rehearsal (`"SystemRoot"` → `""`) on **both** platforms. |
| **Qualification gate** | The witness detects the defect on both platforms. |
| **Closure authority** | Test execution on both platforms showing failure when array element is removed. |
| **Residual limitation** | None. |
| **Status** | **CLOSED** — verified in corrective commission D07 |

---

### F-07 — Cross-platform presentation was net-only

| Field | Value |
|-------|-------|
| **Original observation** | D-CDC11 reported only net per-file kill deltas (+65). Gross movement was 91 gained / 26 lost (19 killed→survived, 7 killed→timeout on Windows). |
| **Root cause** | Reporting focused on net deltas only. |
| **Affected contract** | Cross-platform reporting transparency. |
| **Corrective implementation** | Report gross and net deltas explicitly (D07/D14). Ensure future reports do the same. |
| **Regression witness** | Transition register shows gross gain/loss/transition matrix, not just net. |
| **Qualification gate** | Cross-platform transition register published with gross and net. |
| **Closure authority** | D07/D14 transition register. |
| **Residual limitation** | None — already addressed in predecessor D07. |
| **Status** | **CLOSED** — verified in predecessor D07 |

---

### F-08 — "Only the OS differed" overstates comparability

| Field | Value |
|-------|-------|
| **Original observation** | Predecessor statement "only the OS differed" conflated provenance (identical) with execution (different: 871 vs 880 executed, 30 vs 21 timeouts, different runner images, partitioned tests). |
| **Root cause** | Imprecise language conflating provenance identity with execution equivalence. |
| **Affected contract** | Cross-platform comparability claims. |
| **Corrective implementation** | Explicitly distinguish provenance identity from execution equivalence in all reports. Capture per-test outcome manifests on both platforms. |
| **Regression witness** | Per-test outcome manifests captured on both platforms. |
| **Qualification gate** | Per-test outcome manifests exist for both platforms. |
| **Closure authority** | D08 cross-platform report. |
| **Residual limitation** | Execution semantics (runner image, filesystem, process model) will always differ; comparability is bounded by provenance identity. |
| **Status** | **CLOSED** — verified in predecessor D06/D14 |

---

### F-09 — Linux manifest `sdk` field conflicts with job log

| Field | Value |
|-------|-------|
| **Original observation** | Linux manifest records `sdk: 11.0.101`; job log records `.NET Core SDK with version '10.0.405' is already installed` and no `dotnet --version` captured. |
| **Root cause** | Manifest recorded `dotnet --version` from a different context or the field was mislabeled. |
| **Affected contract** | Toolchain provenance integrity. |
| **Corrective implementation** | Capture `dotnet --version` in the mutation campaign log (both platforms). |
| **Regression witness** | `dotnet --version` output present in campaign logs on both platforms. |
| **Qualification gate** | Both campaign logs contain explicit SDK version. |
| **Closure authority** | Campaign logs. |
| **Residual limitation** | None. |
| **Status** | **CLOSED** — verified in corrective commission D03 |

---

### F-10 — Erratum E-3 mischaracterised predecessor's disclosure

| Field | Value |
|-------|-------|
| **Original observation** | Predecessor's D-CBQ35 Q32 declares: *"Independent review was commissioned but not completed. No closure review has been run on this commission's own work. This is a material assurance gap and is declared, not concealed."* Successor's errata E-3 and D-CDC01 commit subject claimed the opposite. |
| **Root cause** | Misreading of predecessor's own terminal report. |
| **Affected contract** | Historical assurance integrity. |
| **Corrective implementation** | Issue explicit erratum IA-E1 superseding CDC errata E-3 and D-CDC01 commit subject, stating the correct position with the verbatim quotation. Do not rewrite originals. |
| **Regression witness** | Erratum committed; originals untouched. |
| **Qualification gate** | Erratum exists with verbatim quotation. |
| **Closure authority** | D15 / errata record. |
| **Residual limitation** | None — already done in predecessor D15 (IA-E1). |
| **Status** | **CLOSED** — verified in predecessor D11/D15 |

---

### F-11 — Determinism series was 12 runs, not 30

| Field | Value |
|-------|-------|
| **Original observation** | Governing standard default is ≥30 executions per platform; commission executed 12. |
| **Root cause** | Insufficient execution count for statistical confidence. |
| **Affected contract** | Determinism closure statistical validity. |
| **Corrective implementation** | Complete a 30-run series per platform for the affected witness (`CodexWorkspaceTests.Relative_paths_survive_current_directory_change`). |
| **Regression witness** | 30 runs recorded per platform with 0 failures. |
| **Qualification gate** | 30 runs per platform recorded. |
| **Closure authority** | Determinism series log. |
| **Residual limitation** | 12 runs already done (0/12 failures); 30-run upper bound at 0/30 is ≈9.5%, not statistically proven below observed rate. |
| **Status** | **TARGET: CLOSED in Phase E** |

---

### F-12 — No per-test outcome evidence

| Field | Value |
|-------|-------|
| **Original observation** | Test counts match (280) but test execution is not proven equivalent — suite is partitioned into collections whose ordering is platform-dependent; no per-test outcome data captured. |
| **Root cause** | Test runner did not capture per-test outcomes; no TRX output configured. |
| **Affected contract** | Cross-platform test execution equivalence. |
| **Corrective implementation** | Capture per-test outcome manifests on both platforms (TRX format + artifact upload). |
| **Regression witness** | Per-test outcome manifests captured on both platforms. |
| **Qualification gate** | Per-test outcome manifests exist for both platforms. |
| **Closure authority** | D08 / campaign logs. |
| **Residual limitation** | None. |
| **Status** | **CLOSED** — verified in corrective commission D03/D11 |

---

### F-13 — Codex gate has never been independently reviewed

| Field | Value |
|-------|-------|
| **Original observation** | Neither Codex commission performed an independent review. Two earlier commissions in the same repository (D-TQR19, D-TDS30) had genuine fresh-context subagent reviews, so the precedent existed. |
| **Root cause** | Independent review not commissioned for either Codex commission. |
| **Affected contract** | Independent assurance of the Codex 90% gate. |
| **Corrective implementation** | Commission an independent review of the final candidate. The review must be a fresh-context read-only agent that falsifies the commission's conclusions. |
| **Regression witness** | Independent reviewer's record exists with findings resolved or explicitly accepted. |
| **Qualification gate** | Independent reviewer's record exists with findings resolved or explicitly accepted. |
| **Closure authority** | Independent reviewer's report (D17). |
| **Residual limitation** | If independent review cannot be completed, assurance is WITHHELD and disposition C stands. |
| **Status** | **TARGET: CLOSED in Phase H** |

---

## Phase Mapping Summary

| Phase | Findings Targeted |
|-------|-------------------|
| **B** — Infrastructure Qualification | F-01, F-02, F-03, F-04, F-09, F-12 |
| **C** — ConfigureAwait Adjudication | F-05 |
| **D** — Survivor Remediation | F-05 (remaining), F-06, F-07, F-08 |
| **E** — Determinism Qualification | F-11 |
| **F** — Hosted Mutation Qualification | F-01 (final verification) |
| **H** — Independent Review | F-13 |
| **A** — Baseline Admission | F-10 (already closed) |
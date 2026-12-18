# D02 — F-01..F-13 Corrective Closure Matrix

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

This matrix maps every predecessor finding (F-01..F-13) to its root cause, affected contract, required corrective action, regression witness, qualification gate, closure authority, and residual limitation.

---

## F-01 — Windows provenance is asymmetric and weaker than Linux

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Evidence integrity |
| **Root cause** | `run-mutation.ps1` hung before its manifest block on Windows (F-03); workflow reconciliation skipped (`if: always()` missing, F-02) |
| **Affected contract** | Evidence provenance — engine-issued manifest binds report to commit and toolchain |
| **Required corrective action** | 1. Fix runner hang (F-03). 2. Add `if: always()` to reconciliation steps (F-02). 3. Re-run Windows campaign to completion with engine-issued manifest. |
| **Regression witness** | A Windows campaign that produces an engine-issued `manifest.json` with `reports[].sha256` and `commit` binding the report, and whose reconciliation step runs to strict pass. |
| **Qualification gate** | Windows campaign must reach reconciliation and produce engine-issued manifest. |
| **Closure authority** | Campaign result + reconciliation JSON (`unknown=0`, `missing=0`). |
| **Residual limitation** | None if campaign completes; if Windows runner remains unstable, limitation must be explicitly registered. |

---

## F-02 — The reconciliation step is not `if: always()`

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Evidence integrity |
| **Root cause** | Workflow step definition lacks `if: always()` on `Independent reconciliation` and `Quality baseline regression check` steps. |
| **Affected contract** | Evidence integrity — failed campaigns must still be reconciled. |
| **Required corrective action** | Add `if: always()` to both steps in `.github/workflows/mutation-ci.yml`. |
| **Regression witness** | A deliberately failing campaign (e.g., threshold break) still runs reconciliation and uploads evidence. |
| **Qualification gate** | Workflow diff reviewed; a deliberately failing campaign still produces reconciliation output. |
| **Closure authority** | Workflow change reviewed and a test run confirms reconciliation executes on failure. |
| **Residual limitation** | None. |

---

## F-03 — The runner hang mechanism (`Start-Process -Wait`)

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Mutation infrastructure |
| **Root cause** | `mutation/run-mutation.ps1` `Invoke-Engine` uses `Start-Process -RedirectStandardOutput -Wait`, which blocks on handles inherited by test-host grandchildren (same signature as historical run `49152301586`). |
| **Affected contract** | Infrastructure reliability — mutation engine must complete and propagate exit code. |
| **Required corrective action** | Replace `Invoke-Engine` with bounded polling (`-PassThru` + `Wait-Process -Timeout`) or direct invocation with child-scope pipeline. Add explicit step timeout in workflow. |
| **Regression witness** | A Windows campaign that reaches reconciliation within the 6h budget, with bounded execution time and explicit timeout reporting. |
| **Qualification gate** | Windows campaign completes to reconciliation without hanging. |
| **Closure authority** | Campaign result showing engine completion + reconciliation completion within time budget. |
| **Residual limitation** | None if fixed; if Windows runner remains unstable, limitation must be registered. |

---

## F-04 — Five hours of unexplained post-engine execution

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Mutation infrastructure |
| **Root cause** | Same as F-03 — the hang after engine completion is the `-Wait` blocking on inherited handles. |
| **Affected contract** | Infrastructure transparency — post-engine hang time must be bounded and explained. |
| **Required corrective action** | Same fix as F-03; additionally add process-tree dump on timeout (D10 §6). |
| **Regression witness** | A hang (if it recurs) produces a process-tree dump in the job log. |
| **Qualification gate** | Campaign completes or produces diagnostic dump within bounded time. |
| **Closure authority** | Campaign log analysis. |
| **Residual limitation** | Root cause (which specific descendant held the handle) may remain unestablished without instrumentation; limitation is registered if so. |

---

## F-05 — `ConfigureAwait` equivalence classification invalidated

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Survivor adjudication |
| **Root cause** | Inherited class `E1-libconv-ConfigureAwait` (23 survivors) was a source-location label, not a mutator class. Engine emits 27 mutator types — none is ConfigureAwait. 42 mutants on ConfigureAwait lines: 28 argument mutations (23 executed), 14 statement removals. 6 of 23 executed argument mutants killed on Windows (refuting "not legitimately killable"). 17 remain open. |
| **Affected contract** | Survivor classification — equivalence claims must be per-mutant, not by source location. |
| **Required corrective action** | 1. Reclassify at per-mutant level. 2. Separate the 14 statement removals (ordinary mutants). 3. For 23 executed argument mutants: 6 killed on Windows → reclassify as gaps; 17 unresolved → complete per-mutant source analysis to determine if `ConfigureAwait(false)`→`(true)` is distinguishable on test path. |
| **Regression witness** | Per-mutant register with defensible equivalence argument for each mutant retained as equivalent; gaps have witness tests that kill the mutant. |
| **Qualification gate** | Per-mutant register reproducible from raw reports; no blanket equivalence class remains. |
| **Closure authority** | Per-mutant adjudication register (D08). |
| **Residual limitation** | The 17 unresolved mutants may remain unresolved if no `SynchronizationContext` exists on test path; this is a genuine testability limitation, not a classification defect. |

---

## F-06 — Environment-policy witness mirrors production platform split

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Behavioural test deficiencies |
| **Root cause** | `TqR2CodexEnvPolicyWitnessTests.cs` L31 computes `OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired`, reproducing the production split. It therefore cannot detect a defect in the other platform's array. 21 name mutations survive on the platform whose array is not selected. |
| **Affected contract** | C-15 (Required-variable inheritance) — platform-independent contract witnessed by a platform-dependent test. |
| **Required corrective action** | Add a cross-platform witness that asserts **both** `WindowsRequired` and `LinuxRequired` arrays unconditionally. The defect is detectable — predecessor's D-CDC10 §4 rehearsal (`"SystemRoot"` → `""`) caught it. |
| **Regression witness** | The new witness fails under the existing rehearsal (`"SystemRoot"` → `""`) on **both** platforms. |
| **Qualification gate** | The witness detects the defect on both platforms. |
| **Closure authority** | Test execution on both platforms showing failure when array element is removed. |
| **Residual limitation** | None. |

---

## F-07 — Cross-platform presentation was net-only

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Platform contract specification |
| **Root cause** | D-CDC11 reported only net per-file kill deltas (+65). Gross movement was 91 gained / 26 lost (19 killed→survived, 7 killed→timeout on Windows). |
| **Affected contract** | Cross-platform reporting transparency. |
| **Required corrective action** | Report gross and net deltas explicitly (already done in D07). Ensure future reports do the same. |
| **Regression witness** | Transition register shows gross gain/loss/transition matrix, not just net. |
| **Qualification gate** | Cross-platform transition register published with gross and net. |
| **Closure authority** | D07/D14 transition register. |
| **Residual limitation** | None — already addressed in predecessor D07. |

---

## F-08 — "Only the OS differed" overstates comparability

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Platform contract specification |
| **Root cause** | Predecessor statement "only the OS differed" conflated provenance (identical) with execution (different: 871 vs 880 executed, 30 vs 21 timeouts, different runner images, partitioned tests). |
| **Affected contract** | Cross-platform comparability claims. |
| **Required corrective action** | Explicitly distinguish provenance identity from execution equivalence in all reports. Capture per-test outcome manifests on both platforms. |
| **Regression witness** | Per-test outcome manifests captured on both platforms. |
| **Qualification gate** | Per-test outcome manifests exist for both platforms. |
| **Closure authority** | D08 cross-platform report. |
| **Residual limitation** | Execution semantics (runner image, filesystem, process model) will always differ; comparability is bounded by provenance identity. |

---

## F-09 — Linux manifest `sdk` field conflicts with job log

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Platform contract specification |
| **Root cause** | Linux manifest records `sdk: 11.0.101`; job log records `.NET Core SDK with version '10.0.405' is already installed` and no `dotnet --version` captured. |
| **Affected contract** | Toolchain provenance integrity. |
| **Required corrective action** | Capture `dotnet --version` in the mutation campaign log (both platforms). |
| **Regression witness** | `dotnet --version` output present in campaign logs on both platforms. |
| **Qualification gate** | Both campaign logs contain explicit SDK version. |
| **Closure authority** | Campaign logs. |
| **Residual limitation** | None. |

---

## F-10 — Erratum E-3 mischaracterised predecessor's disclosure

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Survivor adjudication / Assurance integrity |
| **Root cause** | Predecessor's D-CBQ35 Q32 declares: *"Independent review was commissioned but not completed. No closure review has been run on this commission's own work. This is a material assurance gap and is declared, not concealed."* Successor's errata E-3 and D-CDC01 commit subject claimed the opposite. |
| **Affected contract** | Historical assurance integrity. |
| **Required corrective action** | Issue explicit erratum IA-E1 superseding CDC errata E-3 and D-CDC01 commit subject, stating the correct position with the verbatim quotation. Do not rewrite originals. |
| **Regression witness** | Erratum committed; originals untouched. |
| **Qualification gate** | Erratum exists with verbatim quotation. |
| **Closure authority** | D15 / errata record. |
| **Residual limitation** | None — already done in predecessor D15 (IA-E1). |

---

## F-11 — Determinism series was 12 runs, not 30

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Behavioural test deficiencies |
| **Root cause** | Governing standard default is ≥30 executions per platform; commission executed 12. |
| **Affected contract** | Determinism closure statistical validity. |
| **Required corrective action** | Complete a 30-run series per platform for the affected witness (`CodexWorkspaceTests.Relative_paths_survive_current_directory_change`). |
| **Regression witness** | 30 runs recorded per platform with 0 failures. |
| **Qualification gate** | 30 runs per platform recorded. |
| **Closure authority** | Determinism series log. |
| **Residual limitation** | 12 runs already done (0/12 failures); 30-run upper bound at 0/30 is ≈9.5%, not statistically proven below observed rate. |

---

## F-12 — No per-test outcome evidence exists

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | Behavioural test deficiencies |
| **Root cause** | Test counts match (280) but test execution is not proven equivalent — suite is partitioned into collections whose ordering is platform-dependent; no per-test outcome data captured. |
| **Affected contract** | Cross-platform test execution equivalence. |
| **Required corrective action** | Capture per-test outcome manifests on both platforms. |
| **Regression witness** | Per-test outcome manifests captured on both platforms. |
| **Qualification gate** | Per-test outcome manifests exist for both platforms. |
| **Closure authority** | D08 / campaign logs. |
| **Residual limitation** | None. |

---

## F-13 — Codex gate has never been independently reviewed

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | Historical governance |
| **Root cause** | Neither Codex commission performed an independent review. Two earlier commissions in the same repository (D-TQR19, D-TDS30) had genuine fresh-context subagent reviews, so the precedent existed. |
| **Affected contract** | Independent assurance of the Codex 90% gate. |
| **Required corrective action** | Commission an independent review of the final candidate. The review must be a fresh-context read-only agent that falsifies the commission's conclusions. |
| **Regression witness** | Independent reviewer's record exists with findings resolved or explicitly accepted. |
| **Qualification gate** | Independent reviewer's record exists with findings. |
| **Closure authority** | Independent reviewer's report (D17). |
| **Residual limitation** | If independent review cannot be completed, assurance is WITHHELD and disposition C stands. |

---

## Summary: Closure Authority Mapping

| Finding | Closure Authority | Phase |
|---------|-------------------|-------|
| F-01 | Windows campaign with engine manifest + reconciliation | B / F |
| F-02 | Workflow change + test run | B |
| F-03 | Windows campaign completes to reconciliation | B |
| F-04 | Campaign log analysis | B |
| F-05 | Per-mutant adjudication register (D08) | D |
| F-06 | Test execution on both platforms | C / E |
| F-06 | Transition register (D07/D14) | C / F |
| F-08 | Per-test outcome manifests | B / F |
| F-09 | Campaign logs with SDK | B / F |
| F-10 | Erratum record (D15) | A (already done) |
| F-11 | Determinism series log | A / E |
| F-12 | Per-test outcome manifests | B / F |
| F-13 | Independent reviewer record (D17) | H |
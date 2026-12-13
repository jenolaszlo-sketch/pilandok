# D-TQR02 - Outstanding Windows Codex campaign reconciliation (run 49152301586)

**Date:** 2026-12-13 (UTC) · **Run:** 49152301586, `windows-latest`, commit `3070baf`, mode `security-codex`, dispatched 2026-12-13T19:18:06Z under PILANDOK-TEST-QUALITY-01 (D-TQ20a).

## 1. What happened to the run

- The mutation **engine completed** on Windows at 19:57:23Z (elapsed 36:40): `902 total mutants will be tested`, **Killed 502 / Survived 365 / Timeout 35 / Errors 0**, final framework score **59.53 %** (below the configured 85 % break threshold, engine exit non-zero - expected and propagated by design).
- The runner **step then hung**: at cancellation (~20:49Z, ~52 min after engine exit) the step was still `in_progress`. Root cause identified in `mutation/run-mutation.ps1`: the engine was invoked as `dotnet @args 2>&1 | Tee-Object ...`; on Windows a grandchild process inheriting the stdout pipe handle keeps the pipeline open after the engine exits, so `Retention-Step` (which copies `StrykerOutput/<latest>` into the evidence tree and writes the manifest) **never executed**. Attempt 1 (run 49050538965) lost its report the same way via the pre-fix script; the partial fix (EAP=Continue + exit propagation) fixed the *exit code* but not the *hang*.
- The run was cancelled by this commission at ~20:49Z. Step "Upload raw mutation reports" had already succeeded: artifact `mutation-campaign-security-codex-49152301586` (1 785 480 bytes) was downloaded to `D:\temp\PILANDOK-TEST-QUALITY-01\campaigns\` and preserved.

## 2. What the artifact contains - and what it does not

- Contains: the inherited `logs/mutation/**` tree at `3070baf` (baseline + remediation evidence, all with their own manifests/reconciliation files - these reconcile cleanly), the smoke report set, and the **engine log** `stryker-security-codex-20261213-192037.log`.
- Does **not** contain: the per-mutant `mutation-report.json` for the Windows run (engine wrote it to `StrykerOutput/2026-12-13.19-20-42/reports/`, which was never retained). Running the independent verifier on the artifact exactly as D-TQ20a instructed (`Verify-MutationResults.ps1 -LogDir <artifact> -ExpectedCommit 3070baf... -ExpectedComponents security-codex -Strict`) returns **exit 2** (`manifest commit c460126... != expected 3070baf...`): the root manifest is the stale committed smoke manifest, proving no campaign report set was ever written for this run. The workflow conclusion alone was therefore **not** treated as evidence - per the commission mandate.

## 3. Genuine reconciliation achievable: engine-aggregate level

From the engine log (arithmetic re-computed, not copied):

| Leg | Tested | Killed | Survived | Timeout | DKR = K/(K+S) | Framework = (K+T)/tested |
|---|---|---|---|---|---|---|
| Linux (baseline, run at `f3feb8e`, the commissioned evidence) | 902 | 508 | 359 | 35 | **58.59 %** | 60.20 % |
| Windows (run 49152301586, `3070baf`) | 902 | 502 | 365 | 35 | **57.90 %** | 59.53 % |

- Identical tested population (902 = 1 353 generated − 243 CompileError − 208 Ignored), so the two legs are directly comparable at aggregate level.
- Delta: −6 killed / +6 survived (−0.69 DKR points). Direction and magnitude are consistent with a small number of platform-conditional branches (e.g. Windows path/casing semantics) behaving differently; **no per-mutant attribution is possible** because the per-mutant report was lost. That limitation is stated, not papered over.
- Conclusion: the Windows leg **corroborates** the Linux baseline at aggregate level (no anomalous divergence, no evidence of engine malfunction on Windows). It does not and cannot refine the survivor register.

## 4. Replacement execution decision and defect fix

- A replacement Windows execution is **not required for the predecessor's claims** (the commissioned measurement was the Linux leg), but the retention defect made any future Windows leg equally lossy, so it is fixed in this commission:
  - `mutation/run-mutation.ps1`: engine now invoked via `Start-Process -RedirectStandardOutput/-RedirectStandardError -Wait -PassThru` (no pipeline; exit code captured immediately; retention + manifest always run). Comment records run 49152301586 as the observed failure.
  - `.github/workflows/mutation-ci.yml`: added a `StrykerOutput/**` fallback artifact upload (`if-no-files-found: warn`) on smoke and campaign jobs, so raw engine output survives even if in-repo retention ever fails again.
- A full Windows re-measurement of the successor candidate is scheduled in Phase D/E of this commission (cross-platform campaigns), with the fixed runner; until it completes, Windows mutation evidence remains aggregate-level only (carried as a residual).

## Verdict

Run 49152301586 **reconciled to the extent the genuine evidence allows**: engine-aggregate counts preserved and arithmetically verified, per-mutant report established as unrecoverable (retention hang, root-caused and fixed), verifier behavior on the artifact documented (exit 2). No claim anywhere in this commission rests on the lost report.

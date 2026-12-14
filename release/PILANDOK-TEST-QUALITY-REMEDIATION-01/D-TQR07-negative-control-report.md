# D-TQR07 — Negative Control Report

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Runner script: `mutation/Invoke-NegativeControls-Remediation.ps1`
Raw evidence: `logs/negative-controls/negative-controls-remediation.json`
Framework: net10.0, local Windows host (pwsh 7)

## 1. Method

For each control a deliberate defect is injected into the production source,
the targeted witness is executed, and the run **must fail**. Before any
injection the targeted witness itself is executed and must be green
(per-control baseline: a witness that cannot fail is not evidence). After the
run the file is restored byte-for-byte and its SHA-256 re-checked, so the tree
cannot be left mutated.

## 2. Results — NC-R01..NC-R07 (commission controls)

| Control | Target boundary (production defect injected) | Witness | Outcome | Hash verified |
|---------|----------------------------------------------|---------|----------|---------------|
| NC-R01 | `ExecutableAdmission.VerifyBeforeLaunch`: non-rooted resolution returns early, skipping launch-time schema verification (the defect fixed under this commission) | `TQR_ADM12` | DETECTED (exit 1) | yes |
| NC-R02 | `CodexExecAdapter.ClassifyError`: usage-limit phrase only recognized from index 1 | `TQR_ADP30` | DETECTED (exit 1) | yes |
| NC-R03 | `WorkflowAuthor.Truncate`: truncation becomes exclusive at the bound | `TQR_AI76` | DETECTED (exit 1) | yes |
| NC-R04 | `PlanningLoop`: token-bound conjunction becomes a disjunction | `TQR_LP56` | DETECTED (exit 1) | yes |
| NC-R05 | `ZhinuPlanningExecutionHost.Flatten`: conditional then-branch no longer flattened | `TQR_DUR32` | DETECTED (exit 1) | yes |
| NC-R06 | `PlanningArtifactCatalog.PublishAsync`: records prepended instead of appended | `TQR_PL91` | DETECTED (exit 1) | yes |
| NC-R07 | `FileSystemArtifactRepository.ResolvePath`: repository-root escape guard removed | `TQR_PL109` | DETECTED (exit 1) | yes |

All seven controls detected their defect; every restore re-verified its
SHA-256. Exit code 0.

## 3. Predecessor controls — NC-01..NC-14 (continued)

`mutation/Invoke-NegativeControls.ps1` (Authorization component, NC-01..NC-14)
continues to run on every qualifying push/PR through the
`negative-controls` job of `.github/workflows/mutation-ci.yml`. Commission
pushes since `8e6163d` executed this job green; no Authorization production
code was touched by this commission, and the controls remain the detection
witness for that boundary.

## 4. Retired control (documented for completeness)

An earlier NC-R07 variant removed the temporary-file cleanup in
`WriteAsync`'s `finally`. It was retired because the staged temporary file only
exists after a *failed* move; on the success path the `finally` delete is
unreachable, so no observable witness can distinguish it (equivalence class
E2, D-TQR09). It was replaced by the repository-root escape control above,
which is observable.
# NEGATIVE_CONTROL_REPORT — PILANDOK-TEST-QUALITY-REMEDIATION-01

Policy artifact (ANDIRIT-MCP-PROD-01-R1): domain-specific negative controls
for each security/contract boundary touched by this commission, each
introducing a deliberate defect and verifying detection.

## Method

`mutation/Invoke-NegativeControls-Remediation.ps1` (net10.0). For each control
the targeted witness is executed **green before injection** (per-control
baseline — a witness that cannot fail is not evidence), the defect is injected
into the production source, the witness is re-executed and must **fail**, the
file is restored byte-for-byte and its SHA-256 re-checked, and the outcome is
recorded. Raw evidence:
`logs/negative-controls/negative-controls-remediation.json`; narrative:
`D-TQR07-negative-control-report.md`.

## Results

| Control | Boundary | Witness | Outcome | Hash verified |
|---------|----------|---------|----------|---------------|
| NC-R01 | `ExecutableAdmission.VerifyBeforeLaunch` launch-time schema verification (the defect fixed by this commission) | TQR_ADM12 | DETECTED | yes |
| NC-R02 | `CodexExecAdapter.ClassifyError` usage-limit position independence | TQR_ADP30 | DETECTED | yes |
| NC-R03 | `WorkflowAuthor.Truncate` inclusive bound | TQR_AI76 | DETECTED | yes |
| NC-R04 | `PlanningLoop` token-bound conjunction | TQR_LP56 | DETECTED | yes |
| NC-R05 | `ZhinuPlanningExecutionHost.Flatten` conditional then-branch traversal | TQR_DUR32 | DETECTED | yes |
| NC-R06 | `PlanningArtifactCatalog.PublishAsync` append ordering of the durable index | TQR_PL91 | DETECTED | yes |
| NC-R07 | `FileSystemArtifactRepository.ResolvePath` repository-root escape guard | TQR_PL109 | DETECTED | yes |

All seven controls detected their defect; all seven restores re-verified.
Exit code 0. The predecessor's Authorization controls (NC-01..NC-14) continue
to run on every push through the `negative-controls` job of `mutation-ci.yml`;
no Authorization production code was touched by this commission.
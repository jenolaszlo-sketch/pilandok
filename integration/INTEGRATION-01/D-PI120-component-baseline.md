# D-PI120 — Per-component mutation baseline (pre-remediation)

Baseline = campaign of D-PI119 against the candidate before Phase F witness tests.
Per-mutant machine-readable registers: `logs/mutation/mutants-<scope>.csv`
(exported from each `mutation-report.json`, fields: file, mutant id, status,
mutator, replacement, line, column).

| Component (scope) | Tested | Killed | Survived | Timeout | Score | Target (high/low/break) | Met? |
| --- | ---:| ---:| ---:| ---:| ---:| --- | --- |
| Penghou.Qingniao (runtime) | 2,892 | 2,892 | 0 | 0 | **100.00%** | 80/70/70 | yes |
| Penghou.Qingniao.Abstractions | 1,744 | 1,744 | 0 | 0 | **100.00%** | 80/70/70 | yes |
| Penghou.Guihua | 1,098 | 485 | 615 | 12 (+1 runtime) | **44.69%** | 80/70/70 | **no** — see D-PI122/D-PI143 (L6) |
| Penghou.Qingniao.Codex (security) | 902 | 499 | 371 | 32 | **58.87%** | 90/85/85 | **no** — Phase F |
| Penghou.Qingniao.Hufu (security) | 113 | 63 | 50 | 0 | **55.75%** | 90/85/85 | **no** — Phase F |

Survivor concentration (pre-remediation):
- Codex: `CodexExecAdapter.cs` 170, `WorkspacePathResolution.cs` 39,
  `CodexEnvironmentPolicy.cs` 34, `ExecutableAdmission.cs` 30,
  `WorkspaceAdmission.cs` 27, `CodexProcess.cs` 25, `WorkspaceIdentity.cs` 19,
  `CodexExecOptions.cs` 18, `CodexJsonlEvent.cs` 9 (371 total).
- Hufu: `HufuDelegationAuthorityPreflight.cs` 19, `HufuExecutionAttachment.cs` 15,
  `HufuProviderStartAuthorizer.cs` 16 (50 total).
- Guihua: `PlanningLoop.cs` 158, `FileSystemArtifactRepository.cs` 63,
  `PlanningArtifactCatalog.cs` 59, `CanonicalJsonContentHash.cs` 46,
  `PlanningGraphSummary.cs` 54, `PatchPreservationValidator.cs` 32 (615 total).

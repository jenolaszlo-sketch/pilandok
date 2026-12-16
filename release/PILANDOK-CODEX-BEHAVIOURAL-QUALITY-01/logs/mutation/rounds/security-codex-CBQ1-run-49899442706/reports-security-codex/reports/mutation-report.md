# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 40.91% | 18     | 26       | 0       | 0           | 6       | 0              | 0              | 18             | 26               | 50            |
| CodexExecAdapter.cs        | 76.04% | 292    | 98       | 19      | 0           | 92      | 101            | 0              | 311            | 98               | 602           |
| CodexExecOptions.cs        | 94.44% | 51     | 3        | 0       | 0           | 14      | 0              | 0              | 51             | 3                | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 79.09% | 83     | 23       | 4       | 0           | 28      | 7              | 0              | 87             | 23               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 76.56% | 49     | 15       | 0       | 0           | 21      | 42             | 0              | 49             | 15               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 46.15% | 12     | 14       | 0       | 0           | 5       | 13             | 0              | 12             | 14               | 44            |
| WorkspacePathResolution.cs | 67.05% | 57     | 29       | 2       | 0           | 27      | 16             | 0              | 59             | 29               | 131           |

## The final mutation score is 74.47%

### *Coverage Thresholds: high:90 low:85 break:85*

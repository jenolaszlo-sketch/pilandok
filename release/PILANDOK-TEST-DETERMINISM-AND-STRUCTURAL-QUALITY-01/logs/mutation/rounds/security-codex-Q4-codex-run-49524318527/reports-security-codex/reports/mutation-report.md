# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 40.91% | 18     | 26       | 0       | 0           | 6       | 0              | 0              | 18             | 26               | 50            |
| CodexExecAdapter.cs        | 75.55% | 285    | 100      | 24      | 0           | 92      | 101            | 0              | 309            | 100              | 602           |
| CodexExecOptions.cs        | 96.30% | 52     | 2        | 0       | 0           | 14      | 0              | 0              | 52             | 2                | 68            |
| CodexJsonlEvent.cs         | 92.45% | 49     | 4        | 0       | 0           | 1       | 23             | 0              | 49             | 4                | 77            |
| CodexProcess.cs            | 79.09% | 83     | 23       | 4       | 0           | 28      | 7              | 0              | 87             | 23               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 76.56% | 49     | 15       | 0       | 0           | 21      | 42             | 0              | 49             | 15               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 50.00% | 13     | 13       | 0       | 0           | 5       | 13             | 0              | 13             | 13               | 44            |
| WorkspacePathResolution.cs | 67.05% | 57     | 29       | 2       | 0           | 27      | 16             | 0              | 59             | 29               | 131           |

## The final mutation score is 74.58%

### *Coverage Thresholds: high:90 low:85 break:85*

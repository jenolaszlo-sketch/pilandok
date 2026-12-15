# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 40.91% | 18     | 26       | 0       | 0           | 6       | 0              | 0              | 18             | 26               | 50            |
| CodexExecAdapter.cs        | 60.39% | 216    | 162      | 31      | 0           | 92      | 101            | 0              | 247            | 162              | 602           |
| CodexExecOptions.cs        | 70.37% | 38     | 16       | 0       | 0           | 14      | 0              | 0              | 38             | 16               | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 78.18% | 83     | 24       | 3       | 0           | 28      | 7              | 0              | 86             | 24               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 76.56% | 49     | 15       | 0       | 0           | 21      | 42             | 0              | 49             | 15               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 50.00% | 13     | 13       | 0       | 0           | 5       | 13             | 0              | 13             | 13               | 44            |
| WorkspacePathResolution.cs | 52.27% | 45     | 42       | 1       | 0           | 27      | 16             | 0              | 46             | 42               | 131           |

## The final mutation score is 64.48%

### *Coverage Thresholds: high:90 low:85 break:85*

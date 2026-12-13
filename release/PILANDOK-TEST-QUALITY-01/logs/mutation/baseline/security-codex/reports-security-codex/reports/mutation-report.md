# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 22.73% | 10     | 34       | 0       | 0           | 6       | 0              | 0              | 10             | 34               | 50            |
| CodexExecAdapter.cs        | 58.44% | 208    | 170      | 31      | 0           | 92      | 101            | 0              | 239            | 170              | 602           |
| CodexExecOptions.cs        | 70.37% | 38     | 16       | 0       | 0           | 14      | 0              | 0              | 38             | 16               | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 77.27% | 82     | 25       | 3       | 0           | 28      | 7              | 0              | 85             | 25               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 52.31% | 34     | 31       | 0       | 0           | 20      | 42             | 0              | 34             | 31               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 42.31% | 11     | 15       | 0       | 0           | 5       | 13             | 0              | 11             | 15               | 44            |
| WorkspacePathResolution.cs | 47.73% | 41     | 46       | 1       | 0           | 27      | 16             | 0              | 42             | 46               | 131           |

## The final mutation score is 60.20%

### *Coverage Thresholds: high:90 low:85 break:85*

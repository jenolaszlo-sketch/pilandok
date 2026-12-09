# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 22.73% | 10     | 34       | 0       | 0           | 6       | 0              | 0              | 10             | 34               | 50            |
| CodexExecAdapter.cs        | 58.44% | 212    | 170      | 27      | 0           | 92      | 101            | 0              | 239            | 170              | 602           |
| CodexExecOptions.cs        | 66.67% | 35     | 18       | 1       | 0           | 14      | 0              | 0              | 36             | 18               | 68            |
| CodexJsonlEvent.cs         | 83.02% | 44     | 9        | 0       | 0           | 1       | 23             | 0              | 44             | 9                | 77            |
| CodexProcess.cs            | 77.27% | 82     | 25       | 3       | 0           | 28      | 7              | 0              | 85             | 25               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 53.85% | 35     | 30       | 0       | 0           | 20      | 42             | 0              | 35             | 30               | 127           |
| WorkspaceAdmission.cs      | 49.06% | 26     | 27       | 0       | 0           | 15      | 41             | 0              | 26             | 27               | 109           |
| WorkspaceIdentity.cs       | 26.92% | 7      | 19       | 0       | 0           | 5       | 13             | 0              | 7              | 19               | 44            |
| WorkspacePathResolution.cs | 55.68% | 48     | 39       | 1       | 0           | 27      | 16             | 0              | 49             | 39               | 131           |

## The final mutation score is 58.87%

### *Coverage Thresholds: high:90 low:85 break:85*

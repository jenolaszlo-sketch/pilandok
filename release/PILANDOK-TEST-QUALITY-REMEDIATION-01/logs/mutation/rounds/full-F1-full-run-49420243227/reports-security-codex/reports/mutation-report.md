# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 43.18% | 19     | 25       | 0       | 0           | 6       | 0              | 0              | 19             | 25               | 50            |
| CodexExecAdapter.cs        | 75.31% | 281    | 101      | 27      | 0           | 92      | 101            | 0              | 308            | 101              | 602           |
| CodexExecOptions.cs        | 94.44% | 51     | 3        | 0       | 0           | 14      | 0              | 0              | 51             | 3                | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 80.91% | 86     | 21       | 3       | 0           | 28      | 7              | 0              | 89             | 21               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 78.12% | 50     | 14       | 0       | 0           | 21      | 42             | 0              | 50             | 14               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 46.15% | 12     | 14       | 0       | 0           | 5       | 13             | 0              | 12             | 14               | 44            |
| WorkspacePathResolution.cs | 68.18% | 58     | 28       | 2       | 0           | 27      | 16             | 0              | 60             | 28               | 131           |

## The final mutation score is 74.69%

### *Coverage Thresholds: high:90 low:85 break:85*

# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 43.18% | 19     | 25       | 0       | 0           | 6       | 0              | 0              | 19             | 25               | 50            |
| CodexExecAdapter.cs        | 78.00% | 294    | 90       | 25      | 0           | 92      | 101            | 0              | 319            | 90               | 602           |
| CodexExecOptions.cs        | 96.30% | 52     | 2        | 0       | 0           | 14      | 0              | 0              | 52             | 2                | 68            |
| CodexJsonlEvent.cs         | 92.45% | 49     | 4        | 0       | 0           | 1       | 23             | 0              | 49             | 4                | 77            |
| CodexProcess.cs            | 83.64% | 89     | 18       | 3       | 0           | 28      | 7              | 0              | 92             | 18               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 85.94% | 55     | 9        | 0       | 0           | 21      | 42             | 0              | 55             | 9                | 127           |
| WorkspaceAdmission.cs      | 84.91% | 45     | 8        | 0       | 0           | 15      | 41             | 0              | 45             | 8                | 109           |
| WorkspaceIdentity.cs       | 73.08% | 19     | 7        | 0       | 0           | 5       | 13             | 0              | 19             | 7                | 44            |
| WorkspacePathResolution.cs | 84.09% | 72     | 14       | 2       | 0           | 27      | 16             | 0              | 74             | 14               | 131           |

## The final mutation score is 80.36%

### *Coverage Thresholds: high:90 low:85 break:85*

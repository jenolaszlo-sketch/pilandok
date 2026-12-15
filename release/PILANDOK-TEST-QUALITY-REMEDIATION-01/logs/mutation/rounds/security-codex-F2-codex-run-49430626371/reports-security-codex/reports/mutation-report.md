# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 45.45% | 20     | 24       | 0       | 0           | 6       | 0              | 0              | 20             | 24               | 50            |
| CodexExecAdapter.cs        | 76.53% | 286    | 96       | 27      | 0           | 92      | 101            | 0              | 313            | 96               | 602           |
| CodexExecOptions.cs        | 94.44% | 51     | 3        | 0       | 0           | 14      | 0              | 0              | 51             | 3                | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 79.09% | 85     | 23       | 2       | 0           | 28      | 7              | 0              | 87             | 23               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 76.56% | 49     | 15       | 0       | 0           | 21      | 42             | 0              | 49             | 15               | 127           |
| WorkspaceAdmission.cs      | 69.81% | 37     | 16       | 0       | 0           | 15      | 41             | 0              | 37             | 16               | 109           |
| WorkspaceIdentity.cs       | 50.00% | 13     | 13       | 0       | 0           | 5       | 13             | 0              | 13             | 13               | 44            |
| WorkspacePathResolution.cs | 68.18% | 58     | 28       | 2       | 0           | 27      | 16             | 0              | 60             | 28               | 131           |

## The final mutation score is 75.25%

### *Coverage Thresholds: high:90 low:85 break:85*

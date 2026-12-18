# Mutation Testing Summary

| File                       | Score   | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------- | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 100.00% | 44     | 0        | 0       | 0           | 6       | 0              | 0              | 44             | 0                | 50            |
| CodexExecAdapter.cs        | 85.33%  | 334    | 60       | 15      | 0           | 92      | 101            | 0              | 349            | 60               | 602           |
| CodexExecOptions.cs        | 94.44%  | 51     | 3        | 0       | 0           | 14      | 0              | 0              | 51             | 3                | 68            |
| CodexJsonlEvent.cs         | 90.57%  | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 78.18%  | 81     | 24       | 5       | 0           | 28      | 7              | 0              | 86             | 24               | 145           |
| CodexSandboxMode.cs        | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 76.56%  | 49     | 15       | 0       | 0           | 21      | 42             | 0              | 49             | 15               | 127           |
| WorkspaceAdmission.cs      | 49.06%  | 26     | 27       | 0       | 0           | 15      | 41             | 0              | 26             | 27               | 109           |
| WorkspaceIdentity.cs       | 26.92%  | 7      | 19       | 0       | 0           | 5       | 13             | 0              | 7              | 19               | 44            |
| WorkspacePathResolution.cs | 76.14%  | 66     | 21       | 1       | 0           | 27      | 16             | 0              | 67             | 21               | 131           |

## The final mutation score is 80.69%

### *Coverage Thresholds: high:90 low:85 break:85*

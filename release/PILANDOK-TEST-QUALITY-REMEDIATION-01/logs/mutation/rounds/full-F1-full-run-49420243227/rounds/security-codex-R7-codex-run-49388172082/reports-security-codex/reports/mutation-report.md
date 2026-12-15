# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 40.91% | 18     | 26       | 0       | 0           | 6       | 0              | 0              | 18             | 26               | 50            |
| CodexExecAdapter.cs        | 78.48% | 292    | 88       | 29      | 0           | 92      | 101            | 0              | 321            | 88               | 602           |
| CodexExecOptions.cs        | 94.44% | 51     | 3        | 0       | 0           | 14      | 0              | 0              | 51             | 3                | 68            |
| CodexJsonlEvent.cs         | 92.45% | 49     | 4        | 0       | 0           | 1       | 23             | 0              | 49             | 4                | 77            |
| CodexProcess.cs            | 78.18% | 83     | 24       | 3       | 0           | 28      | 7              | 0              | 86             | 24               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 78.12% | 50     | 14       | 0       | 0           | 21      | 42             | 0              | 50             | 14               | 127           |
| WorkspaceAdmission.cs      | 71.70% | 38     | 15       | 0       | 0           | 15      | 41             | 0              | 38             | 15               | 109           |
| WorkspaceIdentity.cs       | 46.15% | 12     | 14       | 0       | 0           | 5       | 13             | 0              | 12             | 14               | 44            |
| WorkspacePathResolution.cs | 70.45% | 60     | 26       | 2       | 0           | 27      | 16             | 0              | 62             | 26               | 131           |

## The final mutation score is 76.25%

### *Coverage Thresholds: high:90 low:85 break:85*

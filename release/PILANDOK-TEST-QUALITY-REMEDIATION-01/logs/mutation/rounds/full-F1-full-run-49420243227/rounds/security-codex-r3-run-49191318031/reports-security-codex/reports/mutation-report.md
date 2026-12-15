# Mutation Testing Summary

| File                       | Score  | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| -------------------------- | ------ | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CodexEnvironmentPolicy.cs  | 43.18% | 19     | 25       | 0       | 0           | 6       | 0              | 0              | 19             | 25               | 50            |
| CodexExecAdapter.cs        | 73.59% | 277    | 108      | 24      | 0           | 92      | 101            | 0              | 301            | 108              | 602           |
| CodexExecOptions.cs        | 96.30% | 52     | 2        | 0       | 0           | 14      | 0              | 0              | 52             | 2                | 68            |
| CodexJsonlEvent.cs         | 90.57% | 48     | 5        | 0       | 0           | 1       | 23             | 0              | 48             | 5                | 77            |
| CodexProcess.cs            | 78.18% | 83     | 24       | 3       | 0           | 28      | 7              | 0              | 86             | 24               | 145           |
| CodexSandboxMode.cs        | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CodexTerminationReport.cs  | N\/A   | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ExecutableAdmission.cs     | 82.81% | 53     | 11       | 0       | 0           | 21      | 42             | 0              | 53             | 11               | 127           |
| WorkspaceAdmission.cs      | 67.92% | 36     | 17       | 0       | 0           | 15      | 41             | 0              | 36             | 17               | 109           |
| WorkspaceIdentity.cs       | 50.00% | 13     | 13       | 0       | 0           | 5       | 13             | 0              | 13             | 13               | 44            |
| WorkspacePathResolution.cs | 73.86% | 63     | 23       | 2       | 0           | 27      | 16             | 0              | 65             | 23               | 131           |

## The final mutation score is 74.69%

### *Coverage Thresholds: high:90 low:85 break:85*

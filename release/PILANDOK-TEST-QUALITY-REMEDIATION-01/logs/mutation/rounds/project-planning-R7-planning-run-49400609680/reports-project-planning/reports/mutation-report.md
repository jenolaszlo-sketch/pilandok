# Mutation Testing Summary

| File                                 | Score   | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| ------------------------------------ | ------- | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| ArtifactEnvelope.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactIntegrityException.cs        | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactReference.cs                 | 0.00%   | 0      | 1        | 0       | 0           | 0       | 0              | 0              | 0              | 1                | 1             |
| ArtifactStatus.cs                    | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactWriteRequest.cs              | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CanonicalJsonContentHash.cs          | 79.03%  | 49     | 13       | 0       | 0           | 6       | 2              | 0              | 49             | 13               | 70            |
| FileSystemArtifactRepository.cs      | 79.80%  | 79     | 20       | 0       | 0           | 22      | 2              | 0              | 79             | 20               | 123           |
| IArtifactRepository.cs               | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPlanningArtifactCatalog.cs          | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PatchPreservationValidator.cs        | 92.59%  | 50     | 4        | 0       | 0           | 11      | 11             | 0              | 50             | 4                | 76            |
| PlanningArtifactCatalog.cs           | 75.61%  | 85     | 30       | 8       | 0           | 22      | 0              | 0              | 93             | 30               | 145           |
| PlanningArtifactImpact.cs            | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactIndex.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactKey.cs               | 100.00% | 1      | 0        | 0       | 0           | 0       | 0              | 0              | 1              | 0                | 1             |
| PlanningArtifactNotFoundException.cs | 100.00% | 2      | 0        | 0       | 0           | 0       | 0              | 0              | 2              | 0                | 2             |
| PlanningArtifactRecord.cs            | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactState.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactVersion.cs           | 100.00% | 1      | 0        | 0       | 0           | 0       | 0              | 0              | 1              | 0                | 1             |
| PlanningCheckpoint.cs                | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDecision.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDesignIdentity.cs            | 11.11%  | 1      | 8        | 0       | 0           | 1       | 1              | 0              | 1              | 8                | 11            |
| PlanningGraph.cs                     | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningGraphFragments.cs            | 96.61%  | 56     | 2        | 1       | 0           | 24      | 2              | 0              | 57             | 2                | 85            |
| PlanningGraphSummary.cs              | 96.43%  | 54     | 2        | 0       | 0           | 4       | 19             | 0              | 54             | 2                | 79            |
| PlanningLoop.cs                      | 82.27%  | 230    | 50       | 2       | 0           | 56      | 31             | 3              | 232            | 50               | 372           |
| PlanningLoopContracts.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningLoopPolicy.cs                | 100.00% | 35     | 0        | 0       | 0           | 1       | 0              | 0              | 35             | 0                | 36            |
| PlanningLoopSeams.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStageCatalogueSummary.cs     | 100.00% | 18     | 0        | 0       | 0           | 2       | 7              | 0              | 18             | 0                | 27            |
| PlanningStageDefinition.cs           | 94.83%  | 55     | 3        | 0       | 0           | 5       | 3              | 0              | 55             | 3                | 66            |
| PlanningStagePlan.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStageRunner.cs               | 86.21%  | 25     | 4        | 0       | 0           | 8       | 1              | 0              | 25             | 4                | 38            |
| PlanningStageValidator.cs            | 90.00%  | 89     | 10       | 1       | 0           | 30      | 0              | 0              | 90             | 10               | 130           |
| PublishPlanningArtifactRequest.cs    | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatch.cs                     | 100.00% | 5      | 0        | 0       | 0           | 0       | 0              | 0              | 5              | 0                | 5             |
| WorkflowPatchApplier.cs              | 88.79%  | 102    | 13       | 1       | 0           | 35      | 2              | 0              | 103            | 13               | 153           |

## The final mutation score is 85.59%

### *Coverage Thresholds: high:80 low:70 break:70*

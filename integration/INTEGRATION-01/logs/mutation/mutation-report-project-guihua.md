# Mutation Testing Summary

| File                                 | Score   | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| ------------------------------------ | ------- | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| ArtifactEnvelope.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactIntegrityException.cs        | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactReference.cs                 | 0.00%   | 0      | 1        | 0       | 0           | 0       | 0              | 0              | 0              | 1                | 1             |
| ArtifactStatus.cs                    | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| ArtifactWriteRequest.cs              | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| CanonicalJsonContentHash.cs          | 25.81%  | 16     | 46       | 0       | 0           | 6       | 2              | 0              | 16             | 46               | 70            |
| FileSystemArtifactRepository.cs      | 36.36%  | 36     | 63       | 0       | 0           | 22      | 2              | 0              | 36             | 63               | 123           |
| IArtifactRepository.cs               | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPlanningArtifactCatalog.cs          | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PatchPreservationValidator.cs        | 40.74%  | 22     | 32       | 0       | 0           | 11      | 11             | 0              | 22             | 32               | 76            |
| PlanningArtifactCatalog.cs           | 52.03%  | 56     | 59       | 8       | 0           | 22      | 0              | 0              | 64             | 59               | 145           |
| PlanningArtifactImpact.cs            | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactIndex.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactKey.cs               | 100.00% | 1      | 0        | 0       | 0           | 0       | 0              | 0              | 1              | 0                | 1             |
| PlanningArtifactNotFoundException.cs | 0.00%   | 0      | 2        | 0       | 0           | 0       | 0              | 0              | 0              | 2                | 2             |
| PlanningArtifactRecord.cs            | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactState.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningArtifactVersion.cs           | 100.00% | 1      | 0        | 0       | 0           | 0       | 0              | 0              | 1              | 0                | 1             |
| PlanningCheckpoint.cs                | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDecision.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDesignIdentity.cs            | 11.11%  | 1      | 8        | 0       | 0           | 1       | 1              | 0              | 1              | 8                | 11            |
| PlanningGraph.cs                     | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningGraphFragments.cs            | 69.49%  | 40     | 18       | 1       | 0           | 24      | 2              | 0              | 41             | 18               | 85            |
| PlanningGraphSummary.cs              | 3.57%   | 2      | 54       | 0       | 0           | 4       | 19             | 0              | 2              | 54               | 79            |
| PlanningLoop.cs                      | 44.37%  | 125    | 158      | 1       | 0           | 56      | 31             | 1              | 126            | 158              | 372           |
| PlanningLoopContracts.cs             | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningLoopPolicy.cs                | 40.00%  | 14     | 21       | 0       | 0           | 1       | 0              | 0              | 14             | 21               | 36            |
| PlanningLoopSeams.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStageCatalogueSummary.cs     | 22.22%  | 4      | 14       | 0       | 0           | 2       | 7              | 0              | 4              | 14               | 27            |
| PlanningStageDefinition.cs           | 62.07%  | 36     | 22       | 0       | 0           | 5       | 3              | 0              | 36             | 22               | 66            |
| PlanningStagePlan.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStageRunner.cs               | 41.38%  | 12     | 17       | 0       | 0           | 8       | 1              | 0              | 12             | 17               | 38            |
| PlanningStageValidator.cs            | 56.00%  | 55     | 44       | 1       | 0           | 30      | 0              | 0              | 56             | 44               | 130           |
| PublishPlanningArtifactRequest.cs    | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatch.cs                     | 80.00%  | 4      | 1        | 0       | 0           | 0       | 0              | 0              | 4              | 1                | 5             |
| WorkflowPatchApplier.cs              | 52.59%  | 60     | 55       | 1       | 0           | 35      | 2              | 0              | 61             | 55               | 153           |

## The final mutation score is 44.69%

### *Coverage Thresholds: high:80 low:70 break:70*

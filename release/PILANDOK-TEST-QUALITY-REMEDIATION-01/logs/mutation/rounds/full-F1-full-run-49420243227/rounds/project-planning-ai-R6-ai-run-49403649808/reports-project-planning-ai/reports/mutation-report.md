# Mutation Testing Summary

| File                              | Score   | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| --------------------------------- | ------- | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CatalogueSummaryBuilder.cs        | 89.47%  | 17     | 2        | 0       | 0           | 3       | 2              | 0              | 17             | 2                | 24            |
| EmbeddedPromptLoader.cs           | 80.00%  | 12     | 3        | 0       | 0           | 1       | 0              | 0              | 12             | 3                | 16            |
| FilePromptLoader.cs               | 90.00%  | 18     | 2        | 0       | 0           | 2       | 1              | 0              | 18             | 2                | 23            |
| ILlmPromptContext.cs              | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptBuilder.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptLoader.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptTemplateEngine.cs          | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| LlmPlanningDecider.cs             | 81.25%  | 25     | 6        | 1       | 0           | 8       | 2              | 0              | 26             | 6                | 42            |
| PlanningBootstrapPromptBuilder.cs | 100.00% | 11     | 0        | 0       | 0           | 1       | 0              | 0              | 11             | 0                | 12            |
| PlanningBootstrapPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDecisionPromptBuilder.cs  | 88.89%  | 32     | 4        | 0       | 0           | 2       | 0              | 0              | 32             | 4                | 38            |
| PlanningDecisionPromptContext.cs  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStagePlanProposer.cs      | 81.82%  | 44     | 10       | 1       | 0           | 9       | 3              | 0              | 45             | 10               | 67            |
| PromptBuilderBase.cs              | 80.00%  | 4      | 1        | 0       | 0           | 1       | 0              | 0              | 4              | 1                | 6             |
| PromptTemplate.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PromptTemplateException.cs        | 100.00% | 2      | 0        | 0       | 0           | 0       | 0              | 0              | 2              | 0                | 2             |
| ScribanPromptTemplateEngine.cs    | 57.14%  | 8      | 6        | 0       | 0           | 4       | 8              | 0              | 8              | 6                | 26            |
| WorkflowAuthor.cs                 | 73.12%  | 67     | 25       | 1       | 0           | 13      | 2              | 0              | 68             | 25               | 108           |
| WorkflowAuthoringPromptBuilder.cs | 94.44%  | 17     | 1        | 0       | 0           | 2       | 2              | 0              | 17             | 1                | 22            |
| WorkflowAuthoringPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchPromptBuilder.cs     | 100.00% | 12     | 0        | 0       | 0           | 2       | 0              | 0              | 12             | 0                | 14            |
| WorkflowPatchPromptContext.cs     | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchProposer.cs          | 90.32%  | 83     | 9        | 1       | 0           | 18      | 7              | 0              | 84             | 9                | 118           |

## The final mutation score is 83.76%

### *Coverage Thresholds: high:85 low:75 break:0*

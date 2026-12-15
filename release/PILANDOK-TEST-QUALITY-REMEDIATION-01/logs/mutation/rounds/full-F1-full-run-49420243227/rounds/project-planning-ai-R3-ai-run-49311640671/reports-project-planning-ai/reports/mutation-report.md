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
| LlmPlanningDecider.cs             | 78.12%  | 24     | 7        | 1       | 0           | 8       | 2              | 0              | 25             | 7                | 42            |
| PlanningBootstrapPromptBuilder.cs | 36.36%  | 4      | 7        | 0       | 0           | 1       | 0              | 0              | 4              | 7                | 12            |
| PlanningBootstrapPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDecisionPromptBuilder.cs  | 66.67%  | 24     | 12       | 0       | 0           | 2       | 0              | 0              | 24             | 12               | 38            |
| PlanningDecisionPromptContext.cs  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStagePlanProposer.cs      | 41.82%  | 23     | 32       | 0       | 0           | 9       | 3              | 0              | 23             | 32               | 67            |
| PromptBuilderBase.cs              | 80.00%  | 4      | 1        | 0       | 0           | 1       | 0              | 0              | 4              | 1                | 6             |
| PromptTemplate.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PromptTemplateException.cs        | 100.00% | 2      | 0        | 0       | 0           | 0       | 0              | 0              | 2              | 0                | 2             |
| ScribanPromptTemplateEngine.cs    | 57.14%  | 8      | 6        | 0       | 0           | 4       | 8              | 0              | 8              | 6                | 26            |
| WorkflowAuthor.cs                 | 66.67%  | 61     | 31       | 1       | 0           | 13      | 2              | 0              | 62             | 31               | 108           |
| WorkflowAuthoringPromptBuilder.cs | 55.56%  | 10     | 8        | 0       | 0           | 2       | 2              | 0              | 10             | 8                | 22            |
| WorkflowAuthoringPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchPromptBuilder.cs     | 33.33%  | 4      | 8        | 0       | 0           | 2       | 0              | 0              | 4              | 8                | 14            |
| WorkflowPatchPromptContext.cs     | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchProposer.cs          | 79.57%  | 73     | 19       | 1       | 0           | 18      | 7              | 0              | 74             | 19               | 118           |

## The final mutation score is 67.53%

### *Coverage Thresholds: high:85 low:75 break:0*

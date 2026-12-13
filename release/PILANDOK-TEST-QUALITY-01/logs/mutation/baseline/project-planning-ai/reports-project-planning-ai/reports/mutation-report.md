# Mutation Testing Summary

| File                              | Score   | Killed | Survived | Timeout | No Coverage | Ignored | Compile Errors | Runtime Errors | Total Detected | Total Undetected | Total Mutants |
| --------------------------------- | ------- | ------ | -------- | ------- | ----------- | ------- | -------------- | -------------- | -------------- | ---------------- | ------------- |
| CatalogueSummaryBuilder.cs        | 0.00%   | 0      | 19       | 0       | 0           | 3       | 2              | 0              | 0              | 19               | 24            |
| EmbeddedPromptLoader.cs           | 46.67%  | 7      | 8        | 0       | 0           | 1       | 0              | 0              | 7              | 8                | 16            |
| FilePromptLoader.cs               | 50.00%  | 10     | 10       | 0       | 0           | 2       | 1              | 0              | 10             | 10               | 23            |
| ILlmPromptContext.cs              | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptBuilder.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptLoader.cs                  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| IPromptTemplateEngine.cs          | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| LlmPlanningDecider.cs             | 34.38%  | 11     | 21       | 0       | 0           | 8       | 2              | 0              | 11             | 21               | 42            |
| PlanningBootstrapPromptBuilder.cs | 36.36%  | 4      | 7        | 0       | 0           | 1       | 0              | 0              | 4              | 7                | 12            |
| PlanningBootstrapPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningDecisionPromptBuilder.cs  | 25.00%  | 9      | 27       | 0       | 0           | 2       | 0              | 0              | 9              | 27               | 38            |
| PlanningDecisionPromptContext.cs  | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PlanningStagePlanProposer.cs      | 41.82%  | 23     | 32       | 0       | 0           | 9       | 3              | 0              | 23             | 32               | 67            |
| PromptBuilderBase.cs              | 60.00%  | 3      | 2        | 0       | 0           | 1       | 0              | 0              | 3              | 2                | 6             |
| PromptTemplate.cs                 | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| PromptTemplateException.cs        | 100.00% | 2      | 0        | 0       | 0           | 0       | 0              | 0              | 2              | 0                | 2             |
| ScribanPromptTemplateEngine.cs    | 57.14%  | 8      | 6        | 0       | 0           | 4       | 8              | 0              | 8              | 6                | 26            |
| WorkflowAuthor.cs                 | 32.26%  | 29     | 63       | 1       | 0           | 13      | 2              | 0              | 30             | 63               | 108           |
| WorkflowAuthoringPromptBuilder.cs | 55.56%  | 10     | 8        | 0       | 0           | 2       | 2              | 0              | 10             | 8                | 22            |
| WorkflowAuthoringPromptContext.cs | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchPromptBuilder.cs     | 33.33%  | 4      | 8        | 0       | 0           | 2       | 0              | 0              | 4              | 8                | 14            |
| WorkflowPatchPromptContext.cs     | N\/A    | 0      | 0        | 0       | 0           | 0       | 0              | 0              | 0              | 0                | 0             |
| WorkflowPatchProposer.cs          | 48.39%  | 44     | 48       | 1       | 0           | 18      | 7              | 0              | 45             | 48               | 118           |

## The final mutation score is 39.06%

### *Coverage Thresholds: high:85 low:75 break:0*

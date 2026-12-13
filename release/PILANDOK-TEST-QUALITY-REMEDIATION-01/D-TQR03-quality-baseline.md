# D-TQR03 - Seven-component quality baseline (authoritative, admitted)

**Date:** 2026-12-13 (UTC) · **Source of truth:** `quality/component-quality-baseline.json` (validated by `mutation/Test-QualityBaseline.ps1`, arithmetic re-derived from raw counts). Tiers/thresholds unchanged from PILANDOK-TEST-QUALITY-01; no reclassification (would require separate owner authorization).

Metric: **DKR = killed / (killed + survived)** in percent; framework score = (killed+timeout)/(killed+timeout+survived) reported alongside. Populations are total generated mutants; DKR denominators exclude CompileError/Ignored/RuntimeError by definition.

| # | Component (mode) | Tier | Threshold | Population | Killed | Survived | Timeout | CompileError | Ignored | Other | **Baseline DKR** | Framework | Gate |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Pilandok.Execution.Codex (`security-codex`) | critical | ≥ 90 % | 1 353 | 508 | 359 | 35 | 243 | 208 | RE 0 | **58.59 %** | 60.20 % | **FAIL** |
| 2 | Pilandok.Execution.Authorization (`security-authorization`) | critical | ≥ 90 % | 162 | 102 | 11 | 0 | 26 | 23 | RE 0 | **90.27 %** | 90.27 % | PASS (remediated, must not regress) |
| 3 | Pilandok.Execution (`project-execution`) | high | ≥ 85 % | 3 548 | 2 888 | 0 | 4 | 152 | 504 | RE 0 | **100 %** | 100 % | PASS |
| 4 | Pilandok.Execution.Abstractions (`project-execution-abstractions`) | high | ≥ 85 % | 2 213 | 1 744 | 0 | 0 | 62 | 407 | RE 0 | **100 %** | 100 % | PASS |
| 5 | Pilandok.Planning (`project-planning`) | high | ≥ 85 % | 1 421 | 486 | 614 | 12 | 81 | 227 | RE 1 | **44.18 %** | 44.78 % | **FAIL** |
| 6 | Pilandok.Planning.AI (`project-planning-ai`) | medium | ≥ 80 % | 518 | 164 | 259 | 2 | 27 | 66 | RE 0 | **38.77 %** | 39.06 % | **FAIL** |
| 7 | Pilandok.Planning.Durable (`project-planning-durable`) | medium | ≥ 80 % | 170 | 40 | 94 | 2 | 7 | 27 | RE 0 | **29.85 %** | 30.88 % | **FAIL** |

Executable (DKR-denominator) populations: codex 867, authorization 113, execution 2 888, abstractions 1 744, planning 1 100, planning-ai 423, planning-durable 134. Totals reconcile: 9 385 generated; CompileError 598; Ignored 8 787 (D-TQ11).

Required kills to reach gate (test-only remediation, population frozen):

| Component | Needed DKR | Allowed survivors at gate (approx.) | Survivors now | **To kill** |
|---|---|---|---|---|
| Codex | ≥ 90 % | ≤ 86 | 359 | **≥ 273** |
| Planning | ≥ 85 % | ≤ 86 | 614 | **≥ 528** |
| Planning.AI | ≥ 80 % | ≤ 54 | 259 | **≥ 205** |
| Planning.Durable | ≥ 80 % | ≤ 9 | 94 | **≥ 85** |

(Exact: S ≤ K/9 for 90 %, S ≤ 3K/17 for 85 %, S ≤ K/4 for 80 %; with K = executable − S.)

## Survivor concentration (from `survivors/register-*.csv`, counted at admission)

- **Codex (359):** CodexExecAdapter 170 · WorkspacePathResolution 46 · CodexEnvironmentPolicy 34 · ExecutableAdmission 31 · CodexProcess 25 · WorkspaceAdmission 17 · CodexExecOptions 16 · WorkspaceIdentity 15 · CodexJsonlEvent 5.
- **Planning (614):** PlanningLoop 158 · FileSystemArtifactRepository 62 · PlanningArtifactCatalog 59 · WorkflowPatchApplier 55 · PlanningGraphSummary 54 · CanonicalJsonContentHash 46 · PlanningStageValidator 44 · PatchPreservationValidator 32 · PlanningStageDefinition 22 · PlanningLoopPolicy 21 · PlanningGraphFragments 18 · PlanningStageRunner 17 · PlanningStageCatalogueSummary 14 · PlanningDesignIdentity 8 · 2 misc.
- **Planning.AI (259):** WorkflowAuthor 63 · WorkflowPatchProposer 48 · PlanningStagePlanProposer 32 · PlanningDecisionPromptBuilder 27 · LlmPlanningDecider 21 · CatalogueSummaryBuilder 19 · FilePromptLoader 10 · prompt builders 8+8+7 · ScribanPromptTemplateEngine 6 · PromptBuilderBase 2.
- **Planning.Durable (94):** ZhinuPlanningExecutionHost 94 (single file).

## Open defects carried in (D-TQ13, none reclassified)

- **TQ13-01 (S1, Codex `ExecutableAdmission`)**: 25-mutant substitution branch cluster unasserted - W-13-01.
- **TQ13-02 (S1, Codex `CodexEnvironmentPolicy`)**: 30-mutant allowlist cluster unasserted - W-13-02.
- TQ13-03 (S2, `CodexExecAdapter` launch arguments) - W-13-03 · TQ13-04 (S2, `WorkspacePathResolution` containment) - W-13-04.
- TQ13-06 (S2, `CanonicalJsonContentHash` golden vectors) - W-13-06 · TQ13-07 (S2, `PlanningLoop`, 158) - W-13-07 · TQ13-08 (S2, Planning.AI prompts/parsing, 259) - W-13-08 · TQ13-09 (S3, `ZhinuPlanningExecutionHost`, 94) - W-13-09.
- Equivalence-classified survivors (mechanism-justified, must not be "re-killed" artificially): ConfigureAwait 134 (E1), unreachable guards 125 (E2), `Guid.ToString("")`≡`"D"` 2 (E3, experimentally verified); 1 Planning RuntimeError and 598 CompileError are engine-status facts, reported not hidden.

## Test inventory at admission

59 test files; 548 [Fact]/15 [Theory]/46 InlineData cases; 1 393 executions per CI cell (Windows x64 / Linux x64 × net8.0 / net10.0, runtimes recorded, no roll-forward). Authorization witnesses: `TqContractWitnessTests.cs` (TQ_A1–A14) + `TqRemediationWitnessTests.cs` (TQ_R1–R12). Negative controls NC-01..NC-14 (Authorization), 14/14 detected, Tier-1 CI job green.

## Verdict

Four components need remediation (Codex, Planning, Planning.AI, Planning.Durable); three are qualified and must not regress (Authorization, Execution, Abstractions). Authoritative thresholds and populations are as tabled above - not inferred from any summary.

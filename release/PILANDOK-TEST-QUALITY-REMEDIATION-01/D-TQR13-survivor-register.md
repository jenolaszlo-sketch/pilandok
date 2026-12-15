# D-TQR13 — Mutation Survivor Register

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Policy artifact. Per-round, per-mutant survivor data lives in
`survivors/register-*.csv` (mirrored one CSV per reconciled round, row counts
equal to the report survivor counts). Classification scheme: D-TQR09.

## 1. Registers on file

`survivors/` contains one CSV per reconciled round, e.g.
`register-R8-codex-security-codex-run-49416690651.csv` (177 rows),
`register-R7-planning-project-planning-run-49400609680.csv` (160),
`register-R6-ai-project-planning-ai-run-49403649808.csv` (69),
`register-R4-durable-project-planning-durable-run-49398359961.csv` (57) and
the earlier rounds. Two orphaned empty registers (run-ids belonging to other
components) were pruned at independent-review correction (D-TQR19 F-6).

## 2. Classified register (per-mutant)

`survivors/register-R4-durable-project-planning-durable-run-49398359961-classified.csv`
carries the full per-mutant classification for Planning.Durable with a
`class` (E1/E2/E3) and a per-mutant `reason`:

| Class | Count | Meaning |
|-------|-------|---------|
| E1 | 25 | `ConfigureAwait(false)` → `(true)`; the continuation is still pumped under the test synchronization context |
| E2 | 31 | unreachable through the public contract or the real collaborators (engine-throws-first branches, admission-failure branch, fork-point fallbacks, version-`0`/timestamp-tie paths, sentinel values, JSON-null output, repeat-body flatten) |
| E3 | 1 | `Then.Concat(Else)` → `Then.Except(Else)`: disjoint sets make the replacement value-identical |
| K (killable) | 0 | nothing left to kill in this component |

## 3. Concentration at the final rounds

| Component | Survivors by file (top clusters) |
|-----------|----------------------------------|
| Execution.Codex (R8, 177) | CodexExecAdapter 90, CodexEnvironmentPolicy 25, CodexProcess 18, WorkspacePathResolution 14, ExecutableAdmission 9, WorkspaceAdmission 8, WorkspaceIdentity 7, CodexJsonlEvent 4 |
| Planning (R7, 160) | PlanningLoop 50, PlanningArtifactCatalog 30, FileSystemArtifactRepository 20, WorkflowPatchApplier 13, CanonicalJsonContentHash 13, PlanningStageValidator 10, PlanningDesignIdentity 8, PlanningStageRunner 4 |
| Planning.AI (R6, 69) | WorkflowAuthor 25, PlanningStagePlanProposer 10, WorkflowPatchProposer 9, ScribanPromptTemplateEngine 6, LlmPlanningDecider 6, PlanningDecisionPromptBuilder 4, EmbeddedPromptLoader 3, FilePromptLoader 2 |
| Planning.Durable (R4, 57) | ZhinuPlanningExecutionHost 57 (all classified above) |

## 4. Remaining killable remnant (Execution.Codex)

The codex register's killable set (D-TQR09 §3b) was reduced by batches 7-8
(std budget boundaries, summary windows, usage-limit classification, pump
failure, handle guards, cancel-key replay). The remaining killable survivors
are concentrated in `CodexExecAdapter` timer/deadline boundaries and
`CodexEnvironmentPolicy` comparer boundaries; they are listed for the next
remediation cycle in D-TQR26.
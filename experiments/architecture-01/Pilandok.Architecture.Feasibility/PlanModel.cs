using System.Text.Json;
using Pilandok.Planning;

namespace Pilandok.Architecture.Feasibility;

/// <summary>Centralised legal transitions for the aggregate plan execution.</summary>
public static class PlanExecutionStateMachine
{
    public static bool IsTerminal(PlanExecutionState state) => state is
        PlanExecutionState.Completed or PlanExecutionState.Failed or PlanExecutionState.Cancelled;

    public static bool CanTransition(PlanExecutionState from, PlanExecutionState to)
    {
        if (from == to)
        {
            return true;
        }

        return (from, to) switch
        {
            (PlanExecutionState.Created, PlanExecutionState.Validated) => true,

            (PlanExecutionState.Validated, PlanExecutionState.AwaitingAuthorization) => true,
            (PlanExecutionState.Validated, PlanExecutionState.AwaitingApproval) => true,
            (PlanExecutionState.Validated, PlanExecutionState.Ready) => true,
            (PlanExecutionState.Validated, PlanExecutionState.Failed) => true,
            (PlanExecutionState.Validated, PlanExecutionState.Cancelled) => true,

            (PlanExecutionState.AwaitingAuthorization, PlanExecutionState.Ready) => true,
            (PlanExecutionState.AwaitingAuthorization, PlanExecutionState.AwaitingApproval) => true,
            (PlanExecutionState.AwaitingAuthorization, PlanExecutionState.Failed) => true,
            (PlanExecutionState.AwaitingAuthorization, PlanExecutionState.Cancelled) => true,

            (PlanExecutionState.Ready, PlanExecutionState.AwaitingApproval) => true,
            (PlanExecutionState.Ready, PlanExecutionState.Running) => true,
            (PlanExecutionState.Ready, PlanExecutionState.Cancelled) => true,

            (PlanExecutionState.AwaitingApproval, PlanExecutionState.Ready) => true,
            (PlanExecutionState.AwaitingApproval, PlanExecutionState.Running) => true,
            (PlanExecutionState.AwaitingApproval, PlanExecutionState.Failed) => true,
            (PlanExecutionState.AwaitingApproval, PlanExecutionState.Cancelled) => true,

            (PlanExecutionState.Running, PlanExecutionState.Completed) => true,
            (PlanExecutionState.Running, PlanExecutionState.Failed) => true,
            (PlanExecutionState.Running, PlanExecutionState.Cancelled) => true,
            (PlanExecutionState.Running, PlanExecutionState.Indeterminate) => true,
            (PlanExecutionState.Running, PlanExecutionState.RecoveryRequired) => true,

            // Re-entry: a finished attempt returns the aggregate to a dispatchable
            // state for the next work item, without leaving the Running state
            // through a terminal edge.
            (PlanExecutionState.Running, PlanExecutionState.Ready) => true,
            (PlanExecutionState.Running, PlanExecutionState.AwaitingAuthorization) => true,
            (PlanExecutionState.Running, PlanExecutionState.AwaitingApproval) => true,

            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Ready) => true,
            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Running) => true,
            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Completed) => true,
            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Failed) => true,
            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Cancelled) => true,
            (PlanExecutionState.RecoveryRequired, PlanExecutionState.Indeterminate) => true,

            (PlanExecutionState.Indeterminate, PlanExecutionState.Completed) => true,
            (PlanExecutionState.Indeterminate, PlanExecutionState.Failed) => true,
            (PlanExecutionState.Indeterminate, PlanExecutionState.Cancelled) => true,

            _ => false,
        };
    }

    public static void Ensure(
        PlanExecutionState from,
        PlanExecutionState to,
        string executionId)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidTransitionException(
                $"Execution '{executionId}' cannot transition from '{from}' to '{to}'.");
        }
    }
}

/// <summary>
/// Deterministic planning fixtures built on the real Guihua plan model and
/// <see cref="PlanningStageValidator"/>. No alternative plan model is invented.
/// </summary>
public static class PlanFixtures
{
    public const string Capability = "stage.deterministic";
    public const string UnsupportedCapability = "stage.unavailable";

    public static PlanningStageCatalogue CreateCatalogue()
    {
        return PlanningStageCatalogue.Create(
        [
            new PlanningStageDefinition
            {
                Id = "analyze",
                ArtifactKind = "analysis",
                SystemPack = "system/analysis",
                UserPack = "user/analysis",
                InputKinds = [],
                OutputSchema = "schema:analysis/v1",
                MaxAttempts = 2,
                ModelProfile = "deterministic",
            },
            new PlanningStageDefinition
            {
                Id = "implement",
                ArtifactKind = "code",
                SystemPack = "system/implement",
                UserPack = "user/implement",
                InputKinds = ["analysis"],
                OutputSchema = "schema:code/v1",
                MaxAttempts = 2,
                ModelProfile = "deterministic",
            },
            new PlanningStageDefinition
            {
                Id = "verify",
                ArtifactKind = "evidence",
                SystemPack = "system/verify",
                UserPack = "user/verify",
                InputKinds = ["code"],
                OutputSchema = "schema:evidence/v1",
                MaxAttempts = 1,
                ModelProfile = "deterministic",
            },
        ]);
    }

    public static CanonicalPlan CreatePlan(
        PlanningStageCatalogue catalogue,
        string planId = "plan-0001",
        string? capability = null,
        bool cyclic = false)
    {
        var stages = new List<PlannedStage>
        {
            new()
            {
                StageId = "analyze",
                Name = "analysis/intake",
                DependsOn = [],
                InputArtifacts = [],
            },
            new()
            {
                StageId = "implement",
                Name = "code/core",
                DependsOn = ["analysis/intake"],
                InputArtifacts = [],
            },
            new()
            {
                StageId = "verify",
                Name = "evidence/verify",
                DependsOn = ["code/core"],
                InputArtifacts = [],
            },
        };

        if (cyclic)
        {
            // A structurally invalid plan: the first stage depends on the last.
            stages[0] = stages[0] with { DependsOn = ["evidence/verify"] };
        }

        var stagePlan = new PlanningStagePlan
        {
            Stages = stages,
            Rationale = "Deterministic feasibility fixture: analyze, implement, verify.",
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "architecture-01-fixture",
                InputRevisions = [],
                DefinitionCatalogueVersion = catalogue.Version,
            },
        };

        return CreatePlanFromStagePlan(
            planId,
            stagePlan,
            catalogue.Version,
            capability ?? Capability);
    }

    public static CanonicalPlan CreatePlanFromStagePlan(
        string planId,
        PlanningStagePlan stagePlan,
        string catalogueVersion,
        string capability)
    {
        var workItems = stagePlan.Stages
            .Select(stage => new PlanWorkItem(
                stage.Name,
                stage.StageId,
                stage.DependsOn,
                capability,
                stage.InputArtifacts))
            .ToArray();

        var revision = ComputeRevision(stagePlan);
        return new CanonicalPlan(planId, revision, stagePlan, workItems, catalogueVersion);
    }

    /// <summary>Plan revision identity: the canonical content hash of the plan.</summary>
    public static string ComputeRevision(PlanningStagePlan stagePlan)
    {
        var element = JsonSerializer.SerializeToElement(stagePlan);
        return "sha256:plan/v1:" + CanonicalJsonContentHash.Compute(element);
    }
}

/// <summary>
/// Admission boundary between planning and execution. Structural validity is
/// not authorization: this type only proves the plan is executable in
/// principle for the advertised capability profile.
/// </summary>
public static class PlanAdmission
{
    public static PlanValidationResult Validate(
        CanonicalPlan plan,
        PlanningStageCatalogue catalogue,
        IReadOnlySet<string> knownRevisions,
        IReadOnlySet<string> supportedCapabilities)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(catalogue);
        ArgumentNullException.ThrowIfNull(knownRevisions);
        ArgumentNullException.ThrowIfNull(supportedCapabilities);

        var errors = new List<string>(PlanningStageValidator.Validate(plan.StagePlan, catalogue, knownRevisions));

        if (!string.Equals(plan.DefinitionCatalogueVersion, catalogue.Version, StringComparison.Ordinal))
        {
            errors.Add("Plan was built against a different stage catalogue revision.");
        }

        var expectedRevision = PlanFixtures.ComputeRevision(plan.StagePlan);
        if (!string.Equals(plan.Revision, expectedRevision, StringComparison.Ordinal))
        {
            errors.Add("Plan revision does not match its canonical content (plan was modified).");
        }

        var stageNames = plan.StagePlan.Stages
            .Select(stage => stage.Name)
            .ToHashSet(StringComparer.Ordinal);
        if (plan.WorkItems.Count != plan.StagePlan.Stages.Count)
        {
            errors.Add("Translated work items do not match the plan stages.");
        }

        foreach (var item in plan.WorkItems)
        {
            if (!stageNames.Contains(item.WorkItemId))
            {
                errors.Add($"Work item '{item.WorkItemId}' is not a stage in the plan.");
            }

            if (!supportedCapabilities.Contains(item.RequiredCapability))
            {
                errors.Add(
                    $"Work item '{item.WorkItemId}' requires unsupported capability '{item.RequiredCapability}'.");
            }

            foreach (var dependency in item.DependsOn)
            {
                if (!plan.WorkItems.Any(candidate =>
                        string.Equals(candidate.WorkItemId, dependency, StringComparison.Ordinal)))
                {
                    errors.Add(
                        $"Work item '{item.WorkItemId}' depends on unresolved work item '{dependency}'.");
                }
            }
        }

        var ordered = PlanningStageValidator.Order(plan.StagePlan.Stages);
        if (ordered.Count == 0 && plan.StagePlan.Stages.Count > 0)
        {
            errors.Add("Plan dependency graph is not acyclic.");
        }

        return new PlanValidationResult(errors.Count == 0, errors);
    }

    /// <summary>Deterministic topological work-item order; falls back to plan order.</summary>
    public static IReadOnlyList<PlanWorkItem> Order(CanonicalPlan plan)
    {
        var orderedStages = PlanningStageValidator.Order(plan.StagePlan.Stages);
        if (orderedStages.Count == 0)
        {
            return plan.WorkItems;
        }

        var byId = plan.WorkItems.ToDictionary(item => item.WorkItemId, StringComparer.Ordinal);
        return orderedStages
            .Select(stage => byId[stage.Name])
            .ToArray();
    }
}


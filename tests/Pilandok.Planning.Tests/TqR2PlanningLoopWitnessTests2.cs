#pragma warning disable xUnit1030
#pragma warning disable xUnit1051 // RunAsync helper substitutes TestContext.Current.CancellationToken
using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 6: witnesses for the
/// <see cref="PlanningLoop"/> branches left open after batch 4 - artifact
/// production without a stage runner, stage-runner failure diagnostics, the
/// superseded-pin parser edges, and ordinal-sorted unknown-motivation errors.
/// Scripted collaborators + real filesystem catalog, like batch 4.
/// </summary>
public sealed class TqR2PlanningLoopWitnessTests2 : IDisposable
{
    private const string WorkflowId = "tqr-loop2";
    private const string Goal = "Use the v2 generator.";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-loop2", Guid.NewGuid().ToString("N"));

    private static DescriptorReference ActivityRef(string version, char digest) =>
        new(DescriptorKind.Activity, "guihua.execute", version,
            new ContentDigest("sha256", "descriptor/v1", new string(digest, 64)));

    private static PlanningDesign Design(params string[] billingPins) => new(
        new PlanningGraph
        {
            WorkflowName = "implementation",
            InputType = "string",
            OutputType = "string",
            Steps =
            [
                new PlanningStep
                {
                    Id = "implement_a", Title = "Implement todos", DependsOn = [],
                    RequiredArtifacts = [], AcceptanceCriteria = [],
                },
                new PlanningStep
                {
                    Id = "implement_billing", Title = "Implement billing", DependsOn = ["implement_a"],
                    RequiredArtifacts = billingPins, AcceptanceCriteria = [],
                },
            ],
        },
        new PlanningBindings
        {
            WorkflowName = "implementation",
            Nodes =
            [
                new PlanningNodeBinding
                {
                    StepId = "implement_a",
                    Binding = new PlanningBinding
                    {
                        Role = "implement", Capability = "code.modify", ModelProfile = "implementation",
                        ContextArtifacts = [], Descriptor = ActivityRef("1", 'a'),
                    },
                },
                new PlanningNodeBinding
                {
                    StepId = "implement_billing",
                    Binding = new PlanningBinding
                    {
                        Role = "implement", Capability = "code.modify", ModelProfile = "implementation",
                        ContextArtifacts = billingPins, Descriptor = ActivityRef("1", 'a'),
                    },
                },
            ],
        });

    private static WorkflowPlan EmptyPlan()
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        return new WorkflowPlanBuilder("demo", "1", str, str, "routing/1")
            .AddNode(new ActivityNode("implement_a",
                StructuralNodeIdentity.Create("demo", "implement_a"), ActivityRef("1", 'a'), [], str))
            .AddNode(new ReturnNode("return_result",
                StructuralNodeIdentity.Create("demo", "return_result"),
                new NodeOutputBinding(StructuralNodeIdentity.Create("demo", "implement_a"), [])))
            .SetExecutionOrder(new WorkflowExecutionOrder([
                new WorkflowExecutionRegion("demo", [
                    new WorkflowExecutionPhase([StructuralNodeIdentity.Create("demo", "implement_a")]),
                    new WorkflowExecutionPhase([StructuralNodeIdentity.Create("demo", "return_result")]),
                ]),
            ]))
            .Build();
    }

    private static PlanningDecision Decision(PlanningDecisionContext observation, PlanningAction action,
        string[]? motivating = null, PlannedStage[]? stages = null) => new()
    {
        DesignFingerprint = observation.DesignFingerprint,
        ArtifactRevisions = observation.FreshArtifactRevisions,
        WorkflowVersion = observation.WorkflowVersion,
        Action = action,
        MotivatingArtifacts = motivating
            ?? (action is PlanningAction.Expand or PlanningAction.Revise ? observation.FreshArtifactRevisions : []),
        ProduceStages = stages ?? [],
        Rationale = "Decision under test.",
        FinishReason = action == PlanningAction.Finish ? "Goal met." : null,
    };

    private static PlannedStage Stage(string name, string stageId) => new()
    {
        StageId = stageId, Name = name, DependsOn = [], InputArtifacts = [],
    };

    private async Task<(PlanningArtifactCatalog catalog, PlanningLoopPolicy policy)> NewCatalogAsync(
        params (string kind, string name, int revision, string payload)[] artifacts)
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(new FileSystemArtifactRepository(
            Path.Combine(_root, Guid.NewGuid().ToString("N"))));
        foreach (var (kind, name, revision, payload) in artifacts)
        {
            await catalog.PublishAsync(new PublishPlanningArtifactRequest<string>(
                WorkflowId, new PlanningArtifactKey(kind, name), revision, "test", payload), ct);
        }

        return (catalog, PlanningLoopPolicy.Default);
    }

    // ------------------------------------------------------ produce stages

    [Fact]
    public async Task TQR_LP28_Produce_stages_without_a_stage_runner_fails_with_the_exact_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Validate, stages: [Stage("contracts/spec", "spec")]), 1, []),
        ]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be(
            "The decision requests artifact production, but no stage runner is configured.");
    }

    [Fact]
    public async Task TQR_LP29_Stage_runner_failure_diagnostics_are_joined_with_spaces_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Validate, stages: [Stage("contracts/ghost", "no-such")]), 1, []),
        ]);
        var stageRunner = new PlanningStageRunner(
            PlanningStageCatalogue.Create([]),
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal),
            catalog);
        var loop = NewLoop(catalog, policy, decider, stageRunner);

        var outcome = await loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be(
            "Artifact production failed: Stage instance 'contracts/ghost' references unknown stage id 'no-such'.");
    }

    // ------------------------------------------------------ superseded pins

    [Fact]
    public async Task TQR_LP30_Superseded_pins_skip_malformed_and_unmoved_pins_and_sort_the_rest()
    {
        var ct = TestContext.Current.CancellationToken;
        // Publishing the same key twice yields live revision 2 for it.
        var (catalog, policy) = await NewCatalogAsync(
            ("contracts", "billing", 1, "v1"),
            ("contracts", "billing", 2, "v2"),
            ("contracts", "other", 1, "o1"));
        var design = Design(
            "contracts/billing@1",   // live 2 > pinned 1 -> superseded
            "contracts/billing",     // no '@' -> ignored
            "contracts/billing@x",   // non-numeric -> ignored
            "contracts/billing@2",   // live == pinned -> not superseded
            "contracts/other@5",     // live 1 <= pinned 5 -> not superseded
            "contracts/missing@9");  // no live revision -> ignored
        var decider = new ScriptedDecider([
            observation =>
            {
                observation.SupersededPins.Should().Equal(
                    ["contracts/billing@2 supersedes pinned contracts/billing@1"]);
                return new PlanningDecisionResult(true, Decision(observation, PlanningAction.Finish), 1, []);
            },
        ]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await loop.RunAsync(WorkflowId, Goal, design, "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
    }

    [Fact]
    public async Task TQR_LP31_Multiple_superseded_pins_are_sorted_ordinal()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(
            ("contracts", "zeta", 1, "z1"),
            ("contracts", "zeta", 2, "z2"),
            ("contracts", "alpha", 1, "a1"),
            ("contracts", "alpha", 2, "a2"),
            ("contracts", "mid", 1, "m1"),
            ("contracts", "mid", 2, "m2"));
        var design = Design("contracts/zeta@1", "contracts/alpha@1", "contracts/mid@1");
        var decider = new ScriptedDecider([
            observation =>
            {
                observation.SupersededPins.Should().Equal(
                    "contracts/alpha@2 supersedes pinned contracts/alpha@1",
                    "contracts/mid@2 supersedes pinned contracts/mid@1",
                    "contracts/zeta@2 supersedes pinned contracts/zeta@1");
                return new PlanningDecisionResult(true, Decision(observation, PlanningAction.Finish), 1, []);
            },
        ]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await loop.RunAsync(WorkflowId, Goal, design, "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
    }

    // ------------------------------------------------------ decision validation

    [Fact]
    public async Task TQR_LP32_Unknown_motivating_revisions_produce_ordinal_sorted_rejection()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        PlanningDecisionResult Script(PlanningDecisionContext observation) => new(
            true,
            Decision(observation, PlanningAction.Expand, motivating: ["zeta@9", "alpha@9", "zeta@9"]),
            1, []);
        var decider = new ScriptedDecider([Script, Script, Script]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be(
            "Decision is motivated by unknown artifact revision 'alpha@9'. " +
            "Decision is motivated by unknown artifact revision 'zeta@9'.");
        decider.Observations.Should().HaveCount(3, "shape repair runs three rounds");
        decider.Observations[1].PreviousFailure.Should().Be(outcome.Reason,
            "the rejection is fed back verbatim");
    }

    [Fact]
    public async Task TQR_LP33_Finish_with_produce_stages_is_rejected_with_the_exact_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Finish, stages: [Stage("contracts/spec", "spec")]), 1, []),
        ]);
        // The stage runner must succeed so the loop reaches the Finish
        // action branch that rejects production on a finish decision.
        var stageRunner = new PlanningStageRunner(
            PlanningStageCatalogue.Create(
            [
                new PlanningStageDefinition
                {
                    Id = "spec", ArtifactKind = "contracts", SystemPack = "s", UserPack = "u",
                    InputKinds = [], OutputSchema = "{}", MaxAttempts = 1, ModelProfile = "p",
                },
            ]),
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal)
            {
                ["spec"] = new StubExecutor(),
            },
            catalog);
        var loop = NewLoop(catalog, policy, decider, stageRunner);

        var outcome = await loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "catalogue", "model",
            cancellationToken: ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Finish decisions must not request artifact production.");
    }

    private sealed class StubExecutor : IPlanningStageExecutor
    {
        public string StageId => "spec";

        public Task<StageExecutionResult> ExecuteAsync(
            StageExecutionInput input, CancellationToken cancellationToken = default) =>
            Task.FromResult(new StageExecutionResult(
                true, JsonSerializer.SerializeToElement(new { ok = true }), []));
    }

    // ------------------------------------------------------------------ harness

    private static PlanningLoop NewLoop(
        PlanningArtifactCatalog catalog,
        PlanningLoopPolicy policy,
        IPlanningDecider decider,
        PlanningStageRunner? stageRunner = null) =>
        new(decider,
            new DelegateProposer(current => new ProposedRevision(true, EmptyPatch(current), current, 1, [])),
            new DelegateAuthor(_ => new AuthoredRevision(true, "next-dsl", EmptyPlan(), 1, [])),
            new ScriptedHost(),
            catalog,
            policy,
            new DelegateCompiler(),
            stageRunner);

    private static WorkflowPatch EmptyPatch(PlanningDesign design) => new()
    {
        BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
        DerivedFromArtifacts = ["contracts/billing@2"], Rationale = "No change.",
        AddSteps = [], ReplaceSteps = [], RemoveStepIds = [],
        AddBindings = [], ReplaceBindings = [], DependencyEdits = [],
    };

    private sealed class ScriptedDecider(
        IReadOnlyList<Func<PlanningDecisionContext, PlanningDecisionResult>> script) : IPlanningDecider
    {
        private int next;
        public List<PlanningDecisionContext> Observations { get; } = [];

        public Task<PlanningDecisionResult> DecideAsync(
            PlanningDecisionContext observation, CancellationToken cancellationToken = default)
        {
            Observations.Add(observation);
            var result = script[Math.Min(next, script.Count - 1)](observation);
            next++;
            return Task.FromResult(result);
        }
    }

    private sealed class DelegateProposer(Func<PlanningDesign, ProposedRevision> propose) : IWorkflowPatchProposer
    {
        public Task<ProposedRevision> ProposeAsync(
            string goal, PlanningDesign current, string executionPlan, IReadOnlyList<string> changedArtifacts,
            string catalogueSummary, string model, int maxTokens = 4000,
            CancellationToken cancellationToken = default) => Task.FromResult(propose(current));
    }

    private sealed class DelegateAuthor(Func<WorkflowPatch, AuthoredRevision> author) : IWorkflowAuthor
    {
        public Task<AuthoredRevision> AuthorFromPatchAsync(
            string goal, string executionPlan, string priorDsl, WorkflowPlan priorPlan, WorkflowPatch patch,
            string catalogueSummary, string model, int maxTokens = 4000,
            CancellationToken cancellationToken = default) => Task.FromResult(author(patch));
    }

    private sealed class DelegateCompiler : IPlanningDslCompiler
    {
        public Task<WorkflowPlan?> CompileAsync(string dsl, CancellationToken cancellationToken = default) =>
            Task.FromResult<WorkflowPlan?>(EmptyPlan());
    }

    private sealed class ScriptedHost : IPlanningExecutionHost
    {
        public Task<WorkflowExecutionSnapshot> EnsureWorkflowAsync(
            string workflowId, string dsl, string inputJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(new WorkflowExecutionSnapshot("1", true, "completed; output: \"ok\""));

        public Task RegisterAsync(
            string workflowId, string version, string dsl, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<WorkflowExecutionSnapshot> ObserveAsync(
            string workflowId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new WorkflowExecutionSnapshot("1", true, "completed; output: \"ok\""));

        public Task<RevisionExecutionResult> ExecuteRevisionAsync(
            string workflowId, string dsl, WorkflowPatch patch, CancellationToken cancellationToken = default) =>
            Task.FromResult(new RevisionExecutionResult("2", "v2: forked", null));
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
        catch (Exception)
        {
            // Best-effort cleanup under a unique temp root.
        }
    }
}

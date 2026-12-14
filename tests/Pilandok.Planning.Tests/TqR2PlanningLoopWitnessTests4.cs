#pragma warning disable xUnit1030
#pragma warning disable xUnit1051 // RunAsync helper substitutes TestContext.Current.CancellationToken
using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 9: the last
/// killable <see cref="PlanningLoop"/> boundaries - the loop's own workflow-id
/// guard under a catalog that does not guard it, the comma-joined multi-artifact
/// decision-log line, the reported token-remaining budget, the inclusive
/// continue-while-under-the-bound behavior of the token policy, and the
/// space-/semicolon-joined multi-diagnostic failure texts for artifact
/// production and revision authoring. Scripted collaborators + real
/// filesystem catalog, like batches 4, 6 and 8.
/// </summary>
public sealed class TqR2PlanningLoopWitnessTests4 : IDisposable
{
    private const string WorkflowId = "tqr-loop4";
    private const string Goal = "Use the v2 generator.";
    private const string KnownArtifact = "contracts/billing@1";
    private const string SecondArtifact = "contracts/alpha@1";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-loop4", Guid.NewGuid().ToString("N"));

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
                    RequiredArtifacts = [], AcceptanceCriteria = [],
                },
            ],
        },
        new PlanningBindings
        {
            WorkflowName = "implementation",
            Nodes =
            [
                Node("implement_a", "1", 'a'),
                Node("implement_billing", "1", 'a', billingPins),
            ],
        });

    private static PlanningNodeBinding Node(string stepId, string version, char digest, string[]? pins = null) => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = "implement",
            Capability = "code.modify",
            ModelProfile = "implementation",
            ContextArtifacts = pins ?? [],
            Descriptor = ActivityRef(version, digest),
        },
    };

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

    private static PlanningDecision Decision(
        PlanningDecisionContext observation, PlanningAction action,
        string[]? motivating = null) => new()
    {
        DesignFingerprint = observation.DesignFingerprint,
        ArtifactRevisions = [],
        WorkflowVersion = observation.WorkflowVersion,
        Action = action,
        MotivatingArtifacts = motivating ?? [],
        ProduceStages = [],
        Rationale = "Decision under test.",
        FinishReason = action == PlanningAction.Finish ? "Goal met." : null,
    };

    private static (WorkflowPatch Patch, PlanningDesign Applied) V2Change(PlanningDesign design)
    {
        var billing = design.Bindings.Nodes.Single(n => n.StepId == "implement_billing");
        var patch = new WorkflowPatch
        {
            BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
            DerivedFromArtifacts = ["contracts/billing@2"],
            Rationale = "Use the v2 executor for billing.",
            AddSteps = [],
            ReplaceSteps = [],
            RemoveStepIds = [],
            AddBindings = [],
            ReplaceBindings =
            [
                billing with { Binding = billing.Binding with { Descriptor = ActivityRef("2", 'b') } },
            ],
            DependencyEdits = [],
        };
        return (patch, WorkflowPatchApplier.Apply(design, patch));
    }

    private static WorkflowPatch EmptyPatch(PlanningDesign design) => new()
    {
        BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "No change.",
        AddSteps = [], ReplaceSteps = [], RemoveStepIds = [],
        AddBindings = [], ReplaceBindings = [], DependencyEdits = [],
    };

    private async Task<PlanningArtifactCatalog> NewCatalogAsync(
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

        return catalog;
    }

    private static PlanningLoopPolicy Policy(int maxTotalTokens) => new()
    {
        MaxIterations = 10,
        MaxMutations = 5,
        MaxWorkflowNodes = 50,
        MaxPlanningDepth = 8,
        MaxModelCalls = 30,
        MaxConsecutiveNoOps = 2,
        MaxTotalTokens = maxTotalTokens,
    };

    private static PlanningLoop NewLoop(
        PlanningArtifactCatalog catalog,
        PlanningLoopPolicy policy,
        IPlanningDecider decider,
        IWorkflowPatchProposer? proposer = null,
        IWorkflowAuthor? author = null,
        IPlanningExecutionHost? host = null) =>
        new(decider,
            proposer ?? new DelegateProposer(current => new ProposedRevision(
                true, EmptyPatch(current), current, 1, [])),
            author ?? new DelegateAuthor(_ => new AuthoredRevision(
                true, "next-dsl", EmptyPlan(), 1, [])),
            host ?? new ScriptedHost(),
            catalog,
            policy,
            new DelegateCompiler());

    private static Task<PlanningLoopOutcome> RunAsync(
        PlanningLoop loop, CancellationToken ct) =>
        loop.RunAsync(WorkflowId, Goal, Design(["contracts/billing@1"]), "dsl", "catalogue", "model",
            cancellationToken: ct);

    private static Task<PlanningLoopOutcome> RunAsync(
        PlanningLoop loop, string workflowId, CancellationToken ct) =>
        loop.RunAsync(workflowId, Goal, Design(["contracts/billing@1"]), "dsl", "catalogue", "model",
            cancellationToken: ct);

    private async Task<PlanningCheckpoint> ReadFinalCheckpointAsync(PlanningArtifactCatalog catalog)
    {
        var ct = TestContext.Current.CancellationToken;
        var records = await catalog.ListRevisionsAsync(
            WorkflowId, new PlanningArtifactKey("planning-checkpoint", WorkflowId), ct);
        return await catalog.ReadPayloadAsync<PlanningCheckpoint>(records[^1], ct);
    }

    // ---------------------------------------------------------- loop guards

    [Fact]
    public async Task TQR_LP53_The_loop_itself_rejects_a_blank_workflow_id()
    {
        var ct = TestContext.Current.CancellationToken;
        var loop = new PlanningLoop(
            new ScriptedDecider([]),
            new DelegateProposer(current => new ProposedRevision(true, EmptyPatch(current), current, 1, [])),
            new DelegateAuthor(_ => new AuthoredRevision(true, "next-dsl", EmptyPlan(), 1, [])),
            new ScriptedHost(),
            new RecordingCatalog(),
            PlanningLoopPolicy.Default,
            new DelegateCompiler());

        (await FluentActions.Awaiting(() => RunAsync(loop, " ", ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
    }

    // ---------------------------------------------------------- decision log

    [Fact]
    public async Task TQR_LP54_Decision_log_joins_multiple_motivating_artifacts_with_commas()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = await NewCatalogAsync(
            ("contracts", "billing", 1, "v1"),
            ("contracts", "alpha", 1, "a1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Validate,
                    motivating: [KnownArtifact, SecondArtifact]), 1, []),
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Finish), 1, []),
        ]);
        var loop = NewLoop(catalog, PlanningLoopPolicy.Default, decider);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        var checkpoint = await ReadFinalCheckpointAsync(catalog);
        checkpoint.DecisionLog.Should().Equal(
            ["1:validate[contracts/billing@1,contracts/alpha@1]", "2:finish[]"],
            "multiple motivating artifacts are comma-joined in declared order");
    }

    // ---------------------------------------------------------- token budget

    [Fact]
    public async Task TQR_LP55_Token_remaining_is_reported_when_the_bound_is_set()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
            observation =>
            {
                observation.Remaining.TokensRemaining.Should().Be(4,
                    "three reported tokens against a bound of seven leave four");
                return new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Finish), 1, []);
            },
        ]);
        var proposer = new DelegateProposer(current =>
        {
            var (patch, applied) = V2Change(current);
            return new ProposedRevision(true, patch, applied, 1, []);
        });
        var host = new ScriptedHost(_ => new RevisionExecutionResult("2", "v2: forked", 3));
        var loop = NewLoop(catalog, Policy(7), decider, proposer, host: host);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
    }

    [Fact]
    public async Task TQR_LP56_Under_the_token_bound_the_run_continues()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Finish), 1, []),
        ]);
        var proposer = new DelegateProposer(current =>
        {
            var (patch, applied) = V2Change(current);
            return new ProposedRevision(true, patch, applied, 1, []);
        });
        var host = new ScriptedHost(_ => new RevisionExecutionResult("2", "v2: forked", 3));
        var loop = NewLoop(catalog, Policy(10), decider, proposer, host: host);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished,
            "three reported tokens against a bound of ten is under the bound");
        outcome.Reason.Should().Be("Goal met.");
    }

    // ---------------------------------------------------------- joined failures

    [Fact]
    public async Task TQR_LP57_Artifact_production_failure_joins_multiple_diagnostics_with_spaces()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var plan = new PlanningStagePlan
        {
            Stages =
            [
                new PlannedStage { StageId = "no-such-one", Name = "contracts/ghost-one", DependsOn = [], InputArtifacts = [] },
                new PlannedStage { StageId = "no-such-two", Name = "contracts/ghost-two", DependsOn = [], InputArtifacts = [] },
            ],
            Rationale = "Produce ghosts.",
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "planning-loop", InputRevisions = [], DefinitionCatalogueVersion = "v",
            },
        };
        var catalogue = PlanningStageCatalogue.Create([]);

        // The loop stamps its own provenance, so the expected diagnostics are
        // computed from the equivalent loop-built plan.
        var expected = string.Join(" ", PlanningStageValidator.Validate(
            new PlanningStagePlan
            {
                Stages = plan.Stages,
                Rationale = "Decision under test.",
                Provenance = new PlanningStagePlanProvenance
                {
                    ProducedBy = "planning-loop",
                    InputRevisions = [],
                    DefinitionCatalogueVersion = catalogue.Version,
                },
            },
            catalogue,
            new HashSet<string>(StringComparer.Ordinal)));
        expected.Should().Contain(" ", "two independent validation errors are space-joined");

        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Validate, motivating: [KnownArtifact]) with
                {
                    ProduceStages = plan.Stages,
                }, 1, []),
        ]);
        var stageRunner = new PlanningStageRunner(
            catalogue,
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal),
            catalog);
        var loop = new PlanningLoop(
            decider,
            new DelegateProposer(current => new ProposedRevision(true, EmptyPatch(current), current, 1, [])),
            new DelegateAuthor(_ => new AuthoredRevision(true, "next-dsl", EmptyPlan(), 1, [])),
            new ScriptedHost(),
            catalog,
            PlanningLoopPolicy.Default,
            new DelegateCompiler(),
            stageRunner);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Artifact production failed: " + expected);
    }

    [Fact]
    public async Task TQR_LP58_Authoring_failure_joins_multiple_diagnostics_with_semicolons()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
        ]);
        var proposer = new DelegateProposer(current =>
        {
            var (patch, applied) = V2Change(current);
            return new ProposedRevision(true, patch, applied, 1, []);
        });
        var author = new DelegateAuthor(_ => new AuthoredRevision(
            false, "bad", EmptyPlan(), 1, ["alpha failed", "beta failed"]));
        var loop = NewLoop(catalog, PlanningLoopPolicy.Default, decider, proposer, author);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Revision authoring failed: alpha failed; beta failed");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
                Directory.Delete(_root, recursive: true);
        }
        catch (Exception)
        {
            // Best-effort cleanup under a unique temp root.
        }
    }

    // ------------------------------------------------------------------ harness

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

    private sealed class ScriptedHost(
        Func<int, RevisionExecutionResult>? execute = null) : IPlanningExecutionHost
    {
        public Task<WorkflowExecutionSnapshot> EnsureWorkflowAsync(
            string workflowId, string dsl, string inputJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(new WorkflowExecutionSnapshot("1", false, "started; output: \"ok\""));

        public Task RegisterAsync(
            string workflowId, string version, string dsl, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<WorkflowExecutionSnapshot> ObserveAsync(
            string workflowId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new WorkflowExecutionSnapshot("1", false, "observed; output: \"ok\""));

        public Task<RevisionExecutionResult> ExecuteRevisionAsync(
            string workflowId, string dsl, WorkflowPatch patch, CancellationToken cancellationToken = default) =>
            Task.FromResult(execute?.Invoke(0) ?? new RevisionExecutionResult("2", "v2: forked", null));
    }

    /// <summary>Catalog stub that records access and never touches storage.</summary>
    private sealed class RecordingCatalog : IPlanningArtifactCatalog
    {
        public int AccessCount { get; private set; }

        public Task<PlanningArtifactRecord> PublishAsync<TPayload>(
            PublishPlanningArtifactRequest<TPayload> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("A rejected run must not persist anything.");

        public Task<PlanningArtifactRecord?> GetAsync(
            string workflowId, PlanningArtifactVersion version, CancellationToken cancellationToken = default)
        {
            AccessCount++;
            return Task.FromResult<PlanningArtifactRecord?>(null);
        }

        public Task<PlanningArtifactRecord?> GetCurrentAsync(
            string workflowId, PlanningArtifactKey key, CancellationToken cancellationToken = default)
        {
            AccessCount++;
            return Task.FromResult<PlanningArtifactRecord?>(null);
        }

        public Task<IReadOnlyList<PlanningArtifactRecord>> ListRevisionsAsync(
            string workflowId, PlanningArtifactKey key, CancellationToken cancellationToken = default)
        {
            AccessCount++;
            return Task.FromResult<IReadOnlyList<PlanningArtifactRecord>>([]);
        }

        public Task<IReadOnlyList<PlanningArtifactRecord>> ListCurrentAsync(
            string workflowId, CancellationToken cancellationToken = default)
        {
            AccessCount++;
            return Task.FromResult<IReadOnlyList<PlanningArtifactRecord>>([]);
        }

        public Task<TPayload> ReadPayloadAsync<TPayload>(
            PlanningArtifactRecord record, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<PlanningArtifactImpact> InvalidateAsync(
            string workflowId, PlanningArtifactVersion changed, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<PlanningArtifactRecord> RevalidateAsync(
            string workflowId, PlanningArtifactVersion version, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
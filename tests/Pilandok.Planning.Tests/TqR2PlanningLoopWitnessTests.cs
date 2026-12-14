#pragma warning disable xUnit1030
#pragma warning disable xUnit1051 // RunAsync helper substitutes TestContext.Current.CancellationToken
using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 4: boundary and
/// exact-contract witnesses for <see cref="PlanningLoop"/> and
/// <see cref="PlanningLoopPolicy"/>. Scripted decider/proposer/author/host
/// collaborators and a real filesystem catalog; assertions cover typed
/// terminal outcomes, exact failure reasons, observation/budget contents,
/// checkpoint progression, no-op/token accounting, and every resume refusal.
/// </summary>
public sealed class TqR2PlanningLoopWitnessTests : IDisposable
{
    private const string WorkflowId = "tqr-loop";
    private const string Goal = "Use the v2 generator.";
    private const string CheckpointKind = "planning-checkpoint";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-loop", Guid.NewGuid().ToString("N"));

    private static DescriptorReference ActivityRef(string version, char digest) =>
        new(DescriptorKind.Activity, "guihua.execute", version,
            new ContentDigest("sha256", "descriptor/v1", new string(digest, 64)));

    private static PlanningDesign Design() => new(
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
                    RequiredArtifacts = ["contracts/billing@1"], AcceptanceCriteria = [],
                },
            ],
        },
        new PlanningBindings
        {
            WorkflowName = "implementation",
            Nodes =
            [
                Binding("implement_a", "1", 'a', []),
                Binding("implement_billing", "1", 'a', ["contracts/billing@1"]),
            ],
        });

    private static PlanningNodeBinding Binding(string id, string version, char digest, string[] artifacts) => new()
    {
        StepId = id,
        Binding = new PlanningBinding
        {
            Role = "implement", Capability = "code.modify", ModelProfile = "implementation",
            ContextArtifacts = artifacts, Descriptor = ActivityRef(version, digest),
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

    private static WorkflowPatch BillingV2Patch(PlanningDesign design)
    {
        var billing = design.Bindings.Nodes.Single(node => node.StepId == "implement_billing");
        return new WorkflowPatch
        {
            BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
            DerivedFromArtifacts = ["contracts/billing@2"],
            Rationale = "Use v2.",
            AddSteps = [], ReplaceSteps = [], RemoveStepIds = [],
            AddBindings = [],
            ReplaceBindings = [billing with { Binding = billing.Binding with { Descriptor = ActivityRef("2", 'b') } }],
            DependencyEdits = [],
        };
    }

    private static PlanningDecision Decision(PlanningDecisionContext observation, PlanningAction action) => new()
    {
        DesignFingerprint = observation.DesignFingerprint,
        ArtifactRevisions = observation.FreshArtifactRevisions,
        WorkflowVersion = observation.WorkflowVersion,
        Action = action,
        MotivatingArtifacts = action is PlanningAction.Expand or PlanningAction.Revise
            ? observation.FreshArtifactRevisions
            : [],
        ProduceStages = [],
        Rationale = "Decision under test.",
        FinishReason = action == PlanningAction.Finish ? "Goal met." : null,
    };

    private async Task<Harness> HarnessAsync(PlanningLoopPolicy? policy = null)
    {
        var ct = TestContext.Current.CancellationToken;
        var catalog = new PlanningArtifactCatalog(new FileSystemArtifactRepository(
            Path.Combine(_root, Guid.NewGuid().ToString("N"))));
        await catalog.PublishAsync(new PublishPlanningArtifactRequest<string>(
            WorkflowId, new PlanningArtifactKey("contracts", "billing"), 1, "test", "v1"), ct);
        await catalog.PublishAsync(new PublishPlanningArtifactRequest<string>(
            WorkflowId, new PlanningArtifactKey("contracts", "billing"), 1, "test", "v2"), ct);
        return new Harness(catalog, policy ?? PlanningLoopPolicy.Default);
    }

    private sealed class Harness(PlanningArtifactCatalog catalog, PlanningLoopPolicy policy)
    {
        public PlanningArtifactCatalog Catalog => catalog;
        public ScriptedHost Host { get; } = new();

        public PlanningLoop Loop(
            IPlanningDecider decider,
            Func<PlanningDesign, ProposedRevision>? propose = null,
            Func<WorkflowPatch, AuthoredRevision>? author = null,
            IPlanningDslCompiler? compiler = null) =>
            new(decider,
                new DelegateProposer(propose ?? (current => new ProposedRevision(
                    true, EmptyPatch(current), current, 1, []))),
                new DelegateAuthor(author ?? (_ => new AuthoredRevision(true, "next-dsl", EmptyPlan(), 1, []))),
                Host, catalog, policy, compiler ?? new DelegateCompiler());
    }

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

        public static ScriptedDecider Finish() => new([
            observation => new PlanningDecisionResult(true, Decision(observation, PlanningAction.Finish), 1, []),
        ]);

        public static ScriptedDecider ExpandThenFinish() => new([
            observation => new PlanningDecisionResult(true, Decision(observation, PlanningAction.Expand), 1, []),
            observation => new PlanningDecisionResult(true, Decision(observation, PlanningAction.Finish), 1, []),
        ]);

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
        public bool ReturnNull { get; set; }
        public Task<WorkflowPlan?> CompileAsync(string dsl, CancellationToken cancellationToken = default) =>
            Task.FromResult(ReturnNull ? null : EmptyPlan());
    }

    private sealed class ScriptedHost : IPlanningExecutionHost
    {
        public string Version = "v1";
        public int Ensures { get; private set; }
        public int Observes { get; private set; }
        public int Executes { get; private set; }
        public int? ExecutionTokens { get; set; }
        public bool ExecutionKeepsVersion { get; set; }
        public Exception? RegisterFailure { get; set; }
        public Exception? ExecutionFailure { get; set; }

        public Task<WorkflowExecutionSnapshot> EnsureWorkflowAsync(
            string workflowId, string dsl, string inputJson, CancellationToken cancellationToken = default)
        {
            Ensures++;
            return Task.FromResult(new WorkflowExecutionSnapshot(Version, false, "ensured"));
        }

        public Task RegisterAsync(string workflowId, string version, string dsl,
            CancellationToken cancellationToken = default) =>
            RegisterFailure is null ? Task.CompletedTask : Task.FromException(RegisterFailure);

        public Task<WorkflowExecutionSnapshot> ObserveAsync(
            string workflowId, CancellationToken cancellationToken = default)
        {
            Observes++;
            return Task.FromResult(new WorkflowExecutionSnapshot(Version, false, "observed"));
        }

        public Task<RevisionExecutionResult> ExecuteRevisionAsync(
            string workflowId, string dsl, WorkflowPatch patch, CancellationToken cancellationToken = default)
        {
            Executes++;
            if (ExecutionFailure is not null)
                return Task.FromException<RevisionExecutionResult>(ExecutionFailure);
            if (!ExecutionKeepsVersion)
                Version = "v2";
            return Task.FromResult(new RevisionExecutionResult(Version, "executed", ExecutionTokens));
        }
    }

    private static Task<PlanningLoopOutcome> RunAsync(
        PlanningLoop loop, PlanningDesign? design = null, CancellationToken cancellationToken = default) =>
        loop.RunAsync(WorkflowId, Goal, design ?? Design(), "prior-dsl", "catalogue summary", "stub", 4000,
            cancellationToken == default ? TestContext.Current.CancellationToken : cancellationToken);

    // ------------------------------------------------------ policy and entry guards

    [Fact]
    public void TQR_LP01_Policy_validation_is_complete_and_exact()
    {
        PlanningLoopPolicy.Default.Validate().Should().BeEmpty();
        var invalid = new PlanningLoopPolicy
        {
            MaxIterations = 0, MaxMutations = -1, MaxWorkflowNodes = 0,
            MaxPlanningDepth = -1, MaxModelCalls = 0, MaxConsecutiveNoOps = 0,
            MaxTotalTokens = 0,
        };
        invalid.Validate().Should().Equal(
            "MaxIterations must be at least 1.",
            "MaxMutations must not be negative.",
            "MaxWorkflowNodes must be at least 1.",
            "MaxPlanningDepth must not be negative.",
            "MaxModelCalls must be at least 1.",
            "MaxConsecutiveNoOps must be at least 1.",
            "MaxTotalTokens must be positive when set.");
        (invalid with { MaxMutations = 0, MaxPlanningDepth = 0, MaxTotalTokens = null,
            MaxIterations = 1, MaxWorkflowNodes = 1, MaxModelCalls = 1, MaxConsecutiveNoOps = 1 })
            .Validate().Should().BeEmpty("zero mutation/depth bounds are valid");
    }

    [Fact]
    public async Task TQR_LP02_Run_guards_carry_exact_parameter_names()
    {
        var harness = await HarnessAsync();
        var loop = harness.Loop(ScriptedDecider.Finish());
        var ct = TestContext.Current.CancellationToken;
        (await ((Func<Task>)(() => loop.RunAsync(" ", Goal, Design(), "dsl", "catalogue", "model", 4000, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => loop.RunAsync(WorkflowId, "", Design(), "dsl", "catalogue", "model", 4000, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("goal");
        (await ((Func<Task>)(() => loop.RunAsync(WorkflowId, Goal, null!, "dsl", "catalogue", "model", 4000, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("initial");
        (await ((Func<Task>)(() => loop.RunAsync(WorkflowId, Goal, Design(), " ", "catalogue", "model", 4000, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("initialDsl");
        (await ((Func<Task>)(() => loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "", "model", 4000, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("catalogueSummary");
        (await ((Func<Task>)(() => loop.RunAsync(WorkflowId, Goal, Design(), "dsl", "catalogue", " ", 4000, ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("model");
    }

    [Fact]
    public async Task TQR_LP03_Invalid_policy_and_initial_node_bound_are_exact()
    {
        var invalid = PlanningLoopPolicy.Default with { MaxIterations = 0, MaxMutations = -1 };
        var harness = await HarnessAsync(invalid);
        var loop = harness.Loop(ScriptedDecider.Finish());
        (await ((Func<Task>)(() => RunAsync(loop)))
            .Should().ThrowAsync<ArgumentException>())
            .Which.Message.Should().Be(
                "Invalid planning policy: MaxIterations must be at least 1. MaxMutations must not be negative. (Parameter 'policy')");

        var small = await HarnessAsync(PlanningLoopPolicy.Default with { MaxWorkflowNodes = 1 });
        (await ((Func<Task>)(() => RunAsync(small.Loop(ScriptedDecider.Finish()))))
            .Should().ThrowAsync<ArgumentException>())
            .Which.Message.Should().Be("Initial design exceeds MaxWorkflowNodes. (Parameter 'initial')");
    }

    [Fact]
    public async Task TQR_LP04_Precancelled_run_starts_no_work()
    {
        var harness = await HarnessAsync();
        using var cancelled = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await cancelled.CancelAsync();
        var decider = ScriptedDecider.Finish();
        _ = await ((Func<Task>)(() => RunAsync(harness.Loop(decider), cancellationToken: cancelled.Token)))
            .Should().ThrowAsync<OperationCanceledException>();
        decider.Observations.Should().BeEmpty();
        harness.Host.Ensures.Should().Be(0);
    }

    // ------------------------------------------------------ decision and bounds

    [Fact]
    public async Task TQR_LP05_Model_call_bound_at_iteration_head_is_exhaustion()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxModelCalls = 1 });
        var decider = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Validate), 1, []),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max model calls (1) reached.");
        outcome.Checkpoint.ModelCalls.Should().Be(1);
    }

    [Fact]
    public async Task TQR_LP06_Decider_failure_reason_is_the_joined_diagnostics()
    {
        var harness = await HarnessAsync();
        var decider = new ScriptedDecider([
            _ => new PlanningDecisionResult(false, null, 2, ["parse failed", "budget rejected"]),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("parse failed; budget rejected");
        outcome.Checkpoint.ModelCalls.Should().Be(2);
    }

    [Fact]
    public async Task TQR_LP07_Stale_basis_reobserves_once_then_fails_closed()
    {
        var harness = await HarnessAsync();
        var decider = new ScriptedDecider([
            o => new PlanningDecisionResult(true,
                Decision(o, PlanningAction.Finish) with { DesignFingerprint = "stale" }, 1, []),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Decision basis stayed stale after re-observation.");
        decider.Observations.Should().HaveCount(2);
        harness.Host.Observes.Should().Be(1);
    }

    [Fact]
    public async Task TQR_LP08_Shape_repair_runs_three_rounds_and_returns_sorted_errors()
    {
        var harness = await HarnessAsync();
        var decider = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Validate) with
            {
                Rationale = " ",
                ArtifactRevisions = ["contracts/ghost@9", "contracts/ghost@1", "contracts/ghost@9"],
            }, 1, []),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        const string errors = "Decision must state a rationale. " +
            "Decision observes unknown artifact revision 'contracts/ghost@1'. " +
            "Decision observes unknown artifact revision 'contracts/ghost@9'.";
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be(errors);
        decider.Observations.Should().HaveCount(3);
        decider.Observations[0].PreviousFailure.Should().BeNull();
        decider.Observations[1].PreviousFailure.Should().Be(errors);
        decider.Observations[2].PreviousFailure.Should().Be(errors);
    }

    [Fact]
    public async Task TQR_LP09_Finish_reason_and_expand_motivation_are_required()
    {
        // Fresh harness per case: a finished loop persists a terminal
        // checkpoint that a subsequent run on the same catalog would replay.
        var noReason = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Finish) with { FinishReason = " " }, 1, []),
        ]);
        (await RunAsync((await HarnessAsync()).Loop(noReason))).Reason.Should().Be(
            "Finish decisions must state a reason.");

        var noMotivation = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Expand) with { MotivatingArtifacts = [] }, 1, []),
        ]);
        (await RunAsync((await HarnessAsync()).Loop(noMotivation))).Reason.Should().Be(
            "Expand decisions must name motivating artifacts.");

        var unknownMotivation = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Expand) with
            {
                MotivatingArtifacts = ["contracts/ghost@2", "contracts/ghost@2"],
            }, 1, []),
        ]);
        (await RunAsync((await HarnessAsync()).Loop(unknownMotivation))).Reason.Should().Be(
            "Decision is motivated by unknown artifact revision 'contracts/ghost@2'.");
    }

    [Fact]
    public async Task TQR_LP10_Unknown_action_is_rejected_before_execution()
    {
        var harness = await HarnessAsync();
        var decider = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, (PlanningAction)99), 1, []),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Unknown planning action '99'.");
        harness.Host.Executes.Should().Be(0);
    }

    [Fact]
    public async Task TQR_LP11_Validate_advances_checkpoint_and_logs_exact_decisions()
    {
        var harness = await HarnessAsync();
        var decider = new ScriptedDecider([
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Validate), 1, []),
            o => new PlanningDecisionResult(true, Decision(o, PlanningAction.Finish), 1, []),
        ]);
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        outcome.Reason.Should().Be("Goal met.");
        outcome.Checkpoint.Iteration.Should().Be(1);
        outcome.Checkpoint.DecisionLog.Should().Equal("1:validate[]", "2:finish[]");
        outcome.Checkpoint.ModelCalls.Should().Be(2);
    }

    [Fact]
    public async Task TQR_LP12_Planning_depth_bound_is_exhaustion()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxPlanningDepth = 0 });
        var outcome = await RunAsync(harness.Loop(ScriptedDecider.ExpandThenFinish()));
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max planning depth (0) reached.");
    }

    // ------------------------------------------------------ expansion pipeline

    [Fact]
    public async Task TQR_LP13_Proposal_failure_is_terminal_and_exact()
    {
        var harness = await HarnessAsync();
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(),
            propose: _ => new ProposedRevision(false, null, null, 1, ["bad patch", "stale base"]));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Patch proposal failed: bad patch; stale base");
    }

    [Fact]
    public async Task TQR_LP14_Merged_design_above_node_bound_is_exhaustion()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxWorkflowNodes = 2 });
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
        {
            var enlarged = current with
            {
                Graph = current.Graph with
                {
                    Steps = [.. current.Graph.Steps, new PlanningStep
                    {
                        Id = "third", Title = "Third", DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [],
                    }],
                },
            };
            return new ProposedRevision(true, EmptyPatch(current), enlarged, 1, []);
        });
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Merged design has 3 steps above MaxWorkflowNodes (2).");
    }

    [Fact]
    public async Task TQR_LP15_Mutation_bound_is_exhaustion()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxMutations = 0 });
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
            new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max mutations (0) reached.");
    }

    [Fact]
    public async Task TQR_LP16_Model_call_bound_before_authoring_is_exhaustion()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxModelCalls = 2 });
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
            new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max model calls (2) reached before authoring.");
    }

    [Fact]
    public async Task TQR_LP17_Authoring_failure_is_terminal_and_exact()
    {
        var harness = await HarnessAsync();
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(),
            propose: current => new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []),
            author: _ => new AuthoredRevision(false, "", null, 1, ["compiler rejected"]));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Revision authoring failed: compiler rejected");
    }

    [Fact]
    public async Task TQR_LP18_Execution_exception_is_terminal_and_exact()
    {
        var harness = await HarnessAsync();
        harness.Host.ExecutionFailure = new InvalidOperationException("execution-down");
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
            new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Revision execution failed: execution-down");
    }

    [Fact]
    public async Task TQR_LP19_Same_version_execution_counts_as_noop_convergence()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxConsecutiveNoOps = 1 });
        harness.Host.ExecutionKeepsVersion = true;
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
            new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        outcome.Reason.Should().Be("No-op convergence after 1 consecutive no-change revisions.");
        outcome.Checkpoint.ConsecutiveNoOps.Should().Be(1);
        outcome.Checkpoint.Mutations.Should().Be(0);
        outcome.Checkpoint.StructuralIterations.Should().Be(0);
    }

    [Fact]
    public async Task TQR_LP20_Reported_tokens_accumulate_and_enforce_the_bound()
    {
        var harness = await HarnessAsync(PlanningLoopPolicy.Default with { MaxTotalTokens = 10 });
        harness.Host.ExecutionTokens = 10;
        var loop = harness.Loop(ScriptedDecider.ExpandThenFinish(), propose: current =>
            new ProposedRevision(true, BillingV2Patch(current),
                WorkflowPatchApplier.Apply(current, BillingV2Patch(current)), 1, []));
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max total tokens (10) reached.");
        outcome.Checkpoint.ReportedTokens.Should().Be(10);
        outcome.Checkpoint.Mutations.Should().Be(1);
        outcome.Checkpoint.StructuralIterations.Should().Be(1);
    }

    // ------------------------------------------------------ observation

    [Fact]
    public async Task TQR_LP21_Observation_filters_freshness_and_computes_budget_and_pins()
    {
        var harness = await HarnessAsync();
        var decider = ScriptedDecider.Finish();
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        var observation = decider.Observations.Should().ContainSingle().Subject;
        observation.Goal.Should().Be(Goal);
        observation.FreshArtifactRevisions.Should().Equal(["contracts/billing@2"],
            "checkpoint artifacts and already-known revisions are excluded");
        observation.SupersededPins.Should().Equal([
            "contracts/billing@2 supersedes pinned contracts/billing@1",
        ]);
        observation.WorkflowVersion.Should().Be("v1");
        observation.WorkflowComplete.Should().BeFalse();
        observation.EvidenceSummary.Should().Be("ensured");
        observation.Remaining.Should().Be(new PlanningLoopBudget(10, 5, 8, 30, null));
        observation.PriorCheckpoint.Should().NotBeNull();
        observation.PreviousFailure.Should().BeNull();
    }

    // ------------------------------------------------------ restore and resume

    [Fact]
    public async Task TQR_LP22_Initial_dsl_must_compile()
    {
        var harness = await HarnessAsync();
        var loop = harness.Loop(ScriptedDecider.Finish(), compiler: new DelegateCompiler { ReturnNull = true });
        (await ((Func<Task>)(() => RunAsync(loop))).Should().ThrowAsync<ArgumentException>())
            .Which.Message.Should().Be("Initial DSL does not compile. (Parameter 'initialDsl')");
    }

    private static PlanningCheckpoint Checkpoint(
        PlanningDesign design, PlanningLoopStatus status = PlanningLoopStatus.Running) => new()
    {
        Iteration = 2, WorkflowId = WorkflowId, WorkflowVersion = "v1",
        DesignFingerprint = PlanningDesignIdentity.Compute(design), Design = design,
        Dsl = "checkpoint-dsl", ModelCalls = 2, Mutations = 0, StructuralIterations = 0,
        ReportedTokens = null, ConsecutiveNoOps = 0, KnownArtifactRevisions = [],
        DecisionLog = [], Status = status, TerminalReason = status == PlanningLoopStatus.Running ? null : "done",
    };

    private static async Task PublishCheckpointAsync(
        PlanningArtifactCatalog catalog, PlanningCheckpoint checkpoint) =>
        await catalog.PublishAsync(new PublishPlanningArtifactRequest<PlanningCheckpoint>(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), 1, "test", checkpoint,
            State: PlanningArtifactState.Valid), TestContext.Current.CancellationToken);

    [Fact]
    public async Task TQR_LP23_Terminal_checkpoint_replays_without_new_model_work()
    {
        var harness = await HarnessAsync();
        await PublishCheckpointAsync(harness.Catalog, Checkpoint(Design(), PlanningLoopStatus.Finished));
        var decider = ScriptedDecider.Finish();
        var outcome = await RunAsync(harness.Loop(decider));
        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        outcome.Reason.Should().Be("done");
        decider.Observations.Should().BeEmpty();
        harness.Host.Ensures.Should().Be(0);
    }

    [Fact]
    public async Task TQR_LP24_Checkpoint_fingerprint_mismatch_fails_closed()
    {
        var harness = await HarnessAsync();
        await PublishCheckpointAsync(harness.Catalog, Checkpoint(Design()) with { DesignFingerprint = "wrong" });
        var outcome = await RunAsync(harness.Loop(ScriptedDecider.Finish()));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Checkpoint design does not match its fingerprint.");
    }

    [Fact]
    public async Task TQR_LP25_Workflow_version_divergence_fails_closed()
    {
        var harness = await HarnessAsync();
        await PublishCheckpointAsync(harness.Catalog, Checkpoint(Design()) with { WorkflowVersion = "v-old" });
        var outcome = await RunAsync(harness.Loop(ScriptedDecider.Finish()));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Workflow version moved from 'v-old' to 'v1' while the loop was down.");
    }

    [Fact]
    public async Task TQR_LP26_Checkpoint_dsl_must_still_compile()
    {
        var harness = await HarnessAsync();
        await PublishCheckpointAsync(harness.Catalog, Checkpoint(Design()));
        var loop = harness.Loop(ScriptedDecider.Finish(), compiler: new DelegateCompiler { ReturnNull = true });
        var outcome = await RunAsync(loop);
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Checkpoint DSL no longer compiles against the current catalogue.");
    }

    [Fact]
    public async Task TQR_LP27_Checkpoint_reregistration_failure_fails_closed()
    {
        var harness = await HarnessAsync();
        harness.Host.RegisterFailure = new InvalidOperationException("register-down");
        await PublishCheckpointAsync(harness.Catalog, Checkpoint(Design()));
        var outcome = await RunAsync(harness.Loop(ScriptedDecider.Finish()));
        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Checkpoint revision could not be re-registered: register-down");
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

#pragma warning disable xUnit1030
#pragma warning disable xUnit1051 // RunAsync helper substitutes TestContext.Current.CancellationToken
using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 8: branch and
/// boundary witnesses for <see cref="PlanningLoop"/> - the precancelled-run
/// guard before any catalog access, the workflow-id guard, exact observation
/// budgets at fresh and post-mutation points, the exact decision-log format,
/// the ordinal-sorted fresh and known revisions (including restore from a
/// seeded running checkpoint), the persisted no-op checkpoint, the decider
/// diagnostic join, proposal/authoring rejection shapes, the inclusive
/// MaxWorkflowNodes and MaxModelCalls and MaxTotalTokens boundaries, and the
/// seeded-terminal resume fallback. Scripted collaborators + real filesystem
/// catalog, like batches 4 and 6.
/// </summary>
public sealed class TqR2PlanningLoopWitnessTests3 : IDisposable
{
    private const string WorkflowId = "tqr-loop3";
    private const string Goal = "Use the v2 generator.";
    private const string CheckpointKind = "planning-checkpoint";
    private const string KnownArtifact = "contracts/billing@1";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-planning-loop3", Guid.NewGuid().ToString("N"));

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
        string[]? motivating = null, string? finishReason = null) => new()
    {
        DesignFingerprint = observation.DesignFingerprint,
        ArtifactRevisions = [],
        WorkflowVersion = observation.WorkflowVersion,
        Action = action,
        MotivatingArtifacts = motivating ?? [],
        ProduceStages = [],
        Rationale = "Decision under test.",
        FinishReason = finishReason ?? (action == PlanningAction.Finish ? "Goal met." : null),
    };

    /// <summary>A patch that re-pins the billing descriptor, applied deterministically.</summary>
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

    private static PlanningLoopPolicy Policy(
        int maxIterations = 10, int maxMutations = 5, int maxWorkflowNodes = 50,
        int maxPlanningDepth = 8, int maxModelCalls = 30, int maxConsecutiveNoOps = 2,
        int? maxTotalTokens = null) => new()
        {
            MaxIterations = maxIterations,
            MaxMutations = maxMutations,
            MaxWorkflowNodes = maxWorkflowNodes,
            MaxPlanningDepth = maxPlanningDepth,
            MaxModelCalls = maxModelCalls,
            MaxConsecutiveNoOps = maxConsecutiveNoOps,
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

    private async Task<PlanningCheckpoint> ReadCheckpointAsync(
        PlanningArtifactCatalog catalog, int revision)
    {
        var ct = TestContext.Current.CancellationToken;
        var records = await catalog.ListRevisionsAsync(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), ct);
        return await catalog.ReadPayloadAsync<PlanningCheckpoint>(records[revision - 1], ct);
    }

    // ---------------------------------------------------------- guards

    [Fact]
    public async Task TQR_LP40_RunAsync_guards_the_workflow_id_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync();
        var loop = NewLoop(catalog, policy, new ScriptedDecider([]));

        (await FluentActions.Awaiting(() => loop.RunAsync(
                " ", Goal, Design(), "dsl", "catalogue", "model", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await FluentActions.Awaiting(() => loop.RunAsync(
                WorkflowId, Goal, null!, "dsl", "catalogue", "model", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("initial");
    }

    [Fact]
    public async Task TQR_LP41_Precancelled_run_starts_no_work_at_all()
    {
        var catalog = new RecordingCatalog();
        var loop = new PlanningLoop(
            new ScriptedDecider([observation => new PlanningDecisionResult(
                true, Decision(observation, PlanningAction.Finish), 1, [])]),
            new DelegateProposer(current => new ProposedRevision(true, EmptyPatch(current), current, 1, [])),
            new DelegateAuthor(_ => new AuthoredRevision(true, "next-dsl", EmptyPlan(), 1, [])),
            new ScriptedHost(),
            catalog,
            PlanningLoopPolicy.Default,
            new DelegateCompiler());

        var act = async () => await RunAsync(loop, new CancellationToken(canceled: true));

        (await act.Should().ThrowAsync<OperationCanceledException>()).And.CancellationToken
            .Should().NotBe(CancellationToken.None);
        catalog.AccessCount.Should().Be(0,
            "the precancelled token is observed before the catalog is touched");
    }

    // ---------------------------------------------------------- observation

    [Fact]
    public async Task TQR_LP42_Observation_budget_is_exact_fresh_and_after_one_mutation()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, _) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var policy = Policy(maxIterations: 4, maxMutations: 3, maxPlanningDepth: 2, maxModelCalls: 5);
        var decider = new ScriptedDecider([
            observation =>
            {
                observation.Remaining.IterationsRemaining.Should().Be(4);
                observation.Remaining.MutationsRemaining.Should().Be(3);
                observation.Remaining.StructuralIterationsRemaining.Should().Be(2);
                observation.Remaining.ModelCallsRemaining.Should().Be(5);
                observation.Remaining.TokensRemaining.Should().BeNull(
                    "an unset token bound reports null, and observations still evaluate");
                return new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []);
            },
            observation =>
            {
                observation.Remaining.IterationsRemaining.Should().Be(3);
                observation.Remaining.MutationsRemaining.Should().Be(2);
                observation.Remaining.StructuralIterationsRemaining.Should().Be(1);
                observation.Remaining.ModelCallsRemaining.Should().Be(2);
                return new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Finish), 1, []);
            },
        ]);
        var proposer = new DelegateProposer(current =>
        {
            var (patch, applied) = V2Change(current);
            return new ProposedRevision(true, patch, applied, 1, []);
        });
        var loop = NewLoop(catalog, policy, decider, proposer);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
    }

    [Fact]
    public async Task TQR_LP43_Fresh_and_known_revisions_are_ordinal_sorted_across_a_resume()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(
            ("contracts", "billing", 1, "v1"),
            ("contracts", "zeta", 1, "z1"),
            ("contracts", "alpha", 1, "a1"));

        // Seed a running checkpoint that already knows billing@1 but not the
        // other two revisions; a driver restart must observe them sorted.
        var design = Design(["contracts/billing@1"]);
        await catalog.PublishAsync(new PublishPlanningArtifactRequest<PlanningCheckpoint>(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), 1, "test",
            new PlanningCheckpoint
            {
                Iteration = 1,
                WorkflowId = WorkflowId,
                WorkflowVersion = "1",
                DesignFingerprint = PlanningDesignIdentity.Compute(design),
                Design = design,
                Dsl = "dsl",
                ModelCalls = 0,
                Mutations = 0,
                StructuralIterations = 0,
                ReportedTokens = null,
                ConsecutiveNoOps = 0,
                KnownArtifactRevisions = [KnownArtifact],
                DecisionLog = [],
                Status = PlanningLoopStatus.Running,
            }), ct);

        var decider = new ScriptedDecider([
            observation =>
            {
                observation.FreshArtifactRevisions.Should().Equal(
                    ["contracts/alpha@1", "contracts/zeta@1"],
                    "fresh revisions are ordinal-sorted and known ones are excluded");
                return new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Finish), 1, []);
            },
        ]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        var checkpoint = await ReadCheckpointAsync(catalog, 2);
        checkpoint.KnownArtifactRevisions.Should().Equal(
            ["contracts/alpha@1", "contracts/billing@1", "contracts/zeta@1",
             $"{CheckpointKind}/{WorkflowId}@1"],
            "every persisted known revision is ordinal-sorted");
    }

    // ---------------------------------------------------------- failure shapes

    [Fact]
    public async Task TQR_LP44_Decider_failure_joins_diagnostics_and_never_executes()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync();
        var host = new ScriptedHost();
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(
                false,
                Decision(observation, PlanningAction.Finish),
                1,
                ["alpha failed", "beta failed"]),
        ]);
        var loop = NewLoop(catalog, policy, decider, host: host);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("alpha failed; beta failed",
            "the decision returned alongside the failure is never used");
        host.ExecuteCalls.Should().Be(0);
    }

    [Fact]
    public async Task TQR_LP45_Proposal_without_an_applied_design_is_rejected_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
        ]);
        var proposer = new DelegateProposer(current => new ProposedRevision(
            true, EmptyPatch(current), null!, 2, ["no applied design"]));
        var loop = NewLoop(catalog, policy, decider, proposer);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Patch proposal failed: no applied design");
    }

    [Fact]
    public async Task TQR_LP46_Authoring_without_a_plan_is_rejected_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
        ]);
        var proposer = new DelegateProposer(current =>
        {
            var (patch, applied) = V2Change(current);
            return new ProposedRevision(true, patch, applied, 1, []);
        });

        var nullPlan = NewLoop(catalog, policy, decider, proposer,
            new DelegateAuthor(_ => new AuthoredRevision(true, "next-dsl", null!, 1, [])));
        var nullPlanOutcome = await RunAsync(nullPlan, ct);
        nullPlanOutcome.Status.Should().Be(PlanningLoopStatus.Failed);
        nullPlanOutcome.Reason.Should().Be("Revision authoring failed: ");

        var (catalog2, policy2) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var failed = NewLoop(catalog2, policy2, decider, proposer,
            new DelegateAuthor(_ => new AuthoredRevision(false, "bad", EmptyPlan(), 1, ["compile broke"])));
        var failedOutcome = await RunAsync(failed, ct);
        failedOutcome.Status.Should().Be(PlanningLoopStatus.Failed);
        failedOutcome.Reason.Should().Be("Revision authoring failed: compile broke");
    }

    [Fact]
    public async Task TQR_LP47_Unknown_action_is_rejected_over_exactly_three_rounds()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync();
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, (PlanningAction)99), 1, []),
        ]);
        var loop = NewLoop(catalog, policy, decider);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Failed);
        outcome.Reason.Should().Be("Unknown planning action '99'.");
        decider.Observations.Should().HaveCount(3, "shape repair runs three rounds");
    }

    // ---------------------------------------------------------- boundaries

    [Fact]
    public async Task TQR_LP48_Merged_design_exactly_at_the_node_bound_is_admitted()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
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
        var loop = NewLoop(catalog, Policy(maxWorkflowNodes: 2), decider, proposer);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished,
            "a merged design exactly at MaxWorkflowNodes is not above the bound");
        outcome.Reason.Should().Be("Goal met.");
    }

    [Fact]
    public async Task TQR_LP49_Model_call_bound_before_proposing_is_exhaustion()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 3, []),
        ]);
        var loop = NewLoop(catalog, Policy(maxModelCalls: 3), decider);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max model calls reached before proposing.");
    }

    [Fact]
    public async Task TQR_LP50_Token_bound_is_inclusive_and_accumulates_across_revisions()
    {
        var ct = TestContext.Current.CancellationToken;

        // Two revisions of three reported tokens each with a bound of five:
        // the second crosses the bound inclusive (3 + 3 = 6 >= 5).
        var (catalog, _) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var policy = Policy(maxMutations: 5, maxTotalTokens: 5);
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Finish), 1, []),
        ]);
        var proposeCall = 0;
        var proposer = new DelegateProposer(current =>
        {
            proposeCall++;
            var billing = current.Bindings.Nodes.Single(n => n.StepId == "implement_billing");
            var (version, digest) = proposeCall == 1 ? ("2", 'b') : ("3", 'c');
            var patch = new WorkflowPatch
            {
                BaseDesignFingerprint = PlanningDesignIdentity.Compute(current),
                DerivedFromArtifacts = [KnownArtifact],
                Rationale = "Use the v2 executor for billing.",
                AddSteps = [], ReplaceSteps = [], RemoveStepIds = [], AddBindings = [],
                ReplaceBindings =
                [
                    billing with { Binding = billing.Binding with { Descriptor = ActivityRef(version, digest) } },
                ],
                DependencyEdits = [],
            };
            return new ProposedRevision(true, patch, WorkflowPatchApplier.Apply(current, patch), 1, []);
        });
        var host = new ScriptedHost(call => new RevisionExecutionResult(
            call == 0 ? "2" : "3", $"v{call + 2}: forked", 3));
        var loop = NewLoop(catalog, policy, decider, proposer, host: host);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Exhausted);
        outcome.Reason.Should().Be("Max total tokens (5) reached.",
            "reported tokens accumulate across revisions and the bound is inclusive");

        // An unset token bound tolerates reported tokens; a set one tolerates
        // revisions that report none.
        var (catalog2, _) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var unset = NewLoop(catalog2, PlanningLoopPolicy.Default,
            new ScriptedDecider([
                observation => new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
                observation => new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Finish), 1, []),
            ]),
            proposer: new DelegateProposer(current =>
            {
                var (patch, applied) = V2Change(current);
                return new ProposedRevision(true, patch, applied, 1, []);
            }),
            host: new ScriptedHost(_ => new RevisionExecutionResult("2", "v2: forked", 1)));
        (await RunAsync(unset, ct)).Status.Should().Be(PlanningLoopStatus.Finished);

        var (catalog3, _) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var unreported = NewLoop(catalog3, Policy(maxTotalTokens: 5),
            new ScriptedDecider([
                observation => new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
                observation => new PlanningDecisionResult(true,
                    Decision(observation, PlanningAction.Finish), 1, []),
            ]),
            proposer: new DelegateProposer(current =>
            {
                var (patch, applied) = V2Change(current);
                return new ProposedRevision(true, patch, applied, 1, []);
            }),
            host: new ScriptedHost(_ => new RevisionExecutionResult("2", "v2: forked", null)));
        (await RunAsync(unreported, ct)).Status.Should().Be(PlanningLoopStatus.Finished);
    }

    // ---------------------------------------------------------- persistence

    [Fact]
    public async Task TQR_LP51_No_op_revision_persists_an_intermediate_checkpoint()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, _) = await NewCatalogAsync(("contracts", "billing", 1, "v1"));
        var decider = new ScriptedDecider([
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Expand, motivating: [KnownArtifact]), 1, []),
            observation => new PlanningDecisionResult(true,
                Decision(observation, PlanningAction.Finish), 1, []),
        ]);
        var noOpProposer = new DelegateProposer(current => new ProposedRevision(
            true, V2Change(current).Patch, current, 1, []));
        var loop = NewLoop(catalog, PlanningLoopPolicy.Default, decider, noOpProposer);

        var outcome = await RunAsync(loop, ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        var records = await catalog.ListRevisionsAsync(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), ct);
        records.Should().HaveCount(3,
            "the fresh checkpoint, the no-op advance, and the finish are all persisted");
        var initial = await ReadCheckpointAsync(catalog, 1);
        initial.Iteration.Should().Be(0);
        initial.Status.Should().Be(PlanningLoopStatus.Running);
        var advanced = await ReadCheckpointAsync(catalog, 2);
        advanced.Iteration.Should().Be(1);
        advanced.ConsecutiveNoOps.Should().Be(1);
        advanced.DecisionLog.Should().Equal(["1:expand[contracts/billing@1]"]);
        var final = await ReadCheckpointAsync(catalog, 3);
        final.DecisionLog.Should().Equal(
            ["1:expand[contracts/billing@1]", "2:finish[]"],
            "decision log lines carry the exact iteration:action[artifacts] format");
        final.Status.Should().Be(PlanningLoopStatus.Finished);
    }

    [Fact]
    public async Task TQR_LP52_Terminal_checkpoint_without_a_reason_resumes_with_the_fallback()
    {
        var ct = TestContext.Current.CancellationToken;
        var (catalog, policy) = await NewCatalogAsync();
        var design = Design();
        await catalog.PublishAsync(new PublishPlanningArtifactRequest<PlanningCheckpoint>(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), 1, "test",
            new PlanningCheckpoint
            {
                Iteration = 2,
                WorkflowId = WorkflowId,
                WorkflowVersion = "1",
                DesignFingerprint = PlanningDesignIdentity.Compute(design),
                Design = design,
                Dsl = "dsl",
                ModelCalls = 0,
                Mutations = 0,
                StructuralIterations = 0,
                ReportedTokens = null,
                ConsecutiveNoOps = 0,
                KnownArtifactRevisions = [],
                DecisionLog = [],
                Status = PlanningLoopStatus.Finished,
            }), ct);
        var decider = new ScriptedDecider([]);

        var outcome = await RunAsync(NewLoop(catalog, policy, decider), ct);

        outcome.Status.Should().Be(PlanningLoopStatus.Finished);
        outcome.Reason.Should().Be("Resumed a terminal loop.");
        outcome.Checkpoint.TerminalReason.Should().BeNull();
        decider.Observations.Should().BeEmpty("a terminal checkpoint is never resumed");

        // A seeded reason is returned verbatim.
        var (catalog2, policy2) = await NewCatalogAsync();
        await catalog2.PublishAsync(new PublishPlanningArtifactRequest<PlanningCheckpoint>(
            WorkflowId, new PlanningArtifactKey(CheckpointKind, WorkflowId), 1, "test",
            new PlanningCheckpoint
            {
                Iteration = 2,
                WorkflowId = WorkflowId,
                WorkflowVersion = "1",
                DesignFingerprint = PlanningDesignIdentity.Compute(design),
                Design = design,
                Dsl = "dsl",
                ModelCalls = 0,
                Mutations = 0,
                StructuralIterations = 0,
                ReportedTokens = null,
                ConsecutiveNoOps = 0,
                KnownArtifactRevisions = [],
                DecisionLog = [],
                Status = PlanningLoopStatus.Exhausted,
                TerminalReason = "seeded by the host",
            }), ct);
        var seeded = await RunAsync(NewLoop(catalog2, policy2, new ScriptedDecider([])), ct);
        seeded.Status.Should().Be(PlanningLoopStatus.Exhausted);
        seeded.Reason.Should().Be("seeded by the host");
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
        public int ExecuteCalls { get; private set; }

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
            string workflowId, string dsl, WorkflowPatch patch, CancellationToken cancellationToken = default)
        {
            var call = ExecuteCalls++;
            return Task.FromResult(execute is null
                ? new RevisionExecutionResult("2", "v2: forked", null)
                : execute(call));
        }
    }

    /// <summary>Catalog stub that records access and never touches storage.</summary>
    private sealed class RecordingCatalog : IPlanningArtifactCatalog
    {
        public int AccessCount { get; private set; }

        public Task<PlanningArtifactRecord> PublishAsync<TPayload>(
            PublishPlanningArtifactRequest<TPayload> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("A precancelled run must not persist anything.");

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
#pragma warning disable xUnit1030
using System.Text.Json;
using FluentAssertions;
using Penghou.Baize;
using Penghou.Baize.Router;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Pilandok.Planning;
using Pilandok.Planning.AI;

namespace Pilandok.Planning.AI.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI) batch 6: exact-contract
/// witnesses for the four prompt packs and the model-backed decider - every
/// guard parameter name, the together-rule for patch authoring, the exact
/// rendered collection markers (empty markers and comma/semicolon joins), the
/// decider truncation boundary, the stage-planner malformed-JSON
/// classification and space-joined multi-error validation feedback with its
/// truncation boundary, and the digest hex-classification boundary with a
/// mixed exact-length value. Scripted routers and the real Scriban packs.
/// </summary>
public sealed class TqR2AiWitnessTests6
{
    private static string Digest(char c) => new(c, 64);

    private static ITrustedCatalogue Catalogue() =>
        new InMemoryTrustedCatalogue([new TrustedCatalogueDescriptor(
            new DescriptorReference(DescriptorKind.Activity, "guihua.execute", "1",
                new ContentDigest("sha256", "descriptor/v1", Digest('a'))))]);

    private static PlanningStageCatalogue StageCatalogue() => PlanningStageCatalogue.Create(
    [
        new PlanningStageDefinition
        {
            Id = "spec", ArtifactKind = "contracts", SystemPack = "s", UserPack = "u",
            InputKinds = [], OutputSchema = "{}", MaxAttempts = 1, ModelProfile = "profile-spec",
        },
    ]);

    private static PlanningDecisionPromptContext DecisionContext(
        int iterations = 9, int mutations = 5, int structural = 8, int modelCalls = 29,
        IReadOnlyList<string>? fresh = null, IReadOnlyList<string>? pins = null,
        int? tokens = null, string? previousFailure = null) => new(
        "Use the v2 generator.",
        "plan",
        "fingerprint-1",
        "v1",
        false,
        "nothing executed yet",
        fresh ?? ["contracts/billing@2"],
        pins ?? [],
        iterations,
        mutations,
        structural,
        modelCalls,
        tokens,
        2000,
        previousFailure);

    private static WorkflowPatchPromptContext PatchContext(
        IReadOnlyList<string>? changed = null) => new(
        "Use the v2 generator.",
        "plan",
        "fingerprint-1",
        changed ?? ["contracts/billing@2"],
        "activity guihua.execute@1#aaa",
        4000);

    private static WorkflowAuthoringPromptContext AuthoringContext(
        string? priorDsl = null, IReadOnlyList<string>? changedSteps = null) => new(
        "Implement billing.",
        "activity guihua.execute@1#aaa",
        4000,
        ExecutionPlan: "plan",
        PriorDsl: priorDsl,
        ChangedSteps: changedSteps);

    private static PlanningBootstrapPromptContext BootstrapContext(
        IReadOnlyList<string>? revisions = null) => new(
        "Use the v2 generator.",
        "contracts spec@1",
        "catalogue-1",
        revisions ?? ["contracts/billing@2"],
        4000);

    private static Task<LlmRequest> BuildDecisionAsync(
        PlanningDecisionPromptContext context, CancellationToken ct) =>
        new PlanningDecisionPromptBuilder(
            new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()))
            .BuildAsync(context, ct);

    private static Task<LlmRequest> BuildPatchAsync(
        WorkflowPatchPromptContext context, CancellationToken ct) =>
        new WorkflowPatchPromptBuilder(
            new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()))
            .BuildAsync(context, ct);

    private static Task<LlmRequest> BuildAuthoringAsync(
        WorkflowAuthoringPromptContext context, CancellationToken ct) =>
        new WorkflowAuthoringPromptBuilder(
            new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()))
            .BuildAsync(context, ct);

    private static Task<LlmRequest> BuildBootstrapAsync(
        PlanningBootstrapPromptContext context, CancellationToken ct) =>
        new PlanningBootstrapPromptBuilder(
            new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()))
            .BuildAsync(context, ct);

    // ------------------------------------------------------ decision pack

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task TQR_AI91_Decision_pack_guards_carry_exact_parameter_names(int which)
    {
        var ct = TestContext.Current.CancellationToken;
        var blank = DecisionContext() with
        {
            Goal = which == 0 ? " " : "Use the v2 generator.",
            ExecutionPlan = which == 1 ? " " : "plan",
            DesignFingerprint = which == 2 ? " " : "fingerprint-1",
            WorkflowVersion = which == 3 ? " " : "v1",
            EvidenceSummary = which == 4 ? " " : "nothing executed yet",
        };
        var expected = which switch
        {
            0 => "context.Goal",
            1 => "context.ExecutionPlan",
            2 => "context.DesignFingerprint",
            3 => "context.WorkflowVersion",
            _ => "context.EvidenceSummary",
        };

        (await FluentActions.Awaiting(() => BuildDecisionAsync(blank, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(expected);
    }

    [Fact]
    public async Task TQR_AI92_Decision_pack_rejects_null_fresh_artifacts()
    {
        var ct = TestContext.Current.CancellationToken;
        var nulled = DecisionContext() with { FreshArtifacts = null! };

        (await FluentActions.Awaiting(() => BuildDecisionAsync(nulled, ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("context.FreshArtifacts");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task TQR_AI93_Decision_pack_rejects_each_negative_budget_field(int field)
    {
        var ct = TestContext.Current.CancellationToken;
        var negative = field switch
        {
            0 => DecisionContext(iterations: -1),
            1 => DecisionContext(mutations: -1),
            2 => DecisionContext(structural: -1),
            _ => DecisionContext(modelCalls: -1),
        };

        (await FluentActions.Awaiting(() => BuildDecisionAsync(negative, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Be(
            "Remaining budgets must not be negative. (Parameter 'context')");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task TQR_AI94_Decision_pack_accepts_zero_budget_fields(int field)
    {
        var ct = TestContext.Current.CancellationToken;
        var zero = field switch
        {
            0 => DecisionContext(iterations: 0),
            1 => DecisionContext(mutations: 0),
            2 => DecisionContext(structural: 0),
            _ => DecisionContext(modelCalls: 0),
        };

        _ = await BuildDecisionAsync(zero, ct);
    }

    [Fact]
    public async Task TQR_AI95_Decision_pack_renders_empty_markers_and_joins_exactly()
    {
        var ct = TestContext.Current.CancellationToken;

        var empty = await BuildDecisionAsync(DecisionContext(fresh: [], pins: []), ct);
        TextOf(empty, "system").Should().Contain("(none)",
            "empty collections render the exact marker");

        var joined = await BuildDecisionAsync(DecisionContext(
            fresh: ["contracts/billing@2", "contracts/alpha@1"],
            pins: ["contracts/billing@2 supersedes pinned contracts/billing@1",
                   "contracts/alpha@2 supersedes pinned contracts/alpha@1"]), ct);
        var system = TextOf(joined, "system");
        system.Should().Contain("contracts/billing@2, contracts/alpha@1",
            "fresh revisions are comma-joined in declared order");
        system.Should().Contain(
            "contracts/billing@2 supersedes pinned contracts/billing@1; " +
            "contracts/alpha@2 supersedes pinned contracts/alpha@1",
            "superseded pins are semicolon-joined in declared order");
    }

    // ------------------------------------------------------ patch pack

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task TQR_AI96_Patch_pack_guards_carry_exact_parameter_names(int which)
    {
        var ct = TestContext.Current.CancellationToken;
        var blank = PatchContext() with
        {
            Goal = which == 0 ? " " : "Use the v2 generator.",
            ExecutionPlan = which == 1 ? " " : "plan",
            BaseDesignFingerprint = which == 2 ? " " : "fingerprint-1",
            CatalogueSummary = which == 3 ? " " : "activity guihua.execute@1#aaa",
            ChangedArtifacts = which == 4 ? [] : ["contracts/billing@2"],
        };
        var expected = which switch
        {
            0 => "context.Goal",
            1 => "context.ExecutionPlan",
            2 => "context.BaseDesignFingerprint",
            3 => "context.CatalogueSummary",
            _ => "context",
        };

        (await FluentActions.Awaiting(() => BuildPatchAsync(blank, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(expected);
    }

    [Fact]
    public async Task TQR_AI97_Patch_pack_empty_change_set_message_is_exact()
    {
        var ct = TestContext.Current.CancellationToken;

        var exception = (await FluentActions.Awaiting(() => BuildPatchAsync(PatchContext(changed: []), ct))
            .Should().ThrowAsync<ArgumentException>()).Which;
        exception.Message.Should().Be("Changed artifacts must not be empty. (Parameter 'context')");

        var nulled = PatchContext() with { ChangedArtifacts = null! };
        (await FluentActions.Awaiting(() => BuildPatchAsync(nulled, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Be(
            "Changed artifacts must not be empty. (Parameter 'context')");
    }

    [Fact]
    public async Task TQR_AI98_Patch_pack_joins_changed_artifacts_with_commas()
    {
        var ct = TestContext.Current.CancellationToken;

        var request = await BuildPatchAsync(PatchContext(
            changed: ["contracts/billing@2", "contracts/alpha@1"]), ct);

        TextOf(request).Should().Contain("contracts/billing@2, contracts/alpha@1",
            "changed artifacts are comma-joined in declared order");
    }

    // ------------------------------------------------------ authoring pack

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task TQR_AI99_Authoring_pack_guards_carry_exact_parameter_names(int which)
    {
        var ct = TestContext.Current.CancellationToken;
        var blank = AuthoringContext() with
        {
            Request = which == 0 ? " " : "Implement billing.",
            CatalogueSummary = which == 1 ? " " : "activity guihua.execute@1#aaa",
        };
        var expected = which == 0 ? "context.Request" : "context.CatalogueSummary";

        (await FluentActions.Awaiting(() => BuildAuthoringAsync(blank, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(expected);
    }

    [Fact]
    public async Task TQR_AI100_Authoring_pack_requires_prior_dsl_and_changed_steps_together()
    {
        var ct = TestContext.Current.CancellationToken;

        var orphanDsl = (await FluentActions.Awaiting(
                () => BuildAuthoringAsync(AuthoringContext(priorDsl: "workflow x() {}"), ct))
            .Should().ThrowAsync<ArgumentException>()).Which;
        orphanDsl.Message.Should().Be(
            "PriorDsl and ChangedSteps must be supplied together. (Parameter 'context')");

        var orphanSteps = (await FluentActions.Awaiting(
                () => BuildAuthoringAsync(AuthoringContext(changedSteps: ["implement_a"]), ct))
            .Should().ThrowAsync<ArgumentException>()).Which;
        orphanSteps.Message.Should().Be(
            "PriorDsl and ChangedSteps must be supplied together. (Parameter 'context')");

        // An empty step list is not "supplied": no prior dsl and no steps builds.
        _ = await BuildAuthoringAsync(AuthoringContext(changedSteps: []), ct);
    }

    [Fact]
    public async Task TQR_AI101_Authoring_pack_joins_changed_steps_with_commas()
    {
        var ct = TestContext.Current.CancellationToken;

        var request = await BuildAuthoringAsync(AuthoringContext(
            priorDsl: "workflow implementation(input: string) -> string { return input; }",
            changedSteps: ["implement_billing", "implement_a"]), ct);

        TextOf(request).Should().Contain("implement_billing, implement_a",
            "changed steps are comma-joined in declared order");
    }

    // ------------------------------------------------------ bootstrap pack

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task TQR_AI102_Bootstrap_pack_guards_carry_exact_parameter_names(int which)
    {
        var ct = TestContext.Current.CancellationToken;
        var blank = BootstrapContext() with
        {
            Goal = which == 0 ? " " : "Use the v2 generator.",
            StageCatalogue = which == 1 ? " " : "contracts spec@1",
            CatalogueVersion = which == 2 ? " " : "catalogue-1",
        };
        var expected = which switch
        {
            0 => "context.Goal",
            1 => "context.StageCatalogue",
            _ => "context.CatalogueVersion",
        };

        (await FluentActions.Awaiting(() => BuildBootstrapAsync(blank, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(expected);
    }

    [Fact]
    public async Task TQR_AI103_Bootstrap_pack_rejects_null_revisions_and_renders_markers_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var nulled = BootstrapContext() with { CurrentRevisions = null! };
        (await FluentActions.Awaiting(() => BuildBootstrapAsync(nulled, ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("context.CurrentRevisions");

        var empty = await BuildBootstrapAsync(BootstrapContext(revisions: []), ct);
        TextOf(empty).Should().Contain("(none)", "empty revisions render the exact marker");

        var joined = await BuildBootstrapAsync(BootstrapContext(
            revisions: ["contracts/billing@2", "contracts/alpha@1"]), ct);
        TextOf(joined).Should().Contain("contracts/billing@2, contracts/alpha@1",
            "revisions are comma-joined in declared order");
    }

    // ------------------------------------------------------ decider boundary

    [Fact]
    public async Task TQR_AI104_Decider_truncation_boundary_is_inclusive()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = PlanningDesignStub();
        var fingerprint = PlanningDesignIdentity.Compute(design);
        var observation = new PlanningDecisionContext(
            "Use the v2 generator.",
            PlanningGraphSummary.Render(design),
            fingerprint,
            ["contracts/billing@2"],
            [],
            "v1",
            false,
            "nothing executed yet",
            new PlanningLoopBudget(9, 5, 8, 29, null),
            null,
            null);

        var probe = new LlmPlanningDecider(
            new ScriptedRouter(["{ not json"]),
            new PlanningDecisionPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            "stub-decider",
            maxAttempts: 1);
        var probeResult = await probe.DecideAsync(observation, ct);
        probeResult.Succeeded.Should().BeFalse();
        var failure = probeResult.Diagnostics.Should().ContainSingle().Which;
        failure.Length.Should().BeGreaterThan(10);

        var exact = new LlmPlanningDecider(
            new ScriptedRouter(["{ not json"]),
            new PlanningDecisionPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            "stub-decider",
            maxAttempts: 1,
            maxFailureCharacters: failure.Length);
        var exactResult = await exact.DecideAsync(observation, ct);
        exactResult.Diagnostics.Should().Equal([failure],
            "a failure exactly at the bound is not truncated");

        var tightDecider = new LlmPlanningDecider(
            new ScriptedRouter(["{ not json"]),
            new PlanningDecisionPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            "stub-decider",
            maxAttempts: 1,
            maxFailureCharacters: failure.Length - 1);
        var shortResult = await tightDecider.DecideAsync(observation, ct);
        var truncated = shortResult.Diagnostics.Should().ContainSingle().Which;
        truncated.Should().EndWith("…[truncated]");
        truncated.Length.Should().Be(failure.Length - 1 + "…[truncated]".Length);
    }

    // ------------------------------------------------------ stage planner

    [Fact]
    public async Task TQR_AI105_Stage_planner_classifies_malformed_json_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = StageCatalogue();
        var proposer = new PlanningStagePlanProposer(
            new ScriptedRouter(["{ not json"]),
            new PlanningBootstrapPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            maxAttempts: 1);

        var result = await proposer.ProposeAsync(
            "Goal.", catalogue, ["contracts/billing@2"], "stub-model", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().ContainSingle().Which.Diagnostics.Should().ContainSingle()
            .Which.Should().StartWith("The proposal is not a valid stage plan: ");
    }

    [Fact]
    public async Task TQR_AI106_Stage_planner_joins_multiple_validation_errors_with_spaces()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = StageCatalogue();
        var draft = JsonSerializer.Serialize(new PlanningStagePlan
        {
            Stages =
            [
                new PlannedStage { StageId = "ghost-one", Name = "contracts/g1", DependsOn = [], InputArtifacts = [] },
                new PlannedStage { StageId = "ghost-two", Name = "contracts/g2", DependsOn = [], InputArtifacts = [] },
            ],
            Rationale = "Produce ghosts.",
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "draft", InputRevisions = [], DefinitionCatalogueVersion = "draft",
            },
        });
        var proposer = new PlanningStagePlanProposer(
            new ScriptedRouter([draft]),
            new PlanningBootstrapPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            maxAttempts: 1);

        var result = await proposer.ProposeAsync(
            "Goal.", catalogue, ["contracts/billing@2"], "stub-model", 4000, ct);

        result.Succeeded.Should().BeFalse();
        var stamped = new PlanningStagePlan
        {
            Stages =
            [
                new PlannedStage { StageId = "ghost-one", Name = "contracts/g1", DependsOn = [], InputArtifacts = [] },
                new PlannedStage { StageId = "ghost-two", Name = "contracts/g2", DependsOn = [], InputArtifacts = [] },
            ],
            Rationale = "Produce ghosts.",
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "llm:stub-model",
                InputRevisions = ["contracts/billing@2"],
                DefinitionCatalogueVersion = catalogue.Version,
            },
        };
        var expected = string.Join(" ", PlanningStageValidator.Validate(
            stamped, catalogue,
            new HashSet<string>(StringComparer.Ordinal) { "contracts/billing@2" }));
        expected.Should().Contain(" ", "two independent validation errors are space-joined");

        result.Attempts.Should().ContainSingle().Which.Diagnostics.Should().Equal([expected]);
    }

    [Fact]
    public async Task TQR_AI107_Stage_planner_truncation_boundary_is_inclusive()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = StageCatalogue();
        var draft = JsonSerializer.Serialize(new PlanningStagePlan
        {
            Stages =
            [
                new PlannedStage { StageId = "ghost-one", Name = "contracts/g1", DependsOn = [], InputArtifacts = [] },
                new PlannedStage { StageId = "ghost-two", Name = "contracts/g2", DependsOn = [], InputArtifacts = [] },
            ],
            Rationale = "Produce ghosts.",
            Provenance = new PlanningStagePlanProvenance
            {
                ProducedBy = "draft", InputRevisions = [], DefinitionCatalogueVersion = "draft",
            },
        });
        PlanningStagePlanProposer NewProposer(int bound) => new(
            new ScriptedRouter([draft]),
            new PlanningBootstrapPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            maxAttempts: 1,
            maxFailureCharacters: bound);

        var probe = await NewProposer(4000).ProposeAsync(
            "Goal.", catalogue, ["contracts/billing@2"], "stub-model", 4000, ct);
        var failure = probe.Attempts[0].Diagnostics[0];
        failure.Length.Should().BeGreaterThan(10);

        var exact = await NewProposer(failure.Length).ProposeAsync(
            "Goal.", catalogue, ["contracts/billing@2"], "stub-model", 4000, ct);
        exact.Attempts[0].Diagnostics[0].Should().Be(failure,
            "a failure exactly at the bound is not truncated");

        var shortResult = await NewProposer(failure.Length - 1).ProposeAsync(
            "Goal.", catalogue, ["contracts/billing@2"], "stub-model", 4000, ct);
        var truncated = shortResult.Attempts[0].Diagnostics[0];
        truncated.Should().EndWith("…[truncated]");
        truncated.Length.Should().Be(failure.Length - 1 + "…[truncated]".Length);
    }

    // ------------------------------------------------------ digest boundary

    [Theory]
    [InlineData("a00000000000000000000000000000000000000000000000000000000000000z")]
    [InlineData("z00000000000000000000000000000000000000000000000000000000000000a")]
    public async Task TQR_AI108_Mixed_hex_digests_are_rejected_without_a_catalogue(string digest)
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        digest.Length.Should().Be(64);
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
                new PlanningNodeBinding
                {
                    StepId = "implement_a",
                    Binding = new PlanningBinding
                    {
                        Role = "implement",
                        Capability = "code.modify",
                        ModelProfile = "implementation",
                        ContextArtifacts = [],
                        Descriptor = new DescriptorReference(
                            DescriptorKind.Activity, "guihua.execute", "1",
                            new ContentDigest("sha256", "descriptor/v1", digest)),
                    },
                },
            ],
            DependencyEdits = [],
        };
        var proposer = new WorkflowPatchProposer(
            new ScriptedRouter([JsonSerializer.Serialize(patch)]),
            new WorkflowPatchPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            maxAttempts: 1);

        var result = await proposer.ProposeAsync(
            "Use the v2 generator.", design, PlanningGraphSummary.Render(design),
            ["contracts/billing@2"], "activity guihua.execute@1#aaa", "stub-proposer", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["The proposal carries descriptor 'guihua.execute@1' without an exact 64-hex digest."]);
    }

    // ------------------------------------------------------------------ harness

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
                        Role = "implement",
                        Capability = "code.modify",
                        ModelProfile = "implementation",
                        ContextArtifacts = [],
                        Descriptor = new DescriptorReference(
                            DescriptorKind.Activity, "guihua.execute", "1",
                            new ContentDigest("sha256", "descriptor/v1", Digest('a'))),
                    },
                },
            ],
        });

    private static PlanningDesign PlanningDesignStub() => Design();

    private static string TextOf(LlmRequest request, string role) => string.Concat(request.Messages
        .Where(m => m.Role == role)
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    private static string TextOf(LlmRequest request) => string.Concat(request.Messages
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    private sealed class ScriptedRouter(IReadOnlyList<string> script) : ILlmRouter
    {
        private int next;

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            string model, LlmRequest request, CancellationToken cancellationToken)
        {
            var index = Math.Min(next, script.Count - 1);
            next++;
            return StreamSingle(script[index]);
        }

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            ModelStrategy strategy, LlmRequest request, CancellationToken cancellationToken) =>
            StreamAsync(strategy.ToString(), request, cancellationToken);

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            string model, ILlmPromptBuilder builder, CancellationToken cancellationToken) =>
            StreamAsync(model, builder.Build(ModelStrategy.Auto), cancellationToken);

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            ModelStrategy strategy, ILlmPromptBuilder builder, CancellationToken cancellationToken) =>
            StreamAsync(strategy.ToString(), builder, cancellationToken);

        public IAsyncEnumerable<LlmStreamEvent> StreamRouteAsync(
            string route, ILlmPromptBuilder builder, CancellationToken cancellationToken) =>
            StreamAsync(route, builder, cancellationToken);

        public IAsyncEnumerable<LlmStreamEvent> StreamRouteAsync(
            string route, LlmRequest request, CancellationToken cancellationToken) =>
            StreamAsync(route, request, cancellationToken);

        public ResolvedEndpoint Resolve(string model) => throw new NotImplementedException();
        public Task<ResolvedEndpoint> ResolveAsync(string model, CancellationToken cancellationToken) => throw new NotImplementedException();
        public ResolvedEndpoint Resolve(ModelStrategy strategy) => throw new NotImplementedException();
        public Task<ResolvedEndpoint> ResolveAsync(ModelStrategy strategy, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<ResolvedEndpoint> ResolveRouteAsync(string route, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<LlmRouteExplanation> ExplainModelAsync(string model, LlmRequest? request = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<LlmRouteExplanation> ExplainStrategyAsync(ModelStrategy strategy, LlmRequest? request = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<LlmRouteExplanation> ExplainRouteAsync(string route, LlmRequest? request = null, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        private static async IAsyncEnumerable<LlmStreamEvent> StreamSingle(
            string delta,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.Yield();
            yield return new LlmStreamEvent(delta, null, "stop", null, null, null, null, null, null);
        }
    }
}
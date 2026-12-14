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
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI): witnesses for
/// <see cref="WorkflowAuthor"/> (DSL extraction, guard parameters, the
/// compile-repair loop, exhaustion and truncation contracts, changed-step
/// ordering) and <see cref="LlmPlanningDecider"/> (parse repair, JSON-null
/// and malformed classification, attempt budget, failure truncation).
/// Scripted router; real compiler and admission service; no simulated
/// execution.
/// </summary>
public sealed class TqR2AiWitnessTests
{
    private static string Digest(char c) => new string(c, 64);

    private static ContentDigest Cdigest(char c) => new("sha256", "descriptor/v1", Digest(c));

    private static DescriptorReference ActivityRef(string version, char digest) =>
        new(DescriptorKind.Activity, "guihua.execute", version, Cdigest(digest));

    private static ITrustedCatalogue Catalogue()
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        TrustedCatalogueDescriptor Descriptor(string version, char digest) => new(
            ActivityRef(version, digest),
            callableContract: new CallableContract(
                new CallableSignature([new CallableParameter("task", str)], str),
                CallableEffect.Read, CallableIdempotency.Idempotent, CallableRetrySafety.Safe));
        return new InMemoryTrustedCatalogue([Descriptor("1", 'a'), Descriptor("2", 'b')]);
    }

    private static string ActivityLine(string node, string version, char digest, string task) =>
        $"  activity {node} = activity \"guihua.execute@{version}#{Digest(digest)}\" (task: {task};) -> string;";

    private static string PriorDsl() =>
        "workflow implementation(input: string) -> string {\n" +
        ActivityLine("implement_a", "1", 'a', "input") + "\n" +
        ActivityLine("implement_billing", "1", 'a', "implement_a") + "\n" +
        "  return implement_billing;\n" +
        "}";

    private static string CleanDsl() =>
        "workflow implementation(input: string) -> string {\n" +
        ActivityLine("implement_a", "1", 'a', "input") + "\n" +
        ActivityLine("implement_billing", "2", 'b', "implement_a") + "\n" +
        "  return implement_billing;\n" +
        "}";

    private static PlanningDesign Design() => new(
        new PlanningGraph
        {
            WorkflowName = "implementation",
            InputType = "string",
            OutputType = "string",
            Steps =
            [
                new PlanningStep { Id = "implement_a", Title = "Implement todos", DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [] },
                new PlanningStep { Id = "implement_billing", Title = "Implement billing", DependsOn = ["implement_a"], RequiredArtifacts = [], AcceptanceCriteria = [] },
            ],
        },
        new PlanningBindings
        {
            WorkflowName = "implementation",
            Nodes =
            [
                Binding("implement_a"), Binding("implement_billing"),
            ],
        });

    private static PlanningNodeBinding Binding(string stepId) => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = "implement",
            Capability = "code.modify",
            ModelProfile = "implementation",
            ContextArtifacts = [],
            Descriptor = ActivityRef("1", 'a'),
        },
    };

    private static WorkflowPatch TwoStepPatch(PlanningDesign design) => new()
    {
        BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "Rebind both steps.",
        AddSteps = [],
        ReplaceSteps =
        [
            new PlanningStep { Id = "implement_billing", Title = "Implement billing", DependsOn = ["implement_a"], RequiredArtifacts = [], AcceptanceCriteria = [] },
            new PlanningStep { Id = "implement_a", Title = "Implement todos", DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [] },
        ],
        RemoveStepIds = [],
        AddBindings = [],
        ReplaceBindings = [],
        DependencyEdits = [],
    };

    private static WorkflowAuthor NewAuthor(ILlmRouter router, int maxAttempts = 3, int maxFailureCharacters = 4000) =>
        new(router,
            new WorkflowAuthoringPromptBuilder(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            Catalogue(),
            maxAttempts: maxAttempts,
            maxFailureCharacters: maxFailureCharacters);

    // ------------------------------------------------------ ExtractDsl vectors

    [Theory]
    [InlineData("workflow w() {}", "workflow w() {}")]
    [InlineData("  padded  ", "padded")]
    [InlineData("```fuwen\nworkflow w() {}\n```", "workflow w() {}")]
    [InlineData("```\nworkflow w() {}\n```", "workflow w() {}")]
    [InlineData("```fuwen\nworkflow w() {}\n```\n", "workflow w() {}")]
    [InlineData("```unclosed\nworkflow w() {}", "```unclosed\nworkflow w() {}")]
    [InlineData("```", "```")]
    [InlineData("", "")]
    public void TQR_AI01_ExtractDsl_golden_vectors(string input, string expected) =>
        WorkflowAuthor.ExtractDsl(input).Should().Be(expected);

    [Fact]
    public void TQR_AI02_ExtractDsl_rejects_null() =>
        ((Action)(() => WorkflowAuthor.ExtractDsl(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("content");

    // ------------------------------------------------------ author guards

    [Theory]
    [InlineData(0, "request")]
    [InlineData(1, "catalogueSummary")]
    [InlineData(2, "model")]
    public async Task TQR_AI03_AuthorAsync_guards_carry_exact_parameter_names(int which, string paramName)
    {
        var ct = TestContext.Current.CancellationToken;
        var author = NewAuthor(new ScriptedRouter([PriorDsl()]));
        var args = new string?[] { "goal", "catalogue", "stub-author" };
        args[which] = which == 0 ? null : "  ";
        var act = () => author.AuthorAsync(args[0]!, args[1]!, args[2]!, 4000, ct);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(paramName);
    }

    [Fact]
    public async Task TQR_AI04_Author_rejects_non_positive_attempt_budget()
    {
        var ct = TestContext.Current.CancellationToken;
        var author = NewAuthor(new ScriptedRouter([PriorDsl()]), maxAttempts: 0);
        var act = () => author.AuthorAsync("goal", "catalogue", "stub-author", 4000, ct);
        (await act.Should().ThrowAsync<ArgumentOutOfRangeException>())
            .Which.ParamName.Should().Be("maxAttempts");
    }

    [Fact]
    public async Task TQR_AI05_AuthorFromPlan_and_Patch_guards()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var priorPlan = await new FuwenSourceCompiler(catalogue).CompileAsync(PriorDsl(), cancellationToken: ct);
        var author = NewAuthor(new ScriptedRouter([PriorDsl()]));
        var design = Design();
        var patch = TwoStepPatch(design);

        var plan = () => author.AuthorFromPlanAsync("goal", " ", "catalogue", "stub-author", 4000, ct);
        (await plan.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("executionPlan");

        var priorDsl = () => author.AuthorFromPatchAsync("goal", "plan", "", priorPlan.Plan!, patch, "catalogue", "stub-author", 4000, ct);
        (await priorDsl.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("priorDsl");

        var nullPlan = () => author.AuthorFromPatchAsync("goal", "plan", PriorDsl(), null!, patch, "catalogue", "stub-author", 4000, ct);
        (await nullPlan.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("priorPlan");

        var nullPatch = () => author.AuthorFromPatchAsync("goal", "plan", PriorDsl(), priorPlan.Plan!, null!, "catalogue", "stub-author", 4000, ct);
        (await nullPatch.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("patch");

        var emptyPatch = new WorkflowPatch
        {
            BaseDesignFingerprint = "x", DerivedFromArtifacts = [], Rationale = "none",
            AddSteps = [], ReplaceSteps = [], RemoveStepIds = [], AddBindings = [], ReplaceBindings = [], DependencyEdits = [],
        };
        var idle = () => author.AuthorFromPatchAsync("goal", "plan", PriorDsl(), priorPlan.Plan!, emptyPatch, "catalogue", "stub-author", 4000, ct);
        var exception = (await idle.Should().ThrowAsync<ArgumentException>()).Which;
        exception.ParamName.Should().Be("patch");
        exception.Message.Should().Contain("Patch affects no steps.");
    }

    // ------------------------------------------------------ repair loop contracts

    [Fact]
    public async Task TQR_AI06_Repair_loop_feeds_compile_diagnostics_back_and_admits()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new ScriptedRouter(["this is not fuwen", PriorDsl()]);
        var author = NewAuthor(router);

        var result = await author.AuthorAsync("Implement ticket classification.", "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Dsl.Should().Be(PriorDsl());
        result.Attempts.Should().HaveCount(2);
        result.Attempts[0].Admitted.Should().BeFalse();
        result.Attempts[0].Dsl.Should().Be("this is not fuwen");
        result.Attempts[0].Diagnostics.Should().ContainSingle()
            .Which.Should().MatchRegex(@"[A-Z]+[-_]?[0-9]+:.*path=");
        result.Attempts[1].Admitted.Should().BeTrue();
        result.Attempts[1].Diagnostics.Should().BeEmpty();
        TextOf(router.Requests[1]).Should().Contain(result.Attempts[0].Diagnostics[0],
            "the failure text is fed back into the next prompt");
    }

    [Fact]
    public async Task TQR_AI07_Exhaustion_returns_the_last_dsl_and_all_diagnostics()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new ScriptedRouter(["garbage-one", "garbage-two"]);
        var author = NewAuthor(router, maxAttempts: 2);

        var result = await author.AuthorAsync("goal", "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Dsl.Should().Be("garbage-two", "the result carries the last attempt's extracted DSL");
        result.Admission.Should().BeNull();
        result.Attempts.Should().HaveCount(2);
        result.Diagnostics.Should().HaveCount(2);
        result.Diagnostics.Should().OnlyContain(d => d.Contains("path="));
    }

    [Fact]
    public async Task TQR_AI08_Failure_text_is_truncated_at_the_configured_bound()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new ScriptedRouter(["garbage"]);
        var author = NewAuthor(router, maxAttempts: 1, maxFailureCharacters: 30);

        var result = await author.AuthorAsync("goal", "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeFalse();
        var diagnostic = result.Diagnostics.Should().ContainSingle().Which;
        diagnostic.Should().EndWith("…[truncated]");
        diagnostic.Length.Should().Be(30 + "…[truncated]".Length);
    }

    [Fact]
    public async Task TQR_AI09_Patch_changed_steps_are_sorted_ordinal_in_the_prompt_context()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var compiled = await new FuwenSourceCompiler(catalogue).CompileAsync(PriorDsl(), cancellationToken: ct);
        var design = Design();
        var patch = TwoStepPatch(design); // affects implement_billing then implement_a
        var merged = WorkflowPatchApplier.Apply(design, patch);
        var capturing = new CapturingAuthoringBuilder(
            new WorkflowAuthoringPromptBuilder(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())));
        var router = new ScriptedRouter([CleanDsl()]);
        var author = new WorkflowAuthor(router, capturing, catalogue, maxAttempts: 3);

        var result = await author.AuthorFromPatchAsync(
            "goal", PlanningGraphSummary.Render(merged), PriorDsl(), compiled.Plan!, patch,
            "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        capturing.Contexts.Should().ContainSingle();
        capturing.Contexts[0].ChangedSteps.Should().Equal(["implement_a", "implement_billing"],
            "changed step ids are rendered in ordinal order");
        capturing.Contexts[0].PriorDsl.Should().Be(PriorDsl());
        capturing.Contexts[0].ExecutionPlan.Should().Be(PlanningGraphSummary.Render(merged));
    }

    // ------------------------------------------------------ decider witnesses

    private static PlanningDecisionContext Observation(PlanningDesign design, string? previousFailure = null) =>
        new(
            "Use the v2 generator.",
            PlanningGraphSummary.Render(design),
            PlanningDesignIdentity.Compute(design),
            ["contracts/billing@2"],
            ["contracts/billing@2 supersedes pinned contracts/billing@1"],
            "v1",
            false,
            "nothing executed yet",
            new PlanningLoopBudget(9, 5, 8, 29, null),
            null,
            null);

    private static PlanningDecision Decision(PlanningDesign design) => new()
    {
        DesignFingerprint = PlanningDesignIdentity.Compute(design),
        ArtifactRevisions = ["contracts/billing@2"],
        WorkflowVersion = "v1",
        Action = PlanningAction.Expand,
        MotivatingArtifacts = ["contracts/billing@2"],
        ProduceStages = [],
        Rationale = "Absorb the revision.",
    };

    private static LlmPlanningDecider NewDecider(ILlmRouter router, string model = "stub-decider", int maxAttempts = 3, int maxFailureCharacters = 4000) =>
        new(router,
            new PlanningDecisionPromptBuilder(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            model,
            maxAttempts: maxAttempts,
            maxFailureCharacters: maxFailureCharacters);

    [Fact]
    public async Task TQR_AI10_Decider_guards()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var decider = NewDecider(new ScriptedRouter(["{}"]));

        var nullObservation = () => decider.DecideAsync(null!, ct);
        (await nullObservation.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("observation");

        var blankModel = NewDecider(new ScriptedRouter(["{}"]), model: " ");
        var modelAct = () => blankModel.DecideAsync(Observation(design), ct);
        (await modelAct.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("model");

        var noAttempts = NewDecider(new ScriptedRouter(["{}"]), maxAttempts: 0);
        var attemptsAct = () => noAttempts.DecideAsync(Observation(design), ct);
        (await attemptsAct.Should().ThrowAsync<ArgumentOutOfRangeException>()).Which.ParamName.Should().Be("maxAttempts");
    }

    [Fact]
    public async Task TQR_AI11_Decider_repairs_a_malformed_response_then_succeeds()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var valid = JsonSerializer.Serialize(Decision(design));
        var router = new ScriptedRouter(["{not json", valid]);
        var decider = NewDecider(router);

        var result = await decider.DecideAsync(Observation(design), ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.ModelCalls.Should().Be(2);
        result.Decision!.Action.Should().Be(PlanningAction.Expand);
        result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task TQR_AI12_Decider_classifies_a_json_null_decision()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new ScriptedRouter(["null"]);
        var decider = NewDecider(router, maxAttempts: 2);

        var result = await decider.DecideAsync(Observation(design), ct);

        result.Succeeded.Should().BeFalse();
        result.ModelCalls.Should().Be(2);
        result.Diagnostics.Should().ContainSingle()
            .Which.Should().Be("The decision is JSON null, not a planning decision.");
    }

    [Fact]
    public async Task TQR_AI13_Decider_classifies_malformed_json_with_the_parse_error()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new ScriptedRouter(["{broken"]);
        var decider = NewDecider(router, maxAttempts: 2);

        var result = await decider.DecideAsync(Observation(design), ct);

        result.Succeeded.Should().BeFalse();
        result.ModelCalls.Should().Be(2);
        result.Diagnostics.Should().ContainSingle()
            .Which.Should().StartWith("The decision is not a valid planning decision: ");
    }

    [Fact]
    public async Task TQR_AI14_Decider_unwraps_a_fenced_response()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var valid = JsonSerializer.Serialize(Decision(design));
        var router = new ScriptedRouter(["```json\n" + valid + "\n```"]);
        var decider = NewDecider(router);

        var result = await decider.DecideAsync(Observation(design), ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Decision!.DesignFingerprint.Should().Be(PlanningDesignIdentity.Compute(design));
    }

    [Fact]
    public async Task TQR_AI15_Decider_truncates_the_final_failure_at_the_bound()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new ScriptedRouter(["{broken"]);
        var decider = NewDecider(router, maxAttempts: 1, maxFailureCharacters: 25);

        var result = await decider.DecideAsync(Observation(design), ct);

        result.Succeeded.Should().BeFalse();
        var diagnostic = result.Diagnostics.Should().ContainSingle().Which;
        diagnostic.Should().EndWith("…[truncated]");
        diagnostic.Length.Should().Be(25 + "…[truncated]".Length);
    }

    // ------------------------------------------------------------------ harness

    private sealed class CapturingAuthoringBuilder(
        IPromptBuilder<WorkflowAuthoringPromptContext> inner) : IPromptBuilder<WorkflowAuthoringPromptContext>
    {
        public List<WorkflowAuthoringPromptContext> Contexts { get; } = [];

        public Task<LlmRequest> BuildAsync(WorkflowAuthoringPromptContext context, CancellationToken cancellationToken = default)
        {
            Contexts.Add(context);
            return inner.BuildAsync(context, cancellationToken);
        }
    }

    private static string TextOf(LlmRequest request) => string.Concat(request.Messages
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    private sealed class ScriptedRouter(IReadOnlyList<string> script) : ILlmRouter
    {
        private int next;

        public List<LlmRequest> Requests { get; } = [];

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            string model, LlmRequest request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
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

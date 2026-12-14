#pragma warning disable xUnit1030
using System.Text.Json;
using FluentAssertions;
using Penghou.Baize;
using Penghou.Baize.Router;
using Pilandok.Planning;
using Pilandok.Planning.AI;

namespace Pilandok.Planning.AI.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI) batch 4: exact-contract
/// witnesses for <see cref="PlanningStagePlanProposer"/> - guard parameter
/// names, whitespace filtering and ordinal-sorted known revisions in the
/// pack, prompt-template failure, JSON-null and malformed proposals,
/// validation-error feedback and exhaustion flattening, exact provenance
/// stamping on success, and failure truncation.
/// </summary>
public sealed class TqR2AiWitnessTests4
{
    private static PlanningStageCatalogue Catalogue() => PlanningStageCatalogue.Create(
    [
        new PlanningStageDefinition
        {
            Id = "spec", ArtifactKind = "contracts", SystemPack = "s", UserPack = "u",
            InputKinds = [], OutputSchema = "{}", MaxAttempts = 1, ModelProfile = "profile-spec",
        },
    ]);

    private static PlanningStagePlan Draft(params PlannedStage[] stages) => new()
    {
        Stages = stages,
        Rationale = "Produce contracts.",
        Provenance = new PlanningStagePlanProvenance
        {
            ProducedBy = "draft", InputRevisions = [], DefinitionCatalogueVersion = "draft",
        },
    };

    private static PlannedStage Stage(string name, string stageId) => new()
    {
        StageId = stageId, Name = name, DependsOn = [], InputArtifacts = [],
    };

    private static PlanningStagePlanProposer NewProposer(
        ILlmRouter router,
        IPromptBuilder<PlanningBootstrapPromptContext>? builder = null,
        int maxAttempts = 3,
        int maxFailureCharacters = 4000) =>
        new(router,
            builder ?? new PlanningBootstrapPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            maxAttempts,
            maxFailureCharacters);

    private static Task<PlanningStagePlanProposalResult> Propose(
        PlanningStagePlanProposer proposer, PlanningStageCatalogue catalogue,
        IReadOnlyList<string> revisions, CancellationToken ct) =>
        proposer.ProposeAsync("Goal.", catalogue, revisions, "stub-model", 4000, cancellationToken: ct);

    // ------------------------------------------------------ guards

    [Fact]
    public async Task TQR_AI60_Proposer_guards_carry_exact_parameter_names()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var proposer = NewProposer(new ScriptedRouter(["{}"]));
        var revisions = (IReadOnlyList<string>)new[] { "contracts/billing@2" };

        (await FluentActions.Awaiting(() => proposer.ProposeAsync(" ", catalogue, revisions, "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("goal");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", null!, revisions, "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("catalogue");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", catalogue, null!, "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("currentRevisions");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", catalogue, revisions, "\t", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("model");
        var noAttempts = NewProposer(new ScriptedRouter(["{}"]), maxAttempts: 0);
        (await FluentActions.Awaiting(() => Propose(noAttempts, catalogue, revisions, ct))
            .Should().ThrowAsync<ArgumentOutOfRangeException>()).Which.ParamName.Should().Be("maxAttempts");
    }

    [Fact]
    public async Task TQR_AI61_Known_revisions_are_filtered_and_sorted_ordinal_in_the_pack()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var draft = JsonSerializer.Serialize(Draft(Stage("contracts/spec", "spec")));
        var capturing = new CapturingBootstrapBuilder(
            new PlanningBootstrapPromptBuilder(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())));
        var proposer = NewProposer(new ScriptedRouter([draft]), capturing);

        var result = await Propose(proposer, catalogue,
            new[] { "zeta@1", " ", "alpha@2", null!, "zeta@1" }, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        capturing.Contexts.Should().ContainSingle();
        capturing.Contexts[0].CurrentRevisions.Should().Equal(["alpha@2", "zeta@1"]);
    }

    // ------------------------------------------------------ response paths

    [Fact]
    public async Task TQR_AI62_Prompt_template_failure_terminates_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new ScriptedRouter(["{}"]);
        var proposer = NewProposer(router, new ThrowingBootstrapBuilder());

        var result = await Propose(proposer, Catalogue(), new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["Prompt template 'stage-bootstrap' failed during render: boom"]);
        var attempt = result.Attempts.Should().ContainSingle().Which;
        attempt.Attempt.Should().Be(1);
        attempt.Content.Should().BeEmpty();
        attempt.Accepted.Should().BeFalse();
        router.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task TQR_AI63_Json_null_proposal_is_classified_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var proposer = NewProposer(new ScriptedRouter(["null"]), maxAttempts: 1);

        var result = await Propose(proposer, Catalogue(), new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["The proposal is JSON null, not a stage plan."]);
        result.Attempts.Should().ContainSingle().Which.Content.Should().Be("null");
    }

    // ------------------------------------------------------ validation + success

    [Fact]
    public async Task TQR_AI64_Validation_errors_are_space_joined_fed_back_and_flattened_on_exhaustion()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var bad = JsonSerializer.Serialize(Draft(Stage("contracts/ghost", "no-such")));
        var router = new ScriptedRouter([bad, bad]);
        var proposer = NewProposer(router, maxAttempts: 2);

        var result = await Propose(proposer, catalogue, new[] { "contracts/billing@2" }, ct);

        const string expected = "Stage instance 'contracts/ghost' references unknown stage id 'no-such'.";
        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().HaveCount(2);
        result.Attempts.Should().OnlyContain(a => !a.Accepted && a.Diagnostics.SequenceEqual(new[] { expected }));
        result.Diagnostics.Should().Equal([expected, expected]);
        TextOf(router.Requests[1]).Should().Contain(expected,
            "the validation failure is fed back into the next prompt");
    }

    [Fact]
    public async Task TQR_AI65_Success_stamps_provenance_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var draft = JsonSerializer.Serialize(Draft(Stage("contracts/spec", "spec")));
        var proposer = NewProposer(new ScriptedRouter([draft]));

        var result = await Propose(proposer, catalogue,
            new[] { "zeta@1", "alpha@2" }, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Attempts.Should().ContainSingle().Which.Accepted.Should().BeTrue();
        result.Plan.Should().NotBeNull();
        result.Plan!.Provenance.ProducedBy.Should().Be("llm:stub-model");
        result.Plan.Provenance.InputRevisions.Should().Equal(["alpha@2", "zeta@1"]);
        result.Plan.Provenance.DefinitionCatalogueVersion.Should().Be(catalogue.Version);
        result.Plan.Stages.Should().ContainSingle().Which.StageId.Should().Be("spec");
        result.Plan.Rationale.Should().Be("Produce contracts.");
    }

    [Fact]
    public async Task TQR_AI66_Long_validation_failures_are_truncated_at_the_bound()
    {
        var ct = TestContext.Current.CancellationToken;
        var catalogue = Catalogue();
        var bad = JsonSerializer.Serialize(Draft(
            Stage("contracts/ghost-one", "no-such-one"),
            Stage("contracts/ghost-two", "no-such-two")));
        var router = new ScriptedRouter([bad, bad]);
        var proposer = NewProposer(router, maxAttempts: 2, maxFailureCharacters: 30);

        var result = await Propose(proposer, catalogue, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        foreach (var attempt in result.Attempts)
        {
            var diagnostic = attempt.Diagnostics.Should().ContainSingle().Which;
            diagnostic.Should().EndWith("…[truncated]");
            diagnostic.Length.Should().Be(30 + "…[truncated]".Length);
        }

        TextOf(router.Requests[1]).Should().Contain(result.Attempts[0].Diagnostics[0]);
    }

    // ------------------------------------------------------------------ harness

    private static string TextOf(LlmRequest request) => string.Concat(request.Messages
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    private sealed class CapturingBootstrapBuilder(
        IPromptBuilder<PlanningBootstrapPromptContext> inner) : IPromptBuilder<PlanningBootstrapPromptContext>
    {
        public List<PlanningBootstrapPromptContext> Contexts { get; } = [];

        public Task<LlmRequest> BuildAsync(PlanningBootstrapPromptContext context, CancellationToken cancellationToken = default)
        {
            Contexts.Add(context);
            return inner.BuildAsync(context, cancellationToken);
        }
    }

    private sealed class ThrowingBootstrapBuilder : IPromptBuilder<PlanningBootstrapPromptContext>
    {
        public Task<LlmRequest> BuildAsync(PlanningBootstrapPromptContext context, CancellationToken cancellationToken = default) =>
            throw new PromptTemplateException("stage-bootstrap", "render", "boom");
    }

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

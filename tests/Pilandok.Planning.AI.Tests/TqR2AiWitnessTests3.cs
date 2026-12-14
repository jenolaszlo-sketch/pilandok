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
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI) batch 3: exact-contract
/// witnesses for the <see cref="WorkflowPatchProposer"/> branches not covered
/// by batch 1/2 or the original suite (guard parameter names, whitespace-only
/// change set, empty model response, prompt-template failure, JSON-null and
/// fenced proposals, ordinal-sorted outside-artifact errors, 64-hex digest
/// enforcement without a catalogue, AddBindings error ordering, failure
/// truncation with feedback, interface mapping) plus the
/// <see cref="WorkflowAuthor"/> empty-response and prompt-template paths.
/// </summary>
public sealed class TqR2AiWitnessTests3
{
    private static string Digest(char c) => new(c, 64);

    private static ContentDigest Cdigest(char c) => new("sha256", "descriptor/v1", Digest(c));

    private static DescriptorReference ActivityRef(string version, char digest) =>
        new(DescriptorKind.Activity, "guihua.execute", version, Cdigest(digest));

    private static ITrustedCatalogue Catalogue() =>
        new InMemoryTrustedCatalogue(
        [
            new TrustedCatalogueDescriptor(ActivityRef("1", 'a')),
            new TrustedCatalogueDescriptor(ActivityRef("2", 'b')),
        ]);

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
            Nodes = [Binding("implement_a"), Binding("implement_billing")],
        });

    private static PlanningNodeBinding Binding(string stepId, string version = "1", char digest = 'a') => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = "implement",
            Capability = "code.modify",
            ModelProfile = "implementation",
            ContextArtifacts = [],
            Descriptor = ActivityRef(version, digest),
        },
    };

    private static WorkflowPatch ValidPatch(PlanningDesign design) => new()
    {
        BaseDesignFingerprint = PlanningDesignIdentity.Compute(design),
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "Use the v2 generator for billing.",
        AddSteps = [],
        ReplaceSteps = [],
        RemoveStepIds = [],
        AddBindings = [],
        ReplaceBindings = [Binding("implement_billing", "2", 'b')],
        DependencyEdits = [],
    };

    private static WorkflowPatchProposer NewProposer(
        ILlmRouter router,
        IPromptBuilder<WorkflowPatchPromptContext>? builder = null,
        ITrustedCatalogueDiscovery? catalogue = null,
        int maxAttempts = 3,
        int maxFailureCharacters = 4000) =>
        new(router,
            builder ?? new WorkflowPatchPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            catalogue,
            maxAttempts,
            maxFailureCharacters);

    private static Task<WorkflowPatchProposalResult> Propose(
        WorkflowPatchProposer proposer, PlanningDesign design, IReadOnlyList<string> changed,
        CancellationToken ct, IReadOnlyList<string>? artifacts = null) =>
        proposer.ProposeAsync(
            "Use the v2 generator for billing.",
            design,
            PlanningGraphSummary.Render(design),
            changed,
            "activity guihua.execute@1#aaa",
            "stub-proposer",
            4000,
            cancellationToken: ct);

    // ------------------------------------------------------ proposer guards

    [Fact]
    public async Task TQR_AI40_Proposer_guards_carry_exact_parameter_names()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var proposer = NewProposer(new ScriptedRouter(["{}"]));
        var changed = (IReadOnlyList<string>)new[] { "contracts/billing@2" };

        var goal = await FluentActions.Awaiting(() => proposer.ProposeAsync(" ", design, "plan", changed, "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>();
        goal.Which.ParamName.Should().Be("goal");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", null!, "plan", changed, "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("current");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", design, "\t", changed, "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("executionPlan");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", design, "plan", null!, "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("changedArtifacts");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", design, "plan", changed, "", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("catalogueSummary");
        (await FluentActions.Awaiting(() => proposer.ProposeAsync("g", design, "plan", changed, "cat", null!, cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("model");
        var noAttempts = NewProposer(new ScriptedRouter(["{}"]), maxAttempts: 0);
        (await FluentActions.Awaiting(() => Propose(noAttempts, design, changed, ct))
            .Should().ThrowAsync<ArgumentOutOfRangeException>()).Which.ParamName.Should().Be("maxAttempts");
    }

    [Fact]
    public async Task TQR_AI41_Whitespace_only_change_set_is_rejected_and_blank_entries_filtered()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();

        var empty = NewProposer(new ScriptedRouter(["{}"]));
        var act = () => Propose(empty, design, new[] { " ", null!, "\t" }, ct);
        var exception = (await act.Should().ThrowAsync<ArgumentException>()).Which;
        exception.ParamName.Should().Be("changedArtifacts");
        exception.Message.Should().Contain("Changed artifacts must not be empty.");

        // Blank entries are filtered out, the real one survives, and a valid
        // patch against it still admits.
        var patchJson = JsonSerializer.Serialize(ValidPatch(design));
        var router = new ScriptedRouter([patchJson]);
        var proposer = NewProposer(router);
        var result = await Propose(proposer, design, new[] { " ", "contracts/billing@2" }, ct);
        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
    }

    // ------------------------------------------------------ response paths

    [Fact]
    public async Task TQR_AI42_Empty_model_stream_is_a_parse_failure_fed_back_verbatim()
    {
        // The streaming extension always returns a response for an empty
        // stream (content empty), so the empty-response guard is not
        // reachable through it; the observable contract is the exact parse
        // failure on empty content, fed back into the next prompt.
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new EmptyRouter();
        var proposer = NewProposer(router, maxAttempts: 2);

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Patch.Should().BeNull();
        result.Applied.Should().BeNull();
        result.Attempts.Should().HaveCount(2);
        foreach (var attempt in result.Attempts)
        {
            attempt.Content.Should().BeEmpty();
            attempt.Accepted.Should().BeFalse();
            attempt.Diagnostics.Should().ContainSingle()
                .Which.Should().StartWith("The proposal is not a valid workflow patch: ");
        }

        result.Diagnostics.Should().HaveCount(2);
        TextOf(router.Requests[1]).Should().Contain(result.Attempts[0].Diagnostics[0],
            "the failure is fed back into the next prompt");
    }

    [Fact]
    public async Task TQR_AI43_Prompt_template_failure_terminates_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new ScriptedRouter(["{}"]);
        var proposer = NewProposer(router, new ThrowingPatchBuilder());

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["Prompt template 'workflow-patch' failed during render: boom"]);
        var attempt = result.Attempts.Should().ContainSingle().Which;
        attempt.Attempt.Should().Be(1);
        attempt.Content.Should().BeEmpty();
        attempt.Accepted.Should().BeFalse();
        attempt.Diagnostics.Should().Equal(["Prompt template 'workflow-patch' failed during render: boom"]);
        router.Requests.Should().BeEmpty("the model is never called when the pack fails");
    }

    [Fact]
    public async Task TQR_AI44_Json_null_proposal_is_classified_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var proposer = NewProposer(new ScriptedRouter(["null"]), maxAttempts: 1);

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["The proposal is JSON null, not a workflow patch."]);
        result.Attempts.Should().ContainSingle().Which.Content.Should().Be("null");
    }

    [Fact]
    public async Task TQR_AI45_Fenced_json_proposal_is_unwrapped_and_admitted()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patchJson = JsonSerializer.Serialize(ValidPatch(design));
        var proposer = NewProposer(new ScriptedRouter(["```json\n" + patchJson + "\n```"]));

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Applied!.Bindings.Nodes.Single(n => n.StepId == "implement_billing")
            .Binding.Descriptor.Version.Should().Be("2");
    }

    // ------------------------------------------------------ validation paths

    [Fact]
    public async Task TQR_AI46_Outside_artifact_error_is_distinct_ordinal_sorted_and_exact()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = ValidPatch(design) with
        {
            DerivedFromArtifacts = ["zeta@1", "alpha@1", "zeta@1", "mid@2"],
        };
        var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["The proposal derives from artifacts outside the supplied change set: alpha@1, mid@2, zeta@1."]);
    }

    [Fact]
    public async Task TQR_AI47_Without_catalogue_digests_must_be_exact_64_lowercase_hex()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        const string expected = "The proposal carries descriptor 'guihua.execute@2' without an exact 64-hex digest.";

        foreach (var descriptor in new[]
                 {
                     new DescriptorReference(DescriptorKind.Activity, "guihua.execute", "2",
                         new ContentDigest("sha256", "descriptor/v1", "invented")),
                     new DescriptorReference(DescriptorKind.Activity, "guihua.execute", "2",
                         new ContentDigest("sha256", "descriptor/v1", new string('A', 64))),
                 })
        {
            var patch = ValidPatch(design) with
            {
                ReplaceBindings = [Binding("implement_billing") with
                {
                    Binding = Binding("implement_billing").Binding with { Descriptor = descriptor },
                }],
            };
            var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

            var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

            result.Succeeded.Should().BeFalse();
            result.Diagnostics.Should().Equal([expected]);
        }
    }

    [Fact]
    public async Task TQR_AI48_Add_binding_errors_are_reported_first_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var catalogue = new InMemoryTrustedCatalogue([new TrustedCatalogueDescriptor(ActivityRef("1", 'a'))]);
        var unknown = new DescriptorReference(DescriptorKind.Activity, "guihua.missing", "9",
            new ContentDigest("sha256", "descriptor/v1", "invented"));
        var patch = ValidPatch(design) with
        {
            AddBindings =
            [
                Binding("implement_a") with
                {
                    Binding = Binding("implement_a").Binding with { Descriptor = unknown },
                },
            ],
        };
        var proposer = NewProposer(
            new ScriptedRouter([JsonSerializer.Serialize(patch)]), catalogue: catalogue, maxAttempts: 1);

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["The proposal references unknown descriptor 'Activity guihua.missing@9'; copy references verbatim from the catalogue."]);
    }

    [Fact]
    public async Task TQR_AI49_Long_failures_are_truncated_at_the_bound_and_fed_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var router = new ScriptedRouter(["{ not json", "{ still not json"]);
        var proposer = NewProposer(router, maxAttempts: 2, maxFailureCharacters: 20);

        var result = await Propose(proposer, design, new[] { "contracts/billing@2" }, ct);

        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().HaveCount(2);
        foreach (var attempt in result.Attempts)
        {
            var diagnostic = attempt.Diagnostics.Should().ContainSingle().Which;
            diagnostic.Should().EndWith("…[truncated]");
            diagnostic.Length.Should().Be(20 + "…[truncated]".Length);
        }

        result.Diagnostics.Should().HaveCount(2);
        TextOf(router.Requests[1]).Should().Contain(result.Attempts[0].Diagnostics[0],
            "the truncated failure is fed back into the second prompt");
    }

    [Fact]
    public async Task TQR_AI50_Interface_maps_attempt_count_patch_and_diagnostics()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patchJson = JsonSerializer.Serialize(ValidPatch(design));
        IWorkflowPatchProposer proposer = NewProposer(new ScriptedRouter([patchJson]));

        var revision = await proposer.ProposeAsync(
            "Use the v2 generator for billing.",
            design,
            PlanningGraphSummary.Render(design),
            new[] { "contracts/billing@2" },
            "activity guihua.execute@1#aaa",
            "stub-proposer",
            4000,
            cancellationToken: ct);

        revision.Succeeded.Should().BeTrue();
        revision.ModelCalls.Should().Be(1);
        revision.Patch.Should().NotBeNull();
        revision.Applied.Should().NotBeNull();
        revision.Diagnostics.Should().BeEmpty();
    }

    // ------------------------------------------------------ author paths

    [Fact]
    public async Task TQR_AI51_Author_empty_stream_compiles_to_a_fed_back_parse_failure()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new EmptyRouter();
        var author = new WorkflowAuthor(
            router,
            new WorkflowAuthoringPromptBuilder(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            Catalogue(),
            maxAttempts: 2);

        var result = await author.AuthorAsync("Implement billing.", "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Dsl.Should().BeEmpty();
        result.Admission.Should().BeNull();
        result.Attempts.Should().HaveCount(2);
        foreach (var attempt in result.Attempts)
        {
            attempt.Dsl.Should().BeEmpty();
            attempt.Admitted.Should().BeFalse();
            attempt.Diagnostics.Should().ContainSingle()
                .Which.Should().MatchRegex(@"[A-Z]+[-_]?[0-9]+:.*path=");
        }

        result.Diagnostics.Should().HaveCount(2);
        TextOf(router.Requests[1]).Should().Contain(result.Attempts[0].Diagnostics[0]);
    }

    [Fact]
    public async Task TQR_AI52_Author_prompt_template_failure_terminates_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var router = new ScriptedRouter(["workflow w() {}"]);
        var author = new WorkflowAuthor(
            router,
            new ThrowingAuthoringBuilder(),
            Catalogue());

        var result = await author.AuthorAsync("Implement billing.", "catalogue", "stub-author", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Dsl.Should().BeEmpty();
        result.Admission.Should().BeNull();
        result.Diagnostics.Should().Equal(["Prompt template 'workflow-authoring' failed during load: missing"]);
        var attempt = result.Attempts.Should().ContainSingle().Which;
        attempt.Attempt.Should().Be(1);
        attempt.Dsl.Should().BeEmpty();
        attempt.Admitted.Should().BeFalse();
        router.Requests.Should().BeEmpty();
    }

    // ------------------------------------------------------------------ harness

    private static string TextOf(LlmRequest request) => string.Concat(request.Messages
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    private sealed class ThrowingPatchBuilder : IPromptBuilder<WorkflowPatchPromptContext>
    {
        public Task<LlmRequest> BuildAsync(WorkflowPatchPromptContext context, CancellationToken cancellationToken = default) =>
            throw new PromptTemplateException("workflow-patch", "render", "boom");
    }

    private sealed class ThrowingAuthoringBuilder : IPromptBuilder<WorkflowAuthoringPromptContext>
    {
        public Task<LlmRequest> BuildAsync(WorkflowAuthoringPromptContext context, CancellationToken cancellationToken = default) =>
            throw new PromptTemplateException("workflow-authoring", "load", "missing");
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

    private sealed class EmptyRouter : ILlmRouter
    {
        public List<LlmRequest> Requests { get; } = [];

        public IAsyncEnumerable<LlmStreamEvent> StreamAsync(
            string model, LlmRequest request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Empty();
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

        private static async IAsyncEnumerable<LlmStreamEvent> Empty(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.Yield();
            yield break;
        }
    }
}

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
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI) batch 5: exact-contract
/// witnesses for the remaining <see cref="WorkflowAuthor"/> and
/// <see cref="WorkflowPatchProposer"/> branches - guard parameter names on the
/// public entry points, the no-op patch rejection, exact prompt-context
/// contents for plan- and patch-based authoring, the exact compile-diagnostic
/// join, the preference-check prefix and multi-drift join, the inclusive
/// truncation boundary on both components, the interface result mapping,
/// <see cref="WorkflowAuthor.ExtractDsl"/> fence edge vectors, and the
/// proposer's applier-rejection messages (stale base, empty provenance,
/// unknown step), accepted-attempt contents, catalogue digest resolution
/// including a null catalogue entry, and digest boundary vectors.
/// </summary>
public sealed class TqR2AiWitnessTests5
{
    private static string Digest(char c) => new(c, 64);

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

    private static string ActivityLine(string node, string version, char digest, string task) =>
        $"  activity {node} = activity \"guihua.execute@{version}#{Digest(digest)}\" (task: {task};) -> string;";

    private static string PriorDsl() =>
        "workflow implementation(input: string) -> string {\n" +
        ActivityLine("implement_a", "1", 'a', "input") + "\n" +
        ActivityLine("implement_billing", "1", 'a', "implement_a") + "\n" +
        ActivityLine("implement_extra", "1", 'a', "implement_a") + "\n" +
        "  return implement_billing;\n" +
        "}";

    private static string CleanDsl() =>
        "workflow implementation(input: string) -> string {\n" +
        ActivityLine("implement_a", "1", 'a', "input") + "\n" +
        ActivityLine("implement_billing", "2", 'b', "implement_a") + "\n" +
        ActivityLine("implement_extra", "1", 'a', "implement_a") + "\n" +
        "  return implement_billing;\n" +
        "}";

    private static string DoubleDriftDsl() =>
        "workflow implementation(input: string) -> string {\n" +
        ActivityLine("implement_a", "1", 'a', "\"drift-a\"") + "\n" +
        ActivityLine("implement_billing", "2", 'b', "implement_a") + "\n" +
        ActivityLine("implement_extra", "1", 'a', "\"drift-extra\"") + "\n" +
        "  return implement_billing;\n" +
        "}";

    private static WorkflowPatch BillingV2Patch(PlanningDesign design)
    {
        var billing = design.Bindings.Nodes.Single(node => node.StepId == "implement_billing");
        return new WorkflowPatch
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
                billing with
                {
                    Binding = billing.Binding with { Descriptor = ActivityRef("2", 'b') },
                },
            ],
            DependencyEdits = [],
        };
    }

    private static WorkflowAuthor NewAuthor(
        ILlmRouter router,
        IPromptBuilder<WorkflowAuthoringPromptContext>? builder = null,
        int maxAttempts = 3,
        int maxFailureCharacters = 4000) =>
        new(router,
            builder ?? new WorkflowAuthoringPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader())),
            Catalogue(),
            maxAttempts,
            maxFailureCharacters);

    private static async Task<WorkflowPlan> PriorPlanAsync(CancellationToken ct)
    {
        var compiled = await new FuwenSourceCompiler(Catalogue())
            .CompileAsync(PriorDsl(), cancellationToken: ct);
        compiled.Succeeded.Should().BeTrue(
            string.Join("; ", compiled.Diagnostics.Select(d => $"{d.Code}:{d.Message} path:{d.Path}")));
        return compiled.Plan!;
    }

    // ------------------------------------------------------ author guards

    [Fact]
    public async Task TQR_AI70_Author_entry_point_guards_carry_exact_parameter_names()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var author = NewAuthor(new ScriptedRouter(["{}"]));

        (await FluentActions.Awaiting(() => author.AuthorAsync(" ", "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request");
        (await FluentActions.Awaiting(() => author.AuthorAsync("r", " ", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("catalogueSummary");
        (await FluentActions.Awaiting(() => author.AuthorAsync("r", "cat", "\t", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("model");

        (await FluentActions.Awaiting(() => author.AuthorFromPlanAsync("g", " ", "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("executionPlan");
        var priorPlan = await PriorPlanAsync(ct);
        (await FluentActions.Awaiting(() => author.AuthorFromPatchAsync(
                "g", " ", PriorDsl(), priorPlan, BillingV2Patch(design), "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("executionPlan");
        (await FluentActions.Awaiting(() => author.AuthorFromPatchAsync(
                "g", "plan", " ", priorPlan, BillingV2Patch(design), "cat", "m", cancellationToken: ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("priorDsl");
    }

    [Fact]
    public async Task TQR_AI71_Patch_affecting_no_steps_is_rejected_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var author = NewAuthor(new ScriptedRouter(["{}"]));
        var patch = BillingV2Patch(design) with
        {
            AddSteps = [], ReplaceSteps = [], RemoveStepIds = [],
            AddBindings = [], ReplaceBindings = [], DependencyEdits = [],
        };
        var priorPlan = await PriorPlanAsync(ct);

        (await FluentActions.Awaiting(() => author.AuthorFromPatchAsync(
                "Implement ticket classification.", PlanningGraphSummary.Render(design),
                PriorDsl(), priorPlan, patch, "activity guihua.execute@1#aaa",
                "stub-author", 4000, ct))
            .Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Be(
            "Patch affects no steps. (Parameter 'patch')");
    }

    // ------------------------------------------------------ prompt contexts

    [Fact]
    public async Task TQR_AI72_Plan_authoring_context_is_exact()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var capturing = new CapturingAuthoringBuilder();
        var author = NewAuthor(new ScriptedRouter([PriorDsl()]), capturing);

        _ = await author.AuthorFromPlanAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4096,
            ct);

        var context = capturing.Contexts.Should().ContainSingle().Which;
        context.Request.Should().Be("Implement ticket classification.");
        context.CatalogueSummary.Should().Be("activity guihua.execute@1#aaa");
        context.MaxTokens.Should().Be(4096);
        context.ExecutionPlan.Should().Be(PlanningGraphSummary.Render(design));
        context.PriorDsl.Should().BeNull();
        context.ChangedSteps.Should().BeNull();
        context.PreviousFailure.Should().BeNull();
    }

    [Fact]
    public async Task TQR_AI73_Patch_authoring_context_is_exact_and_feeds_the_drift_back()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var capturing = new CapturingAuthoringBuilder();
        var author = NewAuthor(new ScriptedRouter([DoubleDriftDsl(), DoubleDriftDsl()]), capturing, maxAttempts: 2);
        var priorPlan = await PriorPlanAsync(ct);

        var result = await author.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);

        result.Succeeded.Should().BeFalse();
        capturing.Contexts.Should().HaveCount(2);
        var first = capturing.Contexts[0];
        first.PriorDsl.Should().Be(PriorDsl());
        first.ChangedSteps.Should().Equal(["implement_billing"]);
        first.PreviousFailure.Should().BeNull();
        var second = capturing.Contexts[1];
        second.PriorDsl.Should().Be(PriorDsl());
        second.PreviousFailure.Should().Be(result.Attempts[0].Diagnostics[0],
            "the preservation failure is fed back verbatim");
    }

    // ------------------------------------------------------ failure texts

    [Fact]
    public async Task TQR_AI74_Compile_failure_text_is_the_exact_diagnostic_join()
    {
        var ct = TestContext.Current.CancellationToken;
        const string broken = "not a workflow";
        var compiled = await new FuwenSourceCompiler(Catalogue())
            .CompileAsync(broken, cancellationToken: ct);
        compiled.Succeeded.Should().BeFalse();
        var expected = string.Join("; ", compiled.Diagnostics
            .Select(d => $"{d.Code}:{d.Message} path={d.Path}"));

        var author = NewAuthor(new ScriptedRouter([broken]), maxAttempts: 1);
        var result = await author.AuthorFromPlanAsync(
            "Implement ticket classification.", "plan", "activity guihua.execute@1#aaa",
            "stub-author", 4000, ct);

        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().ContainSingle().Which.Diagnostics
            .Should().Equal([expected]);
    }

    [Fact]
    public async Task TQR_AI75_Preservation_failure_is_prefixed_and_joins_drifts_with_semicolons()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var author = NewAuthor(new ScriptedRouter([DoubleDriftDsl()]), maxAttempts: 1);
        var priorPlan = await PriorPlanAsync(ct);

        var result = await author.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);

        result.Succeeded.Should().BeFalse();
        var failure = result.Attempts.Should().ContainSingle().Which.Diagnostics
            .Should().ContainSingle().Which;
        failure.Should().StartWith("Preservation check failed: ");
        failure.Should().Contain("; ", "multiple drifts are semicolon-joined");
        failure.Count(c => c == ';').Should().Be(1, "exactly two drift sentences");
        failure.Should().Contain("Candidate changes node 'implement_a' outside the patch scope.");
        failure.Should().Contain("Candidate changes node 'implement_extra' outside the patch scope.");
    }

    [Fact]
    public async Task TQR_AI76_Author_truncation_boundary_is_inclusive()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var probeAuthor = NewAuthor(new ScriptedRouter([DoubleDriftDsl()]), maxAttempts: 1);
        var priorPlan = await PriorPlanAsync(ct);
        var probe = await probeAuthor.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);
        var failure = probe.Attempts[0].Diagnostics[0];
        failure.Length.Should().BeGreaterThan(10);

        var exact = NewAuthor(new ScriptedRouter([DoubleDriftDsl()]),
            maxAttempts: 1, maxFailureCharacters: failure.Length);
        var exactResult = await exact.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);
        exactResult.Attempts[0].Diagnostics[0].Should().Be(failure,
            "a failure exactly at the bound is not truncated");
        exactResult.Attempts[0].Diagnostics[0].Should().NotEndWith("…[truncated]");

        var tightAuthor = NewAuthor(new ScriptedRouter([DoubleDriftDsl()]),
            maxAttempts: 1, maxFailureCharacters: failure.Length - 1);
        var shortResult = await tightAuthor.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);
        var truncated = shortResult.Attempts[0].Diagnostics[0];
        truncated.Should().EndWith("…[truncated]");
        truncated.Length.Should().Be(failure.Length - 1 + "…[truncated]".Length);
    }

    [Fact]
    public async Task TQR_AI77_Interface_AuthorFromPatchAsync_maps_success_and_exhaustion()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        IWorkflowAuthor author = NewAuthor(new ScriptedRouter([CleanDsl()]));
        var priorPlan = await PriorPlanAsync(ct);

        var revision = await author.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);

        revision.Succeeded.Should().BeTrue();
        revision.Dsl.Should().Be(CleanDsl());
        revision.ModelCalls.Should().Be(1);
        revision.Diagnostics.Should().BeEmpty();
        var nodes = revision.Plan!.Nodes.OfType<ActivityNode>()
            .ToDictionary(node => node.Name, StringComparer.Ordinal);
        nodes["implement_billing"].Activity.Version.Should().Be("2");

        design = Design();
        IWorkflowAuthor exhausted = NewAuthor(new ScriptedRouter([DoubleDriftDsl(), DoubleDriftDsl()]), maxAttempts: 2);
        var failed = await exhausted.AuthorFromPatchAsync(
            "Implement ticket classification.",
            PlanningGraphSummary.Render(design),
            PriorDsl(),
            priorPlan,
            BillingV2Patch(design),
            "activity guihua.execute@1#aaa",
            "stub-author",
            4000,
            ct);

        failed.Succeeded.Should().BeFalse();
        failed.Plan.Should().BeNull();
        failed.Dsl.Should().Be(DoubleDriftDsl(), "the last attempt's dsl is returned");
        failed.ModelCalls.Should().Be(2);
        failed.Diagnostics.Should().HaveCount(2);
    }

    [Theory]
    [InlineData("workflow w() {}", "workflow w() {}")]
    [InlineData("```", "```")]
    [InlineData("```\n```", "")]
    [InlineData("```\nworkflow w() {}\n```", "workflow w() {}")]
    [InlineData("  ```fuwen\nworkflow w() {}\n```  ", "workflow w() {}")]
    [InlineData("header\n```\nbody\n```", "header\n```\nbody\n```")]
    public void TQR_AI78_ExtractDsl_fence_edge_vectors(string input, string expected)
    {
        WorkflowAuthor.ExtractDsl(input).Should().Be(expected);
    }

    [Fact]
    public void TQR_AI79_ExtractDsl_rejects_null_content()
    {
        ((Action)(() => _ = WorkflowAuthor.ExtractDsl(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("content");
    }

    // ------------------------------------------------------ proposer paths

    [Fact]
    public async Task TQR_AI80_Malformed_json_is_classified_with_the_parse_error()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        const string broken = "{ not json";
        var proposer = NewProposer(new ScriptedRouter([broken]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().ContainSingle();
        var attempt = result.Attempts[0];
        attempt.Accepted.Should().BeFalse();
        attempt.Content.Should().Be(broken, "the raw content is recorded, not a rewrite");
        attempt.Diagnostics.Should().ContainSingle()
            .Which.Should().StartWith("The proposal is not a valid workflow patch: ");
    }

    [Fact]
    public async Task TQR_AI81_Missing_required_properties_is_a_parse_failure()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var proposer = NewProposer(new ScriptedRouter(["{\"rationale\":\"x\"}"]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Attempts.Should().ContainSingle().Which.Diagnostics.Should().ContainSingle()
            .Which.Should().StartWith("The proposal is not a valid workflow patch: ");
    }

    [Fact]
    public async Task TQR_AI82_Stale_base_fingerprint_is_rejected_with_the_exact_message()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with { BaseDesignFingerprint = "stale-fingerprint" };
        var patchJson = JsonSerializer.Serialize(patch);
        var proposer = NewProposer(new ScriptedRouter([patchJson]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Patch.Should().BeNull();
        result.Applied.Should().BeNull();
        result.Attempts.Should().ContainSingle();
        var attempt = result.Attempts[0];
        attempt.Accepted.Should().BeFalse();
        attempt.Content.Should().Be(patchJson);
        attempt.Diagnostics.Should().Equal(
            ["Workflow patch was authored against a different execution design and is stale."]);
    }

    [Fact]
    public async Task TQR_AI83_Empty_provenance_is_rejected_by_the_applier()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with { DerivedFromArtifacts = [] };
        var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["Workflow patch must name the artifact revisions it derives from."]);
    }

    [Fact]
    public async Task TQR_AI84_Unknown_step_reference_is_rejected_by_the_applier()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with
        {
            ReplaceSteps =
            [
                new PlanningStep
                {
                    Id = "ghost", Title = "Ghost", DependsOn = [],
                    RequiredArtifacts = [], AcceptanceCriteria = [],
                },
            ],
        };
        var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["Workflow patch references unknown execution step 'ghost'."]);
    }

    [Fact]
    public async Task TQR_AI85_Accepted_attempt_records_the_verbatim_content()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patchJson = JsonSerializer.Serialize(BillingV2Patch(design));
        var proposer = NewProposer(new ScriptedRouter(["```json\n" + patchJson + "\n```"]));

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Attempts.Should().ContainSingle();
        var attempt = result.Attempts[0];
        attempt.Attempt.Should().Be(1);
        attempt.Accepted.Should().BeTrue();
        attempt.Content.Should().Be(patchJson, "the unwrapped content is recorded");
        attempt.Diagnostics.Should().BeEmpty();
        result.Patch!.BaseDesignFingerprint.Should().Be(PlanningDesignIdentity.Compute(design));
        result.Applied!.Bindings.Nodes.Single(n => n.StepId == "implement_billing")
            .Binding.Descriptor.Version.Should().Be("2");
    }

    [Fact]
    public async Task TQR_AI86_Catalogue_null_entry_is_an_unknown_descriptor()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with
        {
            ReplaceBindings = [Binding("implement_billing", "2", 'b')],
        };
        var proposer = NewProposer(
            new ScriptedRouter([JsonSerializer.Serialize(patch)]),
            catalogue: new NullDiscovery(),
            maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["The proposal references unknown descriptor 'Activity guihua.execute@2'; copy references verbatim from the catalogue."]);
    }

    [Theory]
    [InlineData("0000000000000000000000000000000000000000000000000000000000000000")]
    [InlineData("9999999999999999999999999999999999999999999999999999999999999999")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("ffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffffff")]
    public async Task TQR_AI87_Digest_boundary_vectors_are_exact_hex(string digest)
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with
        {
            ReplaceBindings =
            [
                Binding("implement_billing", "2", 'b') with
                {
                    Binding = Binding("implement_billing", "2", 'b').Binding with
                    {
                        Descriptor = new DescriptorReference(
                            DescriptorKind.Activity, "guihua.execute", "2",
                            new ContentDigest("sha256", "descriptor/v1", digest)),
                    },
                },
            ],
        };
        var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
    }

    [Theory]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaazzzzzzz")]
    [InlineData("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("abcdef")]
    public async Task TQR_AI88_Non_exact_digests_are_rejected_without_a_catalogue(string digest)
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with
        {
            ReplaceBindings =
            [
                Binding("implement_billing", "2", 'b') with
                {
                    Binding = Binding("implement_billing", "2", 'b').Binding with
                    {
                        Descriptor = new DescriptorReference(
                            DescriptorKind.Activity, "guihua.execute", "2",
                            new ContentDigest("sha256", "descriptor/v1", digest)),
                    },
                },
            ],
        };
        var proposer = NewProposer(new ScriptedRouter([JsonSerializer.Serialize(patch)]), maxAttempts: 1);

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            ["The proposal carries descriptor 'guihua.execute@2' without an exact 64-hex digest."]);
    }

    [Fact]
    public async Task TQR_AI89_Catalogue_digest_replaces_the_proposed_reference()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var patch = BillingV2Patch(design) with
        {
            ReplaceBindings =
            [
                Binding("implement_billing", "2", 'b') with
                {
                    Binding = Binding("implement_billing", "2", 'b').Binding with
                    {
                        Descriptor = new DescriptorReference(
                            DescriptorKind.Activity, "guihua.execute", "2",
                            new ContentDigest("sha256", "descriptor/v1", Digest('f'))),
                    },
                },
            ],
        };
        var proposer = NewProposer(
            new ScriptedRouter([JsonSerializer.Serialize(patch)]),
            catalogue: new InMemoryTrustedCatalogue([new TrustedCatalogueDescriptor(ActivityRef("2", 'b'))]));

        var result = await Propose(proposer, design, ct);

        result.Succeeded.Should().BeTrue(string.Join("; ", result.Diagnostics));
        result.Applied!.Bindings.Nodes.Single(n => n.StepId == "implement_billing")
            .Binding.Descriptor.ContentDigest!.Value.Should().Be(Digest('b'),
            "the catalogue entry replaces whatever digest the model emitted");
    }

    [Fact]
    public async Task TQR_AI90_Proposer_truncation_boundary_is_inclusive()
    {
        var ct = TestContext.Current.CancellationToken;
        var design = Design();
        var stale = JsonSerializer.Serialize(
            BillingV2Patch(design) with { BaseDesignFingerprint = "stale-fingerprint" });

        var probe = NewProposer(new ScriptedRouter([stale]), maxAttempts: 1);
        var probeResult = await Propose(probe, design, ct);
        var failure = probeResult.Attempts[0].Diagnostics[0];
        failure.Length.Should().BeGreaterThan(10);

        var exact = NewProposer(new ScriptedRouter([stale]),
            maxAttempts: 1, maxFailureCharacters: failure.Length);
        var exactResult = await Propose(exact, design, ct);
        exactResult.Attempts[0].Diagnostics[0].Should().Be(failure,
            "a failure exactly at the bound is not truncated");

        var tightProposer = NewProposer(new ScriptedRouter([stale]),
            maxAttempts: 1, maxFailureCharacters: failure.Length - 1);
        var shortResult = await Propose(tightProposer, design, ct);
        var truncated = shortResult.Attempts[0].Diagnostics[0];
        truncated.Should().EndWith("…[truncated]");
        truncated.Length.Should().Be(failure.Length - 1 + "…[truncated]".Length);
    }

    // ------------------------------------------------------------------ harness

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
        WorkflowPatchProposer proposer, PlanningDesign design, CancellationToken ct) =>
        proposer.ProposeAsync(
            "Use the v2 generator for billing.",
            design,
            PlanningGraphSummary.Render(design),
            ["contracts/billing@2"],
            "activity guihua.execute@1#aaa",
            "stub-proposer",
            4000,
            cancellationToken: ct);

    private sealed class CapturingAuthoringBuilder : IPromptBuilder<WorkflowAuthoringPromptContext>
    {
        public List<WorkflowAuthoringPromptContext> Contexts { get; } = [];

        public Task<LlmRequest> BuildAsync(
            WorkflowAuthoringPromptContext context, CancellationToken cancellationToken = default)
        {
            Contexts.Add(context);
            return new WorkflowAuthoringPromptBuilder(
                new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()))
                .BuildAsync(context, cancellationToken);
        }
    }

    private sealed class NullDiscovery : ITrustedCatalogueDiscovery
    {
        public bool TryGetDescriptor(
            DescriptorKind kind, string name, string version,
            out TrustedCatalogueDescriptor? descriptor)
        {
            descriptor = null;
            return true;
        }

        public bool TryGetDescriptor(
            DescriptorReference reference, out TrustedCatalogueDescriptor? descriptor)
        {
            descriptor = null;
            return true;
        }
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
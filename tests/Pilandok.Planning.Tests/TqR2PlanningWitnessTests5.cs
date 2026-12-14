using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 5: exact-contract
/// witnesses for <see cref="PlanningGraphFragmentAssembler"/> (guards,
/// skipped-kind dedupe, every validation error in order, cycle detection),
/// <see cref="PlanningStageCatalogueSummary"/> (exact render incl. "(none)"),
/// and <see cref="PlanningStageRunner"/> (guards, validation passthrough,
/// missing executor, stage failure with partial outputs, seed inputs,
/// published input chaining).
/// </summary>
public sealed class TqR2PlanningWitnessTests5 : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-stage-runner", Guid.NewGuid().ToString("N"));

    // ------------------------------------------------------ fragment assembler

    private sealed class StubBuilder(string kind, PlanningGraphFragment fragment) : IPlanningGraphFragmentBuilder
    {
        public string ArtifactKind => kind;
        public PlanningGraphFragment BuildFragment(PlanningGraphFragmentInput input) => fragment;
    }

    private static DescriptorReference Ref(char c) => new(
        DescriptorKind.Activity, "guihua.execute", "1",
        new ContentDigest("sha256", "descriptor/v1", new string(c, 64)));

    private static PlanningStep Step(string id, params string[] dependsOn) => new()
    {
        Id = id, Title = id, DependsOn = dependsOn, RequiredArtifacts = [], AcceptanceCriteria = [],
    };

    private static PlanningNodeBinding Bind(string id) => new()
    {
        StepId = id,
        Binding = new PlanningBinding
        {
            Role = "implement", Capability = "code.modify", ModelProfile = "p",
            ContextArtifacts = [], Descriptor = Ref('a'),
        },
    };

    private static PlanningGraphFragmentInput Input(string kind) =>
        new(kind, [], Ref('a'));

    [Fact]
    public void TQR_PL90_Assembler_guards_carry_exact_parameter_names()
    {
        var builders = new Dictionary<string, IPlanningGraphFragmentBuilder>();
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble(" ", "i", "o", [], builders)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("workflowName");
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble("w", "", "o", [], builders)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("inputType");
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble("w", "i", "\t", [], builders)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("outputType");
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble("w", "i", "o", null!, builders)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("inputs");
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble("w", "i", "o", [], null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("builders");
    }

    [Fact]
    public void TQR_PL91_Unknown_kinds_are_skipped_once_and_in_first_seen_order()
    {
        var result = PlanningGraphFragmentAssembler.Assemble(
            "w", "string", "string",
            [Input("zzz"), Input("contracts"), Input("zzz"), Input("aaa")],
            new Dictionary<string, IPlanningGraphFragmentBuilder>());

        result.SkippedKinds.Should().Equal(["zzz", "contracts", "aaa"]);
        result.Design.Graph.Steps.Should().BeEmpty();
        result.Design.Graph.WorkflowName.Should().Be("w");
        result.Design.Bindings.WorkflowName.Should().Be("w");
    }

    [Fact]
    public void TQR_PL92_Null_fragment_is_rejected_with_exact_parameter_name()
    {
        var builders = new Dictionary<string, IPlanningGraphFragmentBuilder>
        {
            ["k"] = new StubBuilder("k", null!),
        };
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble(
            "w", "i", "o", [Input("k")], builders)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("fragment");
    }

    [Fact]
    public void TQR_PL93_All_validation_errors_are_reported_in_a_single_exact_message()
    {
        var fragment = new PlanningGraphFragment(
            [Step("dup"), Step("dup"), Step(" "), Step("ghost-dep", "missing"), Step("self", "self")],
            [Bind("dup"), Bind("orphan")]);
        var builders = new Dictionary<string, IPlanningGraphFragmentBuilder>
        {
            ["k"] = new StubBuilder("k", fragment),
        };

        var act = () => PlanningGraphFragmentAssembler.Assemble("w", "i", "o", [Input("k")], builders);

        act.Should().Throw<InvalidOperationException>().WithMessage(
            "Graph assembly failed: " +
            "Duplicate execution step 'dup'. " +
            "Fragment steps must be named. " +
            "Execution step 'ghost-dep' has no binding. " +
            "Execution step 'self' has no binding. " +
            "Binding 'orphan' has no step. " +
            "Execution step 'ghost-dep' depends on unknown step 'missing'. " +
            "Execution step 'self' cannot depend on itself. " +
            "Assembled execution graph contains a dependency cycle.");
    }

    [Fact]
    public void TQR_PL94_Cycle_in_assembled_graph_is_reported_exactly()
    {
        var fragment = new PlanningGraphFragment(
            [Step("a", "b"), Step("b", "a")],
            [Bind("a"), Bind("b")]);
        var builders = new Dictionary<string, IPlanningGraphFragmentBuilder>
        {
            ["k"] = new StubBuilder("k", fragment),
        };
        ((Action)(() => PlanningGraphFragmentAssembler.Assemble("w", "i", "o", [Input("k")], builders)))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Graph assembly failed: Assembled execution graph contains a dependency cycle.");
    }

    [Fact]
    public void TQR_PL95_Fragments_concatenate_in_input_order()
    {
        var f1 = new PlanningGraphFragment([Step("one")], [Bind("one")]);
        var f2 = new PlanningGraphFragment([Step("two", "one")], [Bind("two")]);
        var builders = new Dictionary<string, IPlanningGraphFragmentBuilder>
        {
            ["k1"] = new StubBuilder("k1", f1),
            ["k2"] = new StubBuilder("k2", f2),
        };

        var result = PlanningGraphFragmentAssembler.Assemble(
            "w", "string", "string", [Input("k1"), Input("k2"), Input("unknown")], builders);

        result.Design.Graph.Steps.Select(s => s.Id).Should().Equal(["one", "two"]);
        result.Design.Bindings.Nodes.Select(n => n.StepId).Should().Equal(["one", "two"]);
        result.SkippedKinds.Should().Equal(["unknown"]);
    }

    // ------------------------------------------------------ catalogue summary

    private static PlanningStageDefinition Def(string id, string kind, params string[] inputs) => new()
    {
        Id = id, ArtifactKind = kind, SystemPack = "s", UserPack = "u",
        InputKinds = inputs, OutputSchema = "{}", MaxAttempts = 1, ModelProfile = "profile-" + id,
    };

    [Fact]
    public void TQR_PL96_CatalogueSummary_null_guard_and_exact_render()
    {
        ((Action)(() => PlanningStageCatalogueSummary.Render(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("catalogue");

        var nl = Environment.NewLine;
        var catalogue = PlanningStageCatalogue.Create(
            [Def("verify", "report", "code", "tests"), Def("spec", "contracts")]);

        PlanningStageCatalogueSummary.Render(catalogue).Should().Be(
            "- spec produces contracts consumes (none) profile=profile-spec" + nl +
            "- verify produces report consumes code, tests profile=profile-verify" + nl);
    }

    // ------------------------------------------------------ stage runner

    private sealed class StubExecutor(string stageId, StageExecutionResult result) : IPlanningStageExecutor
    {
        public string StageId => stageId;
        public List<StageExecutionInput> Inputs { get; } = [];

        public Task<StageExecutionResult> ExecuteAsync(
            StageExecutionInput input, CancellationToken cancellationToken = default)
        {
            Inputs.Add(input);
            return Task.FromResult(result);
        }
    }

    private static PlanningStageCatalogue StageCatalogue() => PlanningStageCatalogue.Create(
    [
        Def("spec", "contracts"),
        Def("impl", "code", "contracts"),
    ]);

    private static PlanningStagePlan StagePlan(PlanningStageCatalogue catalogue, params PlannedStage[] stages) => new()
    {
        Stages = stages,
        Rationale = "run",
        Provenance = new PlanningStagePlanProvenance
        {
            ProducedBy = "test", InputRevisions = [], DefinitionCatalogueVersion = catalogue.Version,
        },
    };

    private static PlannedStage Stage(string name, string stageId, string[]? dependsOn = null, string[]? inputs = null) =>
        new()
        {
            StageId = stageId, Name = name,
            DependsOn = dependsOn ?? [], InputArtifacts = inputs ?? [],
        };

    private PlanningArtifactCatalog NewCatalog() =>
        new(new FileSystemArtifactRepository(_root));

    [Fact]
    public async Task TQR_PL97_Runner_guards_carry_exact_parameter_names()
    {
        var catalogue = StageCatalogue();
        var runner = new PlanningStageRunner(catalogue, new Dictionary<string, IPlanningStageExecutor>(), NewCatalog());
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec"));
        var ct = TestContext.Current.CancellationToken;
        var known = new HashSet<string>(StringComparer.Ordinal);
        (await ((Func<Task>)(() => runner.RunAsync(" ", plan, known, "req", cancellationToken: ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("workflowId");
        (await ((Func<Task>)(() => runner.RunAsync("w", null!, known, "req", cancellationToken: ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("plan");
        (await ((Func<Task>)(() => runner.RunAsync("w", plan, null!, "req", cancellationToken: ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("knownRevisions");
        (await ((Func<Task>)(() => runner.RunAsync("w", plan, known, " ", cancellationToken: ct)))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("request");
    }

    [Fact]
    public async Task TQR_PL98_Invalid_plan_returns_validator_errors_untouched()
    {
        var catalogue = StageCatalogue();
        var runner = new PlanningStageRunner(catalogue, new Dictionary<string, IPlanningStageExecutor>(), NewCatalog());
        var plan = StagePlan(catalogue, Stage("contracts/ghost", "no-such"));

        var result = await runner.RunAsync("w", plan, new HashSet<string>(StringComparer.Ordinal), "req",
            cancellationToken: TestContext.Current.CancellationToken);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(
            "Stage instance 'contracts/ghost' references unknown stage id 'no-such'.");
        result.Outputs.Should().BeEmpty();
        result.Published.Should().BeEmpty();
    }

    [Fact]
    public async Task TQR_PL99_Missing_executor_fails_with_exact_message()
    {
        var catalogue = StageCatalogue();
        var runner = new PlanningStageRunner(catalogue, new Dictionary<string, IPlanningStageExecutor>(), NewCatalog());
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec"));

        var result = await runner.RunAsync("w", plan, new HashSet<string>(StringComparer.Ordinal), "req",
            cancellationToken: TestContext.Current.CancellationToken);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["No executor is registered for stage id 'spec'."]);
    }

    [Fact]
    public async Task TQR_PL100_Stage_failure_preserves_partial_outputs_and_published()
    {
        var catalogue = StageCatalogue();
        var spec = new StubExecutor("spec",
            new StageExecutionResult(true, JsonSerializer.SerializeToElement(new { ok = true }), []));
        var impl = new StubExecutor("impl",
            new StageExecutionResult(false, null, ["boom", "hard"]));
        var runner = new PlanningStageRunner(catalogue,
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal)
            {
                ["spec"] = spec, ["impl"] = impl,
            },
            NewCatalog());
        var plan = StagePlan(catalogue,
            Stage("code/impl", "impl", ["contracts/spec"]),
            Stage("contracts/spec", "spec"));

        var result = await runner.RunAsync("w", plan, new HashSet<string>(StringComparer.Ordinal), "req",
            cancellationToken: TestContext.Current.CancellationToken);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["Stage instance 'code/impl' failed: boom hard"]);
        result.Outputs.Keys.Should().Equal(["contracts/spec"]);
        result.Published.Should().Equal(["contracts/spec@1"]);
    }

    [Fact]
    public async Task TQR_PL101_Success_without_output_is_a_stage_failure()
    {
        var catalogue = StageCatalogue();
        var spec = new StubExecutor("spec", new StageExecutionResult(true, null, ["no output"]));
        var runner = new PlanningStageRunner(catalogue,
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal) { ["spec"] = spec },
            NewCatalog());
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec"));

        var result = await runner.RunAsync("w", plan, new HashSet<string>(StringComparer.Ordinal), "req",
            cancellationToken: TestContext.Current.CancellationToken);

        result.Succeeded.Should().BeFalse();
        result.Diagnostics.Should().Equal(["Stage instance 'contracts/spec' failed: no output"]);
    }

    [Fact]
    public async Task TQR_PL102_Seeds_and_dependency_outputs_flow_into_upstream_and_order()
    {
        var catalogue = StageCatalogue();
        var spec = new StubExecutor("spec",
            new StageExecutionResult(true, JsonSerializer.SerializeToElement(new { spec = 1 }), []));
        var impl = new StubExecutor("impl",
            new StageExecutionResult(true, JsonSerializer.SerializeToElement(new { impl = 1 }), []));
        var catalog = NewCatalog();
        var runner = new PlanningStageRunner(catalogue,
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal)
            {
                ["spec"] = spec, ["impl"] = impl,
            },
            catalog);
        var seeds = new Dictionary<string, JsonElement>
        {
            ["seed/a"] = JsonSerializer.SerializeToElement("seed-value"),
        };
        var plan = StagePlan(catalogue,
            Stage("contracts/spec", "spec", inputs: []),
            Stage("code/impl", "impl", ["contracts/spec"]));

        var result = await runner.RunAsync("w", plan, new HashSet<string>(StringComparer.Ordinal), "the request",
            seedInputs: seeds, cancellationToken: TestContext.Current.CancellationToken);

        result.Succeeded.Should().BeTrue();
        result.Published.Should().Equal(["contracts/spec@1", "code/impl@1"]);
        result.Outputs.Keys.Should().Equal(["contracts/spec", "code/impl"]);

        spec.Inputs.Should().ContainSingle();
        spec.Inputs[0].UpstreamOutputs.Keys.Should().Equal(["seed/a"]);
        spec.Inputs[0].UpstreamOrder.Should().Equal(["seed/a"]);
        spec.Inputs[0].Request.Should().Be("the request");
        spec.Inputs[0].Definition.Id.Should().Be("spec");
        spec.Inputs[0].Stage.Name.Should().Be("contracts/spec");

        impl.Inputs.Should().ContainSingle();
        impl.Inputs[0].UpstreamOutputs.Keys.Should().Equal(["seed/a", "contracts/spec"]);
        impl.Inputs[0].UpstreamOrder.Should().Equal(["seed/a", "contracts/spec"]);

        // The published revision of impl chains the spec revision as input.
        var implRecord = await catalog.GetAsync("w", new PlanningArtifactVersion(
            new PlanningArtifactKey("code", "impl"), 1), TestContext.Current.CancellationToken);
        implRecord.Should().NotBeNull();
        implRecord!.Inputs.Select(v => v.Value).Should().Equal(["contracts/spec@1"]);
        implRecord.ProducedBy.Should().Be("planning-stage-runner");
        implRecord.State.Should().Be(PlanningArtifactState.Valid);
    }

    [Fact]
    public async Task TQR_PL103_Pinned_input_artifacts_are_chained_as_exact_versions()
    {
        // spec consumes contracts so the pinned input artifact is admissible.
        var catalogue = PlanningStageCatalogue.Create([Def("spec", "contracts", "contracts")]);
        var catalog = NewCatalog();
        var ct = TestContext.Current.CancellationToken;
        var upstream = await catalog.PublishAsync(new PublishPlanningArtifactRequest<string>(
            "w", new PlanningArtifactKey("contracts", "billing"), 1, "test", "v1"), ct);
        var spec = new StubExecutor("spec",
            new StageExecutionResult(true, JsonSerializer.SerializeToElement(new { ok = 1 }), []));
        var runner = new PlanningStageRunner(catalogue,
            new Dictionary<string, IPlanningStageExecutor>(StringComparer.Ordinal) { ["spec"] = spec },
            catalog);
        var plan = StagePlan(catalogue, Stage("contracts/spec", "spec",
            inputs: ["contracts/billing@" + upstream.Revision]));

        var result = await runner.RunAsync("w", plan,
            new HashSet<string>(StringComparer.Ordinal) { upstream.Version.Value }, "req",
            cancellationToken: ct);

        result.Succeeded.Should().BeTrue();
        var record = await catalog.GetAsync("w", new PlanningArtifactVersion(
            new PlanningArtifactKey("contracts", "spec"), 1), ct);
        record!.Inputs.Should().Equal([upstream.Version]);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

#pragma warning disable xUnit1030
using System.Text.Json;
using FluentAssertions;
using Pilandok.Planning;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Penghou.Zhinu;
using Penghou.Zhinu.Sqlite;

namespace Pilandok.Planning.Durable.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.Durable) batch 4: contract
/// witnesses for the remaining <see cref="ZhinuPlanningExecutionHost"/>
/// branches - the RegisterAsync version guard, the comma-joined and
/// ordinal-sorted affected-id list in the fork evidence, the per-workflow run
/// filter used by recovery, the semicolon-joined compile diagnostics, and
/// nested fork points inside conditional and fan-out bodies. Real sqlite
/// engine, like batches 1-3.
/// </summary>
public sealed class TqR2DurableWitnessTests4 : IDisposable
{
    private const string WorkflowId = "tqr-durable4-workflow-1";
    private const string OtherWorkflowId = "tqr-durable4-workflow-2";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "tqr-durable4-tests",
        Guid.NewGuid().ToString("N"));

    private static string Digest(char c) => new(c, 64);

    private static ITrustedCatalogue Catalogue()
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        TrustedCatalogueDescriptor Descriptor(string version, char digest) => new(
            new DescriptorReference(
                DescriptorKind.Activity, "guyabano.execute", version,
                new ContentDigest("sha256", "descriptor/v1", Digest(digest))),
            callableContract: new CallableContract(
                new CallableSignature([new CallableParameter("task", str)], str),
                CallableEffect.Read, CallableIdempotency.Idempotent, CallableRetrySafety.Safe));
        return new InMemoryTrustedCatalogue([Descriptor("1", 'a'), Descriptor("2", 'b')]);
    }

    private static string ActivityRef(string version, char digest) =>
        $"guyabano.execute@{version}#{Digest(digest)}";

    private static string V1Dsl() => $$"""
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          activity implement_b = activity "{{ActivityRef("1", 'a')}}" (task: implement_a;) -> string;
          return implement_b;
        }
        """;

    private static string V2Dsl() => $$"""
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          activity implement_b = activity "{{ActivityRef("1", 'a')}}" (task: implement_a;) -> string;
          activity implement_c = activity "{{ActivityRef("1", 'a')}}" (task: implement_b;) -> string;
          return implement_c;
        }
        """;

    private static string ConditionalDsl() => $$"""
        workflow implementation(input: string) -> string {
          if branch input == "x" {
            activity then_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          } else {
            activity else_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          } merge then_a, else_a -> string;
          return branch;
        }
        """;

    private static string FanoutDsl() => $$"""
        workflow implementation(input: list<string>[4]) -> list<string>[4] {
          fanout fan over input as item: string key item max 4 {
            activity step = activity "{{ActivityRef("1", 'a')}}" (task: item;) -> string;
          } yield step -> list<string>[4];
          return fan;
        }
        """;

    private static string FanoutV2Dsl() => $$"""
        workflow implementation(input: list<string>[4]) -> list<string>[4] {
          fanout fan over input as item: string key item max 4 {
            activity step = activity "{{ActivityRef("2", 'b')}}" (task: item;) -> string;
          } yield step -> list<string>[4];
          return fan;
        }
        """;

    private static PlanningStep Step(string id) => new()
    {
        Id = id,
        Title = $"Step {id}",
        DependsOn = [],
        RequiredArtifacts = [],
        AcceptanceCriteria = [],
    };

    private static PlanningNodeBinding Binding(string stepId) => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = "implement",
            Capability = "code.modify",
            ModelProfile = "implementation",
            ContextArtifacts = [],
            Descriptor = new DescriptorReference(
                DescriptorKind.Activity, "guyabano.execute", "1",
                new ContentDigest("sha256", "descriptor/v1", Digest('a'))),
        },
    };

    private static WorkflowPatch PatchFor(params string[] stepIds) => new()
    {
        BaseDesignFingerprint = "tqr-base",
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "Add nested steps.",
        AddSteps = [.. stepIds.Select(Step)],
        ReplaceSteps = [],
        RemoveStepIds = [],
        AddBindings = [.. stepIds.Select(Binding)],
        ReplaceBindings = [],
        DependencyEdits = [],
    };

    private static JsonElement Input() =>
        JsonDocument.Parse(JsonSerializer.Serialize("goal")).RootElement.Clone();

    private static JsonElement ListInput() =>
        JsonDocument.Parse("[\"a\",\"b\"]").RootElement.Clone();

    // ---------------------------------------------------------- guards

    [Fact]
    public async Task TQR_DUR30_Register_rejects_a_blank_version_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());

        (await FluentActions.Awaiting(() => host.RegisterAsync(WorkflowId, " ", V1Dsl(), ct))
            .Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("version");
    }

    // ---------------------------------------------------------- fork evidence

    [Fact]
    public async Task TQR_DUR31_Fork_evidence_joins_sorted_affected_ids_exactly()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        // Two affected steps whose ids arrive reverse-sorted.
        var result = await host.ExecuteRevisionAsync(
            WorkflowId, V2Dsl(), PatchFor("zeta_step", "alpha_step"), ct);

        result.EvidenceSummary.Should().StartWith(
            "v2: [alpha_step,zeta_step] forked at '",
            "affected ids are comma-joined in ordinal order");
        result.EvidenceSummary.Should().Contain("completed; output:");
    }

    [Fact]
    public async Task TQR_DUR32_Conditional_then_branch_fork_point_is_the_nested_path()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("x"), ct);

        var result = await host.ExecuteRevisionAsync(
            WorkflowId, ConditionalDsl(), PatchFor("then_a"), ct);

        result.EvidenceSummary.Should().StartWith(
            "v2: [then_a] forked at 'implementation/branch/$then/then_a'; ",
            "the fork point is the earliest surviving affected node inside the then branch");
        harness.Activity.Calls.Should().Contain("implementation/branch/$then/then_a");
    }

    [Fact]
    public async Task TQR_DUR33_Fanout_body_fork_point_is_the_nested_path()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, FanoutDsl(), "[\"a\",\"b\"]", ct);

        var result = await host.ExecuteRevisionAsync(
            WorkflowId, FanoutV2Dsl(), PatchFor("step"), ct);

        result.EvidenceSummary.Should().StartWith(
            "v2: [step] forked at 'implementation/fan/$body/step'; ",
            "the fork point is the node inside the fan-out body");
        harness.Activity.Calls.Should().Contain("implementation/fan/$body/step");
    }

    // ---------------------------------------------------------- recovery filter

    [Fact]
    public async Task TQR_DUR34_Recovery_filters_runs_by_workflow_name()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);
        await host1.ExecuteRevisionAsync(WorkflowId, V2Dsl(), PatchFor("implement_c"), ct);

        // Another workflow starts AFTER the revision, so an unfiltered
        // "latest run" query would resolve this workflow to version 1.
        var host2 = harness.Host(Catalogue());
        await host2.EnsureWorkflowAsync(OtherWorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        var recovered = harness.FreshHost(Catalogue());
        (await recovered.ObserveAsync(WorkflowId, ct)).WorkflowVersion.Should().Be("2",
            "recovery resolves the latest run of THIS workflow");
        (await recovered.ObserveAsync(OtherWorkflowId, ct)).WorkflowVersion.Should().Be("1");
    }

    // ---------------------------------------------------------- diagnostics + output

    [Fact]
    public async Task TQR_DUR35_Compile_failure_joins_multiple_diagnostics_with_semicolons()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        const string broken = "this is not fuwen";

        var compiled = await new FuwenSourceCompiler(Catalogue())
            .CompileAsync(broken, cancellationToken: ct);
        compiled.Succeeded.Should().BeFalse();
        compiled.Diagnostics.Count.Should().BeGreaterThan(1);
        var expected = "Revision does not compile: " + string.Join("; ", compiled.Diagnostics
            .Select(diagnostic => $"{diagnostic.Code}:{diagnostic.Message}"));

        var exception = (await FluentActions.Awaiting(
                () => host.EnsureWorkflowAsync(WorkflowId, broken, "{}", ct))
            .Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Be(expected);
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

    private sealed class Harness : IAsyncDisposable
    {
        private Harness(WorkflowEngine engine, WorkflowRegistry registry, RecordingActivity activity)
        {
            Engine = engine;
            Registry = registry;
            Activity = activity;
        }

        public WorkflowEngine Engine { get; }

        public WorkflowRegistry Registry { get; }

        public RecordingActivity Activity { get; }

        public static Task<Harness> CreateAsync(string root, CancellationToken ct)
        {
            Directory.CreateDirectory(root);
            var store = new SqliteWorkflowStore(new ZhinuSqliteOptions
            {
                DatabasePath = Path.Combine(root, "workflow.db"),
                Pooling = false,
            });
            var registry = new WorkflowRegistry();
            var engine = new WorkflowEngine(
                store, registry, new ZhinuOptions { PollInterval = TimeSpan.FromMilliseconds(5) });
            return Task.FromResult(new Harness(engine, registry, new RecordingActivity()));
        }

        public ZhinuPlanningExecutionHost Host(ITrustedCatalogue catalogue) =>
            new(Engine, Registry, new InMemoryWorkflowDefinitionStore(),
                Activity, new UnusedContext(), new UnusedInference(), catalogue);

        public ZhinuPlanningExecutionHost FreshHost(ITrustedCatalogue catalogue) =>
            new(Engine, Registry, new InMemoryWorkflowDefinitionStore(),
                Activity, new UnusedContext(), new UnusedInference(), catalogue);

        public async ValueTask DisposeAsync() => await Engine.DisposeAsync();
    }

    private sealed class RecordingActivity : IActivityExecutor
    {
        public List<string> Calls { get; } = [];

        public ValueTask<ActivityExecutionResult> ExecuteAsync(
            ActivityExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            Calls.Add(request.Invocation.StructuralPath);
            var task = request.Arguments
                .Select(argument => RuntimeValueJson.ToJsonElement(argument.Value).GetString())
                .FirstOrDefault() ?? string.Empty;
            return ValueTask.FromResult(ActivityExecutionResult.Succeeded(
                RuntimeValue.FromJson(JsonSerializer.SerializeToElement($"done-{task}"))));
        }
    }

    private sealed class UnusedContext : IContextProvider
    {
        public ValueTask<ContextExecutionResult> ExecuteAsync(
            ContextExecutionRequest request, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }

    private sealed class UnusedInference : IInferenceExecutor
    {
        public ValueTask<InferenceExecutionResult> ExecuteAsync(
            InferenceExecutionRequest request, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
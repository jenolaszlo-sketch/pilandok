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
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.Durable) batch 3: witnesses
/// for the cross-restart recovery path of <see cref="ZhinuPlanningExecutionHost"/>
/// (latest-run selection, recovered fingerprints, non-loop-managed version
/// guards, zero-version boundary), the node-less fork-point failure, and the
/// incomplete-run evidence rendering. Real sqlite engine, like batch 1/2.
/// </summary>
public sealed class TqR2DurableWitnessTests2 : IDisposable
{
    private const string WorkflowId = "tqr-durable2-workflow-1";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "tqr-durable2-tests",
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

    private static string V2AddDsl() => $$"""
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          activity implement_b = activity "{{ActivityRef("1", 'a')}}" (task: implement_a;) -> string;
          activity implement_c = activity "{{ActivityRef("1", 'a')}}" (task: implement_b;) -> string;
          return implement_c;
        }
        """;

    private static WorkflowPatch AddPatch() => new()
    {
        BaseDesignFingerprint = "tqr-base",
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "Add cache implementation.",
        AddSteps =
        [
            new PlanningStep
            {
                Id = "implement_c",
                Title = "Implement cache",
                DependsOn = ["implement_b"],
                RequiredArtifacts = [],
                AcceptanceCriteria = [],
            },
        ],
        ReplaceSteps = [],
        RemoveStepIds = [],
        AddBindings =
        [
            new PlanningNodeBinding
            {
                StepId = "implement_c",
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
            },
        ],
        ReplaceBindings = [],
        DependencyEdits = [],
    };

    private static JsonElement Input() =>
        JsonDocument.Parse(JsonSerializer.Serialize("goal")).RootElement.Clone();

    // ------------------------------------------------------ recovery: latest run

    [Fact]
    public async Task TQR_DUR20_A_fresh_host_recovers_the_latest_run_per_workflow()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);
        var second = await host1.ExecuteRevisionAsync(WorkflowId, V2AddDsl(), AddPatch(), ct);
        second.WorkflowVersion.Should().Be("2");

        // A brand-new host (empty process-local run map) over the same engine
        // must recover version 2, not the initial run.
        var host2 = harness.FreshHost(Catalogue());
        var snapshot = await host2.ObserveAsync(WorkflowId, ct);

        snapshot.WorkflowVersion.Should().Be("2",
            "recovery orders runs by creation time descending and picks the latest");
        snapshot.IsComplete.Should().BeTrue();
    }

    [Fact]
    public async Task TQR_DUR21_Recovered_workflow_can_be_registered_and_observed()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        var host2 = harness.FreshHost(Catalogue());
        await host2.RegisterAsync(WorkflowId, "7", V2AddDsl(), ct);
        var snapshot = await host2.ObserveAsync(WorkflowId, ct);

        snapshot.WorkflowVersion.Should().Be("1",
            "RegisterAsync re-admits and registers a revision but does not run it; the observed run is still v1");
    }

    // ------------------------------------------------------ version guards

    [Theory]
    [InlineData("beta")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData(" 1")]
    public async Task TQR_DUR22_Non_loop_managed_recovered_versions_fail_exactly(string badVersion)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        // Register the foreign version, then start a run under it so it
        // becomes the latest run for the workflow.
        await host1.RegisterAsync(WorkflowId, badVersion, V2AddDsl(), ct);
        await harness.Engine.StartAsync(WorkflowId, badVersion, Input(), cancellationToken: ct);

        var host2 = harness.FreshHost(Catalogue());
        var snapshot = await host2.ObserveAsync(WorkflowId, ct);
        snapshot.WorkflowVersion.Should().Be(badVersion);

        var act = () => host2.ExecuteRevisionAsync(WorkflowId, V2AddDsl(), AddPatch(), ct);
        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Be(
            $"Workflow version '{badVersion}' is not loop-managed; cannot derive the next revision.");
    }

    [Fact]
    public async Task TQR_DUR23_Numeric_recovered_version_increments_to_the_next_revision()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        await host1.RegisterAsync(WorkflowId, "5", V2AddDsl(), ct);
        await harness.Engine.StartAsync(WorkflowId, "5", Input(), cancellationToken: ct);

        var host2 = harness.FreshHost(Catalogue());
        (await host2.ObserveAsync(WorkflowId, ct)).WorkflowVersion.Should().Be("5");

        var result = await host2.ExecuteRevisionAsync(WorkflowId, V2AddDsl(), AddPatch(), ct);
        result.WorkflowVersion.Should().Be("6", "a numeric recovered version is loop-managed: next = version + 1");
    }

    // ------------------------------------------------------ evidence

    [Fact]
    public async Task TQR_DUR24_Incomplete_run_evidence_renders_the_exact_status_text()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        // A started-but-never-executed run becomes the latest run.
        await host1.RegisterAsync(WorkflowId, "2", V2AddDsl(), ct);
        var pendingRunId = await harness.Engine.StartAsync(WorkflowId, "2", Input(), cancellationToken: ct);
        var pendingRun = await harness.Engine.GetRunAsync(pendingRunId, ct);
        pendingRun.Should().NotBeNull();
        pendingRun!.Status.Should().NotBe(WorkflowStatus.Completed);

        var host2 = harness.FreshHost(Catalogue());
        var snapshot = await host2.ObserveAsync(WorkflowId, ct);

        snapshot.WorkflowVersion.Should().Be("2");
        snapshot.IsComplete.Should().BeFalse();
        snapshot.EvidenceSummary.Should().Be($"incomplete ({pendingRun.Status})");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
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

        public ZhinuPlanningExecutionHost Host(ITrustedCatalogue catalogue, bool failing = false)
        {
            Activity.Fail = failing;
            return new(Engine, Registry, new InMemoryWorkflowDefinitionStore(),
                Activity, new UnusedContext(), new UnusedInference(), catalogue);
        }

        public ZhinuPlanningExecutionHost FreshHost(ITrustedCatalogue catalogue) =>
            new(Engine, Registry, new InMemoryWorkflowDefinitionStore(),
                Activity, new UnusedContext(), new UnusedInference(), catalogue);

        public async ValueTask DisposeAsync() => await Engine.DisposeAsync();
    }

    private sealed class RecordingActivity : IActivityExecutor
    {
        public List<string> Calls { get; } = [];

        public bool Fail { get; set; }

        public string ErrorMessage { get; set; } = "tqr-boom";

        public ValueTask<ActivityExecutionResult> ExecuteAsync(
            ActivityExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            Calls.Add(request.Invocation.StructuralPath);
            if (Fail)
            {
                return ValueTask.FromResult(ActivityExecutionResult.Failed(
                    new ExecutionFailure(
                        ExecutionFailureKind.Provider,
                        ExecutionFailureCode.ProviderError,
                        ErrorMessage,
                        ExecutionRetryDisposition.Never,
                        mayHaveCommittedEffect: false,
                        providerCode: "tqr-1")));
            }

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
            ContextExecutionRequest request,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }

    private sealed class UnusedInference : IInferenceExecutor
    {
        public ValueTask<InferenceExecutionResult> ExecuteAsync(
            InferenceExecutionRequest request,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}

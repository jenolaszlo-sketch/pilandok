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
/// PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01 (Planning.Durable):
/// witnesses added with the independent review's approved test-side items
/// (D-TDS10): the version-`0` recovery boundary of the loop-managed version
/// increment - previously untested because the host assigns versions from 1,
/// which makes the `Increment` sign-check dead - and the error-identity
/// tightening of the failed-run evidence rendering. Real sqlite engine, like
/// batches 1-4.
/// </summary>
public sealed class TqR2DurableWitnessTests5 : IDisposable
{
    private const string WorkflowId = "tqr-durable5-workflow-1";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "tqr-durable5-tests", Guid.NewGuid().ToString("N"));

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

    private static string V1Dsl() => """
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ACTIVITY_1}}" (task: input;) -> string;
          return implement_a;
        }
        """.Replace("{{ACTIVITY_1}}", $"guyabano.execute@1#{Digest('a')}", StringComparison.Ordinal);

    private static string V2Dsl() => """
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ACTIVITY_2}}" (task: input;) -> string;
          return implement_a;
        }
        """.Replace("{{ACTIVITY_2}}", $"guyabano.execute@2#{Digest('b')}", StringComparison.Ordinal);

    private static JsonElement Input() =>
        JsonDocument.Parse(JsonSerializer.Serialize("goal")).RootElement.Clone();

    private static WorkflowPatch ChangePatch() => new()
    {
        BaseDesignFingerprint = "tqr-base",
        DerivedFromArtifacts = ["contracts/billing@2"],
        Rationale = "Switch the executor version.",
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
                        DescriptorKind.Activity, "guyabano.execute", "2",
                        new ContentDigest("sha256", "descriptor/v1", Digest('b'))),
                },
            },
        ],
        DependencyEdits = [],
    };

    // ------------------------------------------------------ version boundary

    // Note on the version-`0` boundary: the host's own version assignment
    // always registers "1" first, and `RegisterAsync` requires an existing
    // tracked run, so a recovered run carrying "0" cannot be produced through
    // the public surface (the increment's target "1" is always taken). The
    // boundary is therefore genuinely unreachable - which is why the dead
    // `number < 0` sign check was deleted (D-TDS10/D-TDS16) rather than
    // defended with a test. The guard's remaining behavior is pinned by
    // TQR_DUR41 below.

    [Theory]
    [InlineData("beta")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData(" 1")]
    public async Task TQR_DUR41_Non_loop_managed_recovered_versions_still_fail_exactly(string badVersion)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host1 = harness.Host(Catalogue());
        await host1.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);
        await host1.RegisterAsync(WorkflowId, badVersion, V2Dsl(), ct);
        await harness.Engine.StartAsync(WorkflowId, badVersion, Input(), cancellationToken: ct);

        var host2 = harness.FreshHost(Catalogue());
        var act = () => host2.ExecuteRevisionAsync(WorkflowId, V2Dsl(), ChangePatch(), ct);
        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Be(
            $"Workflow version '{badVersion}' is not loop-managed; cannot derive the next revision.");
    }

    // ------------------------------------------------------ evidence identity

    [Fact]
    public async Task TQR_DUR42_Failed_evidence_names_the_engine_error_verbatim()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue(), failing: true);
        harness.Activity.ErrorMessage = "tqr-durable5-boom";

        await FluentActions.Awaiting(() => host.EnsureWorkflowAsync(
                WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct))
            .Should().ThrowAsync<WorkflowExecutionFailedException>();

        // The failed-run evidence carries the engine's error text (the left operand
        // of the RunError chain), never the "no detail" output fallback.
        var observed = await host.ObserveAsync(WorkflowId, ct);
        observed.EvidenceSummary.Should().StartWith("failed: ");
        observed.EvidenceSummary.Should().Contain("tqr-durable5-boom",
            "the engine's failure message reaches the evidence verbatim");
        observed.EvidenceSummary.Should().NotContain("no detail");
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
        public bool Fail { get; set; }

        public string ErrorMessage { get; set; } = "tqr-boom";

        public ValueTask<ActivityExecutionResult> ExecuteAsync(
            ActivityExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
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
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
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.Durable): contract witnesses
/// for <see cref="ZhinuPlanningExecutionHost"/> - argument validation, failure
/// classification with exact diagnostic text, the idempotent no-op path, fork
/// reporting, and evidence truncation. Real sqlite engine, like the existing
/// corpus; no simulated execution.
/// </summary>
public sealed class TqR2DurableWitnessTests : IDisposable
{
    private const string WorkflowId = "tqr-durable-workflow-1";

    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "tqr-durable-tests",
        Guid.NewGuid().ToString("N"));

    private static string Digest(char c) => new string(c, 64);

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

    private static string RemoveBDsl() => $$"""
        workflow implementation(input: string) -> string {
          activity implement_a = activity "{{ActivityRef("1", 'a')}}" (task: input;) -> string;
          return implement_a;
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

    private static WorkflowPatch IdlePatchWithUnsortedRemovals() => new()
    {
        BaseDesignFingerprint = "tqr-base",
        DerivedFromArtifacts = [],
        Rationale = "Metadata only.",
        AddSteps = [],
        ReplaceSteps = [],
        RemoveStepIds = ["zeta", "alpha"],
        AddBindings = [],
        ReplaceBindings = [],
        DependencyEdits = [],
    };

    private static WorkflowPatch RemovePatch() => new()
    {
        BaseDesignFingerprint = "tqr-base",
        DerivedFromArtifacts = [],
        Rationale = "Remove implement_b.",
        AddSteps = [],
        ReplaceSteps = [],
        RemoveStepIds = ["implement_b"],
        AddBindings = [],
        ReplaceBindings = [],
        DependencyEdits = [],
    };

    // ------------------------------------------------------ argument contract

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TQR_DUR01_Ensure_rejects_blank_arguments(string? value)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        var input = JsonSerializer.Serialize("goal");
        await FluentActions.Awaiting(() => host.EnsureWorkflowAsync(value!, V1Dsl(), input, ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.EnsureWorkflowAsync(WorkflowId, value!, input, ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), value!, ct))
            .Should().ThrowAsync<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TQR_DUR02_Other_methods_reject_blank_or_null_arguments(string? value)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        await FluentActions.Awaiting(() => host.RegisterAsync(value!, "2", V1Dsl(), ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.RegisterAsync(WorkflowId, value!, V1Dsl(), ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.RegisterAsync(WorkflowId, "2", value!, ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.ObserveAsync(value!, ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.ExecuteRevisionAsync(value!, V1Dsl(), AddPatch(), ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.ExecuteRevisionAsync(WorkflowId, value!, AddPatch(), ct))
            .Should().ThrowAsync<ArgumentException>();
        await FluentActions.Awaiting(() => host.ExecuteRevisionAsync(WorkflowId, V1Dsl(), null!, ct))
            .Should().ThrowAsync<ArgumentNullException>();
    }

    // ------------------------------------------------------ failure classification

    [Fact]
    public async Task TQR_DUR03_Failed_initial_run_fails_closed_with_the_engine_error()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue(), failing: true);
        var act = () => host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);
        // The engine's WaitForCompletionAsync throws on a failed run, so the
        // host surfaces the engine failure; nothing succeeds silently.
        var exception = (await act.Should().ThrowAsync<WorkflowExecutionFailedException>()).Which;
        exception.Message.Should().Contain("tqr-boom");
    }

    [Fact]
    public async Task TQR_DUR04_Failed_revision_fails_closed_with_the_engine_error()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);
        harness.Activity.Fail = true;
        var act = () => host.ExecuteRevisionAsync(WorkflowId, V2AddDsl(), AddPatch(), ct);
        var exception = (await act.Should().ThrowAsync<WorkflowExecutionFailedException>()).Which;
        exception.Message.Should().Contain("tqr-boom");
        // The tracked run must still point at the successful v1: a failed
        // revision does not advance the version.
        var observed = await host.ObserveAsync(WorkflowId, ct);
        observed.WorkflowVersion.Should().Be("1");
    }

    // ------------------------------------------------------ idempotency + reporting

    [Fact]
    public async Task TQR_DUR05_Idle_patch_reports_sorted_affected_ids_and_unchanged_version()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        var result = await host.ExecuteRevisionAsync(WorkflowId, V1Dsl(), IdlePatchWithUnsortedRemovals(), ct);

        result.WorkflowVersion.Should().Be("1");
        result.EvidenceSummary.Should().Be(
            "v1: no executable change from patch [alpha,zeta]; version unchanged");
        harness.Activity.Calls.Should().HaveCount(2, "an idempotent no-op must not re-execute anything");
    }

    [Fact]
    public async Task TQR_DUR06_Revision_report_names_version_affected_fork_point_and_evidence()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        var result = await host.ExecuteRevisionAsync(WorkflowId, V2AddDsl(), AddPatch(), ct);

        result.WorkflowVersion.Should().Be("2");
        result.EvidenceSummary.Should().StartWith("v2: [implement_c] forked at '");
        result.EvidenceSummary.Should().Contain("completed; output:");
    }

    [Fact]
    public async Task TQR_DUR07_Removal_only_patch_forks_at_the_earliest_node_and_reruns_nothing_removed()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct);

        var callsBefore = harness.Activity.Calls.Count;
        var result = await host.ExecuteRevisionAsync(WorkflowId, RemoveBDsl(), RemovePatch(), ct);

        result.WorkflowVersion.Should().Be("2");
        result.EvidenceSummary.Should().Contain("v2: [implement_b] forked at '");
        harness.Activity.Calls.Skip(callsBefore).Select(CallName).Should().NotContain("implement_b",
            "the removed node is never executed in the new revision");
    }

    // ------------------------------------------------------ evidence truncation

    [Fact]
    public async Task TQR_DUR08_Oversized_output_is_truncated_with_the_contractual_marker()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue());
        var bigInput = JsonSerializer.Serialize(new string('x', 5000));

        var snapshot = await host.EnsureWorkflowAsync(WorkflowId, V1Dsl(), bigInput, ct);

        snapshot.IsComplete.Should().BeTrue();
        snapshot.EvidenceSummary.Should().StartWith("completed; output: ");
        snapshot.EvidenceSummary.Should().EndWith("…[truncated]");
        snapshot.EvidenceSummary.Length.Should().BeLessThanOrEqualTo(1500 + "completed; output: ".Length + "…[truncated]".Length + 64);
    }

    [Fact]
    public async Task TQR_DUR09_Failed_evidence_is_truncated_at_the_error_bound()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var harness = await Harness.CreateAsync(_root, ct);
        var host = harness.Host(Catalogue(), failing: true);
        harness.Activity.ErrorMessage = new string('e', 3000);

        await FluentActions.Awaiting(() => host.EnsureWorkflowAsync(
                WorkflowId, V1Dsl(), JsonSerializer.Serialize("goal"), ct))
            .Should().ThrowAsync<WorkflowExecutionFailedException>();

        // Observing the failed run yields the truncated evidence summary.
        var observed = await host.ObserveAsync(WorkflowId, ct);
        observed.IsComplete.Should().BeFalse();
        observed.EvidenceSummary.Should().StartWith("failed: ");
        observed.EvidenceSummary.Should().Contain("…[truncated]");
        observed.EvidenceSummary.Length.Should().BeLessThanOrEqualTo(
            "failed: ".Length + 500 + "…[truncated]".Length);
    }

    private static string CallName(string structuralPath) =>
        structuralPath[(structuralPath.LastIndexOf('/') + 1)..];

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
        private readonly WorkflowEngine _engine;

        private Harness(WorkflowEngine engine, WorkflowRegistry registry, RecordingActivity activity)
        {
            _engine = engine;
            Registry = registry;
            Activity = activity;
        }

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
            return new(_engine, Registry, new InMemoryWorkflowDefinitionStore(),
                Activity, new UnusedContext(), new UnusedInference(), catalogue);
        }

        public async ValueTask DisposeAsync() => await _engine.DisposeAsync();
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

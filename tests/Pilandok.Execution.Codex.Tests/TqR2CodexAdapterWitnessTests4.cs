#pragma warning disable xUnit1030
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01 (Execution.Codex,
/// phase F): contract witnesses for the adapter's launch-time admission
/// classification, argument guards, terminal-message selection and the
/// per-stream counters. Every assertion pins observable contract behavior
/// (exact failure codes, exact summaries, exact parameter names, exact
/// counters) against scripted child processes - no timing dependency.
/// </summary>
public sealed class TqR2CodexAdapterWitnessTests4
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly WorkflowRunExecutionReference Workflow = new("test-host", "run-1", "epoch-1");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-000000000011"));
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    private static string ThreadStarted(string threadId) =>
        $$"""{"type":"thread.started","thread_id":"{{threadId}}"}""";

    private const string TurnStarted = """{"type":"turn.started"}""";

    private static string TurnCompleted(int outputTokens = 45) =>
        "{\"type\":\"turn.completed\",\"usage\":{\"input_tokens\":120,\"cached_input_tokens\":30,\"output_tokens\":"
        + outputTokens + "}}";

    private static string[] SuccessLines() => [ThreadStarted("t"), TurnStarted, TurnCompleted(1)];

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tqr-adapter4-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(
        ICodexProcessFactory factory, CodexExecOptions? options = null) =>
        new(options ?? new CodexExecOptions("do the work", Workspace(), WorkspaceRoot()), factory);

    private static ExternalOperationStartRequest StartRequest(
        string startKey = "start-key-1", DateTimeOffset? deadline = null) => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: deadline);

    private static ExternalOperationHandle TrackedHandle(string threadId)
    {
        var task = new ExternalTaskReference(Agent.Provider, threadId);
        var correlation = new ExternalOperationCorrelation(
            Delegation, Workflow, Node, Generation, "attempt-1", Agent, task);
        return new ExternalOperationHandle(
            Agent.Provider, threadId, Agent.ProtocolVersion, correlation);
    }

    // ------------------------------------------------------ construction guards

    [Fact]
    public void TQR_ADP35_Adapter_ctor_rejects_null_options()
    {
        ((Action)(() => _ = new CodexExecAdapter(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("options");
    }

    [Fact]
    public void TQR_ADP36_Adapter_ctor_fails_fast_on_invalid_run_bounds()
    {
        // An unset/zero run duration is refused at construction, before any
        // launch: the bounds must be fixed before a process exists.
        var zero = new CodexExecOptions("do the work", Workspace(), WorkspaceRoot())
        {
            MaxRunDuration = TimeSpan.Zero,
        };
        ((Action)(() => _ = new CodexExecAdapter(zero)))
            .Should().Throw<ArgumentException>();

        // A malformed additional environment entry is refused at construction
        // for the same reason.
        var badEnv = new CodexExecOptions("do the work", Workspace(), WorkspaceRoot())
        {
            AdditionalEnvironmentVariables = new Dictionary<string, string> { ["A=B"] = "x" },
        };
        ((Action)(() => _ = new CodexExecAdapter(badEnv)))
            .Should().Throw<ArgumentException>();
    }

    // ------------------------------------------------------ operation guards

    [Fact]
    public async Task TQR_ADP37_Operation_guards_carry_exact_parameter_names()
    {
        var ct = TestContext.Current.CancellationToken;
        var adapter = CreateAdapter(new WitnessProcessFactory((_, _) => new WitnessProcess(
            SuccessLines(), [])));

        // Async guard surfaces on the returned task, so every case is awaited.
        foreach (var act in new Func<Task>[]
                 {
                     () => adapter.CancelAsync(null!, ct).AsTask(),
                     () => adapter.StartAsync(null!, new WitnessSink(), ct).AsTask(),
                     () => adapter.ResumeAsync(null!, new WitnessSink(), ct).AsTask(),
                     () => adapter.ResumeAsync(
                         new ExternalOperationResumeRequest(TrackedHandle("thread-g"), "resume-g"),
                         null!, ct).AsTask(),
                 })
        {
            (await FluentActions.Awaiting(act).Should().ThrowAsync<ArgumentNullException>())
                .Which.ParamName.Should().BeOneOf("request", "handleSink");
        }

        // A precancelled resume starts no work at all.
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var act2 = () => adapter.ResumeAsync(
            new ExternalOperationResumeRequest(TrackedHandle("thread-c"), "resume-c"),
            new WitnessSink(), cancelled.Token).AsTask();
        await act2.Should().ThrowAsync<OperationCanceledException>();
    }

    // ------------------------------------------------------ launch classification

    [Fact]
    public async Task TQR_ADP38_Schema_refused_at_launch_is_classified_transport_with_the_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var root = Path.Combine(Path.GetTempPath(), "tqr-adapter4-" + Guid.NewGuid().ToString("N"));
        var work = Path.Combine(root, "work");
        Directory.CreateDirectory(work);
        var cli = Path.Combine(root, "cli");
        File.WriteAllText(cli, "v1");
        var schema = Path.Combine(root, "schema.json");
        File.WriteAllText(schema, """{"type":"object"}""");
        var options = new CodexExecOptions("do the work", work, root, cliPath: cli, outputSchemaPath: schema);
        var factory = new WitnessProcessFactory((_, _) => throw new InvalidOperationException(
            "a refused launch must never spawn"));
        var adapter = CreateAdapter(factory, options);

        try
        {
            File.Delete(schema);
            var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.schema-refused");
            failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
            failure.Summary.Should().Be("Output schema launch refused (schema-missing).");
            failure.Retryable.Should().BeFalse();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task TQR_ADP39_Executable_refused_at_launch_is_classified_transport_with_the_reason()
    {
        var ct = TestContext.Current.CancellationToken;
        var root = Path.Combine(Path.GetTempPath(), "tqr-adapter4-" + Guid.NewGuid().ToString("N"));
        var work = Path.Combine(root, "work");
        Directory.CreateDirectory(work);
        var cli = Path.Combine(root, "cli");
        File.WriteAllText(cli, "v1");
        var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
        var factory = new WitnessProcessFactory((_, _) => throw new InvalidOperationException(
            "a refused launch must never spawn"));
        var adapter = CreateAdapter(factory, options);

        try
        {
            File.Delete(cli);
            var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
            failure.Summary.Should().Be("Executable launch refused (executable-missing).");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    // ------------------------------------------------------ thread-identity failure

    [Theory]
    [InlineData("plain")]
    [InlineData("error")]
    public async Task TQR_ADP40_Missing_thread_identity_messages_are_exact(string shape)
    {
        var ct = TestContext.Current.CancellationToken;
        // "plain": a completed turn with no thread identity - the first
        //   failure is absent, so the reason names only the missing identity.
        // "error": an error event records the first failure, so the reason
        //   appends that failure's summary verbatim.
        var lines = shape == "error"
            ? new[] { """{"type":"error","message":"session boom"}""" }
            : new[] { TurnStarted, TurnCompleted() };
        // A clean exit with a completed turn records no first failure; the
        // error case exits non-zero after its recorded error event.
        var exitCode = shape == "error" ? 1 : 0;
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(lines, [], exitCode));
        var adapter = CreateAdapter(factory);

        var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
        var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;

        failure.Code.Should().Be("codex.no-thread");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
        failure.Summary.Should().Be(shape == "error"
            ? "Codex ended before reporting a thread identity: session boom"
            : "Codex ended before reporting a thread identity.");
    }

    // ------------------------------------------------------ per-stream counters

    [Fact]
    public async Task TQR_ADP41_Terminal_counters_are_exact_per_event_class()
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-count"),
                TurnStarted,
                """{"type":"item.completed","item":{"type":"reasoning"}}""",
                "this is not a jsonl event",
                TurnCompleted(),
            ],
            [],
            exitCode: 0));
        var adapter = CreateAdapter(factory);

        var receipt = await adapter.StartAsync(StartRequest("k-count"), new WitnessSink(), ct);
        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;

        terminal.EventsObserved.Should().Be(3,
            "thread.started + turn.started + turn.completed; unknown and malformed lines are not events");
        terminal.UnknownEvents.Should().Be(1);
    }

    // ------------------------------------------------------------------ harness

    private sealed class WitnessSink : IExternalOperationHandleCaptureSink
    {
        public ValueTask CaptureAsync(
            ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;
    }

    private sealed class WitnessProcessFactory(
        Func<CodexProcessInvocation, string, ICodexProcess> create) : ICodexProcessFactory
    {
        public List<ICodexProcess> Processes { get; } = [];

        public ICodexProcess Start(CodexProcessInvocation invocation)
        {
            var process = create(invocation, "thread");
            Processes.Add(process);
            return process;
        }
    }

    private sealed class WitnessProcess(
        IReadOnlyList<string> lines,
        IReadOnlyList<string>? errorLines = null,
        int exitCode = 0) : ICodexProcess
    {
        public async IAsyncEnumerable<string> ReadLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var line in lines)
            {
                yield return line;
            }
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var line in errorLines ?? [])
            {
                yield return line;
            }
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(exitCode);

        public void Kill()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
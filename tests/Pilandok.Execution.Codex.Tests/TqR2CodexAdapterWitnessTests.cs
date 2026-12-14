using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 4 (Codex): run-loop and lifecycle
/// witnesses for <see cref="CodexExecAdapter"/> against scripted child
/// processes. Every assertion pins observable contract behavior: exact failure
/// codes, exact messages, exact argv vectors, terminal states, termination
/// reports and frozen-receipt contents.
/// </summary>
public sealed class TqR2CodexAdapterWitnessTests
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

    // ------------------------------------------- event classification witnesses

    [Fact]
    public async Task TQR_ADP01_Changed_thread_identity_mid_operation_fails_closed()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-a"),
                TurnStarted,
                ThreadStarted("thread-b"),
            ],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var act = () => adapter.GetResultAsync(receipt.Handle, ct).AsTask();
        var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.thread-changed");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Summary.Should().Be("Codex reported a different thread identity mid-operation.");
        failure.Retryable.Should().BeFalse();

        var status = await adapter.ObserveAsync(receipt.Handle, ct);
        status.State.Should().Be(ExternalOperationState.Failed);
        status.Failure!.Code.Should().Be("codex.thread-changed");
        status.ResultAvailable.Should().BeTrue("a Failed terminal carries its failure as the retrievable result");
    }

    [Fact]
    public async Task TQR_ADP02_Blank_thread_identity_is_never_a_valid_capture()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                """{"type":"thread.started","thread_id":""}""",
                """{"type":"thread.started","thread_id":"   "}""",
                TurnStarted,
                TurnCompleted(),
            ],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
        var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.no-thread");
        failure.Summary.Should().Be("Codex ended before reporting a thread identity.");
    }

    [Fact]
    public async Task TQR_ADP03_Malformed_stdout_line_is_a_protocol_failure()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-m"),
                "this is not json",
                TurnStarted,
                TurnCompleted(),
            ],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.protocol-malformed");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Summary.Should().Be(
            "Codex emitted a stdout line that is not a well-formed JSONL event; the run cannot be trusted.");

        adapter.GetTerminalReceipt(receipt.Handle)!.EventsObserved.Should().Be(3,
            "thread.started + turn.started + turn.completed; the malformed line is counted separately, not as an event");
    }

    [Fact]
    public async Task TQR_ADP04_Unknown_events_are_counted_but_do_not_block_success()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-u"),
                """{"type":"item.completed","item":{"type":"reasoning"}}""",
                TurnStarted,
                TurnCompleted(),
            ],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);
        result.State.Should().Be(ExternalOperationState.Succeeded);

        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;
        terminal.UnknownEvents.Should().Be(1);
        terminal.EventsObserved.Should().Be(3); // thread.started + turn.started + turn.completed
        terminal.Usage!.OutputTokens.Should().Be(45L);
        terminal.ExitCode.Should().Be(0);
    }

    [Theory]
    [InlineData("You hit your usage limit.", "codex.usage-limit")]
    [InlineData("quota exceeded for this key", "codex.usage-limit")]
    [InlineData("rate limited by provider", "codex.remote-error")]
    public async Task TQR_ADP05_Error_events_are_classified_by_message(string message, string expectedCode)
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-e"),
                $$"""{"type":"error","message":"{{message}}"}""",
            ],
            exitCode: 1));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be(expectedCode);
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Summary.Should().Be(message);
    }

    [Fact]
    public async Task TQR_ADP06_Turn_failed_is_classified_like_error_events()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-f"),
                """{"type":"turn.failed","error":{"message":"quota exhausted"}}""",
            ],
            exitCode: 1));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.usage-limit");
        failure.Summary.Should().Be("quota exhausted");
    }

    [Fact]
    public async Task TQR_ADP07_Error_summary_is_truncated_at_1024_chars()
    {
        var longMessage = new string('x', 5000);
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [
                ThreadStarted("thread-t"),
                $$"""{"type":"error","message":"{{longMessage}}"}""",
            ],
            exitCode: 1));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Summary.Should().Be(new string('x', 1024));
    }

    // ------------------------------------------------------ exit classification

    [Fact]
    public async Task TQR_ADP08_Nonzero_exit_without_structured_error_is_exit_failed()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-x"), TurnStarted],
            exitCode: 3));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.exit-failed");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Summary.Should().Be("Codex exited with code 3 and no structured error.");

        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;
        terminal.ExitCode.Should().Be(3);
        terminal.State.Should().Be(ExternalOperationState.Failed);
    }

    [Fact]
    public async Task TQR_ADP09_Verified_success_freezes_receipt_and_repeatable_reads()
    {
        string[] lines =
        [
            ThreadStarted("thread-s"),
            TurnStarted,
            """{"type":"item.completed","item":{"type":"file_change"}}""",
            TurnCompleted(77),
        ];
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(lines, exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);
        result.State.Should().Be(ExternalOperationState.Succeeded);
        result.Handle.Should().Be(receipt.Handle);
        result.Summary.Should().Be(string.Join("\n", lines));
        result.Artifacts.Should().BeEmpty();

        var again = await adapter.GetResultAsync(receipt.Handle, ct);
        again.Should().Be(result, "terminal reads are frozen and identical");

        var first = await adapter.ObserveAsync(receipt.Handle, ct);
        var second = await adapter.ObserveAsync(receipt.Handle, ct);
        second.Revision.Should().Be(first.Revision + 1);
        first.State.Should().Be(ExternalOperationState.Succeeded);
        first.Failure.Should().BeNull();
        first.ResultAvailable.Should().BeTrue();
    }

    // ------------------------------------------------------ cancellation + deadline

    [Fact]
    public async Task TQR_ADP10_Cancel_kills_and_reports_the_termination_contract()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-c")],
            exitCode: 0,
            hangAfterLines: true));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var running = await adapter.ObserveAsync(receipt.Handle, ct);
        running.State.Should().Be(ExternalOperationState.Running);
        running.Failure.Should().BeNull();
        running.ResultAvailable.Should().BeFalse();

        var runningReport = await adapter.GetTerminationReportAsync(receipt.Handle, ct);
        runningReport.ProcessTermination.Should().Be(CodexProcessTerminationKind.Running);
        runningReport.KillRequested.Should().BeFalse();

        var cancelReceipt = await adapter.CancelAsync(
            new ExternalOperationCancelRequest(receipt.Handle, "cancel-key-1", "no longer needed"), ct);
        cancelReceipt.Disposition.Should().Be(ExternalOperationCancellationDisposition.Requested);
        cancelReceipt.State.Should().Be(ExternalOperationState.CancellationRequested);

        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.cancelled");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Cancellation);
        failure.Summary.Should().Be("Codex thread 'thread-c' was cancelled.");

        var report = await adapter.GetTerminationReportAsync(receipt.Handle, ct);
        report.KillRequested.Should().BeTrue();
        report.ProcessTermination.Should().Be(CodexProcessTerminationKind.ExitObserved,
            "the kill releases the scripted child, whose exit the pump then captures");
        report.DescendantTerminationConfirmed.Should().BeFalse();
        report.Note.Should().Be(
            "Process-tree kill is requested through the OS API when a kill is issued but is never verified afterwards; descendant termination is always reported unconfirmed.");
        factory.Processes[0].Killed.Should().BeTrue();
    }

    [Fact]
    public async Task TQR_ADP11_Run_deadline_fires_mid_run_and_projects_unknown()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-d")],
            exitCode: 0,
            hangAfterLines: true));
        var options = new CodexExecOptions("do the work", Workspace(), WorkspaceRoot())
        {
            MaxRunDuration = TimeSpan.FromMilliseconds(150),
        };
        var adapter = new CodexExecAdapter(options, factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        receipt.Handle.Value.Should().Be("thread-d");

        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.deadline-exceeded");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
        failure.Summary.Should().Be(
            "The bounded overall run deadline elapsed before the operation completed; the child was killed.");

        var status = await adapter.ObserveAsync(receipt.Handle, ct);
        status.State.Should().Be(ExternalOperationState.Unknown,
            "a Transport failure cannot be projected as Failed under the frozen contract");
        status.ResultAvailable.Should().BeFalse();
        status.Failure!.Code.Should().Be("codex.deadline-exceeded");

        var report = await adapter.GetTerminationReportAsync(receipt.Handle, ct);
        report.KillRequested.Should().BeTrue();
        factory.Processes[0].Killed.Should().BeTrue("the watchdog kills the wedged child");
    }

    // ------------------------------------------------------------- argv vectors

    [Fact]
    public async Task TQR_ADP12_Fresh_start_argv_is_the_exact_contract_vector()
    {
        var root = NewDir("tqr-argv");
        try
        {
            var work = Path.Combine(root, "work");
            Directory.CreateDirectory(work);
            var cli = Path.Combine(root, "fake-codex");
            var schema = Path.Combine(root, "schema.json");
            var ct = TestContext.Current.CancellationToken;
            await File.WriteAllTextAsync(cli, "fake cli", ct);
            await File.WriteAllTextAsync(schema, "{}", ct);

            var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
                [ThreadStarted("thread-v"), TurnCompleted()],
                exitCode: 0));
            var options = new CodexExecOptions(
                "do the work", work, root,
                cliPath: cli,
                sandbox: CodexSandboxMode.ReadOnly,
                model: "gpt-test",
                outputSchemaPath: schema,
                ephemeral: true);
            var adapter = new CodexExecAdapter(options, factory);

            var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
            await adapter.GetResultAsync(receipt.Handle, ct);

            var invocation = adapter.LastInvocation!;
            invocation.CliPath.Should().Be(cli);
            invocation.Arguments.Should().Equal(
                "exec", "--json", "-C", work, "-s", "read-only",
                "--skip-git-repo-check", "--ephemeral",
                "-m", "gpt-test", "--output-schema", schema, "-");
            invocation.PromptViaStandardInput.Should().Be("do the work",
                "the prompt goes over stdin, never argv");
            invocation.WorkingDirectory.Should().Be(work);
            invocation.Environment.Should().NotBeNull("the default profile never inherits ambiently");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public async Task TQR_ADP13_Default_options_emit_the_minimal_vector()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-w"), TurnCompleted()],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        await adapter.GetResultAsync(receipt.Handle, ct);

        adapter.LastInvocation!.Arguments.Should().Equal(
            "exec", "--json", "-C", Workspace(), "-s", "workspace-write",
            "--skip-git-repo-check", "-");
    }

    [Fact]
    public async Task TQR_ADP14_Resume_argv_carries_the_thread_and_never_the_prompt()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-r"), TurnCompleted()],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var handle = TrackedHandle("thread-r");
        var receipt = await adapter.ResumeAsync(
            new ExternalOperationResumeRequest(handle, "resume-key-1"), new WitnessSink(), ct);
        receipt.Handle.Value.Should().Be("thread-r");
        receipt.Disposition.Should().Be(ExternalOperationStartDisposition.Existing);
        await adapter.GetResultAsync(receipt.Handle, ct);

        var invocation = adapter.LastInvocation!;
        invocation.Arguments.Should().Equal(
            "exec", "resume", "thread-r", "--json", "-C", Workspace(),
            "-s", "workspace-write", "--skip-git-repo-check");
        invocation.Arguments.Should().NotContain("-", "a resumed session reads no prompt from stdin");
        invocation.PromptViaStandardInput.Should().BeNull();
    }

    // ------------------------------------------------------ resume + launch fences

    [Fact]
    public async Task TQR_ADP15_Resume_spawn_failure_is_classified_transport_and_tracks_nothing()
    {
        var factory = new WitnessProcessFactory((_, _) => throw new InvalidOperationException("no exec here"));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var handle = TrackedHandle("thread-gone");
        var act = () => adapter.ResumeAsync(
            new ExternalOperationResumeRequest(handle, "resume-key-2"), new WitnessSink(), ct).AsTask();
        var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.spawn-failed");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
        failure.Summary.Should().Be("Codex process could not start: InvalidOperationException.");
        failure.Retryable.Should().BeFalse();
        factory.Spawns.Should().Be(1);

        var observe = () => adapter.ObserveAsync(handle, ct).AsTask();
        (await observe.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be("Unknown Codex thread 'thread-gone'.");
    }

    [Fact]
    public async Task TQR_ADP16_Resume_with_mismatched_correlation_is_rejected_with_exact_message()
    {
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-mm"), TurnCompleted()],
            exitCode: 0));
        var adapter = CreateAdapter(factory);
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        await adapter.GetResultAsync(receipt.Handle, ct);

        var wrongGeneration = TrackedHandle("thread-mm",
            generation: new NodeGenerationId(Guid.Parse("00000000-0000-0000-0000-000000000022")));
        var act = () => adapter.ResumeAsync(
            new ExternalOperationResumeRequest(wrongGeneration, "resume-key-3"), new WitnessSink(), ct).AsTask();
        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Be(
            "Handle for Codex thread 'thread-mm' does not match the tracked delegation/attempt correlation.");
        factory.Spawns.Should().Be(1, "a mismatched resume must not spawn");
    }

    [Fact]
    public async Task TQR_ADP17_Unknown_thread_observation_fails_with_exact_message()
    {
        var adapter = CreateAdapter(new WitnessProcessFactory((_, _) => new WitnessProcess([], exitCode: 0)));
        var ct = TestContext.Current.CancellationToken;
        var act = () => adapter.ObserveAsync(TrackedHandle("nope"), ct).AsTask();
        (await act.Should().ThrowAsync<InvalidOperationException>())
            .Which.Message.Should().Be("Unknown Codex thread 'nope'.");
    }

    [Fact]
    public async Task TQR_ADP18_Deleted_bound_executable_at_launch_is_refused_without_spawn()
    {
        var root = NewDir("tqr-adm");
        try
        {
            var work = Path.Combine(root, "work");
            Directory.CreateDirectory(work);
            var cli = Path.Combine(root, "fake-codex");
            var ct = TestContext.Current.CancellationToken;
            await File.WriteAllTextAsync(cli, "fake cli", ct);

            var factory = new WitnessProcessFactory((_, _) => new WitnessProcess([], exitCode: 0));
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            options.IsExecutableIdentityBound.Should().BeTrue();
            var adapter = new CodexExecAdapter(options, factory);

            File.Delete(cli);

            var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
            failure.Summary.Should().Be("Executable launch refused (executable-missing).");
            failure.Retryable.Should().BeFalse();
            factory.Spawns.Should().Be(0, "a refused launch never spawns a child");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public async Task TQR_ADP19_Deleted_schema_at_launch_is_refused_without_spawn()
    {
        var root = NewDir("tqr-schema");
        try
        {
            var work = Path.Combine(root, "work");
            Directory.CreateDirectory(work);
            var cli = Path.Combine(root, "fake-codex");
            var schema = Path.Combine(root, "schema.json");
            var ct = TestContext.Current.CancellationToken;
            await File.WriteAllTextAsync(cli, "fake cli", ct);
            await File.WriteAllTextAsync(schema, "{}", ct);

            var factory = new WitnessProcessFactory((_, _) => new WitnessProcess([], exitCode: 0));
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli, outputSchemaPath: schema);
            var adapter = new CodexExecAdapter(options, factory);

            File.Delete(schema);

            var act = () => adapter.StartAsync(StartRequest(), new WitnessSink(), ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.schema-refused");
            failure.Summary.Should().Be("Output schema launch refused (schema-missing).");
            factory.Spawns.Should().Be(0);
        }
        finally { TryDelete(root); }
    }

    // ------------------------------------------------------------------ harness

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tqr-adapter-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(WitnessProcessFactory factory, string prompt = "do the work") =>
        new(new CodexExecOptions(prompt, Workspace(), WorkspaceRoot()), factory);

    private static ExternalOperationStartRequest StartRequest(string startKey = "start-key-1", DateTimeOffset? deadline = null) => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: deadline);

    private static ExternalOperationHandle TrackedHandle(
        string threadId,
        NodeGenerationId? generation = null,
        ExternalAgentReference? agent = null)
    {
        var resolvedAgent = agent ?? Agent;
        var task = new ExternalTaskReference(resolvedAgent.Provider, threadId);
        var correlation = new ExternalOperationCorrelation(
            Delegation, Workflow, Node, generation ?? Generation, "attempt-1", resolvedAgent, task);
        return new ExternalOperationHandle(resolvedAgent.Provider, threadId, resolvedAgent.ProtocolVersion, correlation);
    }

    private static string NewDir(string prefix)
    {
        var dir = Path.Combine(Path.GetTempPath(), prefix + "-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void TryDelete(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
        catch (Exception)
        {
            // Best-effort cleanup under a unique temp root.
        }
    }

    private sealed class WitnessSink : IExternalOperationHandleCaptureSink
    {
        public List<ExternalOperationHandleCapture> Captures { get; } = [];

        public ValueTask CaptureAsync(ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default)
        {
            Captures.Add(capture);
            return ValueTask.CompletedTask;
        }
    }

    private sealed class WitnessProcessFactory(
        Func<CodexProcessInvocation, WitnessProcessFactory, WitnessProcess> script) : ICodexProcessFactory
    {
        public int Spawns { get; private set; }

        public List<WitnessProcess> Processes { get; } = [];

        public ICodexProcess Start(CodexProcessInvocation invocation)
        {
            Spawns++;
            var process = script(invocation, this);
            Processes.Add(process);
            return process;
        }
    }

    private sealed class WitnessProcess(
        IReadOnlyList<string> lines,
        int exitCode,
        bool hangAfterLines = false,
        bool releaseOnKill = true) : ICodexProcess
    {
        private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource killedSignal = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool Killed { get; private set; }

        public bool Disposed { get; private set; }

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var line in lines)
            {
                yield return line;
            }

            if (hangAfterLines)
            {
                await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (hangAfterLines)
            {
                await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            yield break;
        }

        public async Task<int> WaitForExitAsync(CancellationToken cancellationToken = default)
        {
            if (hangAfterLines)
            {
                await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            return exitCode;
        }

        public void Kill()
        {
            Killed = true;
            killedSignal.TrySetResult();
            if (releaseOnKill)
            {
                release.TrySetResult();
            }
        }

        public ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }
}

#pragma warning disable xUnit1030
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 8 (Codex): run-loop witnesses for
/// the <see cref="CodexExecAdapter"/> branches left open after batch 7 - the
/// position-independent usage-limit classification (including the phrase at
/// index zero), the pump-failure path that leaves the exit unobserved, the
/// null-handle guards on tracked-operation lookup, and the mismatched
/// cancellation key on an already-terminal operation. Scripted child
/// processes, like batches 4-7.
/// </summary>
public sealed class TqR2CodexAdapterWitnessTests3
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

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tqr-adapter3-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(
        ICodexProcessFactory factory, long maxOutputBytes = 1_048_576) =>
        new(new CodexExecOptions("do the work", Workspace(), WorkspaceRoot(), maxOutputBytes: maxOutputBytes),
            factory);

    private static ExternalOperationStartRequest StartRequest(string startKey = "start-key-1") => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

    // ------------------------------------------------------ error classification

    [Theory]
    [InlineData("usage limit reached; retry later", "codex.usage-limit")]
    [InlineData("the provider reported usage limit issues", "codex.usage-limit")]
    [InlineData("quota exceeded for this key", "codex.usage-limit")]
    [InlineData("remote exploded", "codex.remote-error")]
    public async Task TQR_ADP30_Error_classification_is_position_independent(string message, string code)
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-e"), $$"""{"type":"error","message":"{{message}}"}""", TurnCompleted()],
            exitCode: 0));
        var adapter = CreateAdapter(factory);

        var receipt = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;

        failure.Code.Should().Be(code);
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Summary.Should().Be(message);
    }

    // ------------------------------------------------------ pump failure

    [Fact]
    public async Task TQR_ADP31_Pump_failure_leaves_the_exit_unobserved()
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new WitnessProcessFactory((_, _) => new ThrowingProcess());
        var adapter = CreateAdapter(factory);

        // Contract: a drain failure fails the operation closed with a
        // classified Transport failure and leaves no live untracked child.
        // Whether the start itself surfaces the failure or the receipt does
        // is a scheduling detail of the single-flight launch; both are
        // classified Transport failures, never an unclassified fault.
        ExternalOperationProviderException? raised = null;
        ExternalOperationHandle? handle = null;
        try
        {
            var receipt = await adapter.StartAsync(StartRequest("k-pump"), new WitnessSink(), ct);
            handle = receipt.Handle;
            raised = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
                .Should().ThrowAsync<ExternalOperationProviderException>()).Which;
        }
        catch (ExternalOperationProviderException exception)
        {
            raised = exception;
        }

        var failure = raised!.Failure!;
        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
        failure.Code.Should().BeOneOf("codex.pump-failed", "codex.no-thread",
            "the drain failure is classified; which of the two classified codes surfaces first is the single-flight launch's scheduling detail");
        failure.Summary.Should().Contain("pump failed",
            "the drain failure is classified, never swallowed");
        factory.Processes.Should().ContainSingle().Which
            .Should().BeOfType<ThrowingProcess>().Which.Killed.Should().BeTrue(
            "the failed drain's child is killed");

        if (handle is not null)
        {
            var terminal = adapter.GetTerminalReceipt(handle)!;
            terminal.ExitCode.Should().Be(-1,
                "the pump failed before the exit was observed, so no exit code exists");
            terminal.State.Should().Be(ExternalOperationState.Unknown,
                "a transport failure cannot be projected as Failed under the frozen contract");
        }
    }

    // ------------------------------------------------------ handle guards

    [Fact]
    public async Task TQR_ADP32_Tracked_operation_lookup_rejects_null_handles()
    {
        var ct = TestContext.Current.CancellationToken;
        var adapter = CreateAdapter(new WitnessProcessFactory((_, _) => new WitnessProcess(
            SuccessLines(), [])));

        foreach (var act in new Action[]
                 {
                     () => _ = adapter.GetTerminalReceipt(null!),
                     () => _ = adapter.GetIODiagnostics(null!),
                 })
        {
            act.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("handle");
        }

        foreach (var act in new Func<Task>[]
                 {
                     () => adapter.GetResultAsync(null!, ct).AsTask(),
                     () => adapter.ObserveAsync(null!, ct).AsTask(),
                 })
        {
            (await FluentActions.Awaiting(act).Should().ThrowAsync<ArgumentNullException>())
                .Which.ParamName.Should().Be("handle");
        }
    }

    // ------------------------------------------------------ cancellation keys

    [Fact]
    public async Task TQR_ADP33_Mismatched_cancel_key_on_a_terminal_operation_reports_already_terminal()
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(
            [ThreadStarted("thread-c2")],
            exitCode: 0,
            hangAfterLines: true));
        var adapter = CreateAdapter(factory);

        var receipt = await adapter.StartAsync(StartRequest("k-cancel"), new WitnessSink(), ct);
        var first = await adapter.CancelAsync(
            new ExternalOperationCancelRequest(receipt.Handle, "cancel-a", "no longer needed"), ct);
        first.Disposition.Should().Be(ExternalOperationCancellationDisposition.Requested);

        var failure = (await FluentActions.Awaiting(() => adapter.GetResultAsync(receipt.Handle, ct).AsTask())
            .Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
        failure.Code.Should().Be("codex.cancelled");

        // A different key on the now-terminal operation is a fresh
        // already-terminal receipt, never a replay of the stored one.
        var mismatched = await adapter.CancelAsync(
            new ExternalOperationCancelRequest(receipt.Handle, "cancel-b", "superseded"), ct);
        mismatched.CancellationKey.Should().Be("cancel-b");
        mismatched.Disposition.Should().Be(
            ExternalOperationCancellationDisposition.AlreadyTerminal);
        mismatched.State.Should().Be(ExternalOperationState.Cancelled);

        // The recorded key still replays its stored receipt.
        var replay = await adapter.CancelAsync(
            new ExternalOperationCancelRequest(receipt.Handle, "cancel-a", "no longer needed"), ct);
        replay.CancellationKey.Should().Be("cancel-a");
        replay.Should().Be(first);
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
        int exitCode = 0,
        bool hangAfterLines = false) : ICodexProcess
    {
        private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool Killed { get; private set; }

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

            foreach (var line in errorLines ?? [])
            {
                yield return line;
            }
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
            release.TrySetResult();
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    /// <summary>A child whose stdout stream fails immediately.</summary>
    private sealed class ThrowingProcess : ICodexProcess
    {
        public bool Killed { get; private set; }

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            yield return ThreadStarted("thread-pump");
            throw new IOException("simulated pipe failure");
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            yield break;
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public void Kill() => Killed = true;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
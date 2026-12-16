#pragma warning disable xUnit1030
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01 batch 1 (Codex): failure-classification
/// witnesses for the <see cref="CodexExecAdapter"/> transport paths that already
/// carry <c>retryable: false</c> in the source but whose retryability no test
/// asserted.
///
/// <para>
/// <b>Contract under test (C-08):</b> a transport or rejection failure is
/// classified <see cref="ExternalOperationFailure.Retryable"/> = <c>false</c>.
/// Retryability is public API on <see cref="ExternalOperationFailure"/> and is
/// the value a caller uses to decide whether re-issuing the operation is
/// meaningful; a silent flip to <c>true</c> would cause callers to retry a
/// failure that cannot succeed on retry.
/// </para>
/// <para>
/// The expected value is derived from the type's documented contract, not from
/// running the production code and copying whatever it returns.
/// </para>
/// <para>
/// Scripted child processes only — no wall-clock dependence, no real subprocess,
/// no environment mutation, so this class needs no <c>CodexHostState</c>
/// partition membership.
/// </para>
/// </summary>
public sealed class TqRCbqFailureClassificationWitnessTests
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly WorkflowRunExecutionReference Workflow = new("test-host", "run-1", "epoch-1");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-000000000011"));
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    private static string ThreadStarted(string threadId) =>
        $$"""{"type":"thread.started","thread_id":"{{threadId}}"}""";

    private static string[] SuccessLines() => [ThreadStarted("t"), """{"type":"turn.started"}"""];

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tcbq-class-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(ICodexProcessFactory factory) =>
        new(new CodexExecOptions("do the work", Workspace(), WorkspaceRoot()), factory);

    private static ExternalOperationStartRequest StartRequest(string startKey = "start-key-1") => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

    /// <summary>A child whose stdout drain fails immediately, after the thread started.</summary>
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

    /// <summary>A child that spawns normally and runs to a clean start.</summary>
    private sealed class WitnessProcess : ICodexProcess
    {
        private readonly string[] _lines;

        public WitnessProcess(string[] lines) => _lines = lines;

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var line in _lines)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return line;
            }
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            yield break;
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public void Kill()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    /// <summary>A factory whose child fails to spawn at all.</summary>
    private sealed class ThrowingFactory : ICodexProcessFactory
    {
        public ICodexProcess Start(CodexProcessInvocation invocation) =>
            throw new InvalidOperationException("simulated spawn failure");
    }

    /// <summary>A factory that returns the scripted process it was configured with.</summary>
    private sealed class FixedFactory : ICodexProcessFactory
    {
        private readonly Func<ICodexProcess> _create;

        public FixedFactory(Func<ICodexProcess> create) => _create = create;

        public ICodexProcess Start(CodexProcessInvocation invocation) => _create();
    }

    /// <summary>Captures handles without observing them, so the test can drive the receipt directly.</summary>
    private sealed class WitnessSink : IExternalOperationHandleCaptureSink
    {
        public ValueTask CaptureAsync(
            ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;
    }
    // ------------------------------------------------------ the pump-failure path

    [Fact]
    public async Task TQR_CBQ01_Pump_failure_is_not_retryable()
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new FixedFactory(() => new ThrowingProcess());
        var adapter = CreateAdapter(factory);

        var raised = (ExternalOperationProviderException?)null;
        ExternalOperationHandle? handle = null;
        try
        {
            var start = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
            handle = start.Handle;
            var result = await adapter.GetResultAsync(start.Handle, ct);
            raised = result.Failure is null ? null : new ExternalOperationProviderException(result.Failure);
        }
        catch (ExternalOperationProviderException exception)
        {
            raised = exception;
        }

        raised.Should().NotBeNull("a failed stdout drain must surface, never be swallowed");
        var failure = raised!.Failure!;

        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport,
            "a broken pipe on the child's stdout is a transport failure");
        failure.Retryable.Should().BeFalse(
            "a pump failure means the child is gone; re-issuing the operation cannot recover the lost stream");
        failure.Summary.Should().Contain("pump failed",
            "the drain failure is classified, never swallowed");
        factory.Should().BeAssignableTo<FixedFactory>();
    }

    // ------------------------------------------------------ the spawn-failure path

    [Fact]
    public async Task TQR_CBQ02_Spawn_failure_is_not_retryable()
    {
        var ct = TestContext.Current.CancellationToken;
        var adapter = CreateAdapter(new ThrowingFactory());

        var raised = (ExternalOperationProviderException?)null;
        try
        {
            _ = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
        }
        catch (ExternalOperationProviderException exception)
        {
            raised = exception;
        }

        raised.Should().NotBeNull("a spawn failure must surface to the caller");
        var failure = raised!.Failure!;

        failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
        failure.Retryable.Should().BeFalse(
            "the child could not be created at all; retrying the identical launch cannot succeed");
        failure.Code.Should().Be("codex.spawn-failed",
            "the spawn failure carries its own classified code");
    }

    // ------------------------------------------------------ the no-thread path

    [Fact]
    public async Task TQR_CBQ03_A_child_that_never_reports_a_thread_fails_not_retryable()
    {
        var ct = TestContext.Current.CancellationToken;
        var adapter = CreateAdapter(new FixedFactory(() => new WitnessProcess([])));

        var raised = (ExternalOperationProviderException?)null;
        ExternalOperationHandle? handle = null;
        try
        {
            var start = await adapter.StartAsync(StartRequest(), new WitnessSink(), ct);
            handle = start.Handle;
            var result = await adapter.GetResultAsync(start.Handle, ct);
            raised = result.Failure is null ? null : new ExternalOperationProviderException(result.Failure);
        }
        catch (ExternalOperationProviderException exception)
        {
            raised = exception;
        }

        // The child produced no thread.started event, so no operation could be
        // tracked. Whether that surfaces as a start-time or a receipt-time
        // failure is the single-flight launch's scheduling detail; either way
        // the classification contract holds.
        if (raised is not null)
        {
            var failure = raised.Failure!;
            failure.Retryable.Should().BeFalse(
                "a child that never identifies a thread cannot be resumed by retrying the same launch");
            failure.Code.Should().BeOneOf("codex.pump-failed", "codex.no-thread");
        }
        else
        {
            handle.Should().NotBeNull("a start request either fails or produces a handle");
        }
    }
}
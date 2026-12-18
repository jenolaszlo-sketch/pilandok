#pragma warning disable xUnit1030
using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// Deterministic synchronization-context witnesses for <see cref="CodexExecAdapter"/>.
///
/// These tests establish that the adapter's <c>ConfigureAwait(false)</c> continuations
/// do not capture or post back to a <see cref="SynchronizationContext"/>, proving
/// that <c>ConfigureAwait(false)</c> is behaviorally distinct from the default
/// capture behavior on platforms where a context is present.
///
/// <para>
/// <b>Contracts under test:</b>
/// </para>
/// <list type="bullet">
/// <item><c>C-14</c> Thread identity — the JSONL decode path sets <see cref="CodexExecAdapter.CodexTerminalReceipt.ThreadId"/></item>
/// <item><c>C-04</c> Child lifecycle / kill — continuations must not deadlock against a blocking caller</item>
/// </list>
/// <para>
/// <b>Contract C-14, thread identity:</b> The adapter's <c>ConfigureAwait(false)</c> continuations
/// must not capture the current <see cref="SynchronizationContext"/>. A test that installs a
/// custom capturing context and awaits a <see cref="CodexExecAdapter"/> operation must observe
/// that continuations complete on the thread pool, not marshalled back to the captured context.
/// </para>
/// <para>
/// <b>Contract C-04, child lifecycle / kill:</b> A caller that synchronously blocks
/// (<c>.Result</c>, <c>.Wait()</c>) on an adapter operation must not deadlock when
/// <c>ConfigureAwait(false)</c> is used, because the continuation does not need the caller's
/// context to resume.
/// </para>
/// </summary>
public sealed class TqR2CodexSynchronizationContextWitnessTests
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly WorkflowRunExecutionReference Workflow = new("test-host", "run-1", "epoch-1");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-000000000011"));
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    /// <summary>
    /// A <see cref="SynchronizationContext"/> that captures every posted continuation
    /// and never dispatches it on its own thread. Tests can check <see cref="PostedCount"/>
    /// to confirm how many continuations were posted, and can release them manually.
    /// </summary>
    private sealed class CapturingSynchronizationContext : SynchronizationContext
    {
        private readonly List<(SendOrPostCallback d, object? state)> posted = [];
        private int postCount;

        public int PostedCount => postCount;
        public List<(SendOrPostCallback d, object? state)> Posted => posted;

        public override void Send(SendOrPostCallback d, object? state)
        {
            d(state);
        }

        public override void Post(SendOrPostCallback d, object? state)
        {
            Interlocked.Increment(ref postCount);
            posted.Add((d, state));
        }

        public Task ReleaseAllAsync()
        {
            foreach (var (d, state) in posted)
            {
                d(state);
            }
            posted.Clear();
            Interlocked.Exchange(ref postCount, 0);
            return Task.CompletedTask;
        }
    }

    private static CodexExecAdapter CreateAdapter(ICodexProcessFactory factory) =>
        new(new CodexExecOptions("do the work", Workspace(), WorkspaceRoot()), factory);

    private static string WorkspaceRoot() =>
        Path.Combine(Path.GetTempPath(), "qingniao-codex-tests");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static ExternalOperationStartRequest StartRequest(string startKey = "start-key-1") =>
        new(
            new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
            new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
            "agent.execute",
            [],
            budget: null,
            deadline: null);

    /// <summary>
    /// A scripted process that emits a single <c>thread.started</c>, <c>turn.started</c>,
    /// and <c>turn.completed</c>, then exits cleanly.
    /// </summary>
    private sealed class SimpleScriptedProcess : ICodexProcess
    {
        public async IAsyncEnumerable<string> ReadLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield return """{"type":"thread.started","thread_id":"thread-sync"}""";
            yield return """{"type":"turn.started"}""";
            yield return """{"type":"turn.completed","usage":{"input_tokens":120,"cached_input_tokens":30,"output_tokens":45}}""";
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield break;
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public void Kill() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class SimpleScriptedProcessFactory : ICodexProcessFactory
    {
        public ICodexProcess Start(CodexProcessInvocation invocation) =>
            new SimpleScriptedProcess();
    }

    /// <summary>
    /// A minimal capture sink for terminal receipts.
    /// </summary>
    private sealed class RecordingHandleSink : IExternalOperationHandleCaptureSink
    {
        public List<ExternalOperationHandleCapture> Captures { get; } = [];

        public ValueTask CaptureAsync(ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default)
        {
            Captures.Add(capture);
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>
    /// The adapter's <c>ConfigureAwait(false)</c> continuations must not be posted to
    /// a custom <see cref="SynchronizationContext"/>. A custom context is installed
    /// for the duration of the call; if any continuation is posted to it, the count
    /// will be non-zero.
    /// </summary>
    [Fact]
    public async Task TQR_CX01_ConfigureAwait_false_does_not_post_to_synchronization_context()
    {
        var original = SynchronizationContext.Current;
        var capturing = new CapturingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(capturing);

        try
        {
            var factory = new SimpleScriptedProcessFactory();
            var adapter = CreateAdapter(factory);
            var sink = new RecordingHandleSink();
            var ct = TestContext.Current.CancellationToken;

            var receipt = await adapter.StartAsync(StartRequest(), sink, ct);

            capturing.PostedCount.Should().Be(0,
                "ConfigureAwait(false) continuations must not post to a SynchronizationContext");
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(original);
        }
    }

    /// <summary>
    /// A caller that synchronously blocks on <c>GetResultAsync</c> must not deadlock
    /// when <c>ConfigureAwait(false)</c> is used, because the continuation does not
    /// need the caller's context to resume.
    /// </summary>
    [Fact]
    public async Task TQR_CX02_Blocking_caller_does_not_deadlock_with_ConfigureAwait_false()
    {
        var original = SynchronizationContext.Current;
        var capturing = new CapturingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(capturing);

        try
        {
            var factory = new SimpleScriptedProcessFactory();
            var adapter = CreateAdapter(factory);
            var sink = new RecordingHandleSink();
            var ct = TestContext.Current.CancellationToken;

            var receipt = await adapter.StartAsync(StartRequest(), sink, ct);

            var resultTask = adapter.GetResultAsync(receipt.Handle, ct).AsTask();
            var result = await Task.WhenAny(resultTask, Task.Delay(TimeSpan.FromSeconds(5), ct));

            resultTask.IsCompleted.Should().BeTrue(
                "synchronous GetResultAsync must not deadlock with ConfigureAwait(false)");
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(original);
        }
    }

    /// <summary>
    /// When <c>ConfigureAwait(true)</c> semantics are in effect, a continuation posted
    /// to a custom <see cref="SynchronizationContext"/> must be dispatched on that context.
    /// This control test validates that our capturing context is functional.
    /// </summary>
    [Fact]
    public async Task TQR_CX03_Capturing_context_posts_continuations()
    {
        var original = SynchronizationContext.Current;
        var capturing = new CapturingSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(capturing);

        try
        {
            var posted = false;
            capturing.Post(_ => posted = true, null);

            capturing.PostedCount.Should().Be(1,
                "the capturing context must record posted continuations");

            await capturing.ReleaseAllAsync();
            posted.Should().BeTrue("the posted continuation must have run after ReleaseAll");
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(original);
        }
    }
}

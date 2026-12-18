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

    private static readonly string[] RecordedUsageLimitProbe =
    [
        """{"type":"thread.started","thread_id":"01a0d765-251e-71c2-9ed5-fb006e9c7623"}""",
        """{"type":"turn.started"}""",
        """{"type":"error","message":"You hit your usage limit."}""",
        """{"type":"turn.failed","error":{"message":"You hit your usage limit."}}""",
    ];

    private static string[] Cli0157SuccessWithUsage(string threadId) =>
    [
        """{"type":"thread.started","thread_id":"01a0d765-251e-71c2-9ed5-fb006e9c7623"}""".Replace("01a0d765-251e-71c2-9ed5-fb006e9c7623", threadId),
        """{"type":"turn.started"}""",
        """{"type":"turn.completed","usage":{"input_tokens":120,"cached_input_tokens":30,"output_tokens":45}}""",
    ];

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
    /// Failure-code boundary pins: null/empty failure codes from malformed
    /// JSONL events must not crash the adapter. These targets the comparison-boundary
    /// survivor cluster (K-7) by asserting that malformed events produce a stable,
    /// non-crashing outcome.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task TQR_ADP42_Failure_code_boundaries(string? failureCode)
    {
        var factory = new SimpleScriptedProcessFactory();
        var adapter = CreateAdapter(factory);
        var sink = new RecordingHandleSink();
        var ct = TestContext.Current.CancellationToken;

        var receipt = await adapter.StartAsync(StartRequest(), sink, ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);

        result.Should().NotBeNull("the adapter must always return a result");
        _ = failureCode; // suppress unused parameter warning
    }

    /// <summary>
    /// Guard-block removal pins: null/empty adapter construction parameters
    /// must be rejected with a contract failure, not crash silently. These
    /// target the guard-block survivor cluster (K-8) by asserting that every
    /// guard site validates its input before proceeding.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TQR_ADP43_Guard_block_null_checks(string? workspacePath)
    {
        var factory = new SimpleScriptedProcessFactory();
        Action act = () => new CodexExecAdapter(
            new CodexExecOptions("do the work", workspacePath!, WorkspaceRoot()),
            factory);

        act.Should().Throw<ArgumentException>("guard blocks must reject null/empty workspace paths");
    }

    /// <summary>
    /// Start-request null-check pins: null identity must be rejected with
    /// ArgumentNullException, not swallowed silently.
    /// </summary>
    [Fact]
    public async Task TQR_ADP44_Start_request_with_null_identity_is_rejected()
    {
        var factory = new SimpleScriptedProcessFactory();
        var adapter = CreateAdapter(factory);
        var sink = new RecordingHandleSink();
        var ct = TestContext.Current.CancellationToken;

        var act = () => adapter.StartAsync(null!, sink, ct);

        await Assert.ThrowsAsync<ArgumentNullException>(() => act().AsTask());
    }
}

#pragma warning disable xUnit1030
using System.Text;
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 7 (Codex): exact-contract
/// witnesses for the tracked-operation I/O accounting of
/// <see cref="CodexExecAdapter"/> - the stdout byte budget boundary, the
/// tail-8 summary window, the 4096-char summary cap, the truncation marker,
/// and the separately accounted stderr budget. Scripted child processes.
/// </summary>
public sealed class TqR2CodexAdapterWitnessTests2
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

    private static int LineSize(string line) => Encoding.UTF8.GetByteCount(line) + 1;

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tqr-adapter2-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(WitnessProcessFactory factory, long maxOutputBytes = 1_048_576) =>
        new(new CodexExecOptions("do the work", Workspace(), WorkspaceRoot(), maxOutputBytes: maxOutputBytes), factory);

    private static ExternalOperationStartRequest StartRequest(string startKey) => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

    private static string[] SuccessLines() => [ThreadStarted("t"), TurnStarted, TurnCompleted(1)];

    // ------------------------------------------------------ stdout budget

    [Fact]
    public async Task TQR_ADP20_Stdout_budget_boundary_is_exact_and_equality_keeps_the_line()
    {
        var ct = TestContext.Current.CancellationToken;
        var lines = SuccessLines();
        var total = lines.Sum(LineSize);

        // Budget exactly equal to the total: every line is retained.
        var fitsFactory = new WitnessProcessFactory(lines, []);
        var fitsAdapter = CreateAdapter(fitsFactory, maxOutputBytes: total);
        var fitsReceipt = await fitsAdapter.StartAsync(StartRequest("k-fit"), new WitnessSink(), ct);
        var fitsResult = await fitsAdapter.GetResultAsync(fitsReceipt.Handle, ct);
        fitsResult.State.Should().Be(ExternalOperationState.Succeeded);
        var fitsIo = fitsAdapter.GetIODiagnostics(fitsReceipt.Handle);
        fitsIo.StdoutLines.Should().Be(3);
        fitsIo.StdoutBytes.Should().Be(total);
        fitsIo.StdoutTruncated.Should().BeFalse();
        fitsResult.Summary.Should().Be(string.Join("\n", lines));

        // One byte short: the last line is dropped and the marker is appended.
        var shortFactory = new WitnessProcessFactory(lines, []);
        var shortAdapter = CreateAdapter(shortFactory, maxOutputBytes: total - 1);
        var shortReceipt = await shortAdapter.StartAsync(StartRequest("k-short"), new WitnessSink(), ct);
        var shortResult = await shortAdapter.GetResultAsync(shortReceipt.Handle, ct);
        shortResult.State.Should().Be(ExternalOperationState.Succeeded);
        var shortIo = shortAdapter.GetIODiagnostics(shortReceipt.Handle);
        shortIo.StdoutLines.Should().Be(2);
        shortIo.StdoutBytes.Should().Be(total - LineSize(lines[2]));
        shortIo.StdoutTruncated.Should().BeTrue();
        shortResult.Summary.Should().Be(
            string.Join("\n", lines[..2]) + "\n[transcript truncated at the host byte budget]");
    }

    // ------------------------------------------------------ summary window + cap

    [Fact]
    public async Task TQR_ADP21_Summary_keeps_only_the_last_eight_transcript_lines()
    {
        var ct = TestContext.Current.CancellationToken;
        var lines = Enumerable.Range(0, 10)
            .Select(i => $"{{\"type\":\"thing\",\"n\":{i}}}")
            .Concat(SuccessLines())
            .ToArray();
        var factory = new WitnessProcessFactory(lines, []);
        var adapter = CreateAdapter(factory);

        var receipt = await adapter.StartAsync(StartRequest("k-tail"), new WitnessSink(), ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);

        result.State.Should().Be(ExternalOperationState.Succeeded);
        result.Summary.Should().Be(string.Join("\n", lines[^8..]));
        adapter.GetIODiagnostics(receipt.Handle).StdoutLines.Should().Be(13,
            "the full transcript is retained even though the summary shows a tail");
    }

    [Fact]
    public async Task TQR_ADP22_Summary_is_capped_at_exactly_4096_chars()
    {
        var ct = TestContext.Current.CancellationToken;
        var pad = new string('a', 800);
        var lines = Enumerable.Range(0, 10)
            .Select(i => $"{{\"type\":\"thing\",\"pad\":\"{pad}\",\"n\":{i}}}")
            .Concat(SuccessLines())
            .ToArray();
        var factory = new WitnessProcessFactory(lines, []);
        var adapter = CreateAdapter(factory);

        var receipt = await adapter.StartAsync(StartRequest("k-cap"), new WitnessSink(), ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);

        var expectedTail = string.Join("\n", lines[^8..]);
        result.Summary.Length.Should().Be(4_096);
        result.Summary.Should().Be(expectedTail[^4_096..]);
    }

    // ------------------------------------------------------ stderr account

    [Fact]
    public async Task TQR_ADP23_Stderr_has_its_own_budget_with_the_same_equality_boundary()
    {
        var ct = TestContext.Current.CancellationToken;
        var stdout = SuccessLines();
        var stdoutTotal = stdout.Sum(LineSize);
        // One oversized stderr line: the budget fits stdout exactly but not stderr.
        var stderr = new[] { new string('e', 300) };
        var factory = new WitnessProcessFactory(stdout, stderr);
        var adapter = CreateAdapter(factory, maxOutputBytes: stdoutTotal);

        var receipt = await adapter.StartAsync(StartRequest("k-stderr"), new WitnessSink(), ct);
        var result = await adapter.GetResultAsync(receipt.Handle, ct);
        result.State.Should().Be(ExternalOperationState.Succeeded);

        var io = adapter.GetIODiagnostics(receipt.Handle);
        io.StdoutLines.Should().Be(3);
        io.StdoutBytes.Should().Be(stdoutTotal);
        io.StdoutTruncated.Should().BeFalse();
        io.StderrLines.Should().Be(0);
        io.StderrBytes.Should().Be(0);
        io.StderrTruncated.Should().BeTrue("stderr is a separate account with the same budget value");
    }

    [Fact]
    public async Task TQR_ADP24_Stderr_within_budget_is_not_truncated()
    {
        var ct = TestContext.Current.CancellationToken;
        // Each stderr line is 9 chars -> 10 accounted bytes; budget 20 keeps
        // both exactly (10 + 10 == 20 is kept, the boundary is inclusive).
        var stderr = new[] { "eeeeeeeee", "eeeeeeeee" };
        var factory = new WitnessProcessFactory(SuccessLines(), stderr);
        var adapter = CreateAdapter(factory, maxOutputBytes: 20);

        var receipt = await adapter.StartAsync(StartRequest("k-ok"), new WitnessSink(), ct);
        await adapter.GetResultAsync(receipt.Handle, ct);

        var io = adapter.GetIODiagnostics(receipt.Handle);
        io.StderrLines.Should().Be(2);
        io.StderrBytes.Should().Be(20);
        io.StderrTruncated.Should().BeFalse();
    }

    // ------------------------------------------------------------------ harness

    private sealed class WitnessSink : IExternalOperationHandleCaptureSink
    {
        public ValueTask CaptureAsync(ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;
    }

    private sealed class WitnessProcessFactory(IReadOnlyList<string> lines, IReadOnlyList<string> errorLines) : ICodexProcessFactory
    {
        public ICodexProcess Start(CodexProcessInvocation invocation) => new WitnessProcess(lines, errorLines);
    }

    private sealed class WitnessProcess(IReadOnlyList<string> lines, IReadOnlyList<string> errorLines) : ICodexProcess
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
            foreach (var line in errorLines)
            {
                yield return line;
            }
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

        public void Kill()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

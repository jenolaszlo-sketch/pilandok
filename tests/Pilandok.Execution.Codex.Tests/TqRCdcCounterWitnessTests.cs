#pragma warning disable xUnit1030
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01 batch 2 (Codex):
/// protocol-accounting witnesses for the <see cref="CodexExecAdapter"/> drain
/// loop.
///
/// <para>
/// <b>Contracts under test (C-05 output bounds; C-14 thread identity is
/// produced by the same JSONL decode path this file pins):</b>
/// </para>
/// <list type="bullet">
/// <item>a stdout line the adapter cannot parse as a well-formed JSONL event is
/// classified <c>codex.protocol-malformed</c> and can never yield success
/// (first failure wins the terminal outcome);</item>
/// <item>the terminal receipt's <see cref="CodexExecAdapter.CodexTerminalReceipt.Summary"/>
/// is the transcript tail, so a malformed line remains visible in it;</item>
/// <item>valid JSON of an unrecognised event type is counted as an unknown
/// event and does <b>not</b> fail the run.</item>
/// </list>
///
/// <para>
/// <b>Why these witnesses exist.</b> Defect-injection rehearsal during Phase D
/// showed that silencing the malformed-line branch leaves the suite green, so
/// the malformed-line classification was unpinned. The expected values below
/// are derived from the classification contract, not from running the
/// production code and copying its output.
/// </para>
/// </summary>
public sealed class TqRCdcCounterWitnessTests
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly WorkflowRunExecutionReference Workflow = new("test-host", "run-1", "epoch-1");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-000000000011"));
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    private const string MalformedLine = "not json at all";

    private static string ThreadStarted(string threadId) =>
        $$"""{"type":"thread.started","thread_id":"{{threadId}}"}""";

    private const string TurnStarted = """{"type":"turn.started"}""";

    private static string TurnCompleted(int outputTokens = 45) =>
        "{\"type\":\"turn.completed\",\"usage\":{\"input_tokens\":120,\"cached_input_tokens\":30,\"output_tokens\":"
        + outputTokens + "}}";

    private static string WorkspaceRoot() => Path.Combine(Path.GetTempPath(), "tcdc-counter-root");

    private static string Workspace() => Path.Combine(WorkspaceRoot(), "work");

    private static CodexExecAdapter CreateAdapter(WitnessProcessFactory factory) =>
        new(new CodexExecOptions("do the work", Workspace(), WorkspaceRoot()), factory);

    private static ExternalOperationStartRequest StartRequest(string startKey = "start-key-1") => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", startKey, Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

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
            if (errorLines is not null)
            {
                foreach (var line in errorLines)
                {
                    yield return line;
                }
            }
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(exitCode);

        public void Kill()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private static async Task<(CodexExecAdapter Adapter, ExternalOperationStartReceipt Receipt, ExternalOperationProviderException? Raised)>
        RunAsync(IReadOnlyList<string> lines, string startKey)
    {
        var ct = TestContext.Current.CancellationToken;
        var factory = new WitnessProcessFactory((_, _) => new WitnessProcess(lines));
        var adapter = CreateAdapter(factory);
        var raised = (ExternalOperationProviderException?)null;
        ExternalOperationStartReceipt? receipt = null;
        try
        {
            receipt = await adapter.StartAsync(StartRequest(startKey), new WitnessSink(), ct);
            var result = await adapter.GetResultAsync(receipt.Handle, ct);
            raised = result.Failure is null ? null : new ExternalOperationProviderException(result.Failure);
        }
        catch (ExternalOperationProviderException exception)
        {
            raised = exception;
        }

        return (adapter, receipt!, raised);
    }

    // ------------------------------------------------------ malformed-line contract

    [Fact]
    public async Task TQR_CDC01_A_malformed_stdout_line_is_a_classified_protocol_failure()
    {
        var (adapter, receipt, raised) = await RunAsync(
            [ThreadStarted("thread-mal"), TurnStarted, MalformedLine, TurnCompleted()], "k-mal");

        // The malformed line remains visible in the transcript tail, so the
        // failure is attributable by the reader.
        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;
        terminal.State.Should().Be(ExternalOperationState.Failed,
            "a protocol failure can never be projected as success");
        terminal.Summary.Should().Contain(MalformedLine,
            "the transcript tail carries the offending line so the failure is attributable");
    }

    [Fact]
    public async Task TQR_CDC02_Malformed_line_failure_is_not_retryable()
    {
        var (_, _, raised) = await RunAsync([ThreadStarted("thread-mal2"), MalformedLine], "k-mal2");

        raised.Should().NotBeNull("a malformed protocol line must surface");
        var failure = raised!.Failure!;
        failure.Code.Should().Be("codex.protocol-malformed",
            "the malformed-line failure carries its own classified code");
        failure.Kind.Should().Be(ExternalOperationFailureKind.Remote);
        failure.Retryable.Should().BeFalse(
            "retrying the identical launch would reproduce the same malformed stream");
    }

    [Fact]
    public async Task TQR_CDC03_An_unknown_event_type_is_not_a_protocol_failure()
    {
        var (adapter, receipt, _) = await RunAsync(
            [
                ThreadStarted("thread-unk"),
                TurnStarted,
                """{"type":"item.completed","item":{"type":"reasoning"}}""",
                TurnCompleted(),
            ], "k-unk");

        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;
        terminal.State.Should().Be(ExternalOperationState.Succeeded,
            "an unrecognised event type is not a protocol failure");
        terminal.UnknownEvents.Should().Be(1,
            "the unrecognised event is counted, not silently dropped");
        terminal.EventsObserved.Should().Be(3,
            "only the three recognised events count as observed events");
    }

    [Fact]
    public async Task TQR_CDC04_Malformed_takes_precedence_over_a_later_completion()
    {
        var (adapter, receipt, _) = await RunAsync(
            [ThreadStarted("thread-order"), TurnStarted, MalformedLine, TurnCompleted()], "k-order");

        // First failure wins the terminal outcome, so the later well-formed
        // turn.completed must not convert the run into a success.
        var terminal = adapter.GetTerminalReceipt(receipt.Handle)!;
        terminal.State.Should().Be(ExternalOperationState.Failed);
        terminal.Summary.Should().Contain(MalformedLine,
            "the offending line is still the attributable cause of the failure");
    }
}

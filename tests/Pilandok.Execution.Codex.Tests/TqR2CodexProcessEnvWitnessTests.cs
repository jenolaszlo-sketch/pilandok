using System.Text;
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 5 (Codex): witnesses for
/// <see cref="BoundedLineReader"/> (byte-framing cap, discard, CRLF, final
/// line), <see cref="CodexEnvironmentPolicy"/> (exact required-variable
/// passthrough, platform comparer, validation) and the real
/// <see cref="ProcessCodexProcessFactory"/> (stdin prompt, exact child
/// environment, kill/dispose backstop).
/// </summary>
[Collection("CodexHostState")]
public sealed class TqR2CodexProcessEnvWitnessTests
{
    // ---------------------------------------------------- BoundedLineReader

    private static async Task<(List<string> Lines, BoundedReadProgress Progress)> ReadAllAsync(
        string content, int maxLineBytes)
    {
        var progress = new BoundedReadProgress();
        var lines = new List<string>();
        await foreach (var line in BoundedLineReader.ReadLinesAsync(
            new MemoryStream(Encoding.UTF8.GetBytes(content)), maxLineBytes, progress,
            TestContext.Current.CancellationToken))
        {
            lines.Add(line);
        }

        return (lines, progress);
    }

    [Fact]
    public async Task TQR_PROC01_Line_exactly_at_the_cap_is_kept_the_next_byte_discards()
    {
        var (lines, progress) = await ReadAllAsync("abcde\nabcdef\nxy\n", maxLineBytes: 5);
        lines.Should().Equal("abcde", "xy");
        progress.Lines.Should().Be(2);
        progress.DiscardedLines.Should().Be(1);
        progress.DiscardedBytes.Should().Be(6, "the discarded content is 'abcdef'");
        progress.Bytes.Should().Be(16, "all raw bytes are accounted, including newlines");
    }

    [Fact]
    public async Task TQR_PROC02_Final_line_without_newline_is_still_yielded()
    {
        var (lines, progress) = await ReadAllAsync("one\ntwo\ntail", maxLineBytes: 1024);
        lines.Should().Equal("one", "two", "tail");
        progress.Lines.Should().Be(3);
    }

    [Fact]
    public async Task TQR_PROC03_Carriage_return_is_stripped_only_at_line_end()
    {
        var (lines, _) = await ReadAllAsync("a\r\nb\rc\r\n", maxLineBytes: 1024);
        lines.Should().Equal("a", "b\rc");
    }

    [Fact]
    public async Task TQR_PROC04_Line_spanning_multiple_chunks_is_reassembled()
    {
        var big = new string('x', 20_000);
        var (lines, progress) = await ReadAllAsync(big + "\nok\n", maxLineBytes: 262_144);
        lines.Should().Equal(big, "ok");
        progress.Lines.Should().Be(2);
        progress.DiscardedLines.Should().Be(0);
    }

    [Fact]
    public async Task TQR_PROC05_Over_cap_line_spanning_chunks_is_discarded_and_drain_continues()
    {
        var flood = new string('y', 20_000);
        var (lines, progress) = await ReadAllAsync(flood + "\nz\n", maxLineBytes: 100);
        lines.Should().Equal(["z"], "draining continues past the discarded flood");
        progress.DiscardedLines.Should().Be(1);
        progress.DiscardedBytes.Should().Be(20_000);
    }

    [Fact]
    public async Task TQR_PROC06_Reader_guards_are_argument_errors()
    {
        var ct = TestContext.Current.CancellationToken;
        var act = () => BoundedLineReader.ReadLinesAsync(null!, 10, null, ct).GetAsyncEnumerator().MoveNextAsync().AsTask();
        await act.Should().ThrowAsync<ArgumentNullException>();
        var act2 = () => BoundedLineReader.ReadLinesAsync(new MemoryStream(), 0, null, ct).GetAsyncEnumerator().MoveNextAsync().AsTask();
        await act2.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    // -------------------------------------------------- CodexEnvironmentPolicy

    [Fact]
    public void TQR_ENV01_Required_platform_variables_pass_through_with_exact_values()
    {
        var required = OperatingSystem.IsWindows()
            ? new[] { "SystemRoot", "windir", "SystemDrive", "ComSpec", "PATHEXT", "PATH", "TEMP", "TMP", "USERPROFILE", "HOMEDRIVE", "HOMEPATH", "NUMBER_OF_PROCESSORS", "PROCESSOR_ARCHITECTURE", "OS" }
            : new[] { "PATH", "HOME", "TMPDIR", "LANG", "LC_ALL", "USER", "LOGNAME" };

        var environment = CodexEnvironmentPolicy.Build(null)!;

        foreach (var name in required)
        {
            var ambient = Environment.GetEnvironmentVariable(name);
            if (ambient is not null)
            {
                environment.Should().ContainKey(name, $"required variable {name} must pass through");
                environment[name].Should().Be(ambient, "the value is passed verbatim");
            }
        }

        environment.Should().ContainKey("PATH");
    }

    [Fact]
    public void TQR_ENV02_Ambient_credentials_are_never_inherited_by_default()
    {
        Environment.SetEnvironmentVariable("TQR_AMBIENT_SECRET", "leak-me");
        try
        {
            var environment = CodexEnvironmentPolicy.Build(null)!;
            environment.Should().NotContainKey("TQR_AMBIENT_SECRET");
        }
        finally
        {
            Environment.SetEnvironmentVariable("TQR_AMBIENT_SECRET", null);
        }
    }

    [Fact]
    public void TQR_ENV03_Name_comparison_follows_the_platform_convention()
    {
        var environment = CodexEnvironmentPolicy.Build(
            new Dictionary<string, string> { ["Path"] = "custom" })!;

        if (OperatingSystem.IsWindows())
        {
            environment["PATH"].Should().Be("custom",
                "on Windows names compare ordinal-ignore-case, so the override replaces PATH");
        }
        else
        {
            environment["PATH"].Should().Be(Environment.GetEnvironmentVariable("PATH"),
                "on Linux names compare ordinal, so 'Path' is a distinct variable");
            environment["Path"].Should().Be("custom");
        }
    }

    [Fact]
    public void TQR_ENV04_Additional_entries_override_defaults_on_exact_name_match()
    {
        var environment = CodexEnvironmentPolicy.Build(
            new Dictionary<string, string> { ["PATH"] = "/custom/bin" })!;
        environment["PATH"].Should().Be("/custom/bin");
    }

    [Fact]
    public void TQR_ENV05_Malformed_additional_entries_are_rejected_with_the_parameter_name()
    {
        var badKey = new Dictionary<string, string> { ["A=B"] = "x" };
        ((Action)(() => CodexEnvironmentPolicy.Build(badKey)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("additional");
        var emptyKey = new Dictionary<string, string> { [""] = "x" };
        ((Action)(() => CodexEnvironmentPolicy.Build(emptyKey)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("additional");
        var nullValue = new Dictionary<string, string> { ["K"] = "v\0" };
        ((Action)(() => CodexEnvironmentPolicy.Build(nullValue)))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("additional");
    }

    // ------------------------------------------- real process factory (IO)

    private static (string Cli, string[] Args) EchoCli() =>
        OperatingSystem.IsWindows()
            ? ("cmd.exe", ["/c", "more"])
            : ("/bin/cat", []);

    private static (string Cli, string[] Args) ImmediateExitCli() =>
        OperatingSystem.IsWindows()
            ? ("cmd.exe", ["/c", "exit 0"])
            : ("/bin/true", []);

    // A bounded child (PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01):
    // the natural lifetime is 8s so a kill/dispose backstop can be proven
    // against it in a fraction of that time on any host.
    private static (string Cli, string[] Args) SleepCli() =>
        OperatingSystem.IsWindows()
            ? ("cmd.exe", ["/c", "ping -n 8 127.0.0.1 >nul"])
            : ("/bin/sleep", ["8"]);

    private static (string Cli, string[] Args) PrintEnvCli(string variable) =>
        OperatingSystem.IsWindows()
            ? ("cmd.exe", ["/c", "echo", $"%{variable}%"])
            : ("/bin/sh", ["-c", $"printenv {variable} || true"]);

    private static CodexProcessInvocation Invocation(
        string cli, string[] args, string? prompt = null,
        IReadOnlyDictionary<string, string>? environment = null) =>
        new(cli, args, Path.GetTempPath())
        {
            PromptViaStandardInput = prompt,
            Environment = environment,
        };

    private static async Task<List<string>> DrainAsync(ICodexProcess process, CancellationToken ct)
    {
        var lines = new List<string>();
        await foreach (var line in process.ReadLinesAsync(ct))
        {
            lines.Add(line);
        }

        return lines;
    }

    [Fact]
    public async Task TQR_REAL01_Prompt_travels_over_stdin_and_is_echoed_back()
    {
        var (cli, args) = EchoCli();
        var factory = new ProcessCodexProcessFactory();
        var ct = TestContext.Current.CancellationToken;

        await using var process = factory.Start(Invocation(cli, args, prompt: "hello-stdin-prompt"));
        var lines = await DrainAsync(process, ct);
        var exit = await process.WaitForExitAsync(ct);

        lines.Should().Equal("hello-stdin-prompt");
        exit.Should().Be(0);
    }

    [Fact]
    public async Task TQR_REAL02_Without_a_prompt_stdin_is_closed_at_spawn_so_the_child_ends()
    {
        var (cli, args) = EchoCli();
        var factory = new ProcessCodexProcessFactory();
        var ct = TestContext.Current.CancellationToken;

        await using var process = factory.Start(Invocation(cli, args, prompt: null));
        var lines = await DrainAsync(process, ct);
        var exit = await process.WaitForExitAsync(ct);

        string.Join("\n", lines).Should().BeNullOrWhiteSpace(
            "EOF on stdin makes the echo process exit immediately; no prompt is echoed");
        exit.Should().Be(0);
    }

    [Fact]
    public async Task TQR_REAL03_A_child_that_never_reads_stdin_does_not_break_the_spawn()
    {
        var (cli, args) = ImmediateExitCli();
        var factory = new ProcessCodexProcessFactory();
        var ct = TestContext.Current.CancellationToken;

        await using var process = factory.Start(Invocation(cli, args, prompt: new string('p', 1_000_000)));
        var exit = await process.WaitForExitAsync(ct);
        exit.Should().Be(0, "a failed stdin write is swallowed; the real exit outcome is reported");
    }

    [Fact]
    public async Task TQR_REAL04_Kill_terminates_a_running_child_promptly()
    {
        var (cli, args) = SleepCli();
        var factory = new ProcessCodexProcessFactory();
        var ct = TestContext.Current.CancellationToken;

        await using var process = factory.Start(Invocation(cli, args));
        process.Kill();

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        var exit = await process.WaitForExitAsync(timeout.Token);
        // Killed processes report a signal exit code; the contract is that the
        // wait completes promptly, not the specific code.
        exit.Should().NotBe(0);
    }

    [Fact]
    public async Task TQR_REAL05_Dispose_kills_a_blocked_child_instead_of_hanging()
    {
        var (sleepCli, sleepArgs) = SleepCli();
        var factory = new ProcessCodexProcessFactory();
        var ct = TestContext.Current.CancellationToken;

        var sleeper = factory.Start(Invocation(sleepCli, sleepArgs));
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(4));
        var sw = System.Diagnostics.Stopwatch.StartNew();
        await sleeper.DisposeAsync().AsTask().WaitAsync(timeout.Token);
        sw.Stop();
        sw.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(4),
            "disposal is a backstop kill: it must not wait for the 8s child to exit on its own");
    }

    [Fact]
    public async Task TQR_REAL06_The_child_gets_exactly_the_configured_environment()
    {
        Environment.SetEnvironmentVariable("TQR_AMBIENT_SECRET", "leak-me");
        try
        {
            var (markerCli, markerArgs) = PrintEnvCli("TQR_CHILD_MARKER");
            var (secretCli, secretArgs) = PrintEnvCli("TQR_AMBIENT_SECRET");
            var factory = new ProcessCodexProcessFactory();
            var ct = TestContext.Current.CancellationToken;
            var environment = new Dictionary<string, string> { ["TQR_CHILD_MARKER"] = "yes" };

            await using var marker = factory.Start(Invocation(markerCli, markerArgs, environment: environment));
            var markerLines = await DrainAsync(marker, ct);
            await marker.WaitForExitAsync(ct);

            await using var secret = factory.Start(Invocation(secretCli, secretArgs, environment: environment));
            var secretLines = await DrainAsync(secret, ct);
            await secret.WaitForExitAsync(ct);

            markerLines.Should().Equal(["yes"], "the configured variable reaches the child");
            string.Join("\n", secretLines).Should().NotContain("leak-me",
                "the ambient environment was cleared; credential variables do not leak");
        }
        finally
        {
            Environment.SetEnvironmentVariable("TQR_AMBIENT_SECRET", null);
        }
    }

    [Fact]
    public async Task TQR_REAL07_Over_cap_child_output_is_discarded_but_the_run_completes()
    {
        var (cli, args) = EchoCli();
        var factory = new ProcessCodexProcessFactory(maxLineBytes: 16);
        var ct = TestContext.Current.CancellationToken;

        var process = factory.Start(Invocation(cli, args, prompt: new string('p', 100)));
        var lines = await DrainAsync(process, ct);
        var exit = await process.WaitForExitAsync(ct);
        await process.DisposeAsync();

        lines.Should().BeEmpty("the 100-byte echo line exceeds the 16-byte cap and is discarded");
        exit.Should().Be(0, "discarding never blocks or fails the child");
        ((ICodexProcessDiagnostics)process).Stdout.DiscardedLines.Should().Be(1);
    }

    [Fact]
    public void TQR_REAL08_Unknown_executable_fails_at_spawn()
    {
        var factory = new ProcessCodexProcessFactory();
        var act = () => factory.Start(Invocation(
            "tqr-definitely-not-a-real-binary-9f8e7d", [], prompt: null));
        act.Should().Throw<Exception>();
    }
}

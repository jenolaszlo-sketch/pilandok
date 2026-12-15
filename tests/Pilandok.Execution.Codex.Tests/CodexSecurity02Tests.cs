using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// SECURITY-02 adversarial challenge corpus (SEC21–SEC42). Each test names
/// the adjacent finding it challenges (F1–F6) and asserts the security
/// invariant, never an implementation detail. Real child processes are used
/// where the invariant is about the actual OS-level child (environment,
/// stdin), because invocation configuration alone would not prove it.
/// </summary>
[Collection("CodexHostState")]
public sealed class CodexSecurity02Tests
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-000000000001"));
    private static readonly WorkflowRunExecutionReference Workflow = new("test-host", "run-1", "epoch-1");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-000000000011"));
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    private const string TurnStarted = """{"type":"turn.started"}""";
    private const string TurnCompleted = """{"type":"turn.completed","usage":{"input_tokens":3,"output_tokens":2}}""";

    private static string ThreadStarted(string threadId) =>
        """{"type":"thread.started","thread_id":"THREAD"}""".Replace("THREAD", threadId, StringComparison.Ordinal);

    private static string[] CliSuccess(string threadId) =>
        [ThreadStarted(threadId), TurnStarted, TurnCompleted];

    // ---------------------------------------------------------------- F1

    [Fact]
    public async Task SEC21_Executable_replacement_after_admission_is_refused_without_spawn()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            options.IsExecutableIdentityBound.Should().BeTrue();
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f1"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            // Replacement: the old file object is gone, a new one holds the path.
            File.Delete(cli);
            File.WriteAllText(cli, "v2-replacement");

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            // A replaced file object is normally a different identity; if the
            // filesystem reuses the index, the content hash still refuses it.
            failure.Summary.Should().Match(s =>
                s.Contains("executable-identity-changed", StringComparison.Ordinal)
                || s.Contains("executable-content-changed", StringComparison.Ordinal));
            factory.Spawns.Should().Be(0, "a rejected admission must create no child process");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC21b_Executable_in_place_content_rewrite_is_refused_without_spawn()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "original content");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f1b"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            // Same file object (same identity), rewritten content: identity
            // pinning alone would miss this; the content hash must not.
            File.WriteAllText(cli, "tampered content");

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Summary.Should().Contain("executable-content-changed");
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC21c_Executable_replaced_by_symlink_is_refused_where_links_are_available()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f1c"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            var target = Path.Combine(root, "target-cli");
            File.WriteAllText(target, "v2-target");
            File.Delete(cli);
            try
            {
                File.CreateSymbolicLink(cli, target);
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or PlatformNotSupportedException)
            {
                // Link creation is privileged on this host; the identity and
                // hash pins are exercised by substitution/rewrite elsewhere
                // and this control runs on the Linux CI leg.
                return;
            }

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Summary.Should().Match(s =>
                s.Contains("executable-identity-changed", StringComparison.Ordinal)
                || s.Contains("executable-content-changed", StringComparison.Ordinal));
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC21d_A_legitimate_update_is_admitted_only_through_fresh_options()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var first = new CodexExecOptions("do the work", work, root, cliPath: cli);

            File.WriteAllText(cli, "v2-updated");
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f1d"), 0));
            var stale = new CodexExecAdapter(first, factory);
            var act = () => stale.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!.Code
                .Should().Be("codex.executable-refused");
            factory.Spawns.Should().Be(0);

            // Re-admission through fresh host configuration accepts the update.
            var fresh = new CodexExecOptions("do the work", work, root, cliPath: cli);
            var adapter = new CodexExecAdapter(fresh, factory);
            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            (await WaitTerminalAsync(adapter, receipt.Handle)).State.Should().Be(ExternalOperationState.Succeeded);
            factory.Spawns.Should().Be(1);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC22_Schema_replacement_after_admission_is_refused_without_spawn()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions(
                "do the work", work, root, cliPath: cli, outputSchemaPath: schema);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f2"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            File.Delete(schema);
            File.WriteAllText(schema, """{"type":"string"}""");

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.schema-refused");
            failure.Summary.Should().Match(s =>
                s.Contains("schema-identity-changed", StringComparison.Ordinal)
                || s.Contains("schema-content-changed", StringComparison.Ordinal));
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC22b_Schema_in_place_content_rewrite_is_refused_without_spawn()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions(
                "do the work", work, root, cliPath: cli, outputSchemaPath: schema);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-f2b"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            File.WriteAllText(schema, """{"type":"array"}""");

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.schema-refused");
            failure.Summary.Should().Contain("schema-content-changed");
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC23_Stable_pinned_executable_spawns_with_resolved_path()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "stable");
            const string prompt = "secret prompt text that must not appear in argv";
            var options = new CodexExecOptions(prompt, work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-ok"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            var status = await WaitTerminalAsync(adapter, receipt.Handle);
            status.State.Should().Be(ExternalOperationState.Succeeded);

            factory.Spawns.Should().Be(1);
            var invocation = adapter.LastInvocation!;
            invocation.CliPath.Should().Be(Path.GetFullPath(cli));
            invocation.Arguments.Should().Contain("-");
            invocation.Arguments.Should().NotContain(prompt);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC24_Path_shadowing_between_admission_and_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        var pathVariable = Environment.GetEnvironmentVariable("PATH");
        try
        {
            var dirA = Path.Combine(root, "path-a");
            var dirB = Path.Combine(root, "path-b");
            Directory.CreateDirectory(dirA);
            Directory.CreateDirectory(dirB);
            File.WriteAllText(Path.Combine(dirA, "sec02cli"), "a");
            File.WriteAllText(Path.Combine(dirA, "sec02cli.exe"), "a");
            File.WriteAllText(Path.Combine(dirB, "sec02cli"), "b");
            File.WriteAllText(Path.Combine(dirB, "sec02cli.exe"), "b");

            Environment.SetEnvironmentVariable("PATH", dirA);
            var options = new CodexExecOptions("do the work", work, root, cliPath: "sec02cli");
            options.IsExecutableIdentityBound.Should().BeTrue("the bare name resolved through the host PATH at admission");

            // Shadowing: the same bare name now resolves to a different file.
            Environment.SetEnvironmentVariable("PATH", dirB);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-shadow"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Summary.Should().Contain("executable-resolution-changed");
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", pathVariable);
            TryDelete(root);
        }
    }

    [Fact]
    public void SEC25_Missing_schema_at_admission_is_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var act = () => new CodexExecOptions(
                "do the work", work, root, cliPath: cli,
                outputSchemaPath: Path.Combine(root, "missing-schema.json"));
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC26_Refusals_do_not_disclose_paths()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-x"), 0));
            var adapter = new CodexExecAdapter(options, factory);
            File.WriteAllText(cli, "tampered");

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var exception = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which;
            var text = exception.Failure!.Summary + " " + exception.Message;
            text.Should().NotContain(root);
            text.Should().NotContain("sec02-cli");
            text.Should().NotContain(work);
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC26b_Executable_appearing_after_unresolved_admission_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = Path.Combine(root, "late-cli");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            options.IsExecutableIdentityBound.Should().BeFalse("the file did not exist at admission");

            // The file appears between admission and launch (PATH/drop attack).
            File.WriteAllText(cli, "dropped");
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-late"), 0));
            var adapter = new CodexExecAdapter(options, factory);

            var act = () => adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure!;
            failure.Code.Should().Be("codex.executable-refused");
            failure.Summary.Should().Contain("executable-appeared");
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------------- F2

    [Fact]
    public async Task SEC27_Default_environment_excludes_ambient_canary()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", "canary-value-123");
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-env"), 0));
            var adapter = new CodexExecAdapter(options, factory);
            await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

            var environment = adapter.LastInvocation!.Environment;
            environment.Should().NotBeNull("the default is an explicit allowlist, not full inheritance");
            environment!.ContainsKey("SEC02_CANARY_TOKEN").Should().BeFalse();
            environment.ContainsKey("PATH").Should().BeTrue("platform-required variables must remain functional");
        }
        finally
        {
            Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC27r_Real_child_process_environment_excludes_ambient_canary()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", "canary-value-123");
        try
        {
            var options = new CodexExecOptions("p", work, root, cliPath: "unused-cli");
            var environment = options.BuildChildEnvironment();
            environment.Should().NotBeNull();

            var (cli, arguments) = EnvironmentPrinter();
            var lines = await ReadAllAsync(new ProcessCodexProcessFactory().Start(
                new CodexProcessInvocation(cli, arguments, work) { Environment = environment }));

            lines.Should().NotContain(
                line => line.StartsWith("SEC02_CANARY_TOKEN=", StringComparison.OrdinalIgnoreCase),
                "the actual child environment must not inherit the canary");
            lines.Should().Contain(
                line => line.StartsWith("PATH=", StringComparison.OrdinalIgnoreCase),
                "platform-required variables must reach the real child");
        }
        finally
        {
            Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC28_Explicit_host_addition_reaches_the_child_environment()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", "canary-value-123");
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string>
                {
                    ["SEC02_HOST_GRANTED"] = "yes",
                },
            };
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-env2"), 0));
            var adapter = new CodexExecAdapter(options, factory);
            await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

            var environment = adapter.LastInvocation!.Environment!;
            environment["SEC02_HOST_GRANTED"].Should().Be("yes");
            environment.ContainsKey("SEC02_CANARY_TOKEN").Should().BeFalse("authority expands only explicitly");
        }
        finally
        {
            Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC28r_Real_child_receives_only_the_explicit_addition()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", "canary-value-123");
        try
        {
            var options = new CodexExecOptions("p", work, root, cliPath: "unused-cli")
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string>
                {
                    ["SEC02_HOST_GRANTED"] = "yes",
                },
            };
            var (cli, arguments) = EnvironmentPrinter();
            var lines = await ReadAllAsync(new ProcessCodexProcessFactory().Start(
                new CodexProcessInvocation(cli, arguments, work) { Environment = options.BuildChildEnvironment() }));

            lines.Should().Contain(line => line.Equals("SEC02_HOST_GRANTED=yes", StringComparison.OrdinalIgnoreCase));
            lines.Should().NotContain(line => line.StartsWith("SEC02_CANARY_TOKEN=", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC29_Full_inherit_is_an_explicit_weak_profile()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", "canary-value-123");
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli) { InheritFullEnvironment = true };
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-inherit"), 0));
            var adapter = new CodexExecAdapter(options, factory);
            await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

            adapter.LastInvocation!.Environment.Should().BeNull(
                "full inheritance is representable and unambiguous (null), and is a weaker explicit profile");

            // Real child: inheritance actually carries the ambient canary.
            var (realCli, realArguments) = EnvironmentPrinter();
            var lines = await ReadAllAsync(new ProcessCodexProcessFactory().Start(
                new CodexProcessInvocation(realCli, realArguments, work) { Environment = null }));
            lines.Should().Contain(line => line.StartsWith("SEC02_CANARY_TOKEN=", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            Environment.SetEnvironmentVariable("SEC02_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public void SEC30_Invalid_environment_entry_is_rejected_at_construction()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["BAD=NAME"] = "x" },
            };
            var act = () => new CodexExecAdapter(
                options, new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("t"), 0)));
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------------- F3

    [Fact]
    public async Task SEC31_Prompt_is_absent_from_argv_and_delivered_through_stdin()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            const string prompt = "line one\nline two ünïcode: do the secret work";
            var options = new CodexExecOptions(prompt, work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("thread-stdin"), 0));
            var adapter = new CodexExecAdapter(options, factory);
            await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

            var invocation = adapter.LastInvocation!;
            invocation.PromptViaStandardInput.Should().Be(prompt);
            invocation.Arguments.Should().Contain("-");
            invocation.Arguments.Should().NotContain(prompt);
            invocation.Arguments.Should().NotContain("line one");
            // The transport object necessarily holds the prompt in-process
            // (that is how it is written to stdin); the security property is
            // that it is never placed in the child's argv / process listing.
            string.Join(" ", invocation.Arguments).Should().NotContain("line one");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC31r_Real_child_receives_multiline_and_large_prompt_over_stdin()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var prompt = "START\n" + new string('x', 30_000) + "\nEND ünïcode";
            var (cli, arguments) = StdinEcho();
            var options = new CodexExecOptions("p", work, root, cliPath: "unused-cli");
            var lines = await ReadAllAsync(new ProcessCodexProcessFactory().Start(
                new CodexProcessInvocation(cli, arguments, work)
                {
                    Environment = options.BuildChildEnvironment(),
                    PromptViaStandardInput = prompt,
                }));

            var received = string.Join("\n", lines);
            received.Should().Contain("START");
            received.Should().Contain("END");
            received.Length.Should().BeGreaterThan(29_000, "the large prompt must arrive intact");
            if (!OperatingSystem.IsWindows())
            {
                received.Should().Be(prompt, "cat echoes the exact stdin bytes on Linux");
            }
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC31b_Blocked_stdin_transmission_never_blocks_the_operation()
    {
        var (root, work) = NewWorkspace();
        try
        {
            // Far more than any OS pipe buffer, delivered to a child that
            // never reads stdin. The write is asynchronous, so the observable
            // start cannot be held hostage by a blocked transmission; the
            // kill closes the pipe and ends the writer.
            // Bounded child (8s natural lifetime) so both bounds below sit
            // comfortably under it on any host, and the run never leases a
            // 30s sleeper.
            var prompt = new string('x', 4 * 1024 * 1024);
            var (cli, arguments) = OperatingSystem.IsWindows()
                ? ((string Cli, string[] Arguments))(Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe", ["/c", "ping -n 8 127.0.0.1 >nul"])
                : ("/bin/sh", ["-c", "sleep 8"]);

            var elapsed = Stopwatch.StartNew();
            var process = new ProcessCodexProcessFactory().Start(
                new CodexProcessInvocation(cli, arguments, work) { PromptViaStandardInput = prompt });
            elapsed.Stop();

            elapsed.Elapsed.Should().BeLessThan(
                TimeSpan.FromSeconds(4),
                "spawning and starting the prompt write cannot wait for a child that never reads");

            process.Kill();
            var dispose = process.DisposeAsync().AsTask();
            var finished = await Task.WhenAny(
                dispose, Task.Delay(TimeSpan.FromSeconds(4), TestContext.Current.CancellationToken));
            finished.Should().BeSameAs(dispose, "disposal must not wait on a blocked stdin writer");
            await dispose;
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC32_Resume_invocation_carries_no_prompt_and_no_stdin_positional()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("do the work", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(
                [ThreadStarted("thread-resume")], exitCode: 0, hangAfterLines: true));
            var adapter = new CodexExecAdapter(options, factory);

            var resume = await adapter.ResumeAsync(
                new ExternalOperationResumeRequest(TrackedHandle("thread-resume"), "resume-1"),
                new RecordingHandleSink(),
                TestContext.Current.CancellationToken);

            var invocation = adapter.LastInvocation!;
            invocation.PromptViaStandardInput.Should().BeNull();
            invocation.Arguments.Should().NotContain("-");
            invocation.Arguments.Should().NotContain("do the work");
            invocation.Arguments.Should().Contain("resume");

            await adapter.CancelAsync(
                new ExternalOperationCancelRequest(resume.Handle, "cancel-resume", "stop"),
                TestContext.Current.CancellationToken);
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------------- F4

    [Fact]
    public async Task SEC33_Malformed_record_followed_by_valid_completion_never_succeeds()
    {
        var adapter = CreateAdapterFor(
            [ThreadStarted("thread-m1"), "{not json", TurnCompleted], out var factory);
        var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

        var status = await WaitTerminalAsync(adapter, receipt.Handle);
        status.State.Should().Be(ExternalOperationState.Failed);
        status.Failure!.Code.Should().Be("codex.protocol-malformed");
        factory.Spawns.Should().Be(1);
    }

    [Fact]
    public async Task SEC34_Valid_completion_followed_by_malformed_record_still_fails_closed()
    {
        var adapter = CreateAdapterFor(
            [ThreadStarted("thread-m2"), TurnCompleted, "garbage line after completion"], out _);
        var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

        var status = await WaitTerminalAsync(adapter, receipt.Handle);
        status.State.Should().Be(ExternalOperationState.Failed);
        status.Failure!.Code.Should().Be("codex.protocol-malformed");
    }

    [Fact]
    public async Task SEC39_Truncated_final_record_is_a_protocol_failure()
    {
        var adapter = CreateAdapterFor(
            [ThreadStarted("thread-m3"), TurnCompleted, """{"type":"turn."""], out _);
        var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

        var status = await WaitTerminalAsync(adapter, receipt.Handle);
        status.State.Should().Be(ExternalOperationState.Failed);
        status.Failure!.Code.Should().Be("codex.protocol-malformed");
    }

    [Fact]
    public async Task SEC40_Unknown_valid_extension_event_does_not_block_success()
    {
        var adapter = CreateAdapterFor(
            [ThreadStarted("thread-u1"), """{"type":"item.completed","item":{"id":"x"}}""", TurnCompleted], out _);
        var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

        var status = await WaitTerminalAsync(adapter, receipt.Handle);
        status.State.Should().Be(ExternalOperationState.Succeeded,
            "a well-formed unmodeled event is counted, not treated as a protocol failure");
    }

    [Fact]
    public async Task SEC41_Conflicting_terminal_events_first_failure_wins()
    {
        var adapter = CreateAdapterFor(
            [ThreadStarted("thread-c1"), """{"type":"error","message":"boom"}""", TurnCompleted], out _);
        var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);

        var status = await WaitTerminalAsync(adapter, receipt.Handle);
        status.State.Should().Be(ExternalOperationState.Failed);
        status.Failure!.Code.Should().Be("codex.remote-error");
    }

    [Fact]
    public void SEC42_Oversized_raw_record_is_truncated_not_crashing()
    {
        var oversized = "{\"type\":\"item.completed\",\"raw\":\"" + new string('a', 5_000) + "\"}";
        var parsed = CodexJsonlEvent.TryParse(oversized);
        var unknown = Assert.IsType<CodexJsonlEvent.Unknown>(parsed);
        unknown.Raw.Length.Should().Be(1_024, "raw capture is bounded");
    }

    // ---------------------------------------------------------------- F5

    [Fact]
    public async Task SEC35_Cancellation_reports_observed_exit_not_confirmed_tree_termination()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(
                [ThreadStarted("thread-cancel")], exitCode: 0, hangAfterLines: true, releaseOnKill: true));
            var adapter = new CodexExecAdapter(options, factory);

            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            await adapter.CancelAsync(
                new ExternalOperationCancelRequest(receipt.Handle, "cancel-1", "stop"),
                TestContext.Current.CancellationToken);

            var status = await adapter.ObserveAsync(receipt.Handle, TestContext.Current.CancellationToken);
            status.State.Should().Be(ExternalOperationState.Cancelled);

            var report = await adapter.GetTerminationReportAsync(receipt.Handle, TestContext.Current.CancellationToken);
            report.KillRequested.Should().BeTrue();
            report.ProcessTermination.Should().Be(CodexProcessTerminationKind.ExitObserved);
            report.DescendantTerminationConfirmed.Should().BeFalse(
                "a tree kill is requested, never verified; descendants are never reported confirmed");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC36_Kill_failure_is_recorded_and_termination_stays_unconfirmed()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                MaxRunDuration = TimeSpan.FromMilliseconds(400),
            };
            var process = new UnkillableProcess();
            var adapter = new CodexExecAdapter(options, new ScriptedProcessFactory((_, _) => process));

            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            await adapter.CancelAsync(
                new ExternalOperationCancelRequest(receipt.Handle, "cancel-kill-fail", "stop"),
                TestContext.Current.CancellationToken);

            var status = await adapter.ObserveAsync(receipt.Handle, TestContext.Current.CancellationToken);
            status.State.Should().Be(ExternalOperationState.Unknown);
            status.Failure!.Code.Should().Be("codex.kill-failed");

            var report = await adapter.GetTerminationReportAsync(receipt.Handle, TestContext.Current.CancellationToken);
            report.KillRequested.Should().BeTrue();
            report.ProcessTermination.Should().Be(CodexProcessTerminationKind.KillRequestedUnconfirmed);
            report.DescendantTerminationConfirmed.Should().BeFalse();
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------------- F6

    [Fact]
    public async Task SEC37_Deadline_bounds_a_hung_child_and_retry_cannot_extend_it()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                MaxRunDuration = TimeSpan.FromMilliseconds(400),
            };
            var factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(
                [ThreadStarted("thread-deadline")], exitCode: 0, hangAfterLines: true, releaseOnKill: false));
            var adapter = new CodexExecAdapter(options, factory);

            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            var elapsed = Stopwatch.StartNew();
            var status = await WaitTerminalAsync(adapter, receipt.Handle);
            elapsed.Stop();

            status.State.Should().Be(ExternalOperationState.Unknown);
            status.Failure!.Code.Should().Be("codex.deadline-exceeded");
            elapsed.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(20),
                "the externally observable operation must be bounded by the deadline");
            factory.Processes.Should().ContainSingle().Which.Killed.Should().BeTrue();

            // A retried start for the same key attaches; it must not spawn or
            // extend the bounded operation.
            var retry = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            retry.Disposition.Should().Be(ExternalOperationStartDisposition.Existing);
            factory.Spawns.Should().Be(1);

            var report = await adapter.GetTerminationReportAsync(receipt.Handle, TestContext.Current.CancellationToken);
            report.KillRequested.Should().BeTrue();
            report.ProcessTermination.Should().Be(CodexProcessTerminationKind.KillRequestedUnconfirmed,
                "exit was never observed after the deadline kill");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public async Task SEC37b_Continuous_output_cannot_extend_the_run_deadline()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions(
                "p", work, root, cliPath: cli, maxOutputBytes: long.MaxValue)
            {
                MaxRunDuration = TimeSpan.FromMilliseconds(400),
            };
            var process = new ContinuousProcess();
            var adapter = new CodexExecAdapter(options, new ScriptedProcessFactory((_, _) => process));

            var receipt = await adapter.StartAsync(StartRequest(), new RecordingHandleSink(), TestContext.Current.CancellationToken);
            var elapsed = Stopwatch.StartNew();
            var status = await WaitTerminalAsync(adapter, receipt.Handle);
            elapsed.Stop();

            status.State.Should().Be(ExternalOperationState.Unknown);
            status.Failure!.Code.Should().Be("codex.deadline-exceeded",
                "output volume must not extend a deadline measured from launch");
            elapsed.Elapsed.Should().BeLessThan(
                TimeSpan.FromSeconds(20),
                "continuous output cannot keep the externally observable operation alive");
            process.Killed.Should().BeTrue();

            var produced = process.LinesProduced;
            await Task.Delay(250, TestContext.Current.CancellationToken);
            process.LinesProduced.Should().Be(
                produced,
                "terminalizing must stop the pumps; no background reader may survive the operation");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void SEC38_Non_positive_deadline_is_rejected_at_construction()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                MaxRunDuration = TimeSpan.Zero,
            };
            var act = () => new CodexExecAdapter(
                options, new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("t"), 0)));
            act.Should().Throw<ArgumentOutOfRangeException>();
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ------------------------------------------- mutation witnesses (Phase F)
    // Targeted negative/boundary tests added because the INTEGRATION-01 mutation
    // baseline left specific mutants alive in the security-sensitive files
    // (CodexEnvironmentPolicy, CodexJsonlEvent). Each test kills at least one
    // recorded survivor (see D-PI122/D-PI124).

    [Theory]
    [InlineData("=x")]            // empty name before '='
    [InlineData("A=B")]           // '=' inside the name
    public void MW_F2_Malformed_environment_key_is_rejected_at_construction(string key)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { [key] = "x" },
            };
            var act = () => new CodexExecAdapter(
                options, new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("t"), 0)));
            act.Should().Throw<ArgumentException>(
                "environment variable names must be non-empty and contain no '='");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void MW_F2_Environment_key_with_null_character_is_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["A\0B"] = "x" },
            };
            var act = () => new CodexExecAdapter(
                options, new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("t"), 0)));
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void MW_F2_Environment_value_with_null_character_is_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["OK"] = "x\0y" },
            };
            var act = () => new CodexExecAdapter(
                options, new ScriptedProcessFactory((_, _) => new ScriptedProcess(CliSuccess("t"), 0)));
            act.Should().Throw<ArgumentException>(
                "environment variable values must not contain null characters");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void MW_F4_Non_object_usage_falls_back_to_flat_token_fields()
    {
        var parsed = CodexJsonlEvent.TryParse(
            """{"type":"turn.completed","usage":5,"input_tokens":7}""");
        var completed = parsed.Should().BeOfType<CodexJsonlEvent.TurnCompleted>().Subject;
        completed.Usage.Should().BeEquivalentTo(new CodexJsonlEvent.CodexUsage(7, null, null),
            "a non-object usage member must not shadow flat event-level token fields");
    }

    [Fact]
    public void MW_F4_Partial_usage_is_preserved_not_discarded()
    {
        var parsed = CodexJsonlEvent.TryParse(
            """{"type":"turn.completed","usage":{"input_tokens":5}}""");
        var completed = parsed.Should().BeOfType<CodexJsonlEvent.TurnCompleted>().Subject;
        completed.Usage.Should().BeEquivalentTo(new CodexJsonlEvent.CodexUsage(5, null, null),
            "partial usage is schema-tolerated; only a fully absent usage is null");
    }

    [Fact]
    public void MW_F4_Zero_token_counts_are_valid_usage()
    {
        var parsed = CodexJsonlEvent.TryParse(
            """{"type":"turn.completed","usage":{"input_tokens":0,"output_tokens":0}}""");
        var completed = parsed.Should().BeOfType<CodexJsonlEvent.TurnCompleted>().Subject;
        completed.Usage.Should().BeEquivalentTo(new CodexJsonlEvent.CodexUsage(0, null, 0),
            "zero is a valid token count, not a missing one");
    }

    // ------------------------------------------------------------- helpers

    private static CodexExecAdapter CreateAdapterFor(
        IReadOnlyList<string> lines,
        out ScriptedProcessFactory factory,
        int exitCode = 0)
    {
        var (root, work) = NewWorkspace();
        var cli = CreateCliFile(root, "v1");
        factory = new ScriptedProcessFactory((_, _) => new ScriptedProcess(lines, exitCode));
        // The unique temp workspace is retained for the process lifetime;
        // these adapter-only cases do not inspect the filesystem afterwards.
        return new CodexExecAdapter(new CodexExecOptions("p", work, root, cliPath: cli), factory);
    }

    private static (string Root, string Work) NewWorkspace()
    {
        var root = Path.Combine(Path.GetTempPath(), "sec02-" + Guid.NewGuid().ToString("N"));
        var work = Path.Combine(root, "work");
        Directory.CreateDirectory(work);
        return (root, work);
    }

    private static string CreateCliFile(string root, string content)
    {
        var cli = Path.Combine(root, "sec02-cli");
        File.WriteAllText(cli, content);
        return cli;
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

    private static (string Cli, string[] Arguments) EnvironmentPrinter() =>
        OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe", ["/c", "set"])
            : ("/usr/bin/env", []);

    private static (string Cli, string[] Arguments) StdinEcho() =>
        OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe", ["/c", "more"])
            : ("/bin/cat", []);

    private static async Task<List<string>> ReadAllAsync(ICodexProcess process)
    {
        var lines = new List<string>();
        var stderrDrain = Task.Run(async () =>
        {
            await foreach (var _ in process.ReadErrorLinesAsync())
            {
            }
        });
        await foreach (var line in process.ReadLinesAsync())
        {
            lines.Add(line);
        }

        await process.WaitForExitAsync();
        await stderrDrain;
        await process.DisposeAsync();
        return lines;
    }

    private static async Task<ExternalOperationObservation> WaitTerminalAsync(
        CodexExecAdapter adapter,
        ExternalOperationHandle handle)
    {
        var elapsed = Stopwatch.StartNew();
        while (elapsed.Elapsed < TimeSpan.FromSeconds(20))
        {
            var status = await adapter.ObserveAsync(handle, TestContext.Current.CancellationToken);
            if (status.State is not ExternalOperationState.Running
                and not ExternalOperationState.CancellationRequested)
            {
                return status;
            }

            await Task.Delay(25);
        }

        throw new TimeoutException("The operation did not reach a terminal state within the test bound.");
    }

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
        return new ExternalOperationHandle(Agent.Provider, threadId, Agent.ProtocolVersion, correlation);
    }

    private sealed class RecordingHandleSink : IExternalOperationHandleCaptureSink
    {
        public List<ExternalOperationHandleCapture> Captures { get; } = [];

        public ValueTask CaptureAsync(
            ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default)
        {
            Captures.Add(capture);
            return ValueTask.CompletedTask;
        }
    }

    private sealed class ScriptedProcessFactory(
        Func<CodexProcessInvocation, ScriptedProcessFactory, ICodexProcess> script) : ICodexProcessFactory
    {
        public int Spawns { get; private set; }

        public List<ScriptedProcess> Processes { get; } = [];

        public ICodexProcess Start(CodexProcessInvocation invocation)
        {
            Spawns++;
            var process = script(invocation, this);
            if (process is ScriptedProcess scripted)
            {
                Processes.Add(scripted);
            }

            return process;
        }
    }

    private sealed class ScriptedProcess(
        IReadOnlyList<string> lines,
        int exitCode,
        bool hangAfterLines = false,
        bool releaseOnKill = true) : ICodexProcess
    {
        private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool Killed { get; private set; }

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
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
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield return "diagnostic";
            if (hangAfterLines)
            {
                await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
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
            if (releaseOnKill)
            {
                release.TrySetResult();
            }
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    /// <summary>A child that emits output forever and never exits on its own.</summary>
    private sealed class ContinuousProcess : ICodexProcess
    {
        private int produced;

        public bool Killed { get; private set; }

        public int LinesProduced => Volatile.Read(ref produced);

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield return """{"type":"thread.started","thread_id":"thread-continuous"}""";
            while (!cancellationToken.IsCancellationRequested)
            {
                Interlocked.Increment(ref produced);
                yield return """{"type":"item.completed","raw":"tick"}""";
                await Task.Delay(2, cancellationToken);
            }
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                yield return "tick";
                await Task.Delay(2, cancellationToken);
            }
        }

        public async Task<int> WaitForExitAsync(CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
            return 0;
        }

        public void Kill()
        {
            Killed = true;
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    /// <summary>A child whose termination request fails with access denied and that never exits on its own.</summary>
    private sealed class UnkillableProcess : ICodexProcess
    {
        public bool KillAttempted { get; private set; }

        public async IAsyncEnumerable<string> ReadLinesAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield return ThreadStarted("thread-unkillable");
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
        }

        public async IAsyncEnumerable<string> ReadErrorLinesAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            while (true)
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
                yield return string.Empty;
            }
        }

        public async Task<int> WaitForExitAsync(CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
            return 0;
        }

        public void Kill()
        {
            KillAttempted = true;
            throw new Win32Exception(5, "Access is denied.");
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

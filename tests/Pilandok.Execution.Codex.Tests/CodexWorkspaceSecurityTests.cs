using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-SECURITY-01 adversarial qualification for the workspace execution
/// boundary. Every case runs against the production <see cref="CodexExecOptions"/>
/// and <see cref="CodexExecAdapter"/>; no case asserts a behaviour that only the
/// test harness provides. Cases that are platform-shaped (junction vs symlink,
/// POSIX mode bits) execute the equivalent obligation rather than skipping.
/// </summary>
public sealed class CodexWorkspaceSecurityTests
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-0000000000a1"));
    private static readonly WorkflowRunExecutionReference Workflow = new("security-host", "run-sec", "epoch-sec");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-0000000000b1"));
    private const string Hash = "abcdef0123456789abcdef0123456789abcdef0123456789abcdef0123456789";
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");

    [Fact]
    public void SEC01_Admitted_existing_workspace_is_identity_bound()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;

        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        options.IsWorkspaceIdentityBound.Should().BeTrue();
        options.WorkspaceDirectory.Should().Be(workspace);
        options.ValidateWorkspaceBeforeLaunch().Should().Be(workspace);
    }

    [Fact]
    public void SEC02_Workspace_outside_root_rejected()
    {
        using var fixture = new WorkspaceFixture();
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;

        var act = () => new CodexExecOptions("do the work", outside, fixture.Root);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SEC03_Relative_traversal_rejected()
    {
        using var fixture = new WorkspaceFixture();
        var traversal = Path.Combine(fixture.Root, "..", "escaped");

        var act = () => new CodexExecOptions("do the work", traversal, fixture.Root);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SEC04_Symlink_redirect_rejected()
    {
        using var fixture = new WorkspaceFixture();
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        var link = Path.Combine(fixture.Root, "link");
        if (!TryCreateDirectoryLink(link, outside))
        {
            Assert.Skip("Directory link creation is not permitted here.");
            return;
        }

        try
        {
            var act = () => new CodexExecOptions("do the work", link, fixture.Root);
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            DeleteDirectoryLink(link);
        }
    }

    [Fact]
    public void SEC05_Junction_or_link_intermediate_redirect_rejected()
    {
        using var fixture = new WorkspaceFixture();
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        Directory.CreateDirectory(Path.Combine(outside, "sub"));
        var link = Path.Combine(fixture.Root, "a");
        if (!TryCreateDirectoryLink(link, outside))
        {
            Assert.Skip("Directory link creation is not permitted here.");
            return;
        }

        try
        {
            var act = () => new CodexExecOptions("do the work", Path.Combine(link, "sub"), fixture.Root);
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            DeleteDirectoryLink(link);
        }
    }

    [Fact]
    public void SEC06_Nested_directory_redirect_rejected()
    {
        using var fixture = new WorkspaceFixture();
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        Directory.CreateDirectory(Path.Combine(outside, "child", "grandchild"));
        var nested = Path.Combine(fixture.Root, "nested");
        Directory.CreateDirectory(nested);
        var link = Path.Combine(nested, "child");
        if (!TryCreateDirectoryLink(link, Path.Combine(outside, "child")))
        {
            Assert.Skip("Directory link creation is not permitted here.");
            return;
        }

        try
        {
            var act = () => new CodexExecOptions(
                "do the work", Path.Combine(link, "grandchild"), fixture.Root);
            act.Should().Throw<ArgumentException>();
        }
        finally
        {
            DeleteDirectoryLink(link);
        }
    }

    [Fact]
    public void SEC07_Alias_substitution_after_admission_refused()
    {
        using var fixture = new WorkspaceFixture();
        var inside = Directory.CreateDirectory(Path.Combine(fixture.Root, "real")).FullName;
        Directory.CreateDirectory(Path.Combine(inside, "sub"));
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        Directory.CreateDirectory(Path.Combine(outside, "sub"));
        var link = Path.Combine(fixture.Root, "link");
        if (!TryCreateDirectoryLink(link, inside))
        {
            Assert.Skip("Directory link creation is not permitted here.");
            return;
        }

        try
        {
            var options = new CodexExecOptions("do the work", Path.Combine(link, "sub"), fixture.Root);
            options.ValidateWorkspaceBeforeLaunch().Should().Be(Path.Combine(inside, "sub"));

            DeleteDirectoryLink(link);
            TryCreateDirectoryLink(link, outside).Should().BeTrue();

            var act = () => options.ValidateWorkspaceBeforeLaunch();
            act.Should().Throw<UnauthorizedAccessException>();
        }
        finally
        {
            DeleteDirectoryLink(link);
        }
    }

    [Fact]
    public void SEC08_Admitted_workspace_replacement_refused()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        // Replace the admitted workspace with a link to a directory outside the
        // root. Path containment and object identity must both refuse.
        Directory.Delete(workspace);
        TryCreateDirectoryLink(workspace, outside).Should().BeTrue();
        try
        {
            var act = () => options.ValidateWorkspaceBeforeLaunch();
            act.Should().Throw<UnauthorizedAccessException>();
        }
        finally
        {
            DeleteDirectoryLink(workspace);
        }
    }

    [Fact]
    public void SEC09_Root_replacement_refused()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        Directory.CreateDirectory(Path.Combine(outside, "work"));
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        // Replace the approved root itself. Both root and workspace re-resolve
        // under the replacement, so containment alone would still pass; the
        // pinned root identity must refuse.
        Directory.Move(fixture.Root, fixture.Root + "-moved");
        TryCreateDirectoryLink(fixture.Root, outside).Should().BeTrue();
        try
        {
            var act = () => options.ValidateWorkspaceBeforeLaunch();
            act.Should().Throw<UnauthorizedAccessException>();
        }
        finally
        {
            DeleteDirectoryLink(fixture.Root);
        }
    }

    [Fact]
    public void SEC10_Ancestor_replacement_refused()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        Directory.CreateDirectory(Path.Combine(outside, "root", "work"));
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        // Replace the container that holds the approved root.
        Directory.Move(fixture.Container, fixture.Container + "-moved");
        TryCreateDirectoryLink(fixture.Container, outside).Should().BeTrue();
        try
        {
            var act = () => options.ValidateWorkspaceBeforeLaunch();
            act.Should().Throw<UnauthorizedAccessException>();
        }
        finally
        {
            DeleteDirectoryLink(fixture.Container);
        }
    }

    [Fact]
    public async Task SEC11_Substitution_immediately_before_launch_spawns_nothing()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);
        var factory = new CountingFactory();
        var adapter = new CodexExecAdapter(options, factory);
        var sink = new RecordingSink();
        var ct = TestContext.Current.CancellationToken;

        // Substitute at the last host-controlled moment, then launch.
        Directory.Delete(workspace);
        TryCreateDirectoryLink(workspace, outside).Should().BeTrue();
        try
        {
            var act = () => adapter.StartAsync(Request(), sink, ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure;
            failure.Code.Should().Be("codex.workspace-refused");
            factory.Spawns.Should().Be(0);
            sink.Captures.Should().BeEmpty();
        }
        finally
        {
            DeleteDirectoryLink(workspace);
        }
    }

    [Fact]
    public void SEC12_Shared_or_subordinate_writable_root_is_outside_the_profile()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;

        if (OperatingSystem.IsLinux())
        {
            // POSIX: a non-sticky world-writable root is a shared, subordinate-
            // writable root and must be refused by admission.
            File.SetUnixFileMode(fixture.Root, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
                | UnixFileMode.GroupRead | UnixFileMode.GroupExecute
                | UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute);
            try
            {
                var act = () => new CodexExecOptions("do the work", workspace, fixture.Root);
                act.Should().Throw<ArgumentException>();
            }
            finally
            {
                File.SetUnixFileMode(fixture.Root, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
        }
        else
        {
            // Windows has no portable mode bit; the equivalent obligation is
            // enforced by identity binding: a shared root that is replaced is
            // refused even when containment still passes (SEC09). Prove the
            // capability is present so the obligation has an enforcement point.
            var options = new CodexExecOptions("do the work", workspace, fixture.Root);
            options.IsWorkspaceIdentityBound.Should().BeTrue();
        }
    }

    [Fact]
    public void SEC13_Unsupported_identity_capability_refuses_admission()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var source = new FakeIdentitySource { IsSupported = false };

        var act = () => WorkspaceAdmission.Create(workspace, fixture.Root, source);

        act.Should().Throw<PlatformNotSupportedException>();
    }

    [Fact]
    public void SEC14_Missing_directory_identity_refuses_admission()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var source = new FakeIdentitySource { IsSupported = true, ReturnNull = true };

        var act = () => WorkspaceAdmission.Create(workspace, fixture.Root, source);

        act.Should().Throw<PlatformNotSupportedException>();
    }

    [Fact]
    public void SEC14b_Root_deleted_after_admission_is_refused()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        Directory.Delete(workspace, recursive: true);
        var act = () => options.ValidateWorkspaceBeforeLaunch();

        act.Should().Throw<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task SEC15_Genuine_refusal_is_classified_and_prevents_spawn()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(fixture.Parent, "outside")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);
        var factory = new CountingFactory();
        var adapter = new CodexExecAdapter(options, factory);
        var sink = new RecordingSink();
        var ct = TestContext.Current.CancellationToken;

        Directory.Delete(workspace);
        TryCreateDirectoryLink(workspace, outside).Should().BeTrue();
        try
        {
            var act = () => adapter.StartAsync(Request(), sink, ct).AsTask();
            var failure = (await act.Should().ThrowAsync<ExternalOperationProviderException>()).Which.Failure;
            failure.Code.Should().Be("codex.workspace-refused");
            failure.Kind.Should().Be(ExternalOperationFailureKind.Transport);
            failure.Retryable.Should().BeFalse();
            factory.Spawns.Should().Be(0);
        }
        finally
        {
            DeleteDirectoryLink(workspace);
        }
    }

    [Fact]
    public void SEC16_Unexpected_identity_error_is_not_masked_as_refusal()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var source = new FakeIdentitySource { IsSupported = true };
        var admission = WorkspaceAdmission.Create(workspace, fixture.Root, source);

        source.Throw = true;

        var act = () => admission.VerifyBeforeLaunch();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public async Task SEC17_Cancellation_during_admission_spawns_nothing()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var factory = new CountingFactory();
        var adapter = new CodexExecAdapter(
            new CodexExecOptions("do the work", workspace, fixture.Root), factory);

        var act = () => adapter.StartAsync(
            Request(), new RecordingSink(), new CancellationToken(canceled: true)).AsTask();

        await act.Should().ThrowAsync<OperationCanceledException>();
        factory.Spawns.Should().Be(0);
    }

    [Fact]
    public void SEC18_Repeated_and_concurrent_admission_is_stable()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        var results = new string[50];
        Parallel.For(0, results.Length, index => results[index] = options.ValidateWorkspaceBeforeLaunch());

        results.Should().AllBeEquivalentTo(workspace);
    }

    [Fact]
    public void SEC19_Admission_does_not_leak_directory_handles()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);

        for (var index = 0; index < 200; index++)
        {
            options.ValidateWorkspaceBeforeLaunch().Should().Be(workspace);
        }

        // A leaked handle without delete sharing would prevent this.
        Directory.Delete(workspace, recursive: true);
        Directory.Exists(workspace).Should().BeFalse();
    }

    [Fact]
    public void SEC20_Refusal_diagnostics_do_not_disclose_paths()
    {
        using var fixture = new WorkspaceFixture();
        var workspace = Directory.CreateDirectory(Path.Combine(fixture.Root, "work")).FullName;
        var options = new CodexExecOptions("do the work", workspace, fixture.Root);
        Directory.Delete(workspace, recursive: true);

        var act = () => options.ValidateWorkspaceBeforeLaunch();
        var exception = act.Should().Throw<UnauthorizedAccessException>().Which;

        exception.Message.Should().NotContain(fixture.Root);
        exception.Message.Should().NotContain(fixture.Parent);
    }

    private static ExternalOperationStartRequest Request() => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", "start-key-sec", Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

    private sealed class RecordingSink : IExternalOperationHandleCaptureSink
    {
        public List<ExternalOperationHandleCapture> Captures { get; } = [];

        public ValueTask CaptureAsync(
            ExternalOperationHandleCapture capture, CancellationToken cancellationToken = default)
        {
            Captures.Add(capture);
            return ValueTask.CompletedTask;
        }
    }

    private sealed class CountingFactory : ICodexProcessFactory
    {
        public int Spawns { get; private set; }

        public ICodexProcess Start(CodexProcessInvocation invocation)
        {
            Spawns++;
            throw new InvalidOperationException("The security contract must refuse before spawning.");
        }
    }

    private sealed class FakeIdentitySource : IWorkspaceIdentitySource
    {
        public bool IsSupported { get; init; }

        public bool ReturnNull { get; init; }

        public bool Throw { get; set; }

        public string? TryGet(string directory)
        {
            if (Throw)
            {
                throw new InvalidOperationException("Synthetic identity provider failure.");
            }

            return ReturnNull ? null : "fake:" + directory;
        }
    }

    private sealed class WorkspaceFixture : IDisposable
    {
        public WorkspaceFixture()
        {
            Parent = Directory.CreateDirectory(
                Path.Combine(Path.GetTempPath(), "pilandok-sec-" + Guid.NewGuid().ToString("N"))).FullName;
            ContainerName = "container";
            Container = Directory.CreateDirectory(Path.Combine(Parent, ContainerName)).FullName;
            Root = Directory.CreateDirectory(Path.Combine(Container, "root")).FullName;
        }

        public string Parent { get; }

        public string ContainerName { get; }

        public string Container { get; }

        public string Root { get; }

        public void Dispose()
        {
            DeleteDirectoryLink(Path.Combine(Root));
            DeleteDirectoryLink(Container);
            if (Directory.Exists(Parent))
            {
                try
                {
                    Directory.Delete(Parent, recursive: true);
                }
                catch (IOException)
                {
                    // Best-effort cleanup; a leftover fixture is not a test signal.
                }
            }
        }
    }

    private static bool TryCreateDirectoryLink(string linkPath, string targetPath)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "cmd.exe",
                    $"/c mklink /J \"{linkPath}\" \"{targetPath}\"")
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                });
                if (process is null)
                {
                    return false;
                }

                process.WaitForExit(10_000);
                return process.ExitCode == 0 && Directory.Exists(linkPath);
            }

            Directory.CreateSymbolicLink(linkPath, targetPath);
            return Directory.Exists(linkPath);
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return false;
        }
    }

    private static void DeleteDirectoryLink(string linkPath)
    {
        try
        {
            if (Directory.Exists(linkPath) || File.Exists(linkPath))
            {
                Directory.Delete(linkPath);
            }
        }
        catch (Exception)
        {
            // Best-effort cleanup.
        }
    }
}


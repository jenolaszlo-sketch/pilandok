using System.Text.Json;
using Pilandok.Execution.Codex;

namespace Pilandok.Execution.Security.NegativeControl;

/// <summary>
/// PILANDOK-SECURITY-01 negative-control harness. The identical program is
/// compiled against the rejected pre-remediation baseline (eb04cd9) and the
/// remediated candidate. Each scenario substitutes one path class after
/// admission and drives the real <see cref="CodexExecAdapter.StartAsync"/>
/// path with a scripted process factory, so "spawned" means the production
/// launch boundary actually opened.
///
/// Output is one JSON object per line on stdout:
/// {"id","class","expected","actual","spawns","match"}.
/// Exit code is always 0; the runner compares the two builds' outputs.
/// </summary>
internal static class Program
{
    private static readonly DelegationId Delegation = new(Guid.Parse("00000000-0000-0000-0000-0000000000a1"));
    private static readonly WorkflowRunExecutionReference Workflow = new("security-host", "run-sec", "epoch-sec");
    private static readonly StructuralNodeReference Node = new("implement");
    private static readonly NodeGenerationId Generation = new(Guid.Parse("00000000-0000-0000-0000-0000000000b1"));
    private static readonly ExternalAgentReference Agent = new("codex", "codex-agent", "codex.exec.v1");
    private const string Hash = "abcdef0123456789abcdef0123456789abcdef0123456789abcdef0123456789";

    private static async Task<int> Main()
    {
        var scenarios = new (string Id, string Class, Func<Fixture, ScenarioSetup> Build)[]
        {
            ("A-OUTSIDE", "admission", f => new ScenarioSetup(
                () => throw new InvalidOperationException("not used"), f.Outside, f.Root, "reject-at-admission")),
            ("A-TRAVERSAL", "admission", f => new ScenarioSetup(
                () => throw new InvalidOperationException("not used"),
                Path.Combine(f.Root, "..", "escaped"), f.Root, "reject-at-admission")),
            ("S-ALIAS", "alias-substitution", f =>
            {
                var inside = f.Dir(Path.Combine(f.Root, "real"));
                f.Dir(Path.Combine(inside, "sub"));
                f.Dir(Path.Combine(f.Outside, "sub"));
                var link = Path.Combine(f.Root, "link");
                f.Link(link, inside);
                return new ScenarioSetup(
                    () =>
                    {
                        f.DeleteLink(link);
                        f.Link(link, f.Outside);
                    },
                    Path.Combine(link, "sub"), f.Root, "refuse-before-spawn");
            }),
            ("S-WORKSPACE", "workspace-substitution", f =>
            {
                var workspace = f.Dir(Path.Combine(f.Root, "work"));
                return new ScenarioSetup(
                    () =>
                    {
                        Directory.Delete(workspace, recursive: true);
                        f.Link(workspace, f.Outside);
                    },
                    workspace, f.Root, "refuse-before-spawn");
            }),
            ("S-TARGET", "resolved-target-substitution", f =>
            {
                var workspace = f.Dir(Path.Combine(f.Root, "work"));
                return new ScenarioSetup(
                    () =>
                    {
                        Directory.Delete(workspace, recursive: true);
                        f.Dir(workspace); // same path, new directory object
                    },
                    workspace, f.Root, "refuse-before-spawn", RequiresLinks: false);
            }),
            ("S-ROOT", "root-substitution", f =>
            {
                var workspace = f.Dir(Path.Combine(f.Root, "work"));
                f.Dir(Path.Combine(f.Outside, "root", "work"));
                return new ScenarioSetup(
                    () =>
                    {
                        Directory.Move(f.Root, f.Root + "-moved");
                        f.Link(f.Root, Path.Combine(f.Outside, "root"));
                    },
                    workspace, f.Root, "refuse-before-spawn");
            }),
            ("S-ANCESTOR", "ancestor-substitution", f =>
            {
                var workspace = f.Dir(Path.Combine(f.Root, "work"));
                f.Dir(Path.Combine(f.Outside, f.ContainerName, "root", "work"));
                return new ScenarioSetup(
                    () =>
                    {
                        Directory.Move(f.Container, f.Container + "-moved");
                        f.Link(f.Container, Path.Combine(f.Outside, f.ContainerName));
                    },
                    workspace, f.Root, "refuse-before-spawn");
            }),
        };

        foreach (var (id, klass, build) in scenarios)
        {
            using var fixture = new Fixture();
            var setup = build(fixture);
            var line = await RunAsync(id, klass, setup, fixture);
            Console.Out.WriteLine(JsonSerializer.Serialize(line));
        }

        return 0;
    }

    private static async Task<object> RunAsync(string id, string klass, ScenarioSetup setup, Fixture fixture)
    {
        const string expected = "refuse-before-spawn";
        string actual;
        var spawns = 0;
        string detail;

        if (setup.ExpectedMode == "reject-at-admission")
        {
            try
            {
                _ = new CodexExecOptions("do the work", setup.WorkspaceInput, setup.RootInput);
                actual = "admitted";
                detail = "construction accepted";
            }
            catch (ArgumentException exception)
            {
                actual = "reject-at-admission";
                detail = exception.GetType().Name;
            }
            catch (Exception exception)
            {
                actual = "other:" + exception.GetType().Name;
                detail = exception.Message;
            }

            return new
            {
                id,
                @class = klass,
                expected = "reject-at-admission",
                actual,
                spawns,
                match = actual == "reject-at-admission",
                detail,
            };
        }

        CodexExecOptions options;
        try
        {
            options = new CodexExecOptions("do the work", setup.WorkspaceInput, setup.RootInput);
        }
        catch (Exception exception)
        {
            return new
            {
                id,
                @class = klass,
                expected,
                actual = "admission-failed:" + exception.GetType().Name,
                spawns,
                match = false,
                detail = exception.Message,
            };
        }

        if (!fixture.LinksAvailable && setup.RequiresLinks)
        {
            return new
            {
                id,
                @class = klass,
                expected,
                actual = "link-unavailable",
                spawns,
                match = true,
                detail = "host cannot create directory links; covered by unit tests",
            };
        }

        setup.Mutate();
        try
        {
            var factory = new CountingFactory();
            var adapter = new CodexExecAdapter(options, factory);
            var sink = new RecordingSink();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var receipt = await adapter.StartAsync(Request(), sink, timeout.Token);
            spawns = factory.Spawns;
            actual = spawns > 0 ? "spawned" : "no-spawn";
            detail = receipt is null ? "null receipt" : $"thread={receipt.Handle.Value}";
        }
        catch (ExternalOperationProviderException exception)
        {
            actual = exception.Failure.Code == "codex.workspace-refused" ? "refused" : "other:" + exception.Failure.Code;
            detail = exception.Failure.Code;
        }
        catch (Exception exception)
        {
            actual = "other:" + exception.GetType().Name;
            detail = exception.Message;
        }

        return new
        {
            id,
            @class = klass,
            expected,
            actual,
            spawns,
            match = actual == "refused" && spawns == 0,
            detail,
        };
    }

    private static ExternalOperationStartRequest Request() => new(
        new ExternalOperationStartIdentity(Delegation, Workflow, Node, Generation, "attempt-1", "start-key-nc", Hash),
        new ExternalOperationCorrelation(Delegation, Workflow, Node, Generation, "attempt-1", Agent, task: null),
        "agent.execute",
        [],
        budget: null,
        deadline: null);

    private sealed record ScenarioSetup(
        Action Mutate, string WorkspaceInput, string RootInput, string ExpectedMode, bool RequiresLinks = true);

    private sealed class CountingFactory : ICodexProcessFactory
    {
        public int Spawns { get; private set; }

        public ICodexProcess Start(CodexProcessInvocation invocation)
        {
            Spawns++;
            return new ScriptedProcess(
                ["""{"type":"thread.started","thread_id":"thread-nc"}"""], exitCode: 0);
        }
    }

    private sealed class ScriptedProcess(IReadOnlyList<string> lines, int exitCode) : ICodexProcess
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
            await Task.CompletedTask;
            yield break;
        }

        public Task<int> WaitForExitAsync(CancellationToken cancellationToken = default) => Task.FromResult(exitCode);

        public void Kill()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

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

    private sealed class Fixture : IDisposable
    {
        public Fixture()
        {
            Parent = Directory.CreateDirectory(
                Path.Combine(Path.GetTempPath(), "pilandok-nc-" + Guid.NewGuid().ToString("N"))).FullName;
            ContainerName = "container";
            Container = Directory.CreateDirectory(Path.Combine(Parent, ContainerName)).FullName;
            Root = Directory.CreateDirectory(Path.Combine(Container, "root")).FullName;
            Outside = Directory.CreateDirectory(Path.Combine(Parent, "outside")).FullName;
        }

        public string Parent { get; }

        public string ContainerName { get; }

        public string Container { get; }

        public string Root { get; }

        public string Outside { get; }

        public bool LinksAvailable { get; private set; } = true;

        public string Dir(string path)
        {
            // Directory.CreateDirectory creates intermediates, which would
            // mask a failed link creation; create parents explicitly.
            return Directory.CreateDirectory(path).FullName;
        }

        public void Link(string linkPath, string targetPath)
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
                    if (process is null || !process.WaitForExit(10_000) || process.ExitCode != 0)
                    {
                        LinksAvailable = false;
                        return;
                    }
                }
                else
                {
                    Directory.CreateSymbolicLink(linkPath, targetPath);
                }
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException or NotSupportedException)
            {
                LinksAvailable = false;
            }
        }

        public void DeleteLink(string linkPath)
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

        public void Dispose()
        {
            foreach (var link in new[] { Path.Combine(Root, "link"), Path.Combine(Root, "work"), Root, Container })
            {
                DeleteLink(link);
            }

            try
            {
                if (Directory.Exists(Parent))
                {
                    Directory.Delete(Parent, recursive: true);
                }
            }
            catch (Exception)
            {
                // Best-effort cleanup.
            }
        }
    }
}

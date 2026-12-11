using System.Diagnostics;
using System.Text.Json;

namespace Pilandok.Architecture.Qh02;

/// <summary>
/// Bounded filesystem experiment for the four QH-02 skipped tests. It runs only
/// inside a disposable directory supplied on the command line and never touches
/// the repository, the approved workspace root, or any shared path.
/// </summary>
internal static class Program
{
    private static readonly List<ExperimentResult> Results = [];
    private static string _base = string.Empty;

    public static int Main(string[] args)
    {
        _base = Path.GetFullPath(
            args.Length > 0
                ? args[0]
                : Path.Combine(Path.GetTempPath(), "pilandok-qh02-experiment"));

        if (Directory.Exists(_base))
        {
            RemoveJunctionsUnder(_base);
            Directory.Delete(_base, recursive: true);
        }

        Directory.CreateDirectory(_base);

        try
        {
            RunSymlinkPrivilegeProbe();
            RunJunctionPrivilegeProbe();
            RunInteriorJunctionResolution();
            RunAliasSwapInvisible();
            RunStoredComponentSwapDetected();
            RunRootSubstitutionPassesContainment();
            RunExceptionTypeMismatch();
        }
        finally
        {
            RemoveJunctionsUnder(_base);
            try
            {
                Directory.Delete(_base, recursive: true);
            }
            catch (IOException)
            {
                // Evidence of a failed cleanup is more useful than aborting the report.
            }
        }

        var allMatched = Results.All(result => result.Matched);
        Console.WriteLine(JsonSerializer.Serialize(
            new
            {
                Experiments = Results,
                AllMatched = allMatched,
            },
            new JsonSerializerOptions { WriteIndented = true }));

        File.WriteAllText(
            Path.Combine(AppContext.BaseDirectory, "qh02-experiment-results.json"),
            JsonSerializer.Serialize(
                new
                {
                    GeneratedAt = DateTimeOffset.UtcNow,
                    OperatingSystem = Environment.OSVersion.ToString(),
                    BaseDirectory = _base,
                    Experiments = Results,
                    AllMatched = allMatched,
                },
                new JsonSerializerOptions { WriteIndented = true }));

        return allMatched ? 0 : 1;
    }

    private static void RunSymlinkPrivilegeProbe()
    {
        var root = NewRoot("symlink-probe");
        var outside = NewRoot("symlink-outside");
        var link = Path.Combine(root, "link");
        var created = false;
        var exceptionType = string.Empty;

        try
        {
            Directory.CreateSymbolicLink(link, outside);
            created = true;
        }
        catch (Exception exception) when (
            exception is UnauthorizedAccessException or IOException)
        {
            exceptionType = exception.GetType().Name;
        }

        Add(
            "X1",
            "Symlink creation privilege",
            "Determine whether this host can create a directory symbolic link without elevation.",
            "An unprivileged Windows host denies Directory.CreateSymbolicLink with UnauthorizedAccessException or IOException; the skipped real-symlink test therefore cannot run here.",
            created
                ? "Symlink creation succeeded; the real-symlink test can run unmodified."
                : $"Symlink creation denied ({exceptionType}); the skip is environmental, not a missing capability claim.",
            created || exceptionType.Length > 0,
            "CodexWorkspaceTests.Real_escaping_symlink_rejected_or_skipped (CodexWorkspaceTests.cs:205, skip 218)");

        RemoveJunction(link);
    }

    private static void RunJunctionPrivilegeProbe()
    {
        var root = NewRoot("junction-probe");
        var outside = NewRoot("junction-outside");
        var link = Path.Combine(root, "link");
        var created = TryCreateJunction(link, outside);

        Add(
            "X2",
            "Junction creation privilege",
            "Determine whether this host can create a directory junction without elevation.",
            "Windows junction creation via mklink /J succeeds for an unprivileged user in a user-writable directory.",
            created
                ? "Junction created successfully; the two junction tests can run."
                : "Junction creation failed; the junction tests would skip here.",
            created,
            "CodexWorkspaceTests.Rejects_escaping_intermediate_junction (:271), Accepts_contained_intermediate_junction (:315)");

        RemoveJunction(link);
    }

    private static void RunInteriorJunctionResolution()
    {
        var root = Directory.CreateDirectory(Path.Combine(NewRoot("interior-root"), "root")).FullName;
        var real = Directory.CreateDirectory(Path.Combine(root, "real")).FullName;
        Directory.CreateDirectory(Path.Combine(real, "sub"));
        var link = Path.Combine(root, "a");
        var created = TryCreateJunction(link, real);

        if (!created)
        {
            Add("X3", "Interior junction resolution", "Resolve a contained interior junction.",
                "Unavailable.", "Junction could not be created.", false,
                "CodexWorkspaceTests.Accepts_contained_intermediate_junction");
            return;
        }

        var options = new Pilandok.Execution.Codex.CodexExecOptions(
            "probe", Path.Combine(link, "sub"), root);
        var expected = Path.Combine(real, "sub");
        var actual = options.WorkspaceDirectory;

        Add(
            "X3",
            "Interior junction resolution",
            "Prove that a contained interior junction is resolved to its physical target at construction.",
            "CodexExecOptions stores the physical target root/real/sub, not the alias root/a/sub.",
            actual,
            string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase),
            "CodexWorkspaceTests.Accepts_contained_intermediate_junction (:315)");
    }

    private static void RunAliasSwapInvisible()
    {
        var parent = NewRoot("alias-swap");
        var root = Directory.CreateDirectory(Path.Combine(parent, "root")).FullName;
        var real = Directory.CreateDirectory(Path.Combine(root, "real")).FullName;
        Directory.CreateDirectory(Path.Combine(real, "sub"));
        var outside = NewRoot("alias-swap-outside");
        Directory.CreateDirectory(Path.Combine(outside, "sub"));
        var link = Path.Combine(root, "link");
        TryCreateJunction(link, real);

        var options = new Pilandok.Execution.Codex.CodexExecOptions(
            "probe", Path.Combine(link, "sub"), root);
        var admitted = options.WorkspaceDirectory;

        RemoveJunction(link);
        TryCreateJunction(link, outside);

        var refused = false;
        var validated = string.Empty;
        try
        {
            validated = options.ValidateWorkspaceBeforeLaunch();
        }
        catch (Exception)
        {
            refused = true;
        }

        Add(
            "X4",
            "Alias swap after admission is invisible to validation",
            "Determine whether swapping the original alias after construction is detected.",
            "It is not detected: validation re-resolves the stored physical path, so the alias swap is invisible and the stored path is unchanged.",
            refused ? "Validation refused the swap." : $"Validation succeeded and returned '{validated}'.",
            !refused && string.Equals(validated, admitted, StringComparison.OrdinalIgnoreCase),
            "CodexWorkspaceTests.Validate_before_launch_refuses_swapped_link (:233) — exactly-once swap detection is not implemented");

        RemoveJunction(link);
    }

    private static void RunStoredComponentSwapDetected()
    {
        var parent = NewRoot("component-swap");
        var root = Directory.CreateDirectory(Path.Combine(parent, "root")).FullName;
        var workspace = Directory.CreateDirectory(Path.Combine(root, "real", "sub")).FullName;
        var outside = NewRoot("component-swap-outside");
        Directory.CreateDirectory(Path.Combine(outside, "sub"));

        var options = new Pilandok.Execution.Codex.CodexExecOptions("probe", workspace, root);
        var admitted = options.WorkspaceDirectory;

        // Swap the component that is still present in the stored resolved path.
        var real = Path.Combine(root, "real");
        Directory.Move(real, Path.Combine(root, "real-moved"));
        TryCreateJunction(real, outside);

        var exceptionType = "none";
        var refused = false;
        try
        {
            options.ValidateWorkspaceBeforeLaunch();
        }
        catch (Exception exception)
        {
            refused = true;
            exceptionType = exception.GetType().Name;
        }

        Add(
            "X5",
            "Stored-component swap is detected, with the wrong exception type",
            "Determine what happens when the stored workspace component is repointed after admission.",
            "Validation refuses the launch, but throws UnauthorizedAccessException; the adapter catches ArgumentException, so the refusal is not mapped to codex.workspace-refused.",
            $"refused={refused}, exception={exceptionType}, admitted={admitted}",
            refused && exceptionType == nameof(UnauthorizedAccessException),
            "CodexExecAdapter.StartAsync_refuses_workspace_that_escaped_after_admission (:988)");

        RemoveJunction(real);
    }

    private static void RunRootSubstitutionPassesContainment()
    {
        var parent = NewRoot("root-substitution");
        var root = Directory.CreateDirectory(Path.Combine(parent, "root")).FullName;
        Directory.CreateDirectory(Path.Combine(root, "real", "sub"));
        var outside = NewRoot("root-substitution-outside");
        Directory.CreateDirectory(Path.Combine(outside, "real", "sub"));

        var options = new Pilandok.Execution.Codex.CodexExecOptions(
            "probe", Path.Combine(root, "real", "sub"), root);
        var admitted = options.WorkspaceDirectory;

        // Replace the approved root itself: both root and workspace re-resolve
        // under the attacker-controlled target, so containment still passes.
        var moved = Path.Combine(parent, "root-moved");
        Directory.Move(root, moved);
        TryCreateJunction(root, outside);

        var refused = false;
        var validated = "none";
        try
        {
            validated = options.ValidateWorkspaceBeforeLaunch();
        }
        catch (Exception)
        {
            refused = true;
        }

        var stillContained = validated.StartsWith(
            Path.Combine(parent, "root") + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase);

        Add(
            "X6",
            "Root substitution passes containment",
            "Determine whether replacing the approved root itself is detected.",
            "It is not detected: both root and workspace re-resolve under the replacement, so containment passes and the validated workspace points outside the original directory.",
            refused
                ? "Validation refused the substitution."
                : $"Validation accepted '{validated}' (contains marker: {stillContained}).",
            !refused && validated.Contains("root-substitution-outside", StringComparison.OrdinalIgnoreCase),
            "Residual TOCTOU: path identity, not directory object identity");

        RemoveJunction(root);
    }

    private static void RunExceptionTypeMismatch()
    {
        var unauthorizedIsArgument = typeof(UnauthorizedAccessException)
            .IsSubclassOf(typeof(ArgumentException));

        Add(
            "X7",
            "Exception hierarchy mismatch",
            "Determine whether catching ArgumentException also catches UnauthorizedAccessException.",
            "It does not: UnauthorizedAccessException derives from SystemException, so the adapter's catch does not observe the validation refusal.",
            $"UnauthorizedAccessException is ArgumentException: {unauthorizedIsArgument}",
            !unauthorizedIsArgument,
            "CodexExecOptions.cs:109-114 throws UnauthorizedAccessException; CodexExecAdapter.cs:322 catches ArgumentException");
    }

    private static string NewRoot(string name)
    {
        var path = Path.Combine(_base, name);
        Directory.CreateDirectory(path);
        return path;
    }

    private static bool TryCreateJunction(string link, string target)
    {
        var start = new ProcessStartInfo("cmd.exe")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add("/c");
        start.ArgumentList.Add("mklink");
        start.ArgumentList.Add("/J");
        start.ArgumentList.Add(link);
        start.ArgumentList.Add(target);

        using var process = Process.Start(start);
        if (process is null)
        {
            return false;
        }

        process.WaitForExit();
        return process.ExitCode == 0 && Directory.Exists(link);
    }

    private static void RemoveJunction(string path)
    {
        if (!Directory.Exists(path))
        {
            return;
        }

        var info = new DirectoryInfo(path);
        if ((info.Attributes & FileAttributes.ReparsePoint) == 0)
        {
            Directory.Delete(path, recursive: true);
            return;
        }

        var start = new ProcessStartInfo("cmd.exe")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add("/c");
        start.ArgumentList.Add("rmdir");
        start.ArgumentList.Add(path);
        using var process = Process.Start(start);
        process?.WaitForExit();
    }

    private static void RemoveJunctionsUnder(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }

        foreach (var path in Directory.EnumerateDirectories(
                     directory, "*", SearchOption.AllDirectories))
        {
            var info = new DirectoryInfo(path);
            if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                RemoveJunction(path);
            }
        }
    }

    private static void Add(
        string id,
        string title,
        string objective,
        string hypothesis,
        string actual,
        bool matched,
        string sourceReference)
    {
        Results.Add(new ExperimentResult
        {
            Id = id,
            Title = title,
            Objective = objective,
            Hypothesis = hypothesis,
            Actual = actual,
            Matched = matched,
            SourceReference = sourceReference,
        });

        Console.WriteLine($"{(matched ? "MATCH" : "DIFF ")} {id} {title}");
    }
}

public sealed class ExperimentResult
{
    public required string Id { get; init; }

    public required string Title { get; init; }

    public required string Objective { get; init; }

    public required string Hypothesis { get; init; }

    public required string Actual { get; init; }

    public required bool Matched { get; init; }

    public required string SourceReference { get; init; }
}

using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 3 (Codex): containment and
/// canonicalization witnesses for <see cref="WorkspacePathResolution"/> and
/// <see cref="PhysicalWorkspaceFileSystem"/>. A configurable fake filesystem
/// makes link cycles, relative link targets and missing-parent walks
/// deterministic; real-filesystem tests cover the physical query seam
/// (dangling links, final-target chains, case probing) where the contract is
/// about the actual OS filesystem.
/// </summary>
[Collection("CodexHostState")]
public sealed class TqR2CodexPathWitnessTests
{
    // ------------------------------------------------- fake-fs containment

    private static string FakeRoot(string name) =>
        Path.GetFullPath(Path.Combine(Path.GetTempPath(), "tqrfake", name));

    private static string Join(params string[] parts) => Path.Combine(parts);

    [Fact]
    public void TQR_PATH01_Sibling_prefix_directory_is_not_under_root()
    {
        var root = FakeRoot("p01");
        var sibling = FakeRoot("p01-evil");
        var fs = new FakeFs();
        fs.AddDir(root);
        fs.AddDir(sibling);
        var act = () => WorkspacePathResolution.ResolveAndValidate(sibling, root, fs);
        act.Should().Throw<ArgumentException>()
            .Which.Message.Should().Contain("strictly beneath the approved workspace root");
    }

    [Fact]
    public void TQR_PATH02_Root_itself_is_never_a_candidate()
    {
        var root = FakeRoot("p02");
        var fs = new FakeFs();
        fs.AddDir(root);
        var act = () => WorkspacePathResolution.ResolveAndValidate(root, root, fs);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void TQR_PATH03_Link_cycle_fails_closed_as_non_convergence()
    {
        var root = FakeRoot("p03");
        var loop = Join(root, "work", "loop");
        var fs = new FakeFs();
        fs.AddDir(root);
        fs.AddDir(Join(root, "work"));
        // The loop points to itself: resolution can never converge.
        fs.AddLink(loop, loop);
        var act = () => WorkspacePathResolution.ResolveAndValidate(Join(loop, "deeper"), root, fs);
        // The budget throw is an ArgumentException, so the outer catch wraps it;
        // the non-convergence reason must still be visible in the exception chain.
        act.Should().Throw<ArgumentException>()
            .Which.ToString().Should().Contain("link resolution did not converge");
    }

    [Fact]
    public void TQR_PATH04_Final_target_fallback_is_used_when_single_link_target_is_null()
    {
        var root = FakeRoot("p04");
        var outside = FakeRoot("p04-outside");
        var fs = new FakeFs();
        fs.AddDir(root);
        fs.AddDir(outside);
        fs.AddDir(Join(root, "link"));
        // Single-level target unknown, but the final target escapes the root.
        fs.AddFinalTarget(Join(root, "link"), outside);
        var act = () => WorkspacePathResolution.ResolveAndValidate(Join(root, "link", "child"), root, fs);
        act.Should().Throw<ArgumentException>(
            "an escape discovered only through the final-target chain must be refused");
    }

    [Fact]
    public void TQR_PATH05_Relative_link_target_resolves_against_the_link_directory()
    {
        var root = FakeRoot("p05");
        var fs = new FakeFs();
        fs.AddDir(root);
        fs.AddDir(Join(root, "real"));
        fs.AddDir(Join(root, "alias"));
        fs.AddLink(Join(root, "alias"), "real"); // relative target
        var (workspace, resolvedRoot) = WorkspacePathResolution.ResolveAndValidate(Join(root, "alias"), root, fs);
        workspace.Should().Be(Join(root, "real"));
        resolvedRoot.Should().Be(root);
    }

    [Fact]
    public void TQR_PATH06_Missing_parent_appends_remainder_lexically()
    {
        var root = FakeRoot("p06");
        var fs = new FakeFs();
        fs.AddDir(root);
        // work does not exist yet; the whole remainder is appended lexically.
        var (workspace, _) = WorkspacePathResolution.ResolveAndValidate(Join(root, "work", "sub", "deep"), root, fs);
        workspace.Should().Be(Join(root, "work", "sub", "deep"));
    }

    [Fact]
    public void TQR_PATH07_Null_arguments_are_rejected()
    {
        var fs = new FakeFs();
        var root = FakeRoot("p07");
        ((Action)(() => WorkspacePathResolution.ResolveAndValidate(null!, root, fs)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("workspaceDirectory");
        ((Action)(() => WorkspacePathResolution.ResolveAndValidate(Join(root, "w"), null!, fs)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("approvedWorkspaceRoot");
        ((Action)(() => WorkspacePathResolution.ResolveAndValidate(Join(root, "w"), root, null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("fileSystem");
    }

    [Fact]
    public void TQR_PATH08_Unusable_path_is_an_argument_error_not_a_containment_verdict()
    {
        var act = () => WorkspacePathResolution.ToCanonicalAbsolute("bad\0path", "workspaceDirectory");
        var exception = act.Should().Throw<ArgumentException>().Which;
        exception.ParamName.Should().Be("workspaceDirectory");
        exception.Message.Should().Contain("The path is not a usable filesystem path.");
    }

    [Fact]
    public void TQR_PATH09_Canonicalization_trims_trailing_separators_and_keeps_root()
    {
        var sep = Path.DirectorySeparatorChar;
        var work = Join(Path.GetTempPath().TrimEnd(sep), "tqr", "work");
        WorkspacePathResolution.ToCanonicalAbsolute(work + sep + sep, "p")
            .Should().Be(Path.GetFullPath(work));
        if (OperatingSystem.IsWindows())
        {
            WorkspacePathResolution.ToCanonicalAbsolute(sep.ToString(), "p")
                .Should().MatchRegex("^[A-Za-z]:\\\\$",
                    "on Windows the bare root canonicalizes to the current drive root");
            WorkspacePathResolution.ToCanonicalAbsolute("C:", "p")
                .Should().Be("C:" + sep, "a bare drive letter canonicalizes to the drive root");
            WorkspacePathResolution.ToCanonicalAbsolute("C:/temp/work/", "p")
                .Should().Be("C:" + sep + "temp" + sep + "work",
                    "the alternate separator is normalized on Windows");
        }
        else
        {
            WorkspacePathResolution.ToCanonicalAbsolute(sep.ToString(), "p")
                .Should().Be(sep.ToString(), "the filesystem root stays the root");
        }
    }

    [Fact]
    public void TQR_PATH10_Case_comparison_follows_the_probed_filesystem()
    {
        var root = FakeRoot("p10");
        var sensitive = new FakeFs { CaseSensitive = true };
        sensitive.AddDir(root);
        WorkspacePathResolution.DetermineComparison(root, sensitive).Should().Be(StringComparison.Ordinal);
        var insensitive = new FakeFs { CaseSensitive = false };
        insensitive.AddDir(root);
        WorkspacePathResolution.DetermineComparison(root, insensitive).Should().Be(StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TQR_PATH11_Case_rules_follow_the_probed_filesystem_for_root_and_sibling()
    {
        var root = FakeRoot("p11");
        var sensitive = new FakeFs { CaseSensitive = true };
        sensitive.AddDir(root);
        sensitive.AddDir(Join(root, "work"));
        // On a case-SENSITIVE filesystem a case-variant child is a distinct,
        // legitimately contained path: accepted verbatim.
        var (wsSensitive, _) = WorkspacePathResolution.ResolveAndValidate(Join(root, "WORK"), root, sensitive);
        wsSensitive.Should().Be(Join(root, "WORK"));

        var insensitive = new FakeFs { CaseSensitive = false };
        insensitive.AddDir(root);
        // On a case-INSENSITIVE filesystem a case-variant of the ROOT itself
        // is the root: it is never a candidate workspace.
        var rootVariant = Join(Path.GetDirectoryName(root)!, Path.GetFileName(root).ToUpperInvariant());
        var act = () => WorkspacePathResolution.ResolveAndValidate(rootVariant, root, insensitive);
        act.Should().Throw<ArgumentException>(
            "on a case-insensitive filesystem a case-variant of the root is the root itself");
    }

    // ------------------------------------------- physical filesystem seam

    [Fact]
    public void TQR_PHYS01_Get_final_target_of_missing_path_is_null()
    {
        var root = NewDir();
        try
        {
            PhysicalWorkspaceFileSystem.Instance.GetFinalTarget(Path.Combine(root, "missing"))
                .Should().BeNull("a path that does not exist cannot be a link");
            PhysicalWorkspaceFileSystem.Instance.GetLinkTarget(Path.Combine(root, "missing"))
                .Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS02_Non_link_file_has_no_targets()
    {
        var root = NewDir();
        try
        {
            var file = Path.Combine(root, "plain.txt");
            File.WriteAllText(file, "x");
            PhysicalWorkspaceFileSystem.Instance.GetLinkTarget(file).Should().BeNull();
            PhysicalWorkspaceFileSystem.Instance.GetFinalTarget(file).Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS03_Dangling_link_reports_target_and_is_refused_end_to_end()
    {
        var root = NewDir();
        try
        {
            var outside = Path.Combine(Path.GetTempPath(), "tqr-path-outside-" + Guid.NewGuid().ToString("N"));
            var link = Path.Combine(root, "dangling");
            try
            {
                File.CreateSymbolicLink(link, outside);
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or PlatformNotSupportedException)
            {
                return; // link creation privileged on this host; covered on Linux CI
            }

            var fs = PhysicalWorkspaceFileSystem.Instance;
            fs.GetLinkTarget(link).Should().Be(outside,
                "a dangling link must still report its exact target so escapes are refused before execution");
            var act = () => WorkspacePathResolution.ResolveAndValidate(link, root, fs);
            act.Should().Throw<ArgumentException>(
                "a dangling link resolving outside the approved root must be refused");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS04_Final_target_follows_a_link_chain_to_the_end()
    {
        var root = NewDir();
        try
        {
            var final = Path.Combine(root, "final");
            Directory.CreateDirectory(final);
            var mid = Path.Combine(root, "mid");
            var leaf = Path.Combine(root, "leaf");
            try
            {
                // The chain resolves to a directory, so both links are
                // directory links. On Windows a file-typed reparse point
                // aimed at a directory target cannot be resolved by
                // ResolveLinkTarget (it throws), which made this witness
                // fail deterministically on hosted Windows runners while
                // passing on hosts that tolerated the type mismatch.
                // Directory-typed links are correct on every platform and
                // preserve the chain-resolution contract under test.
                Directory.CreateSymbolicLink(mid, final);
                Directory.CreateSymbolicLink(leaf, mid);
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or PlatformNotSupportedException)
            {
                return;
            }

            PhysicalWorkspaceFileSystem.Instance.GetFinalTarget(leaf).Should().Be(final);
            PhysicalWorkspaceFileSystem.Instance.GetLinkTarget(leaf).Should().Be(mid);
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS05_Case_probe_of_missing_root_is_conservatively_sensitive()
    {
        var root = NewDir();
        try
        {
            PhysicalWorkspaceFileSystem.Instance.IsCaseSensitive(Path.Combine(root, "missing"))
                .Should().BeTrue("an unprobeable root must fail closed to exact-case comparison");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS06_Case_probe_leaves_no_probe_files_behind()
    {
        var root = NewDir();
        try
        {
            PhysicalWorkspaceFileSystem.Instance.IsCaseSensitive(root).Should().Be(
                OperatingSystem.IsWindows() ? false : true,
                "the temp root on Windows is case-insensitive, on Linux case-sensitive");
            Directory.GetFiles(root, ".qingniao-case-*").Should().BeEmpty(
                "the probe file must be deleted after probing");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_PHYS07_Real_escaping_symlink_is_refused_end_to_end()
    {
        var root = NewDir();
        try
        {
            // The escape target is a SIBLING of the root, genuinely outside it.
            var outside = Path.Combine(Path.GetTempPath(), "tqr-path-outside-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(outside);
            var work = Path.Combine(root, "work");
            var link = Path.Combine(root, "linked");
            try
            {
                Directory.CreateDirectory(work);
                Directory.CreateSymbolicLink(link, outside);
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or PlatformNotSupportedException)
            {
                TryDelete(outside);
                return;
            }

            var act = () => new CodexExecOptions("p", link, root);
            act.Should().Throw<ArgumentException>(
                "a workspace that is a link resolving outside the approved root must be refused at admission");
            TryDelete(outside);
        }
        finally { TryDelete(root); }
    }

    // ---------------------------------------------------------- fake + helpers

    private sealed class FakeFs : IWorkspaceFileSystem
    {
        private readonly HashSet<string> dirs = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> links = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> finalTargets = new(StringComparer.Ordinal);

        public bool CaseSensitive { get; set; } = true;

        public void AddDir(string path) => dirs.Add(path);
        public void AddLink(string path, string target) => links[path] = target;
        public void AddFinalTarget(string path, string target) => finalTargets[path] = target;

        public bool DirectoryExists(string path) => Matches(dirs, path);

        public bool FileExists(string path) => false;

        public string? GetLinkTarget(string path) => links.TryGetValue(path, out var t) ? t : null;

        public string? GetFinalTarget(string path) => finalTargets.TryGetValue(path, out var t) ? t : null;

        public bool IsCaseSensitive(string resolvedRoot) => CaseSensitive;

        private bool Matches(HashSet<string> set, string path)
        {
            // An ancestor of a registered path exists too (the walk probes
            // from the filesystem root down), so treat prefixes as present.
            var separator = Path.DirectorySeparatorChar;
            foreach (var entry in set)
            {
                if (entry.Equals(path, StringComparison.Ordinal)
                    || entry.StartsWith(path + separator, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }

    private static string NewDir()
    {
        var root = Path.Combine(Path.GetTempPath(), "tqr-path-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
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
}

using System.IO;
using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 1 (Codex): contract witnesses for
/// the two open S1 clusters (TQ13-01 ExecutableAdmission substitution reasons,
/// TQ13-02 CodexEnvironmentPolicy allowlist) plus the remaining refusal
/// reasons. Every test asserts the observable contract: the machine-readable
/// <c>Reason</c> token, the exact refusal message shape, or the exact child
/// environment dictionary - never private implementation state.
/// </summary>
[Collection("CodexHostState")]
public sealed class TqR2CodexWitnessTests
{
    // The contractual platform-required allowlist, pinned independently of the
    // production array so that a mutated/deleted entry fails the per-name test.
    private static readonly string[] WindowsRequired =
    [
        "SystemRoot", "windir", "SystemDrive", "ComSpec", "PATHEXT",
        "PATH", "TEMP", "TMP", "USERPROFILE", "HOMEDRIVE", "HOMEPATH",
        "NUMBER_OF_PROCESSORS", "PROCESSOR_ARCHITECTURE", "OS",
    ];

    private static readonly string[] LinuxRequired =
    [
        "PATH", "HOME", "TMPDIR", "LANG", "LC_ALL", "USER", "LOGNAME",
    ];

    private static string[] PlatformRequired =>
        OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired;

    public static IEnumerable<object[]> RequiredVariableNames =>
        PlatformRequired.Select(name => new object[] { name });

    // ---------------------------------------------------------- environment

    [Theory]
    [MemberData(nameof(RequiredVariableNames))]
    public void TQR_ENV01_Every_required_variable_is_forwarded_with_the_host_value(string name)
    {
        var (root, work) = NewWorkspace();
        var previous = Environment.GetEnvironmentVariable(name);
        var sentinel = "tqr-sentinel-" + name;
        Environment.SetEnvironmentVariable(name, sentinel);
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            var environment = options.BuildChildEnvironment();
            environment.Should().NotBeNull("the default profile is an explicit allowlist, not full inheritance");
            environment!.ContainsKey(name).Should().BeTrue(
                $"required variable {name} must be forwarded from the host environment");
            var hostValue = Environment.GetEnvironmentVariable(name);
            hostValue.Should().NotBeNull();
            environment[name].Should().Be(hostValue,
                $"required variable {name} must carry the host value, not a filtered or altered one");
        }
        finally
        {
            Environment.SetEnvironmentVariable(name, previous);
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ENV02_Default_environment_contains_only_required_and_additional_names()
    {
        var (root, work) = NewWorkspace();
        Environment.SetEnvironmentVariable("TQR_CANARY_TOKEN", "canary-value-123");
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["TQR_HOST_GRANTED"] = "yes" },
            };
            var environment = options.BuildChildEnvironment()!;
            environment.ContainsKey("TQR_CANARY_TOKEN").Should().BeFalse(
                "ambient credential-bearing variables must be excluded by default");
            environment["TQR_HOST_GRANTED"].Should().Be("yes", "explicit host additions are forwarded");
            var allowed = new HashSet<string>(PlatformRequired, StringComparer.Ordinal);
            if (OperatingSystem.IsWindows())
            {
                allowed = new HashSet<string>(PlatformRequired, StringComparer.OrdinalIgnoreCase);
            }

            allowed.Add("TQR_HOST_GRANTED");
            foreach (var key in environment.Keys)
            {
                allowed.Contains(key).Should().BeTrue(
                    $"unexpected child variable '{key}' leaked past the allowlist");
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("TQR_CANARY_TOKEN", null);
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ENV03_Additional_entry_overrides_required_name_with_platform_comparer()
    {
        var (root, work) = NewWorkspace();
        var hostPath = Environment.GetEnvironmentVariable("PATH") ?? "host-path";
        Environment.SetEnvironmentVariable("PATH", hostPath);
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["PaTh"] = "tqr-override" },
            };
            var environment = options.BuildChildEnvironment()!;
            if (OperatingSystem.IsWindows())
            {
                // OrdinalIgnoreCase: "PaTh" and "PATH" are the same key.
                environment["PATH"].Should().Be("tqr-override",
                    "on Windows the host addition must override the required PATH entry");
            }
            else
            {
                // Ordinal: distinct keys, both present.
                environment["PATH"].Should().Be(hostPath);
                environment["PaTh"].Should().Be("tqr-override");
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", hostPath);
            TryDelete(root);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("A=B")]
    [InlineData("A\0B")]
    public void TQR_ENV04_Build_rejects_malformed_variable_names(string key)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { [key] = "x" },
            };
            var act = () => options.BuildChildEnvironment();
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("additional");
            exception.Message.Should().Contain(
                "Environment variable names must be non-empty and contain no '=' or null characters.");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ENV05_Build_rejects_null_character_in_value()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["OK"] = "x\0y" },
            };
            var act = () => options.BuildChildEnvironment();
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("additional");
            exception.Message.Should().Contain(
                "Environment variable values must not contain null characters.");
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------- admission

    [Fact]
    public void TQR_ADM01_Executable_missing_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            options.IsExecutableIdentityBound.Should().BeTrue();
            File.Delete(cli);
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<ExecutableRefusedException>().Which;
            exception.Reason.Should().Be("executable-missing");
            exception.Message.Should().Be("Executable launch refused (executable-missing).");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM02_Executable_unreadable_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);

            // Cross-platform determinism for "unreadable": the contract is
            // that an unreadable executable is refused, not that one specific
            // IO mechanism produces it. Windows enforces FileShare.None
            // exclusively; Unix advisory locking is not enforced, so the
            // permission bits are made the mechanism there. Both produce the
            // UnauthorizedAccessException/IOException the admission classifies
            // as executable-unreadable. The file is readable at admission (it
            // is hashed then) and made unreadable only for the launch check.
            if (OperatingSystem.IsWindows())
            {
                using var lockStream = new FileStream(cli, FileMode.Open, FileAccess.Read, FileShare.None);
                var act = () => options.ValidateExecutableBeforeLaunch();
                var exception = act.Should().Throw<ExecutableRefusedException>().Which;
                exception.Reason.Should().Be("executable-unreadable");
            }
            else
            {
                File.SetUnixFileMode(cli, UnixFileMode.None);
                try
                {
                    var act = () => options.ValidateExecutableBeforeLaunch();
                    var exception = act.Should().Throw<ExecutableRefusedException>().Which;
                    exception.Reason.Should().Be("executable-unreadable");
                }
                finally
                {
                    File.SetUnixFileMode(cli, UnixFileMode.UserRead | UnixFileMode.UserWrite);
                }
            }

        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM03_Executable_substituted_at_launch_is_refused_with_identity_reason()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            // Replace the file object: a different file moved onto the path.
            var replacement = Path.Combine(root, "replacement-cli");
            File.WriteAllText(replacement, "v2-different-object");
            File.Delete(cli);
            File.Move(replacement, cli);
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<ExecutableRefusedException>().Which;
            exception.Reason.Should().Be("executable-identity-changed");
            exception.Message.Should().Be("Executable launch refused (executable-identity-changed).");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM04_Executable_content_rewritten_at_launch_is_refused_with_content_reason()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "original content");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            File.WriteAllText(cli, "tampered content");
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<ExecutableRefusedException>().Which;
            exception.Reason.Should().Be("executable-content-changed");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM05_Executable_appearing_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = Path.Combine(root, "late-cli");
            var options = new CodexExecOptions("p", work, root, cliPath: cli);
            options.IsExecutableIdentityBound.Should().BeFalse(
                "an absolute path that does not exist at admission cannot be identity-pinned");
            File.WriteAllText(cli, "dropped");
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<ExecutableRefusedException>().Which;
            exception.Reason.Should().Be("executable-appeared");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM06_Schema_missing_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions("p", work, root, cliPath: cli, outputSchemaPath: schema);
            File.Delete(schema);
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<SchemaRefusedException>().Which;
            exception.Reason.Should().Be("schema-missing");
            exception.Message.Should().Be("Output schema launch refused (schema-missing).");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM07_Schema_substituted_at_launch_is_refused_with_identity_reason()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions("p", work, root, cliPath: cli, outputSchemaPath: schema);
            var replacement = Path.Combine(root, "replacement-schema.json");
            File.WriteAllText(replacement, """{"type":"array"}""");
            File.Delete(schema);
            File.Move(replacement, schema);
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<SchemaRefusedException>().Which;
            exception.Reason.Should().Be("schema-identity-changed");
            exception.Message.Should().Be("Output schema launch refused (schema-identity-changed).");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM08_Schema_unreadable_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions("p", work, root, cliPath: cli, outputSchemaPath: schema);

            // Same cross-platform mechanism as TQR_ADM02: an exclusive handle
            // on Windows, permission bits on Unix.
            if (OperatingSystem.IsWindows())
            {
                using var lockStream = new FileStream(schema, FileMode.Open, FileAccess.Read, FileShare.None);
                var act = () => options.ValidateExecutableBeforeLaunch();
                var exception = act.Should().Throw<SchemaRefusedException>().Which;
                exception.Reason.Should().Be("schema-unreadable");
            }
            else
            {
                File.SetUnixFileMode(schema, UnixFileMode.None);
                try
                {
                    var act = () => options.ValidateExecutableBeforeLaunch();
                    var exception = act.Should().Throw<SchemaRefusedException>().Which;
                    exception.Reason.Should().Be("schema-unreadable");
                }
                finally
                {
                    File.SetUnixFileMode(schema, UnixFileMode.UserRead | UnixFileMode.UserWrite);
                }
            }
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM09_Schema_content_rewritten_at_launch_is_refused()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "v1");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions("p", work, root, cliPath: cli, outputSchemaPath: schema);
            File.WriteAllText(schema, """{"type":"array"}""");
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<SchemaRefusedException>().Which;
            exception.Reason.Should().Be("schema-content-changed");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM10_Stable_admission_verifies_and_returns_the_resolved_path()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var cli = CreateCliFile(root, "stable");
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions("p", work, root, cliPath: cli, outputSchemaPath: schema);
            var resolved = options.ValidateExecutableBeforeLaunch();
            resolved.Should().Be(Path.GetFullPath(cli));
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM11_Bare_unresolved_cli_name_is_returned_weakly_without_identity_binding()
    {
        var (root, work) = NewWorkspace();
        try
        {
            const string bareName = "tqr-definitely-not-on-path-cli";
            var options = new CodexExecOptions("p", work, root, cliPath: bareName);
            options.IsExecutableIdentityBound.Should().BeFalse(
                "a bare name that does not resolve through PATH cannot be pinned");
            var resolved = options.ValidateExecutableBeforeLaunch();
            resolved.Should().Be(bareName, "the unresolved bare name is returned for the OS to reject at spawn");
        }
        finally
        {
            TryDelete(root);
        }
    }

    [Fact]
    public void TQR_ADM12_Schema_is_verified_at_launch_even_for_a_bare_unresolved_cli()
    {
        // Contract (VerifyBeforeLaunch): "Re-establishes executable AND SCHEMA
        // trust immediately before launch." A bare unresolved CLI must not
        // skip schema re-verification.
        var (root, work) = NewWorkspace();
        try
        {
            var schema = Path.Combine(root, "schema.json");
            File.WriteAllText(schema, """{"type":"object"}""");
            var options = new CodexExecOptions(
                "p", work, root, cliPath: "tqr-definitely-not-on-path-cli", outputSchemaPath: schema);
            File.Delete(schema);
            var act = () => options.ValidateExecutableBeforeLaunch();
            var exception = act.Should().Throw<SchemaRefusedException>().Which;
            exception.Reason.Should().Be("schema-missing");
        }
        finally
        {
            TryDelete(root);
        }
    }

    // ---------------------------------------------------------- helpers

    private static (string Root, string Work) NewWorkspace()
    {
        var root = Path.Combine(Path.GetTempPath(), "tqr-codex-" + Guid.NewGuid().ToString("N"));
        var work = Path.Combine(root, "work");
        Directory.CreateDirectory(work);
        return (root, work);
    }

    private static string CreateCliFile(string root, string content)
    {
        var cli = Path.Combine(root, "tqr-cli");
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
}

using FluentAssertions;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 batch 2 (Codex): input-validation and
/// identity-contract witnesses for <see cref="CodexExecOptions"/> (prompt,
/// model, paths, sandbox enum, output bound, deadline, environment entries)
/// and <see cref="WorkspaceIdentity"/> object-identity semantics. All assertions
/// are on the public/internal contract surface (exception type + ParamName +
/// diagnostic sentence, property values, identity tokens), never on
/// implementation details.
/// </summary>
public sealed class TqR2CodexOptionsWitnessTests
{
    // ------------------------------------------------------- CodexExecOptions

    [Fact]
    public void TQR_OPT01_Undefined_sandbox_enum_is_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var act = () => new CodexExecOptions("p", work, root, sandbox: (CodexSandboxMode)999);
            var exception = act.Should().Throw<ArgumentOutOfRangeException>().Which;
            exception.ParamName.Should().Be("sandbox");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT02_Model_is_kept_verbatim_and_null_stays_null()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var withModel = new CodexExecOptions("p", work, root, model: "host-model-1");
            withModel.Model.Should().Be("host-model-1");
            var without = new CodexExecOptions("p", work, root);
            without.Model.Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TQR_OPT03_Blank_model_is_rejected(string model)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var act = () => new CodexExecOptions("p", work, root, model: model);
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("model");
            exception.Message.Should().Contain("A value is required.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT04_Model_boundary_256_chars_ok_257_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var ok = new CodexExecOptions("p", work, root, model: new string('m', 256));
            ok.Model.Should().Be(new string('m', 256));
            var act = () => new CodexExecOptions("p", work, root, model: new string('m', 257));
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("model");
            exception.Message.Should().Contain("A value is too long or contains null characters.");
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void TQR_OPT05_Non_positive_max_output_bytes_is_rejected(long maxOutputBytes)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var act = () => new CodexExecOptions("p", work, root, maxOutputBytes: maxOutputBytes);
            var exception = act.Should().Throw<ArgumentOutOfRangeException>().Which;
            exception.ParamName.Should().Be("maxOutputBytes");
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TQR_OPT06_Blank_prompt_is_rejected(string prompt)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var act = () => new CodexExecOptions(prompt, work, root);
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("prompt");
            exception.Message.Should().Contain("A value is required.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT07_Prompt_boundary_and_null_character()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var ok = new CodexExecOptions(new string('x', 32_768), work, root);
            ok.Prompt.Should().Be(new string('x', 32_768));
            var tooLong = () => new CodexExecOptions(new string('x', 32_769), work, root);
            tooLong.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("prompt");
            var withNull = () => new CodexExecOptions("a\0b", work, root);
            var exception = withNull.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("prompt");
            exception.Message.Should().Contain("A value is too long or contains null characters.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT08_Prompt_is_trimmed()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var options = new CodexExecOptions("  do the work  ", work, root);
            options.Prompt.Should().Be("do the work");
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void TQR_OPT09_Non_positive_deadline_is_rejected_by_effective_deadline(int seconds)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var options = new CodexExecOptions("p", work, root) { MaxRunDuration = TimeSpan.FromSeconds(seconds) };
            var act = () => options.EffectiveMaxRunDuration();
            var exception = act.Should().Throw<ArgumentOutOfRangeException>().Which;
            exception.ParamName.Should().Be("MaxRunDuration");
            exception.Message.Should().Contain("The overall run deadline must be positive.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT10_Default_deadline_is_thirty_minutes_and_explicit_positive_is_used()
    {
        var (root, work) = NewWorkspace();
        try
        {
            new CodexExecOptions("p", work, root).EffectiveMaxRunDuration().Should().Be(TimeSpan.FromMinutes(30));
            var explicitValue = TimeSpan.FromMinutes(5);
            new CodexExecOptions("p", work, root) { MaxRunDuration = explicitValue }
                .EffectiveMaxRunDuration().Should().Be(explicitValue);
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData("")]
    [InlineData("A=B")]
    [InlineData("A\0B")]
    public void TQR_OPT11_Malformed_additional_environment_name_is_rejected(string key)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var options = new CodexExecOptions("p", work, root)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { [key] = "x" },
            };
            var act = () => options.ValidateChildEnvironment();
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("AdditionalEnvironmentVariables");
            exception.Message.Should().Contain(
                "Environment variable names must be non-empty and contain no '=' or null characters.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT12_Null_character_in_additional_environment_value_is_rejected()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var options = new CodexExecOptions("p", work, root)
            {
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["OK"] = "x\0y" },
            };
            var act = () => options.ValidateChildEnvironment();
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("AdditionalEnvironmentVariables");
            exception.Message.Should().Contain("Environment variable values must not contain null characters.");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_OPT13_Full_inheritance_skips_entry_validation_and_builds_null()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var options = new CodexExecOptions("p", work, root)
            {
                InheritFullEnvironment = true,
                AdditionalEnvironmentVariables = new Dictionary<string, string> { ["BAD=NAME"] = "x" },
            };
            var act = () => options.ValidateChildEnvironment();
            act.Should().NotThrow("full inheritance replaces the allowlist entirely");
            options.BuildChildEnvironment().Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TQR_OPT14_Blank_cli_path_is_rejected(string cliPath)
    {
        var (root, work) = NewWorkspace();
        try
        {
            var act = () => new CodexExecOptions("p", work, root, cliPath: cliPath);
            var exception = act.Should().Throw<ArgumentException>().Which;
            exception.ParamName.Should().Be("cliPath");
        }
        finally { TryDelete(root); }
    }

    // ------------------------------------------------------ WorkspaceIdentity

    [Fact]
    public void TQR_ID01_File_identity_is_stable_and_distinct_per_file()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var a = Path.Combine(root, "a.bin");
            var b = Path.Combine(root, "b.bin");
            File.WriteAllText(a, "a");
            File.WriteAllText(b, "b");
            var idA1 = WorkspaceIdentity.TryGetFile(a);
            var idA2 = WorkspaceIdentity.TryGetFile(a);
            var idB = WorkspaceIdentity.TryGetFile(b);
            idA1.Should().NotBeNull();
            idA1.Should().Be(idA2, "identity is a property of the file object, not of the call");
            idB.Should().NotBeNull();
            idB.Should().NotBe(idA1, "different file objects must have different identities");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_ID02_Missing_file_has_no_identity()
    {
        var (root, work) = NewWorkspace();
        try
        {
            WorkspaceIdentity.TryGetFile(Path.Combine(root, "missing.bin")).Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_ID03_Recreated_file_object_has_a_different_identity()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var path = Path.Combine(root, "swap.bin");
            File.WriteAllText(path, "v1");
            var before = WorkspaceIdentity.TryGetFile(path);
            var replacement = Path.Combine(root, "replacement.bin");
            File.WriteAllText(replacement, "v2");
            File.Delete(path);
            File.Move(replacement, path);
            var after = WorkspaceIdentity.TryGetFile(path);
            after.Should().NotBeNull();
            after.Should().NotBe(before, "substitution must be detectable via object identity");
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_ID04_Directory_identity_is_stable_distinct_and_null_for_missing()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var other = Path.Combine(root, "other");
            Directory.CreateDirectory(other);
            var idWork1 = WorkspaceIdentity.TryGet(work);
            var idWork2 = WorkspaceIdentity.TryGet(work);
            var idOther = WorkspaceIdentity.TryGet(other);
            idWork1.Should().NotBeNull();
            idWork1.Should().Be(idWork2);
            idOther.Should().NotBeNull();
            idOther.Should().NotBe(idWork1);
            WorkspaceIdentity.TryGet(Path.Combine(root, "missing-dir")).Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_ID05_Identity_is_supported_on_this_host()
    {
        // The admission classes refuse outright when identity is unsupported,
        // so the supported case is the contractual one on CI hosts. The
        // observable consequence is pinned on the real filesystem object:
        // an existing file resolves a non-null identity token and a missing
        // one resolves null (the weak case the admission classes refuse).
        WorkspaceIdentity.IsSupported.Should().BeTrue();
        var (root, work) = NewWorkspace();
        try
        {
            var file = Path.Combine(root, "supported.bin");
            File.WriteAllText(file, "x");
            WorkspaceIdentity.TryGetFile(file).Should().NotBeNull();
            WorkspaceIdentity.TryGetFile(Path.Combine(root, "absent.bin")).Should().BeNull();
        }
        finally { TryDelete(root); }
    }

    [Fact]
    public void TQR_ID06_Unix_identity_token_format_is_prefixed_when_on_linux()
    {
        var (root, work) = NewWorkspace();
        try
        {
            var file = Path.Combine(root, "fmt.bin");
            File.WriteAllText(file, "x");
            var id = WorkspaceIdentity.TryGetFile(file);
            if (OperatingSystem.IsLinux())
            {
                id.Should().MatchRegex("^unix:[0-9a-f]{16}:[0-9a-f]{16}$",
                    "the Linux identity is 'unix:' + 16-hex device + 16-hex inode");
            }
            else
            {
                id.Should().NotBeNullOrEmpty();
            }
        }
        finally { TryDelete(root); }
    }

    // ---------------------------------------------------------- helpers

    private static (string Root, string Work) NewWorkspace()
    {
        var root = Path.Combine(Path.GetTempPath(), "tqr-opts-" + Guid.NewGuid().ToString("N"));
        var work = Path.Combine(root, "work");
        Directory.CreateDirectory(work);
        return (root, work);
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

using FluentAssertions;
using Pilandok.Execution.Codex;

namespace Pilandok.Execution.Codex.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Codex) batch 6: witnesses for
/// <see cref="CodexEnvironmentPolicy"/> — the exact required-variable lists
/// per platform (each ambient required variable must be inherited verbatim),
/// the additional-variable validation contract, and override semantics.
/// Ambient variables are set and restored per test.
/// </summary>
[Collection("CodexHostState")]
public sealed class TqR2CodexEnvPolicyWitnessTests
{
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

    [Fact]
    public void TQR_ENV01_Every_required_variable_is_inherited_verbatim()
    {
        // Test-side platform contract: on Windows we expect WindowsRequired;
        // on Linux we expect LinuxRequired. This is the independently
        // specified contract — the test does NOT mirror the production's
        // platform-selection logic but independently specifies the expected
        // required variables for the current platform.
        string[] required;
        if (OperatingSystem.IsWindows())
        {
            required = WindowsRequired; // test's independent expectation for Windows
        }
        else
        {
            required = LinuxRequired; // test's independent expectation for Linux
        }

        var set = new List<(string Name, string? Old)>();
        try
        {
            foreach (var name in required)
            {
                var old = Environment.GetEnvironmentVariable(name);
                set.Add((name, old));
                Environment.SetEnvironmentVariable(name, "tqr-value-" + name);
            }

            var environment = CodexEnvironmentPolicy.Build(null);

            environment.Should().NotBeNull();
            foreach (var name in required)
            {
                // Some variables (e.g. NUMBER_OF_PROCESSORS on Windows) are
                // recomputed by the OS, so compare against the live value.
                var live = Environment.GetEnvironmentVariable(name);
                environment.Should().ContainKey(name,
                    $"required variable '{name}' must be inherited");
                environment![name].Should().Be(live,
                    $"required variable '{name}' must be inherited verbatim");
            }
        }
        finally
        {
            foreach (var (name, old) in set)
                Environment.SetEnvironmentVariable(name, old);
        }
    }

    [Fact]
    public void TQR_ENV02_Ambient_credentials_are_never_inherited()
    {
        var old = Environment.GetEnvironmentVariable("TQR_SECRET_TOKEN");
        Environment.SetEnvironmentVariable("TQR_SECRET_TOKEN", "leak-me");
        try
        {
            var environment = CodexEnvironmentPolicy.Build(null);

            environment.Should().NotBeNull();
            environment!.Keys.Should().NotContain("TQR_SECRET_TOKEN");
            environment.Values.Should().NotContain("leak-me");
        }
        finally
        {
            Environment.SetEnvironmentVariable("TQR_SECRET_TOKEN", old);
        }
    }

    [Fact]
    public void TQR_ENV03_Additional_variables_are_added_and_override_required()
    {
        var environment = CodexEnvironmentPolicy.Build(new Dictionary<string, string>
        {
            ["TQR_ADDED"] = "added-value",
            ["PATH"] = "/tqr/custom/bin",
        });

        environment.Should().NotBeNull();
        environment!["TQR_ADDED"].Should().Be("added-value");
        environment["PATH"].Should().Be("/tqr/custom/bin",
            "an explicit addition overrides the inherited required value");
    }

    [Fact]
    public void TQR_ENV04_Additional_variable_names_are_validated_exactly()
    {
        var actEmpty = () => CodexEnvironmentPolicy.Build(new Dictionary<string, string> { [""] = "v" });
        actEmpty.Should().Throw<ArgumentException>()
            .WithMessage("Environment variable names must be non-empty and contain no '=' or null characters. (Parameter 'additional')");

        var actEquals = () => CodexEnvironmentPolicy.Build(new Dictionary<string, string> { ["A=B"] = "v" });
        actEquals.Should().Throw<ArgumentException>()
            .WithMessage("Environment variable names must be non-empty and contain no '=' or null characters. (Parameter 'additional')");

        var actNullChar = () => CodexEnvironmentPolicy.Build(new Dictionary<string, string> { ["A\0B"] = "v" });
        actNullChar.Should().Throw<ArgumentException>()
            .WithMessage("Environment variable names must be non-empty and contain no '=' or null characters. (Parameter 'additional')");
    }

    [Fact]
    public void TQR_ENV05_Additional_variable_values_must_not_contain_null_characters()
    {
        var act = () => CodexEnvironmentPolicy.Build(new Dictionary<string, string> { ["OK"] = "v\0" });
        act.Should().Throw<ArgumentException>()
            .WithMessage("Environment variable values must not contain null characters. (Parameter 'additional')");
    }

    [Fact]
    public void TQR_ENV06_Name_matching_follows_platform_convention()
    {
        // On Windows the comparer is ordinal-ignore-case: "path" overrides
        // "PATH". On Linux it is ordinal: "path" is a separate variable.
        var environment = CodexEnvironmentPolicy.Build(new Dictionary<string, string>
        {
            ["path"] = "/tqr/lowercase",
        });

        environment.Should().NotBeNull();
        if (OperatingSystem.IsWindows())
        {
            environment!["PATH"].Should().Be("/tqr/lowercase");
            environment.Keys.Should().ContainSingle(k => string.Equals(k, "PATH", StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            environment!["path"].Should().Be("/tqr/lowercase");
            environment.ContainsKey("PATH").Should().Be(
                Environment.GetEnvironmentVariable("PATH") is not null,
                "ordinal comparer keeps 'path' and 'PATH' distinct");
        }
    }
}

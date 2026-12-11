namespace Pilandok.Execution.Codex;

/// <summary>
/// Default child-process environment policy. The child is an untrusted
/// subordinate: it must never inherit ambient credential authority from the
/// host process by default. The default set contains only platform-required
/// variables and non-secret configuration; credential-bearing variables
/// (API keys, tokens, passwords, cloud credentials, SSH agent sockets,
/// credential-helper configuration) and proxy variables (which may embed
/// credentials in URLs) are excluded and must be added deliberately by the
/// host through <c>CodexExecOptions.AdditionalEnvironmentVariables</c>.
/// </summary>
/// <remarks>
/// This is an application-level containment policy, not filesystem isolation:
/// the child can still read files the host principal can read. Environment
/// filtering alone is never claimed as an isolation mechanism. Variable-name
/// comparison follows platform convention: ordinal-ignore-case on Windows,
/// ordinal on Linux.
/// </remarks>
internal static class CodexEnvironmentPolicy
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

    /// <summary>Builds the exact environment for one child process.</summary>
    /// <param name="additional">Host-authorized additions (override defaults on name match).</param>
    /// <returns>The exact environment, or null when the host opted into full inheritance.</returns>
    public static IReadOnlyDictionary<string, string>? Build(
        IReadOnlyDictionary<string, string>? additional)
    {
        var comparer = OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;
        var environment = new Dictionary<string, string>(comparer);
        var required = OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired;
        foreach (var name in required)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (value is not null)
            {
                environment[name] = value;
            }
        }

        if (additional is not null)
        {
            foreach (var pair in additional)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Key.IndexOf('=') >= 0 || pair.Key.IndexOf('\0') >= 0)
                {
                    throw new ArgumentException(
                        "Environment variable names must be non-empty and contain no '=' or null characters.",
                        nameof(additional));
                }

                if (pair.Value.IndexOf('\0') >= 0)
                {
                    throw new ArgumentException(
                        "Environment variable values must not contain null characters.",
                        nameof(additional));
                }

                environment[pair.Key] = pair.Value;
            }
        }

        return environment;
    }
}

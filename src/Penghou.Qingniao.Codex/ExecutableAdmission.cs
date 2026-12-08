using System.Runtime.InteropServices;

namespace Penghou.Qingniao.Codex;

/// <summary>Launch refusal because the admitted executable no longer holds.</summary>
internal sealed class ExecutableRefusedException : UnauthorizedAccessException
{
    public ExecutableRefusedException(string reason, Exception? inner = null)
        : base($"Executable launch refused ({reason}).", inner)
    {
        Reason = reason;
    }

    /// <summary>Machine-readable refusal reason token (no paths).</summary>
    public string Reason { get; }
}

/// <summary>Launch refusal because the admitted output schema no longer holds.</summary>
internal sealed class SchemaRefusedException : UnauthorizedAccessException
{
    public SchemaRefusedException(string reason, Exception? inner = null)
        : base($"Output schema launch refused ({reason}).", inner)
    {
        Reason = reason;
    }

    /// <summary>Machine-readable refusal reason token (no paths).</summary>
    public string Reason { get; }
}

/// <summary>
/// Admission of the external CLI executable and output schema. The executable
/// is host configuration, never workspace or agent input: it is resolved once
/// at admission (absolute path, or bare name resolved through the host PATH)
/// and, when it exists, its filesystem object identity is pinned. Immediately
/// before launch the resolution and identity are re-established; a missing,
/// moved, replaced or re-pointed executable (including PATH shadowing between
/// admission and launch) is a refusal, never a spawn.
/// </summary>
/// <remarks>
/// This is an application-level trust boundary within profile S1, not an
/// OS-enforced isolation: the residual interval between verification and the
/// OS process creation is not closed (same documented TOCTOU as QH-02). A CLI
/// update legitimately changes the executable identity; the host must then
/// admit fresh options. That is deliberate: silent in-place updates of the
/// executable would otherwise be indistinguishable from substitution.
/// </remarks>
internal sealed class ExecutableAdmission
{
    private readonly string requestedCliPath;
    private readonly string resolvedCliPath;
    private readonly string? cliIdentity;
    private readonly string? schemaPath;
    private readonly string? schemaIdentity;

    private ExecutableAdmission(
        string requestedCliPath,
        string resolvedCliPath,
        string? cliIdentity,
        string? schemaPath,
        string? schemaIdentity)
    {
        this.requestedCliPath = requestedCliPath;
        this.resolvedCliPath = resolvedCliPath;
        this.cliIdentity = cliIdentity;
        this.schemaPath = schemaPath;
        this.schemaIdentity = schemaIdentity;
    }

    /// <summary>Gets whether the executable existed at admission and was identity-pinned.</summary>
    public bool IsExecutableIdentityBound => cliIdentity is not null;

    /// <summary>Gets the resolved executable path admitted for launch.</summary>
    public string ResolvedCliPath => resolvedCliPath;

    /// <summary>
    /// Creates the admission. <paramref name="cliPath"/> is host
    /// configuration. The schema, when supplied, must exist at admission and
    /// is identity-pinned as trusted host configuration.
    /// </summary>
    /// <exception cref="ArgumentException">Invalid configuration.</exception>
    /// <exception cref="PlatformNotSupportedException">The host cannot establish file identity.</exception>
    public static ExecutableAdmission Create(string cliPath, string? outputSchemaPath)
    {
        if (!WorkspaceIdentity.IsSupported)
        {
            throw new PlatformNotSupportedException(
                "Executable identity binding is not supported on this host; admission is refused.");
        }

        var resolvedCli = ResolveExecutable(cliPath);
        var cliIdentity = WorkspaceIdentity.TryGetFile(resolvedCli);
        if (File.Exists(resolvedCli) && cliIdentity is null)
        {
            throw new PlatformNotSupportedException(
                "File identity cannot be established for the CLI executable; admission is refused.");
        }

        string? schemaPath = null;
        string? schemaIdentity = null;
        if (outputSchemaPath is not null)
        {
            schemaPath = Path.GetFullPath(outputSchemaPath);
            if (!File.Exists(schemaPath))
            {
                throw new ArgumentException(
                    "The output schema file must exist at admission; it is trusted host configuration.",
                    nameof(outputSchemaPath));
            }

            schemaIdentity = WorkspaceIdentity.TryGetFile(schemaPath);
            if (schemaIdentity is null)
            {
                throw new PlatformNotSupportedException(
                    "File identity cannot be established for the output schema; admission is refused.");
            }
        }

        return new ExecutableAdmission(cliPath, resolvedCli, cliIdentity, schemaPath, schemaIdentity);
    }

    /// <summary>
    /// Re-establishes executable and schema trust immediately before launch.
    /// </summary>
    /// <returns>The resolved executable path to spawn.</returns>
    /// <exception cref="ExecutableRefusedException">The executable no longer holds.</exception>
    /// <exception cref="SchemaRefusedException">The schema no longer holds.</exception>
    public string VerifyBeforeLaunch()
    {
        string resolved;
        try
        {
            resolved = ResolveExecutable(requestedCliPath);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            throw new ExecutableRefusedException("executable-unresolvable", exception);
        }

        if (!PathEquals(resolved, resolvedCliPath))
        {
            // PATH resolution moved between admission and launch: possible
            // shadowing. Refuse rather than spawn an unadmitted path.
            throw new ExecutableRefusedException("executable-resolution-changed");
        }

        if (!Path.IsPathRooted(resolved))
        {
            // Bare name that was not resolvable through PATH at admission or
            // at launch: the OS resolves it at spawn. Identity pinning is
            // unavailable in this weak case (exposed via
            // IsExecutableIdentityBound); hosts that require pinning supply
            // an existing absolute path at admission.
            return resolved;
        }

        if (File.Exists(resolved))
        {
            if (cliIdentity is null)
            {
                // The file appeared after admission (for example an attacker
                // dropped it onto a PATH entry): refuse rather than spawn an
                // unadmitted file.
                throw new ExecutableRefusedException("executable-appeared");
            }

            var current = WorkspaceIdentity.TryGetFile(resolved);
            if (!string.Equals(current, cliIdentity, StringComparison.Ordinal))
            {
                // Replaced, updated in place, or re-pointed through a link.
                throw new ExecutableRefusedException("executable-identity-changed");
            }
        }
        else if (cliIdentity is not null)
        {
            throw new ExecutableRefusedException("executable-missing");
        }

        if (schemaPath is not null)
        {
            if (!File.Exists(schemaPath))
            {
                throw new SchemaRefusedException("schema-missing");
            }

            var currentSchema = WorkspaceIdentity.TryGetFile(schemaPath);
            if (!string.Equals(currentSchema, schemaIdentity, StringComparison.Ordinal))
            {
                throw new SchemaRefusedException("schema-identity-changed");
            }
        }

        return resolved;
    }

    /// <summary>
    /// Resolves the CLI path: absolute or rooted paths are canonicalized;
    /// bare names are resolved through the host PATH (Windows also applies
    /// PATHEXT). No shell is ever involved.
    /// </summary>
    private static string ResolveExecutable(string cliPath)
    {
        if (Path.IsPathRooted(cliPath))
        {
            return Path.GetFullPath(cliPath);
        }

        var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var extensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE;.CMD;.BAT;.COM")
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
            : [string.Empty];

        foreach (var directory in pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var dir = directory.Trim();
            if (dir.Length == 0)
            {
                continue;
            }

            string full;
            try
            {
                full = Path.GetFullPath(Path.Combine(dir, cliPath));
            }
            catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
            {
                continue;
            }

            foreach (var extension in extensions)
            {
                var candidate = OperatingSystem.IsWindows() && extension.Length > 0
                    && !cliPath.EndsWith(extension, StringComparison.OrdinalIgnoreCase)
                        ? full + extension
                        : full;
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        // Not found on PATH: admit the name with its would-be resolution
        // recorded as the bare name; launch then requires existence at the
        // same resolution (see VerifyBeforeLaunch).
        return cliPath;
    }

    private static bool PathEquals(string left, string right) =>
        string.Equals(
            left,
            right,
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
}

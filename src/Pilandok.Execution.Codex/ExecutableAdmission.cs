using System.Runtime.InteropServices;

namespace Pilandok.Execution.Codex;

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
/// Two complementary pins are recorded at admission and re-verified at
/// launch: the filesystem object identity (substitution / re-pointing) and a
/// SHA-256 content hash (in-place content rewrite of the same file object).
/// This is an application-level trust boundary within profile S1, not an
/// OS-enforced isolation: the residual interval between verification and the
/// OS process creation is not closed (same documented TOCTOU as QH-02), and
/// the pinned location itself must sit where the subordinate cannot write
/// (the same trusted-host-configuration prerequisite as the approved root).
/// A CLI update legitimately changes both pins; the host must then admit
/// fresh options. That is deliberate: silent executable updates would
/// otherwise be indistinguishable from substitution.
/// </remarks>
internal sealed class ExecutableAdmission
{
    private readonly string requestedCliPath;
    private readonly string resolvedCliPath;
    private readonly string? cliIdentity;
    private readonly string? cliHash;
    private readonly string? schemaPath;
    private readonly string? schemaIdentity;
    private readonly string? schemaHash;

    private ExecutableAdmission(
        string requestedCliPath,
        string resolvedCliPath,
        string? cliIdentity,
        string? cliHash,
        string? schemaPath,
        string? schemaIdentity,
        string? schemaHash)
    {
        this.requestedCliPath = requestedCliPath;
        this.resolvedCliPath = resolvedCliPath;
        this.cliIdentity = cliIdentity;
        this.cliHash = cliHash;
        this.schemaPath = schemaPath;
        this.schemaIdentity = schemaIdentity;
        this.schemaHash = schemaHash;
    }

    /// <summary>Gets whether the executable existed at admission and was identity-pinned.</summary>
    public bool IsExecutableIdentityBound => cliIdentity is not null;

    /// <summary>Gets the resolved executable path admitted for launch.</summary>
    public string ResolvedCliPath => resolvedCliPath;

    /// <summary>
    /// Creates the admission. <paramref name="cliPath"/> is host
    /// configuration. The schema, when supplied, must exist at admission and
    /// is identity-pinned as trusted host configuration. Both existing files
    /// are additionally content-hashed (SHA-256): object identity alone does
    /// not detect an in-place content rewrite of the same file object, so the
    /// hash is the content-integrity half of the pin and the identity is the
    /// substitution half.
    /// </summary>
    /// <exception cref="ArgumentException">Invalid configuration.</exception>
    /// <exception cref="PlatformNotSupportedException">The host cannot establish file identity or read the file for hashing.</exception>
    public static ExecutableAdmission Create(string cliPath, string? outputSchemaPath)
    {
        if (!WorkspaceIdentity.IsSupported)
        {
            throw new PlatformNotSupportedException(
                "Executable identity binding is not supported on this host; admission is refused.");
        }

        var resolvedCli = ResolveExecutable(cliPath);
        string? cliIdentity = null;
        string? cliHash = null;
        if (File.Exists(resolvedCli))
        {
            cliIdentity = WorkspaceIdentity.TryGetFile(resolvedCli);
            if (cliIdentity is null)
            {
                throw new PlatformNotSupportedException(
                    "File identity cannot be established for the CLI executable; admission is refused.");
            }

            cliHash = HashFile(resolvedCli)
                ?? throw new PlatformNotSupportedException(
                    "The CLI executable cannot be read for content hashing; admission is refused.");
        }

        string? schemaPath = null;
        string? schemaIdentity = null;
        string? schemaHash = null;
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

            schemaHash = HashFile(schemaPath)
                ?? throw new PlatformNotSupportedException(
                    "The output schema cannot be read for content hashing; admission is refused.");
        }

        return new ExecutableAdmission(cliPath, resolvedCli, cliIdentity, cliHash, schemaPath, schemaIdentity, schemaHash);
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

        if (Path.IsPathRooted(resolved))
        {
            // Absolute/rooted resolution: the executable pin is fully
            // re-established. A bare name that stays unresolved is the weak
            // case (no pin possible, exposed via IsExecutableIdentityBound)
            // and falls through to the schema check below.
            if (File.Exists(resolved))
            {
                if (cliIdentity is null || cliHash is null)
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

                var currentHash = HashFile(resolved);
                if (currentHash is null)
                {
                    throw new ExecutableRefusedException("executable-unreadable");
                }

                if (!string.Equals(currentHash, cliHash, StringComparison.OrdinalIgnoreCase))
                {
                    // Same file object, rewritten content: identity alone would
                    // miss this; the content hash catches it.
                    throw new ExecutableRefusedException("executable-content-changed");
                }
            }
            else if (cliIdentity is not null)
            {
                throw new ExecutableRefusedException("executable-missing");
            }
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

            var currentSchemaHash = HashFile(schemaPath);
            if (currentSchemaHash is null)
            {
                throw new SchemaRefusedException("schema-unreadable");
            }

            if (!string.Equals(currentSchemaHash, schemaHash, StringComparison.OrdinalIgnoreCase))
            {
                throw new SchemaRefusedException("schema-content-changed");
            }
        }

        return resolved;
    }

    /// <summary>SHA-256 content hash of a file, or null when it cannot be read.</summary>
    private static string? HashFile(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var sha = System.Security.Cryptography.SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(stream));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return null;
        }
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

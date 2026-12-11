namespace Pilandok.Execution.Codex;

/// <summary>
/// One Codex execution: the task prompt, the approved workspace it may touch,
/// and the bounds the host enforces. Both directories are stored as canonical
/// absolute paths with symlinks, junctions and reparse points resolved: the
/// workspace must sit strictly beneath <see cref="ApprovedWorkspaceRoot"/> on
/// the physical filesystem, never be the root itself, and never escape it
/// through a link. Re-validate with <see cref="ValidateWorkspaceBeforeLaunch"/>
/// immediately before spawning; path checks alone are not a sandbox.
/// </summary>
public sealed record CodexExecOptions
{
    private readonly WorkspaceAdmission admission;
    private readonly ExecutableAdmission executableAdmission;

    /// <summary>Creates Codex execution options with validation.</summary>
    public CodexExecOptions(
        string prompt,
        string workspaceDirectory,
        string approvedWorkspaceRoot,
        string cliPath = "codex",
        CodexSandboxMode sandbox = CodexSandboxMode.WorkspaceWrite,
        string? model = null,
        string? outputSchemaPath = null,
        long maxOutputBytes = 1_048_576,
        bool ephemeral = false)
    {
        Prompt = RequireText(prompt, nameof(prompt), 32_768);
        var workspace = RequirePath(workspaceDirectory, nameof(workspaceDirectory));
        var root = RequirePath(approvedWorkspaceRoot, nameof(approvedWorkspaceRoot));
        admission = WorkspaceAdmission.Create(workspace, root);
        WorkspaceDirectory = admission.Workspace;
        ApprovedWorkspaceRoot = admission.Root;
        IsWorkspaceIdentityBound = admission.IsIdentityBound;

        CliPath = RequireText(cliPath, nameof(cliPath), 1_024);
        OutputSchemaPath = outputSchemaPath is null
            ? null
            : RequireText(outputSchemaPath, nameof(outputSchemaPath), 1_024);
        executableAdmission = ExecutableAdmission.Create(CliPath, OutputSchemaPath);
        IsExecutableIdentityBound = executableAdmission.IsExecutableIdentityBound;
        if (!Enum.IsDefined(sandbox))
        {
            throw new ArgumentOutOfRangeException(nameof(sandbox));
        }

        Model = model is null ? null : RequireText(model, nameof(model), 256);
        if (maxOutputBytes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxOutputBytes));
        }

        Sandbox = sandbox;
        MaxOutputBytes = maxOutputBytes;
        Ephemeral = ephemeral;
    }

    /// <summary>Gets the task instruction sent to Codex.</summary>
    public string Prompt { get; }
    /// <summary>Gets the workspace Codex runs in: canonical absolute, physically resolved, strictly beneath the approved root.</summary>
    public string WorkspaceDirectory { get; }
    /// <summary>Gets the approved root the workspace must sit under: canonical absolute and physically resolved.</summary>
    public string ApprovedWorkspaceRoot { get; }
    /// <summary>Gets the CLI executable name or path.</summary>
    public string CliPath { get; }
    /// <summary>Gets the sandbox policy.</summary>
    public CodexSandboxMode Sandbox { get; }
    /// <summary>Gets the optional model override.</summary>
    public string? Model { get; }
    /// <summary>Gets the optional JSON Schema path for the final response.</summary>
    public string? OutputSchemaPath { get; }
    /// <summary>Gets the maximum captured stdout bytes.</summary>
    public long MaxOutputBytes { get; }
    /// <summary>Gets whether session files are persisted (false keeps resume).</summary>
    public bool Ephemeral { get; }

    /// <summary>
    /// Gets whether the approved root existed at admission and its operating
    /// system identity was captured. When false, admission is path-based only;
    /// hosts that require identity binding must admit an existing root and
    /// treat this value as a capability boundary, not a hint.
    /// </summary>
    public bool IsWorkspaceIdentityBound { get; }

    /// <summary>
    /// Gets whether the CLI executable existed at admission and its filesystem
    /// object identity was pinned. When false, the executable was not found at
    /// admission; launch then requires the same resolution and existence, but
    /// cannot detect replacement of a file that was absent at admission.
    /// </summary>
    public bool IsExecutableIdentityBound { get; }

    /// <summary>
    /// Gets or sets the bounded overall run deadline, measured monotonically
    /// from process launch. When null, the adapter applies
    /// <see cref="DefaultMaxRunDuration"/>. Must be positive when set. The
    /// deadline bounds the whole run (startup, prompt transmission, output,
    /// cleanup); it cannot be extended by child output or retries, and it is
    /// not an OS-level resource-containment guarantee.
    /// </summary>
    public TimeSpan? MaxRunDuration { get; init; }

    /// <summary>
    /// Gets or sets host-authorized additional environment variables for the
    /// child process. These are the only way credential-bearing or proxy
    /// variables reach the child; they are never inherited ambiently.
    /// </summary>
    public IReadOnlyDictionary<string, string>? AdditionalEnvironmentVariables { get; init; }

    /// <summary>
    /// Gets or sets whether the child inherits the full parent environment.
    /// Default false: the child receives only the platform-required variables
    /// plus <see cref="AdditionalEnvironmentVariables"/>. Setting true is an
    /// explicit, weaker compatibility profile and must be identifiable as such
    /// by the host.
    /// </summary>
    public bool InheritFullEnvironment { get; init; }

    /// <summary>The bounded default overall run deadline applied when <see cref="MaxRunDuration"/> is null.</summary>
    public static readonly TimeSpan DefaultMaxRunDuration = TimeSpan.FromMinutes(30);

    private static string RequireText(string? value, string name, int maximumLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A value is required.", name);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maximumLength || trimmed.IndexOf('\0') >= 0)
        {
            throw new ArgumentException("A value is too long or contains null characters.", name);
        }

        return trimmed;
    }

    private static string RequirePath(string? value, string name) => RequireText(value, name, 32_768);

    /// <summary>
    /// Re-establishes containment and directory identity immediately before
    /// launch and returns the canonical workspace directory to spawn in.
    /// </summary>
    /// <remarks>
    /// Construction-time validation cannot see links, junctions, renames or
    /// replacements made afterwards, so the adapter (and any direct host use)
    /// must call this right before spawning and refuse on failure. A changing
    /// filesystem is an access refusal, not a caller argument error. This is a
    /// containment and identity check, not a sandbox: the residual interval
    /// between this call and the operating system's process launch is governed
    /// by the supported execution profile, which requires an approved root and
    /// ancestors that the subordinate cannot rewrite.
    /// </remarks>
    /// <returns>The canonical workspace directory.</returns>
    /// <exception cref="UnauthorizedAccessException">Containment or identity can no longer be established.</exception>
    public string ValidateWorkspaceBeforeLaunch() => admission.VerifyBeforeLaunch();

    /// <summary>
    /// Re-establishes executable and output-schema trust immediately before
    /// launch and returns the resolved executable path to spawn.
    /// </summary>
    /// <remarks>
    /// The executable is host configuration, never workspace or agent input.
    /// A missing, moved, replaced or re-pointed executable — including PATH
    /// shadowing between admission and launch — is a refusal, not a spawn.
    /// Refusal messages carry reason tokens only, never paths. Like the
    /// workspace check, this is an application-level check within profile S1;
    /// the residual interval before the OS process creation is governed by the
    /// same documented TOCTOU limitation.
    /// </remarks>
    /// <returns>The resolved executable path.</returns>
    /// <exception cref="UnauthorizedAccessException">Executable or schema trust can no longer be established.</exception>
    public string ValidateExecutableBeforeLaunch() => executableAdmission.VerifyBeforeLaunch();

    /// <summary>Builds the exact child environment, or null for full inheritance (explicit weak profile).</summary>
    internal IReadOnlyDictionary<string, string>? BuildChildEnvironment()
    {
        if (InheritFullEnvironment)
        {
            return null;
        }

        return CodexEnvironmentPolicy.Build(AdditionalEnvironmentVariables);
    }

    /// <summary>Gets the effective bounded overall run deadline, validating any explicit value.</summary>
    internal TimeSpan EffectiveMaxRunDuration()
    {
        var value = MaxRunDuration ?? DefaultMaxRunDuration;
        if (value <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxRunDuration), "The overall run deadline must be positive.");
        }

        return value;
    }

    /// <summary>
    /// Validates host-authorized additional environment entries eagerly (the
    /// adapter calls this at construction so a malformed entry is a
    /// caller argument error, never a mid-launch surprise).
    /// </summary>
    internal void ValidateChildEnvironment()
    {
        if (InheritFullEnvironment || AdditionalEnvironmentVariables is null)
        {
            return;
        }

        foreach (var pair in AdditionalEnvironmentVariables)
        {
            if (string.IsNullOrEmpty(pair.Key) || pair.Key.IndexOf('=') >= 0 || pair.Key.IndexOf('\0') >= 0)
            {
                throw new ArgumentException(
                    "Environment variable names must be non-empty and contain no '=' or null characters.",
                    nameof(AdditionalEnvironmentVariables));
            }

            if (pair.Value.IndexOf('\0') >= 0)
            {
                throw new ArgumentException(
                    "Environment variable values must not contain null characters.",
                    nameof(AdditionalEnvironmentVariables));
            }
        }
    }
}

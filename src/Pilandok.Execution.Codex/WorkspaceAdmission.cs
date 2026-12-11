namespace Pilandok.Execution.Codex;

/// <summary>
/// Supplies stable directory identity. A seam so admission rules can be tested
/// with synthetic identities and with platforms that cannot provide one.
/// </summary>
internal interface IWorkspaceIdentitySource
{
    /// <summary>Gets whether this host can establish a stable directory identity.</summary>
    bool IsSupported { get; }

    /// <summary>Gets the identity token for an existing directory, or null.</summary>
    string? TryGet(string directory);
}

/// <summary>Production identity source backed by the operating system.</summary>
internal sealed class PhysicalWorkspaceIdentitySource : IWorkspaceIdentitySource
{
    /// <summary>Gets the shared instance.</summary>
    public static readonly PhysicalWorkspaceIdentitySource Instance = new();

    private PhysicalWorkspaceIdentitySource()
    {
    }

    /// <inheritdoc />
    public bool IsSupported => WorkspaceIdentity.IsSupported;

    /// <inheritdoc />
    public string? TryGet(string directory) => WorkspaceIdentity.TryGet(directory);
}

/// <summary>
/// The admission record for one workspace: the requested inputs, the resolved
/// and physically contained paths, and the directory identities that must still
/// hold immediately before a launch.
/// </summary>
/// <remarks>
/// <para>
/// Admission is a <em>containment and identity</em> check, not a sandbox. It
/// answers three questions at admission and again before launch: is the
/// workspace still beneath the approved root, do the original inputs still
/// resolve to the admitted paths, and are the admitted directories still the
/// same operating-system objects? A directory replaced by a junction, symlink,
/// mount or rename changes identity and is refused.
/// </para>
/// <para>
/// The residual window between the final verification and the operating
/// system's process launch is not closed by this type. The supported execution
/// profile therefore requires that the approved root and its ancestors are not
/// writable by the subordinate process or by untrusted local users; under that
/// assumption a substituted directory cannot be installed inside the window.
/// </para>
/// </remarks>
internal sealed class WorkspaceAdmission
{
    private readonly string requestedWorkspace;
    private readonly string requestedRoot;
    private readonly string workspace;
    private readonly string root;
    private readonly string[] ancestorIdentities;
    private readonly string? workspaceIdentity;
    private readonly IWorkspaceIdentitySource identitySource;

    private WorkspaceAdmission(
        string requestedWorkspace,
        string requestedRoot,
        string workspace,
        string root,
        string[] ancestorIdentities,
        string? workspaceIdentity,
        IWorkspaceIdentitySource identitySource)
    {
        this.requestedWorkspace = requestedWorkspace;
        this.requestedRoot = requestedRoot;
        this.workspace = workspace;
        this.root = root;
        this.ancestorIdentities = ancestorIdentities;
        this.workspaceIdentity = workspaceIdentity;
        this.identitySource = identitySource;
    }

    /// <summary>Gets the admitted canonical workspace path.</summary>
    public string Workspace => workspace;

    /// <summary>Gets the admitted canonical root path.</summary>
    public string Root => root;

    /// <summary>
    /// Gets whether the approved root existed at admission and its operating
    /// system identity was captured. Path-only admission occurs when the root
    /// does not exist yet; hosts that require identity binding must admit an
    /// existing root.
    /// </summary>
    public bool IsIdentityBound => ancestorIdentities.Length > 0;

    /// <summary>Creates an admission record from caller-supplied paths.</summary>
    /// <exception cref="ArgumentException">The paths cannot be admitted.</exception>
    /// <exception cref="PlatformNotSupportedException">The host cannot establish directory identity.</exception>
    public static WorkspaceAdmission Create(
        string workspaceInput,
        string rootInput,
        IWorkspaceIdentitySource? identitySource = null)
    {
        var source = identitySource ?? PhysicalWorkspaceIdentitySource.Instance;
        if (!source.IsSupported)
        {
            throw new PlatformNotSupportedException(
                "Workspace identity binding is not supported on this host; admission is refused.");
        }

        var (workspace, root) = WorkspacePathResolution.ResolveAndValidate(
            workspaceInput, rootInput, PhysicalWorkspaceFileSystem.Instance);

        // Canonicalize the inputs once so a later working-directory change
        // cannot alter what they mean, while still re-resolving any link or
        // junction component at launch.
        var requestedWorkspace = WorkspacePathResolution.ToCanonicalAbsolute(
            workspaceInput, nameof(workspaceInput));
        var requestedRoot = WorkspacePathResolution.ToCanonicalAbsolute(
            rootInput, nameof(rootInput));

        EnsureRootIsNotWorldWritable(root);

        var ancestors = CaptureAncestors(root, source);
        if (Directory.Exists(root) && ancestors.Length == 0)
        {
            throw new PlatformNotSupportedException(
                "Directory identity cannot be established for the approved root; admission is refused.");
        }

        string? workspaceIdentity = null;
        if (Directory.Exists(workspace))
        {
            workspaceIdentity = source.TryGet(workspace);
            if (workspaceIdentity is null)
            {
                throw new PlatformNotSupportedException(
                    "Directory identity cannot be established for the admitted workspace; admission is refused.");
            }
        }

        return new WorkspaceAdmission(
            requestedWorkspace,
            requestedRoot,
            workspace,
            root,
            ancestors,
            workspaceIdentity,
            source);
    }

    /// <summary>
    /// Re-establishes containment and identity immediately before a launch and
    /// returns the workspace to spawn in.
    /// </summary>
    /// <exception cref="UnauthorizedAccessException">Admission evidence no longer holds.</exception>
    public string VerifyBeforeLaunch()
    {
        (string Workspace, string Root) resolved;
        try
        {
            resolved = WorkspacePathResolution.ResolveAndValidate(
                requestedWorkspace, requestedRoot, PhysicalWorkspaceFileSystem.Instance);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            throw Refuse("workspace-admission-mismatch", exception);
        }

        if (!PathEquals(resolved.Workspace, workspace) || !PathEquals(resolved.Root, root))
        {
            throw Refuse("workspace-admission-mismatch", null);
        }

        (string Workspace, string Root) stored;
        try
        {
            stored = WorkspacePathResolution.ResolveAndValidate(
                workspace, root, PhysicalWorkspaceFileSystem.Instance);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            throw Refuse("workspace-admission-mismatch", exception);
        }

        if (!PathEquals(stored.Workspace, workspace) || !PathEquals(stored.Root, root))
        {
            throw Refuse("workspace-admission-mismatch", null);
        }

        if (IsIdentityBound)
        {
            var current = CaptureAncestors(root, identitySource);
            if (!IdentitiesEqual(current, ancestorIdentities))
            {
                throw Refuse("workspace-identity-changed", null);
            }

            if (workspaceIdentity is not null)
            {
                var currentWorkspace = identitySource.TryGet(workspace);
                if (!string.Equals(currentWorkspace, workspaceIdentity, StringComparison.Ordinal))
                {
                    throw Refuse("workspace-identity-changed", null);
                }
            }
        }

        return workspace;
    }

    private static string[] CaptureAncestors(string resolvedRoot, IWorkspaceIdentitySource source)
    {
        if (!Directory.Exists(resolvedRoot))
        {
            return [];
        }

        var components = WorkspacePathResolution.SplitComponents(resolvedRoot);
        var identities = new List<string>(components.Count);
        var current = components[0];
        for (var index = 1; index < components.Count; index++)
        {
            current = Path.Combine(current, components[index]);
            var identity = source.TryGet(current);
            if (identity is null)
            {
                // A component between the volume root and the admitted root
                // could not be identified: fail closed rather than accept a
                // partially pinned chain.
                throw new PlatformNotSupportedException(
                    "Directory identity cannot be established for an approved-root ancestor; admission is refused.");
            }

            identities.Add(identity);
        }

        return [.. identities];
    }

    private static void EnsureRootIsNotWorldWritable(string root)
    {
        if (!OperatingSystem.IsLinux() || !Directory.Exists(root))
        {
            return;
        }

        var mode = File.GetUnixFileMode(root);
        var worldWritable = (mode & UnixFileMode.OtherWrite) != 0;
        var sticky = (mode & UnixFileMode.StickyBit) != 0;
        if (worldWritable && !sticky)
        {
            throw new ArgumentException(
                "The approved workspace root is writable by other users and is not sticky; " +
                "a shared, subordinate-writable root is outside the supported execution profile.",
                "approvedWorkspaceRoot");
        }
    }

    private static bool IdentitiesEqual(string[] left, string[] right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

        for (var index = 0; index < left.Length; index++)
        {
            if (!string.Equals(left[index], right[index], StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    private static bool PathEquals(string left, string right) =>
        string.Equals(
            left,
            right,
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

    private static UnauthorizedAccessException Refuse(string reason, Exception? inner) =>
        new($"Workspace launch refused ({reason}).", inner);
}

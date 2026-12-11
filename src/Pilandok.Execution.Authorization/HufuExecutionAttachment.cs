using System.Text;
using Penghou.Hufu;

namespace Pilandok.Execution.Authorization;

/// <summary>
/// Encodes a Hufu child execution context as the opaque value of a
/// <see cref="DelegationExecutionAttachment"/>. The attachment carries only
/// what the execution side needs to reconstruct the child
/// <see cref="AuthenticatedAuthorityContext"/>: no lineage, parent grant,
/// approval tuple, or delegability data.
/// </summary>
/// <remarks>
/// <para>
/// The value is <b>not</b> a bearer credential and is <b>not</b> a
/// message authentication code. It is a bound transport record: the encoding
/// names the delegation and generation it was issued for, and resolution
/// requires the caller to supply the delegation and generation obtained from
/// host-owned durable state. A copied attachment from another delegation or
/// generation is therefore refused, but a party that can author the value for
/// the correct delegation can still fabricate context fields, because no
/// shared secret exists at this boundary. Qingniao never interprets the value;
/// the execution side must resolve it through <see cref="TryResolve"/> with its
/// expected binding and refuse to run when resolution fails (wrong kind,
/// malformed value, foreign or stale binding, or unresolvable context), never
/// falling back to running without authority.
/// </para>
/// <para>
/// Resolution proves only that the value was encoded for the named
/// delegation and generation. Before constructing an authorized execution the
/// consumer must additionally revalidate the resolved context (tenant,
/// subject, run, revision, fence) against the host-owned execution record and
/// current Hufu authority, exactly as it would for any other unauthenticated
/// input. Authenticating the attachment itself would require a host-owned key
/// with defined ownership, rotation, and domain separation; no such key exists
/// at this boundary, so no authenticity is claimed and none may be inferred.
/// </para>
/// </remarks>
public static class HufuExecutionAttachment
{
    /// <summary>Well-known attachment kind produced by the Hufu preflight.</summary>
    public const string Kind = "penghou.hufu.authority-context";

    /// <summary>Current encoding version. Earlier versions are refused, never upgraded implicitly.</summary>
    public const string EncodingVersion = "hufu-context-v2";

    /// <summary>
    /// Encodes a child execution context as an attachment value bound to the
    /// delegation and generation it was derived for.
    /// </summary>
    /// <exception cref="ArgumentException">A binding or context field is invalid.</exception>
    public static string Encode(string delegationId, string generation, AuthenticatedAuthorityContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return string.Join(
            ".",
            EncodingVersion,
            Field(Binding(delegationId, nameof(delegationId))),
            Field(Binding(generation, nameof(generation))),
            Field(context.TenantId),
            Field(context.SubjectId),
            Field(context.RunId),
            Field(context.RevisionId),
            Field(context.FenceId));
    }

    /// <summary>
    /// Decodes an attachment value to its child execution context after
    /// checking that it is bound to the expected delegation and generation.
    /// Throws on any malformed or foreign input; prefer
    /// <see cref="TryResolve"/> at execution boundaries.
    /// </summary>
    /// <param name="value">The attachment value.</param>
    /// <param name="expectedDelegationId">
    /// The delegation identity from host-owned durable state, never the
    /// attachment itself.
    /// </param>
    /// <param name="expectedGeneration">The generation from host-owned durable state.</param>
    /// <exception cref="ArgumentException">A value is missing.</exception>
    /// <exception cref="FormatException">
    /// The value is malformed, from an unsupported encoding version, or bound to
    /// a different delegation or generation.
    /// </exception>
    public static AuthenticatedAuthorityContext Decode(
        string value,
        string expectedDelegationId,
        string expectedGeneration)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("An execution attachment value is required.", nameof(value));
        }

        var expectedDelegation = Binding(expectedDelegationId, nameof(expectedDelegationId));
        var expectedGenerationValue = Binding(expectedGeneration, nameof(expectedGeneration));

        var parts = value.Split('.');
        if (parts.Length != 8 || !string.Equals(parts[0], EncodingVersion, StringComparison.Ordinal))
        {
            throw new FormatException("The execution attachment value is not a supported Hufu authority context.");
        }

        var delegationId = Unfield(parts[1]);
        var generation = Unfield(parts[2]);
        if (!string.Equals(delegationId, expectedDelegation, StringComparison.Ordinal)
            || !string.Equals(generation, expectedGenerationValue, StringComparison.Ordinal))
        {
            throw new FormatException(
                "The execution attachment value is bound to a different delegation or generation.");
        }

        return new AuthenticatedAuthorityContext(
            Unfield(parts[3]),
            Unfield(parts[4]),
            Unfield(parts[5]),
            Unfield(parts[6]),
            Unfield(parts[7]));
    }

    /// <summary>
    /// Resolves an execution attachment to its Hufu child execution context,
    /// requiring it to be bound to the expected delegation and generation.
    /// Returns false (never throws) for a missing attachment, a foreign kind, a
    /// malformed value, an unsupported version, a foreign or stale binding, or
    /// an invalid context. A false result must fail closed: do not construct an
    /// authorized execution from it.
    /// </summary>
    /// <param name="attachment">The attachment to resolve.</param>
    /// <param name="expectedDelegationId">The delegation identity from host-owned durable state.</param>
    /// <param name="expectedGeneration">The generation from host-owned durable state.</param>
    /// <param name="context">The resolved context, or null.</param>
    public static bool TryResolve(
        DelegationExecutionAttachment? attachment,
        string expectedDelegationId,
        string expectedGeneration,
        out AuthenticatedAuthorityContext? context)
    {
        context = null;
        if (attachment is null
            || !string.Equals(attachment.Kind, Kind, StringComparison.Ordinal))
        {
            return false;
        }

        try
        {
            var resolved = Decode(attachment.Value, expectedDelegationId, expectedGeneration);
            if (!AuthorityValidation.ValidContext(resolved))
            {
                return false;
            }

            context = resolved;
            return true;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return false;
        }
    }

    private static string Binding(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl))
        {
            throw new ArgumentException("A delegation binding is required.", parameterName);
        }

        return value;
    }

    private static string Field(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("An authority context field is required.", nameof(value));
        }

        return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
    }

    private static string Unfield(string value)
    {
        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(value));
        }
        catch (FormatException exception)
        {
            throw new FormatException("The execution attachment value is not a Hufu authority context.", exception);
        }

        if (string.IsNullOrEmpty(decoded))
        {
            throw new FormatException("The execution attachment value is not a Hufu authority context.");
        }

        return decoded;
    }
}

using FluentAssertions;
using Penghou.Hufu;

namespace Pilandok.Execution.Authorization.Tests;

/// <summary>
/// Proves the Hufu preflight adapter: strict boring requested-authority
/// mapping that fails closed, exact Hufu-to-Qingniao status preservation, an
/// opaque attachment carrying only the child execution context, and no adapter
/// grant cache (Hufu owns derivation idempotency).
/// </summary>
public sealed class HufuDelegationAuthorityPreflightTests
{
    private static readonly DateTimeOffset NotBefore = new(2026, 10, 8, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = NotBefore.AddHours(1);
    private static readonly AuthorityStoreActor Actor = new("tenant", "host", "session-1");
    private static readonly AuthenticatedAuthorityContext ParentContext =
        new("tenant", "supervisor", "run-parent", "rev", "fence");
    private static readonly AuthenticatedAuthorityContext ChildContext =
        new("tenant", "delegation", "run-child", "rev", "fence");

    [Fact]
    public async Task Permit_returns_a_resolvable_attachment_carrying_only_the_child_context()
    {
        var grant = new AuthorityGrant(
            "grant-child",
            [AuthorityAction.ReadFile],
            new AuthorityScope("workspace", "src/service", AuthorityScopeKind.Subtree),
            [],
            NotBefore,
            ExpiresAt);
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Permit, grant, "grant-parent", "deriv-1", null));
        var preflight = CreatePreflight(store);
        var ct = TestContext.Current.CancellationToken;
        var delegation = new DelegationId(Guid.NewGuid());
        var generation = new NodeGenerationId(Guid.NewGuid());

        var decision = await preflight.PreflightAsync(CreateContext(delegation, generation), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Permit);
        decision.ExecutionAttachment.Should().NotBeNull();
        decision.ExecutionAttachment!.Kind.Should().Be(HufuExecutionAttachment.Kind);
        HufuExecutionAttachment.TryResolve(
            decision.ExecutionAttachment,
            delegation.Value.ToString("D"),
            generation.Value.ToString("D"),
            out var resolved).Should().BeTrue();
        resolved.Should().Be(ChildContext);
        store.Calls.Should().Be(1);
        store.LastCommand!.ParentGrantId.Should().Be("grant-parent");
        store.LastCommand.Requested.Actions.Should().Equal(AuthorityAction.ReadFile);
    }

    [Fact]
    public async Task Deny_preserves_the_hufu_reason_without_collapsing()
    {
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Deny, null, "grant-parent", "deriv-1", "hufu.not-contained"));
        var preflight = CreatePreflight(store);
        var ct = TestContext.Current.CancellationToken;

        var decision = await preflight.PreflightAsync(CreateContext(), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Be("hufu.not-contained");
        decision.ExecutionAttachment.Should().BeNull();
    }

    [Fact]
    public async Task Unavailable_preserves_its_distinct_status()
    {
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Unavailable, null, "grant-parent", "deriv-1", "hufu.store-behind"));
        var preflight = CreatePreflight(store);
        var ct = TestContext.Current.CancellationToken;

        var decision = await preflight.PreflightAsync(CreateContext(), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Unavailable);
        decision.Reason.Should().Be("hufu.store-behind");
        decision.ExecutionAttachment.Should().BeNull();
    }

    [Fact]
    public async Task Unknown_action_fails_closed_as_deny_without_calling_the_store()
    {
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Permit, null, "grant-parent", "deriv-1", null));
        var preflight = CreatePreflight(store);
        var requested = new Pilandok.Execution.RequestedAuthority(
            ["DeleteEverything"],
            new RequestedAuthorityScope("workspace", "src", RequestedAuthorityScopeKind.Subtree),
            [],
            NotBefore,
            ExpiresAt);
        var ct = TestContext.Current.CancellationToken;

        var decision = await preflight.PreflightAsync(CreateContext(requested: requested), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Contain("Unknown authority action");
        store.Calls.Should().Be(0);
    }

    [Fact]
    public async Task Exclusion_outside_scope_fails_closed_as_deny_without_calling_the_store()
    {
        // Qingniao carries the envelope verbatim; Hufu rejects the
        // non-contained exclusion and the adapter refuses rather than narrowing.
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Permit, null, "grant-parent", "deriv-1", null));
        var preflight = CreatePreflight(store);
        var requested = new Pilandok.Execution.RequestedAuthority(
            ["ReadFile"],
            new RequestedAuthorityScope("workspace", "src/service", RequestedAuthorityScopeKind.Subtree),
            [new RequestedAuthorityScope("workspace", "src/other", RequestedAuthorityScopeKind.Subtree)],
            NotBefore,
            ExpiresAt);
        var ct = TestContext.Current.CancellationToken;

        var decision = await preflight.PreflightAsync(CreateContext(requested: requested), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        store.Calls.Should().Be(0);
    }

    [Fact]
    public async Task Unreachable_store_fails_closed_as_unavailable()
    {
        var store = new ThrowingDerivationStore();
        var preflight = CreatePreflight(store);
        var ct = TestContext.Current.CancellationToken;

        var decision = await preflight.PreflightAsync(CreateContext(), ct);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Unavailable);
        decision.ExecutionAttachment.Should().BeNull();
    }

    [Fact]
    public async Task Adapter_keeps_no_grant_cache_and_repeats_the_derivation_call()
    {
        var grant = new AuthorityGrant(
            "grant-child",
            [AuthorityAction.ReadFile],
            new AuthorityScope("workspace", "src/service", AuthorityScopeKind.Subtree),
            [],
            NotBefore,
            ExpiresAt);
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Permit, grant, "grant-parent", "deriv-1", null));
        var preflight = CreatePreflight(store);
        var context = CreateContext();
        var ct = TestContext.Current.CancellationToken;

        var first = await preflight.PreflightAsync(context, ct);
        var second = await preflight.PreflightAsync(context, ct);

        first.Status.Should().Be(DelegationAuthorityPreflightStatus.Permit);
        second.Status.Should().Be(DelegationAuthorityPreflightStatus.Permit);
        first.ExecutionAttachment.Should().Be(second.ExecutionAttachment);
        store.Calls.Should().Be(2);
    }

    [Fact]
    public void TryResolve_rejects_foreign_kind_malformed_value_and_missing_attachment()
    {
        var (delegation, generation) = Binding();

        HufuExecutionAttachment.TryResolve(null, delegation, generation, out var missing).Should().BeFalse();
        missing.Should().BeNull();

        var foreign = new DelegationExecutionAttachment(
            "other.kind", HufuExecutionAttachment.Encode(delegation, generation, ChildContext));
        HufuExecutionAttachment.TryResolve(foreign, delegation, generation, out var wrongKind).Should().BeFalse();
        wrongKind.Should().BeNull();

        var malformed = new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, "not-a-context");
        HufuExecutionAttachment.TryResolve(malformed, delegation, generation, out var badValue).Should().BeFalse();
        badValue.Should().BeNull();
    }

    [Fact]
    public void Attachment_round_trip_is_exact_and_kind_scoped()
    {
        var (delegation, generation) = Binding();
        var value = HufuExecutionAttachment.Encode(delegation, generation, ChildContext);

        HufuExecutionAttachment.Decode(value, delegation, generation).Should().Be(ChildContext);

        var attachment = new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, value);
        attachment.Kind.Should().Be("penghou.hufu.authority-context");
        HufuExecutionAttachment.TryResolve(attachment, delegation, generation, out var resolved).Should().BeTrue();
        resolved.Should().Be(ChildContext);
    }

    [Fact]
    public void Attachment_copied_to_another_delegation_is_refused()
    {
        var (delegation, generation) = Binding();
        var attachment = new DelegationExecutionAttachment(
            HufuExecutionAttachment.Kind,
            HufuExecutionAttachment.Encode(delegation, generation, ChildContext));

        HufuExecutionAttachment.TryResolve(
            attachment, Guid.NewGuid().ToString("D"), generation, out var resolved).Should().BeFalse();
        resolved.Should().BeNull();
    }

    [Fact]
    public void Attachment_from_an_earlier_generation_is_refused()
    {
        var (delegation, generation) = Binding();
        var attachment = new DelegationExecutionAttachment(
            HufuExecutionAttachment.Kind,
            HufuExecutionAttachment.Encode(delegation, generation, ChildContext));

        HufuExecutionAttachment.TryResolve(
            attachment, delegation, Guid.NewGuid().ToString("D"), out var resolved).Should().BeFalse();
        resolved.Should().BeNull();
    }

    [Fact]
    public void Legacy_unbound_encoding_is_refused_not_upgraded()
    {
        var (delegation, generation) = Binding();
        static string Field(string value) =>
            Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        var legacy = string.Join(
            ".",
            "hufu-context-v1",
            Field(ChildContext.TenantId),
            Field(ChildContext.SubjectId),
            Field(ChildContext.RunId),
            Field(ChildContext.RevisionId),
            Field(ChildContext.FenceId));
        var attachment = new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, legacy);

        HufuExecutionAttachment.TryResolve(attachment, delegation, generation, out var resolved).Should().BeFalse();
        resolved.Should().BeNull();
    }

    [Fact]
    public void Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context()
    {
        // Documented limit of this boundary: with no host-owned key there is
        // no authenticity. A party that can author the value for the correct
        // delegation can fabricate context fields, so a resolvable attachment
        // is never sufficient authority on its own. This test exists to keep
        // the residual honest and would need to be replaced, not relaxed, if a
        // keyed encoding is ever introduced.
        var (delegation, generation) = Binding();
        static string Field(string value) =>
            Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        var forged = string.Join(
            ".",
            HufuExecutionAttachment.EncodingVersion,
            Field(delegation),
            Field(generation),
            Field("other-tenant"),
            Field(ChildContext.SubjectId),
            Field(ChildContext.RunId),
            Field(ChildContext.RevisionId),
            Field(ChildContext.FenceId));

        HufuExecutionAttachment.TryResolve(
            new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, forged),
            delegation,
            generation,
            out var resolved).Should().BeTrue("the encoding is not a MAC; consumer revalidation is mandatory");
        resolved!.TenantId.Should().Be("other-tenant");
    }

    private static (string Delegation, string Generation) Binding() =>
        (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));

    private static HufuDelegationAuthorityPreflight CreatePreflight(IAuthorityDerivationStore store) =>
        new(store, Actor, ParentContext, (_, _) => ChildContext);

    private static DelegationAuthorityPreflightContext CreateContext(
        DelegationId? delegationId = null,
        NodeGenerationId? generation = null,
        Pilandok.Execution.RequestedAuthority? requested = null) =>
        new(
            delegationId ?? new DelegationId(Guid.NewGuid()),
            generation ?? new NodeGenerationId(Guid.NewGuid()),
            "grant-parent",
            requested ?? new Pilandok.Execution.RequestedAuthority(
                ["ReadFile"],
                new RequestedAuthorityScope("workspace", "src/service", RequestedAuthorityScopeKind.Subtree),
                [],
                NotBefore,
                ExpiresAt));

    private sealed class FakeDerivationStore(
        Func<AuthorityDerivationCommand, AuthorityGrantDerivationResult> derive) : IAuthorityDerivationStore
    {
        public int Calls { get; private set; }
        public AuthorityDerivationCommand? LastCommand { get; private set; }

        public ValueTask<AuthorityGrantDerivationResult> DeriveAsync(
            AuthorityDerivationCommand command,
            CancellationToken cancellationToken = default)
        {
            Calls++;
            LastCommand = command;
            return new(derive(command));
        }

        public ValueTask<AuthorityGrantLineage?> GetLineageAsync(
            string childGrantId,
            CancellationToken cancellationToken = default) =>
            new((AuthorityGrantLineage?)null);
    }

    private sealed class ThrowingDerivationStore : IAuthorityDerivationStore
    {
        public ValueTask<AuthorityGrantDerivationResult> DeriveAsync(
            AuthorityDerivationCommand command,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromException<AuthorityGrantDerivationResult>(
                new InvalidOperationException("Derivation store unavailable."));

        public ValueTask<AuthorityGrantLineage?> GetLineageAsync(
            string childGrantId,
            CancellationToken cancellationToken = default) =>
            new((AuthorityGrantLineage?)null);
    }
}

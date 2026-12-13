using FluentAssertions;
using Penghou.Hufu;

namespace Pilandok.Execution.Authorization.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-01 Phase G behavioural witnesses. Each test is named
/// for the surviving mutant it is designed to kill in the native baseline
/// campaigns (D-TQ12/D-TQ13): reason-code propagation on deny/unavailable,
/// the cancellation pre-check, guard rails on both host seams, and the
/// documented deny reasons of the preflight adapter. They assert behaviour and
/// contract tokens, never implementation details.
/// </summary>
public sealed class TqContractWitnessTests
{
    private static readonly DateTimeOffset NotBefore = new(2026, 10, 8, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = NotBefore.AddHours(1);
    private static readonly AuthorityStoreActor Actor = new("tenant", "host", "session-1");
    private static readonly AuthenticatedAuthorityContext ParentContext =
        new("tenant", "supervisor", "run-parent", "rev", "fence");
    private static readonly AuthenticatedAuthorityContext ChildContext =
        new("tenant", "delegation", "run-child", "rev", "fence");

    // ---- authorizer: reason-code propagation (kills the "?? constant" defaults) ----

    [Fact]
    public async Task TQ_A1_Deny_propagates_the_authority_reason_code()
    {
        var authority = new RecordingAuthority((request, _) => ValueTask.FromResult(
            new AuthorityRequestAuthorization(request, AuthorityStatus.Deny,
                new AuthorityDecision(AuthorityStatus.Deny, "authority.deny-because", "snapshot-x", "evaluator-x",
                    new string('b', 64)), false)));
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(
            new ProviderStartAuthorizationContext(new DelegationId(Guid.NewGuid()), "workspace", "codex", 0),
            TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Denied);
        outcome.ReasonCode.Should().Be("authority.deny-because",
            "a deny carrying an authority reason code must not collapse to the bounded default");
    }

    [Fact]
    public async Task TQ_A2_Unavailable_propagates_the_authority_reason_code()
    {
        var authority = new RecordingAuthority((request, _) => ValueTask.FromResult(
            new AuthorityRequestAuthorization(request, AuthorityStatus.Unavailable,
                new AuthorityDecision(AuthorityStatus.Unavailable, "authority.store-far", "snapshot-x", "evaluator-x",
                    new string('b', 64)), false)));
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(
            new ProviderStartAuthorizationContext(new DelegationId(Guid.NewGuid()), "workspace", "codex", 0),
            TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Unavailable);
        outcome.ReasonCode.Should().Be("authority.store-far");
    }

    // ---- authorizer: cancellation and input guards ----

    [Fact]
    public async Task TQ_A3_Already_cancelled_token_refuses_before_any_binding_resolution()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var resolverCalled = false;
        var authority = new RecordingAuthority();
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang",
            (_, _) =>
            {
                resolverCalled = true;
                return ValueTask.FromResult<(string, string)?>(("tester", "workspace"));
            });

        var act = async () => await authorizer.AuthorizeAsync(
            new ProviderStartAuthorizationContext(new DelegationId(Guid.NewGuid()), "workspace", "codex", 0),
            cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        resolverCalled.Should().BeFalse("cancellation must be observed before any binding work begins");
        authority.Requests.Should().BeEmpty();
    }

    [Fact]
    public void TQ_A4_Blank_tenant_identity_is_rejected_at_construction()
    {
        var authority = new RecordingAuthority();

        var act = () => new HufuProviderStartAuthorizer(
            authority, "   ", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        act.Should().Throw<ArgumentException>("a start authorizer without a tenant identity must not exist");
    }

    // ---- preflight: host seam guards ----

    [Fact]
    public void TQ_A5_Preflight_requires_all_host_seams()
    {
        var okStore = new FakeDerivationStore();
        Func<string, string, AuthenticatedAuthorityContext> okFactory = (_, _) => ChildContext;
        var nullStore = new Action(() => new HufuDelegationAuthorityPreflight(null!, Actor, ParentContext, okFactory));
        var nullActor = new Action(() => new HufuDelegationAuthorityPreflight(okStore, null!, ParentContext, okFactory));
        var nullParent = new Action(() => new HufuDelegationAuthorityPreflight(okStore, Actor, null!, okFactory));
        var nullFactory = new Action(() => new HufuDelegationAuthorityPreflight(okStore, Actor, ParentContext, null!));

        nullStore.Should().Throw<ArgumentNullException>();
        nullActor.Should().Throw<ArgumentNullException>();
        nullParent.Should().Throw<ArgumentNullException>();
        nullFactory.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task TQ_A6_Preflight_rejects_a_null_context_before_touching_the_store()
    {
        var store = new FakeDerivationStore();
        var preflight = new HufuDelegationAuthorityPreflight(store, Actor, ParentContext, (_, _) => ChildContext);

        var act = async () => await preflight.PreflightAsync(
            null!, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<ArgumentNullException>();
        store.Calls.Should().Be(0);
    }

    // ---- preflight: documented deny reasons (audit surface) ----

    [Fact]
    public async Task TQ_A7_Child_context_factory_returning_no_context_denies_with_its_reason()
    {
        var store = new FakeDerivationStore();
        var preflight = new HufuDelegationAuthorityPreflight(store, Actor, ParentContext, (_, _) => null!);

        var decision = await preflight.PreflightAsync(CreateContext(), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Contain("returned no context");
        store.Calls.Should().Be(0);
    }

    [Fact]
    public async Task TQ_A8_Unbounded_host_child_context_denies_with_its_reason()
    {
        var store = new FakeDerivationStore();
        var preflight = new HufuDelegationAuthorityPreflight(
            store, Actor, ParentContext, (_, _) => new AuthenticatedAuthorityContext(
                "tenant", "delegation", "run\u0001child", "rev", "fence"));

        var decision = await preflight.PreflightAsync(CreateContext(), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Contain("not a bounded authenticated context");
        store.Calls.Should().Be(0);
    }

    [Fact]
    public async Task TQ_A9_Hufu_deny_without_a_reason_keeps_the_documented_default_token()
    {
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Deny, null, "grant-parent", "deriv-1", null));
        var preflight = new HufuDelegationAuthorityPreflight(store, Actor, ParentContext, (_, _) => ChildContext);

        var decision = await preflight.PreflightAsync(CreateContext(), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Be("hufu.derivation-denied");
    }

    [Fact]
    public async Task TQ_A10_Hufu_unavailable_without_a_reason_keeps_the_documented_default_token()
    {
        var store = new FakeDerivationStore(_ =>
            new AuthorityGrantDerivationResult(AuthorityStatus.Unavailable, null, "grant-parent", "deriv-1", null));
        var preflight = new HufuDelegationAuthorityPreflight(store, Actor, ParentContext, (_, _) => ChildContext);

        var decision = await preflight.PreflightAsync(CreateContext(), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Unavailable);
        decision.Reason.Should().Be("hufu.derivation-unavailable");
    }

    [Fact]
    public void TQ_A11_An_unknown_scope_kind_cannot_be_constructed_so_the_mapper_default_is_defence_in_depth()
    {
        // The adapter's "unknown authority scope kind" branch is unreachable
        // through the public contract: the requested-scope constructor refuses
        // undefined enum values. This test pins that precondition, which is what
        // makes the surviving mapper default a documented defensive branch
        // rather than an unguarded hole.
        var act = () => new RequestedAuthorityScope("workspace", "src/service", (RequestedAuthorityScopeKind)999);

        act.Should().Throw<ArgumentOutOfRangeException>(
            "an undefined scope kind must never enter the authority envelope");
    }

    [Fact]
    public void TQ_A12_A_null_requested_authority_cannot_be_constructed_so_the_mapper_null_guard_is_defence_in_depth()
    {
        // Same reasoning as TQ_A11 for MapRequestedAuthority's null guard: the
        // preflight context constructor already refuses a null requested
        // authority, so an unguarded mapper null could only be reached by
        // bypassing the contract.
        var act = () => new DelegationAuthorityPreflightContext(
            new DelegationId(Guid.NewGuid()),
            new NodeGenerationId(Guid.NewGuid()),
            "grant-parent",
            null!);

        act.Should().Throw<ArgumentNullException>(
            "a preflight without requested authority must not exist");
    }

    // ---- attachment: the fail-closed validity gate (kills "return false -> true") ----

    [Fact]
    public void TQ_A13_TryResolve_refuses_a_decodable_but_invalid_child_context()
    {
        var (delegation, generation) = Binding();
        static string Field(string value) =>
            Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        // Every field is present and decodable, but the child context carries a
        // control character: resolution must fail closed, never return true with
        // an unbounded context, and never construct an authorized execution.
        var forged = string.Join(
            ".",
            HufuExecutionAttachment.EncodingVersion,
            Field(delegation),
            Field(generation),
            Field("tenant"),
            Field("delegation"),
            Field("run\u0001child"),
            Field("rev"),
            Field("fence"));

        HufuExecutionAttachment.TryResolve(
            new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, forged),
            delegation,
            generation,
            out var resolved).Should().BeFalse(
            "a decodable value does not make a bounded context; TryResolve must validate and fail closed");
        resolved.Should().BeNull();
    }

    [Fact]
    public void TQ_A14_Encode_rejects_an_empty_context_field()
    {
        var emptyFieldContext = new AuthenticatedAuthorityContext("tenant", "delegation", "", "rev", "fence");
        var (delegation, generation) = Binding();

        var act = () => HufuExecutionAttachment.Encode(delegation, generation, emptyFieldContext);

        act.Should().Throw<ArgumentException>("an empty authority context field must never reach the encoded value")
            .WithMessage("*authority context field*");
    }

    private static (string Delegation, string Generation) Binding() =>
        (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));

    private static DelegationAuthorityPreflightContext CreateContext(
        Pilandok.Execution.RequestedAuthority? requested = null) =>
        new(
            new DelegationId(Guid.NewGuid()),
            new NodeGenerationId(Guid.NewGuid()),
            "grant-parent",
            requested ?? new Pilandok.Execution.RequestedAuthority(
                ["ReadFile"],
                new RequestedAuthorityScope("workspace", "src/service", RequestedAuthorityScopeKind.Subtree),
                [],
                NotBefore,
                ExpiresAt));

    private sealed class RecordingAuthority(
        Func<AuthorityRequest, CancellationToken, ValueTask<AuthorityRequestAuthorization>>? authorize = null)
        : IAuthorityRequestAuthorizer
    {
        public List<AuthorityRequest> Requests { get; } = [];

        public async ValueTask<AuthorityRequestAuthorization> AuthorizeAsync(
            AuthorityRequest request, CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            return authorize is null
                ? new AuthorityRequestAuthorization(request, AuthorityStatus.Permit,
                    new AuthorityDecision(AuthorityStatus.Permit, "authority.permit", "snapshot-1", "evaluator-1",
                        new string('a', 64)), true)
                : await authorize(request, cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed class FakeDerivationStore(
        Func<AuthorityDerivationCommand, AuthorityGrantDerivationResult>? derive = null) : IAuthorityDerivationStore
    {
        public int Calls { get; private set; }
        public AuthorityDerivationCommand? LastCommand { get; private set; }

        public ValueTask<AuthorityGrantDerivationResult> DeriveAsync(
            AuthorityDerivationCommand command, CancellationToken cancellationToken = default)
        {
            Calls++;
            LastCommand = command;
            var result = derive?.Invoke(command)
                ?? new AuthorityGrantDerivationResult(AuthorityStatus.Permit,
                    new AuthorityGrant("grant-child", [AuthorityAction.ReadFile],
                        new AuthorityScope("workspace", "src/service", AuthorityScopeKind.Subtree), [],
                        NotBefore, ExpiresAt), "grant-parent", "deriv-1", null);
            return new(result);
        }

        public ValueTask<AuthorityGrantLineage?> GetLineageAsync(
            string childGrantId, CancellationToken cancellationToken = default) =>
            new((AuthorityGrantLineage?)null);
    }
}
using FluentAssertions;
using Penghou.Hufu;

namespace Pilandok.Execution.Authorization.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-01 Phase G remediation witnesses, round 2. Each test
/// targets a survivor that is genuinely observable through the public
/// contract. The remaining baseline survivors of this component are classified
/// in the survivor register (D-TQ12): engine-equivalent format specifiers,
/// ConfigureAwait arguments, opaque identity representations, and defensive
/// guards that the public contract makes unreachable.
/// </summary>
public sealed class TqRemediationWitnessTests
{
    private static readonly DateTimeOffset NotBefore = new(2026, 10, 8, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ExpiresAt = NotBefore.AddHours(1);
    private static readonly AuthorityStoreActor Actor = new("tenant", "host", "session-1");
    private static readonly AuthenticatedAuthorityContext ParentContext =
        new("tenant", "supervisor", "run-parent", "rev", "fence");
    private static readonly AuthenticatedAuthorityContext ChildContext =
        new("tenant", "delegation", "run-child", "rev", "fence");

    private static DelegationAuthorityPreflightContext CreateContext(
        string parentGrantId = "grant-parent",
        string action = "ReadFile") =>
        new(
            new DelegationId(Guid.NewGuid()),
            new NodeGenerationId(Guid.NewGuid()),
            parentGrantId,
            new RequestedAuthority(
                [action],
                new RequestedAuthorityScope("workspace", "src/service", RequestedAuthorityScopeKind.Subtree),
                [],
                NotBefore,
                ExpiresAt));

    private static HufuDelegationAuthorityPreflight Preflight(
        FakeDerivationStore store,
        Func<string, string, AuthenticatedAuthorityContext>? factory = null) =>
        new(store, Actor, ParentContext, factory ?? ((_, _) => ChildContext));

    // ---- action mapping is case-sensitive (never silently accepted) ----

    [Fact]
    public async Task TQ_R1_Authority_action_names_are_case_sensitive()
    {
        var store = new FakeDerivationStore();

        var decision = await Preflight(store).PreflightAsync(
            CreateContext(action: "readfile"), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny,
            "Hufu authority action names are canonical; a differently-cased name must not be accepted");
        decision.Reason.Should().Contain("Unknown authority action");
        store.Calls.Should().Be(0, "a mapping failure must never reach the derivation store");
    }

    // ---- authorizer reason-code tokens on its three failure seams ----

    [Fact]
    public async Task TQ_R2_Binding_resolver_failure_is_unavailable_with_its_reason_token()
    {
        var authorizer = new HufuProviderStartAuthorizer(
            new RecordingAuthority(), "marang",
            (_, _) => throw new InvalidOperationException("host state unreadable"));

        var outcome = await authorizer.AuthorizeAsync(
            StartContext(), TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Unavailable);
        outcome.ReasonCode.Should().Be("qingniao.start-binding-unavailable");
    }

    [Fact]
    public async Task TQ_R3_Non_canonical_provider_is_denied_with_the_request_invalid_token()
    {
        var authorizer = new HufuProviderStartAuthorizer(
            new RecordingAuthority(), "marang",
            (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        // "codex/" is not a bounded canonical provider path: the request
        // construction fails closed rather than authorizing a non-canonical
        // executable name.
        var outcome = await authorizer.AuthorizeAsync(
            StartContext(provider: "codex/"), TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Denied);
        outcome.ReasonCode.Should().Be("qingniao.start-request-invalid");
    }

    [Fact]
    public async Task TQ_R4_Authority_failure_is_unavailable_with_its_reason_token()
    {
        var authority = new RecordingAuthority((_, _) =>
            throw new InvalidOperationException("authority store offline"));
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang",
            (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(
            StartContext(), TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Unavailable);
        outcome.ReasonCode.Should().Be("qingniao.start-authority-unavailable");
    }

    // ---- preflight diagnostics: the refusal names what was wrong ----

    [Fact]
    public async Task TQ_R5_A_malformed_derivation_command_is_denied_with_its_cause()
    {
        var store = new FakeDerivationStore();

        // A control character in the parent grant label passes the preflight
        // context's bounds but is not a bounded Hufu token: the command is
        // malformed and the start must be denied with the cause, never sent to
        // the store.
        var decision = await Preflight(store).PreflightAsync(
            CreateContext(parentGrantId: "grant\u0001parent"), TestContext.Current.CancellationToken);

        decision.Status.Should().Be(DelegationAuthorityPreflightStatus.Deny);
        decision.Reason.Should().Contain("The derivation command is malformed");
        store.Calls.Should().Be(0);
    }

    // ---- attachment decode/encode diagnostics ----

    [Fact]
    public void TQ_R6_Decode_refuses_a_missing_value_by_name()
    {
        var act = () => HufuExecutionAttachment.Decode("", "delegation", "generation");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*execution attachment value is required*");
    }

    [Fact]
    public void TQ_R7_Decode_refuses_an_unsupported_shape_with_its_reason()
    {
        var act = () => HufuExecutionAttachment.Decode("v1.a.b", "delegation", "generation");

        act.Should().Throw<FormatException>()
            .WithMessage("*not a supported Hufu authority context*");
    }

    [Fact]
    public void TQ_R8_Decode_refuses_a_foreign_binding_with_its_reason()
    {
        var (delegation, generation) = (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));
        var forged = HufuExecutionAttachment.Encode(delegation, generation, ChildContext);

        var act = () => HufuExecutionAttachment.Decode(
            forged, Guid.NewGuid().ToString("D"), generation);

        act.Should().Throw<FormatException>()
            .WithMessage("*bound to a different delegation or generation*");
    }

    [Fact]
    public void TQ_R9_Encode_refuses_an_unbounded_binding_with_its_reason()
    {
        var act = () => HufuExecutionAttachment.Encode("delegation\u0001id", "generation", ChildContext);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*delegation binding is required*");
    }

    [Fact]
    public void TQ_R10_Unfield_refuses_non_base64_with_its_reason()
    {
        var (delegation, generation) = (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));
        static string F(string value) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        var value = string.Join(
            ".", HufuExecutionAttachment.EncodingVersion, "!!!", F(generation),
            F("tenant"), F("delegation"), F("run"), F("rev"), F("fence"));

        var act = () => HufuExecutionAttachment.Decode(value, delegation, generation);

        act.Should().Throw<FormatException>()
            .WithMessage("*not a Hufu authority context*");
    }

    [Fact]
    public void TQ_R11_Unfield_refuses_an_empty_decoded_field_with_its_reason()
    {
        var (delegation, generation) = (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));
        static string F(string value) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        var value = string.Join(
            ".", HufuExecutionAttachment.EncodingVersion, "", F(generation),
            F("tenant"), F("delegation"), F("run"), F("rev"), F("fence"));

        var act = () => HufuExecutionAttachment.Decode(value, delegation, generation);

        act.Should().Throw<FormatException>()
            .WithMessage("*not a Hufu authority context*");
    }

    [Fact]
    public void TQ_R12_A_blank_tenant_identity_is_rejected_with_its_reason()
    {
        var act = () => new HufuProviderStartAuthorizer(
            new RecordingAuthority(), " ", (_, _) => ValueTask.FromResult<(string, string)?>(("t", "w")));

        act.Should().Throw<ArgumentException>()
            .WithMessage("*tenant identity is required*");
    }

    private static ProviderStartAuthorizationContext StartContext(string provider = "codex") =>
        new(new DelegationId(Guid.NewGuid()), "workspace", provider, 0);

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

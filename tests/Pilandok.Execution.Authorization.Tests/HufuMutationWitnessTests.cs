using FluentAssertions;
using Penghou.Hufu;

namespace Pilandok.Execution.Authorization.Tests;

/// <summary>
/// INTEGRATION-01 Phase F mutation witnesses for the F7 attachment/authorizer
/// boundary. Each test kills at least one surviving mutant recorded in the
/// security-hufu baseline (D-PI121/D-PI122); they assert the security
/// invariant, not implementation details.
/// </summary>
public sealed class HufuMutationWitnessTests
{
    private static readonly AuthenticatedAuthorityContext ChildContext =
        new("tenant", "delegation", "run-child", "rev", "fence");

    private static (string Delegation, string Generation) Binding() =>
        (Guid.NewGuid().ToString("D"), Guid.NewGuid().ToString("D"));

    private static string Field(string value) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));

    [Fact]
    public void MW_F7_Version_prefix_is_enforced_even_with_correct_part_count()
    {
        var (delegation, generation) = Binding();
        // Eight parts but a foreign version prefix: the length check alone
        // must not let a wrong-version value through.
        var forged = string.Join(
            ".",
            "hufu-context-v1",
            Field(delegation),
            Field(generation),
            Field(ChildContext.TenantId),
            Field(ChildContext.SubjectId),
            Field(ChildContext.RunId),
            Field(ChildContext.RevisionId),
            Field(ChildContext.FenceId));
        var attachment = new DelegationExecutionAttachment(HufuExecutionAttachment.Kind, forged);

        var act = () => HufuExecutionAttachment.Decode(forged, delegation, generation);
        act.Should().Throw<FormatException>();
        HufuExecutionAttachment.TryResolve(attachment, delegation, generation, out var resolved).Should().BeFalse();
        resolved.Should().BeNull();
    }

    [Fact]
    public void MW_F7_Binding_with_control_character_is_rejected()
    {
        var act = () => HufuExecutionAttachment.Encode("del\u0001eg", "gen", ChildContext);
        act.Should().Throw<ArgumentException>(
            "a delegation binding containing control characters must never reach the encoded value");
    }

    [Fact]
    public void MW_F7_Encode_null_context_throws()
    {
        var act = () => HufuExecutionAttachment.Encode("d", "g", null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void MW_F7_Decode_empty_value_throws_argument_not_format()
    {
        var act = () => HufuExecutionAttachment.Decode("", "d", "g");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public async Task MW_F7_Null_authorization_context_denies_without_throwing()
    {
        var authority = new AuthorityFake();
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(null!, TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Denied);
        outcome.ReasonCode.Should().Be("qingniao.start-context-invalid");
        authority.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task MW_F7_Deny_without_decision_reason_uses_bounded_default_reason()
    {
        var authority = new AuthorityFake((request, _) => ValueTask.FromResult(
            new AuthorityRequestAuthorization(request, AuthorityStatus.Deny, null, false)));
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(
            new ProviderStartAuthorizationContext(new DelegationId(Guid.NewGuid()), "workspace", "codex", 0),
            TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Denied);
        outcome.ReasonCode.Should().Be("qingniao.start-denied");
    }

    [Fact]
    public async Task MW_F7_Unavailable_without_decision_reason_uses_bounded_default_reason()
    {
        var authority = new AuthorityFake((request, _) => ValueTask.FromResult(
            new AuthorityRequestAuthorization(request, AuthorityStatus.Unavailable, null, false)));
        var authorizer = new HufuProviderStartAuthorizer(
            authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("tester", "workspace")));

        var outcome = await authorizer.AuthorizeAsync(
            new ProviderStartAuthorizationContext(new DelegationId(Guid.NewGuid()), "workspace", "codex", 0),
            TestContext.Current.CancellationToken);

        outcome.Status.Should().Be(ProviderStartAuthorizationStatus.Unavailable);
        outcome.ReasonCode.Should().Be("qingniao.start-unavailable");
    }

    private sealed class AuthorityFake(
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
}

// Fail-closed authorization behavior of Pilandok.Execution.Authorization,
// using ONLY the published package (+ its public Penghou.Hufu dependency).

using Penghou.Hufu;
using Pilandok.Execution;
using Pilandok.Execution.Authorization;

var context = new ProviderStartAuthorizationContext(
    new DelegationId(Guid.NewGuid()), "workspace", "codex", 0);

// 1. A missing start gate fails closed (never permits).
var missingGate = await FailClosedProviderStartAuthorizer.Instance.AuthorizeAsync(context);
Console.WriteLine($"missing gate        -> {missingGate.Status} ({missingGate.ReasonCode})");

// 2. Hufu-backed gate: unknown delegation binding denies before any authority contact.
var unknownBinding = new HufuProviderStartAuthorizer(
    new AuthorityFake(), "marang", (_, _) => ValueTask.FromResult<(string, string)?>(null));
var denied = await unknownBinding.AuthorizeAsync(context);
Console.WriteLine($"unknown binding     -> {denied.Status} ({denied.ReasonCode})");

// 3. Hufu-backed gate: known binding + fresh permitting authority decision permits.
var authority = new AuthorityFake();
var knownBinding = new HufuProviderStartAuthorizer(
    authority, "marang", (_, _) => ValueTask.FromResult<(string, string)?>(("subject-1", "workspace")));
var permitted = await knownBinding.AuthorizeAsync(context);
Console.WriteLine($"known binding+permit-> {permitted.Status} ({permitted.ReasonCode}), authority calls: {authority.Requests.Count}");

var ok = missingGate.Status == ProviderStartAuthorizationStatus.Unavailable
    && denied.Status == ProviderStartAuthorizationStatus.Denied
    && permitted.Status == ProviderStartAuthorizationStatus.Permitted
    && authority.Requests.Count == 1;
if (!ok)
{
    Console.Error.WriteLine("Fail-closed expectations not met.");
    return 1;
}
return 0;

/// <summary>Minimal permitting authority fake; the unknown-binding case never reaches it.</summary>
internal sealed class AuthorityFake : IAuthorityRequestAuthorizer
{
    public List<AuthorityRequest> Requests { get; } = [];

    public ValueTask<AuthorityRequestAuthorization> AuthorizeAsync(
        AuthorityRequest request, CancellationToken cancellationToken = default)
    {
        Requests.Add(request);
        var decision = new AuthorityDecision(
            AuthorityStatus.Permit, "authority.permit", "snapshot-1", "evaluator-1", new string('a', 64));
        return ValueTask.FromResult(new AuthorityRequestAuthorization(request, AuthorityStatus.Permit, decision, true));
    }
}

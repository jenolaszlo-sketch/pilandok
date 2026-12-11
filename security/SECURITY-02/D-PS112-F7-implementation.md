# D-PS112 — F7 implementation: workspace binding and bound attachment

## Workspace binding (`HufuProviderStartAuthorizer`)

Order of operations in `AuthorizeAsync`:

1. Reject an invalid context (`qingniao.start-context-invalid`).
2. Resolve the host-owned delegation binding (`SubjectId`, `WorkspaceId`) from
   durable state. Unknown binding denies (`qingniao.start-binding-unknown`);
   resolver failure is `Unavailable` (`qingniao.start-binding-unavailable`),
   never a permit.
3. **Compare `context.Workspace` to the resolved `WorkspaceId` with ordinal
   comparison.** A mismatch denies `qingniao.start-workspace-mismatch`
   **before any authority contact**. This is the independently trusted expected
   context: it comes from host-owned durable state, not from provider labels or
   the request.
4. Require the provider path to be canonical (no folding), then build the
   authority request from the resolved binding and a fresh context with
   revision `g0` and fence `provider-start`.
5. Call Hufu; `Deny` denies, `Unavailable` stays unavailable, only an explicit
   authorization permits.

## Bound attachment (`HufuExecutionAttachment`, `hufu-context-v2`)

Encoding is `hufu-context-v2.<delegation>.<generation>.<tenant>.<subject>.<run>.<revision>.<fence>`,
each field Base64(UTF-8), dot-separated.

`Decode(value, expectedDelegationId, expectedGeneration)`:

- rejects empty values (`ArgumentException`);
- splits on `.` and requires exactly 8 parts plus the exact `hufu-context-v2`
  prefix — anything else, including legacy `hufu-context-v1`, is
  `FormatException` and is **never upgraded implicitly**;
- compares the encoded delegation and generation to the caller's expected
  values (ordinal) and throws `FormatException` on a foreign or stale binding;
- Base64-decodes and rejects empty fields.

`TryResolve(attachment, expectedDelegationId, expectedGeneration, out context)`
returns false (never throws) for a missing attachment, foreign kind, malformed
value, unsupported version, foreign/stale binding, or an invalid context. The
caller must fail closed on false; it must not fall back to running without
authority.

The expected delegation and generation are parameters, not fields read from the
attachment: they must come from host-owned durable state. That is what makes a
copied attachment from another delegation or generation useless.

## Contract text

The XML documentation states, in the public surface:

- the value is not a bearer credential and not a MAC;
- resolution proves only that the value was encoded for the named delegation
  and generation;
- the consumer must additionally revalidate the resolved context against the
  host-owned execution record and current Hufu authority;
- authenticating the attachment would need a host-owned key with defined
  ownership, rotation, and domain separation, which does not exist here.

## Public API

`Encode`, `Decode`, and `TryResolve` change signature and gain
`EncodingVersion`. The Hufu package's public API is entirely unshipped
(`PublicAPI.Shipped.txt` contains only `#nullable enable`), so this is a
preview-breaking change recorded in `CHANGELOG.md`, not a shipped-contract
break. No `PublicAPI.Shipped.txt` line changed.

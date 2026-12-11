# D-PS10 — Refusal classification mapping (Phase E)

The baseline bug (QH-02 X7): `ValidateWorkspaceBeforeLaunch` wrapped
containment failure in `UnauthorizedAccessException`, but the adapter caught
only `ArgumentException` — so the refusal either escaped unclassified
(observed in S-WORKSPACE on baseline: raw `UnauthorizedAccessException`
reached the caller) or was invisible entirely (S-ALIAS/S-ROOT spawned).

## Mapping after remediation

| Source condition | `ValidateWorkspaceBeforeLaunch` throws | Adapter mapping | Spawn? |
| --- | --- | --- | --- |
| Original inputs no longer resolve / no longer contained / resolve to different admitted paths | `UnauthorizedAccessException("workspace-admission-mismatch")` | `ExternalOperationProviderException`, `ExternalOperationFailureKind.Transport`, code `codex.workspace-refused`, `retryable: false` | no |
| Pinned root/ancestor/workspace identity changed or unobtainable at launch | `UnauthorizedAccessException("workspace-identity-changed")` | same mapping | no |
| Host cannot establish identity at admission | `PlatformNotSupportedException` at construction | n/a (construction fails closed) | no |
| Identity provider throws unexpectedly at launch | propagates unmasked (SEC-16) | **not** classified as refusal | no |
| Cancellation requested before launch | `OperationCanceledException` (SEC-17) | propagates | no |
| Construction-time bad input | `ArgumentException` | n/a (thrown at construction, unchanged) | no |

Refusal messages deliberately contain **no paths** (SEC-20): the reason token
(`workspace-admission-mismatch` / `workspace-identity-changed`) is the only
detail, so a refusal cannot be used to probe the host filesystem layout.

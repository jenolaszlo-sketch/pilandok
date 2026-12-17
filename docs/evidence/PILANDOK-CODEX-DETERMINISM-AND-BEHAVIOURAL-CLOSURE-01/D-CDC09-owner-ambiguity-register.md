# D-CDC09 â€” Owner-Controlled Ambiguity Register

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

Both ambiguities are recovered from the predecessor's D-CBQ06 Â§4. Neither is
resolved unilaterally: the mandate forbids choosing an interpretation merely
because it yields more mutant kills.

## A-1 â€” Is `retryable: false` a guarantee or an implementation default?

| Aspect | Detail |
|--------|--------|
| Existing behaviour | `ExternalOperationFailure.Retryable` is `false` on every transport/rejection path exercised so far |
| Documented contract | `Retryable` is public API whose purpose is to let callers decide whether re-issuing is meaningful |
| Interpretation 1 (**guarantee**) | every transport/rejection failure must be non-retryable; a `true` is a defect |
| Interpretation 2 (**advisory metadata**) | the field is a hint; individual paths may legitimately be retryable |
| Affected production | 12 survivors on `retryable: false` sites (K-1), three now killed |
| Affected tests | batch 1 of the predecessor pinned interpretation 1 |
| Compatibility | interpretation 1 is the stricter reading; a caller written against 1 keeps working under 2 |
| **Recommendation** | **interpretation 1** â€” the field exists to inform retry decisions, so a value that misleads the caller is a defect |
| **Owner decision required** | confirm or reject interpretation 1; rejection requires re-assessing 12 survivors as non-gaps |

## A-2 â€” Are the `WindowsRequired` variable names a contract?

| Aspect | Detail |
|--------|--------|
| Existing behaviour | `CodexEnvironmentPolicy` selects `WindowsRequired` on Windows and `LinuxRequired` elsewhere |
| Documented contract | the child inherits "only platform-required variables and non-secret configuration" |
| Interpretation 1 (**contract**) | the exact name set is part of the containment contract on each platform |
| Interpretation 2 (**platform behaviour**) | the set is an implementation detail that may vary by OS version |
| Affected production | 14 survivors on `WindowsRequired` literals â€” unreachable on Linux |
| Affected tests | `TQR_ENV01` iterates the platform's own list, so it cannot catch a cross-platform omission |
| Compatibility | interpretation 1 is stricter; it would require Windows-side witnesses |
| Cross-platform note | under interpretation 1, **Linux-only qualification cannot establish the Codex DKR**, because 14 mutants are structurally unkillable there |
| **Recommendation** | **interpretation 1** â€” the containment policy is the security-relevant surface and its per-platform name set is observable behaviour |
| **Owner decision required** | confirm or reject; if confirmed, Windows mutation qualification is **mandatory** for the Codex gate, not merely desirable |

## Status

Both ambiguities are **open**. Work not depending on them (batches 2, 3, 4, and
the K-6/K-11 triage) continues; work depending on them (batch 5 and any
cross-platform DKR claim) is blocked and recorded as such.

# D-PS18 — Architecture amendment: security boundary (Phase H)

Amends D-PA06 (execution semantics) and D-PA10 (target architecture).

## Amendment A1 — the execution boundary is containment + identity, not a sandbox

The Codex adapter's filesystem boundary is now specified as: admission-time
containment (pre-existing), retained original inputs, OS object-identity
pinning of root/ancestors/workspace, pre-launch re-verification from the
original inputs, precise refusal classification, and launch from the
validated path only (D-PS05, D-PS12). The architecture documents must describe
this boundary as **not a sandbox**: the child remains an untrusted subordinate
with write access to the approved root by design, and no filesystem isolation
is claimed from path validation.

## Amendment A2 — supported profile S1 is part of the architecture

Any composition that launches agents must state which execution profile it
assumes. S1 (D-PS07): real existing root, pinned identities, ancestors not
writable by the subordinate, Linux non-sticky world-writable roots rejected.
Deployments that cannot meet S1 require an OS-level boundary (job object +
ACL, landlock/seccomp, container/VM) — a separate, separately-authorized
layer. The residual verify→spawn window is acknowledged in the architecture
as not closed by the adapter.

## Amendment A3 — refusal is a first-class outcome

`codex.workspace-refused` (Transport, non-retryable) is a defined, tested
outcome of the launch path, distinct from caller argument errors
(`ArgumentException` at construction) and from unexpected internal errors
(which propagate unmasked, SEC-16). Architecture consumers must treat a
workspace refusal as "re-admit with fresh options", never as retryable.

# D-PR108 — Supported security profiles and residual limitations

## S1 — Qualified trusted-host execution (the only qualified profile)

Prerequisites (all required, from D-PS07 + R1–R3):

1. Trusted host: the host process is not attacker-controlled; host authenticates
   callers and authorizes workspaces/providers itself.
2. Approved workspace root is a real existing directory; root and **all ancestors
   are not writable by the subordinate process or untrusted local users** (host OS
   ACLs — operational prerequisite R1, not runtime-verifiable).
3. Executable and schema at **pinned absolute locations** not writable by the
   subordinate principal (`CliPath` rooted; `IsExecutableIdentityBound=true`).
4. Identity binding active: OS object identity + SHA-256 content pin, re-verified
   immediately before spawn.
5. Credential propagation: default environment allowlist; host additions explicit.
6. Hufu attachment lifecycle trusted: producer and consumer on the trusted host;
   workspace resolved from host-owned durable state, compared ordinally.
7. Platforms: Windows x64 and Linux x64 (admission fails closed elsewhere); TFMs
   net8.0 and net10.0.

Documented residuals inside S1: verify→spawn TOCTOU window (R2, mitigated not
closed); bare-name resolution is the weak case (R3 — always pin absolute paths);
F7 attachment is not a MAC (R4 — consumers must revalidate context); keyed F7 is a
future prerequisite (R5).

## Compatibility configurations (explicit opt-in, do NOT inherit S1 claims)

| Configuration | Status | Security claim |
| --- | --- | --- |
| Bare-name `CliPath` resolved via PATH | supported-with-restriction (weak): `IsExecutableIdentityBound=false`, documented | no identity pin; TOCTOU exploitable (N1 demonstrated) |
| `InheritFullEnvironment=true` | explicit opt-in weak profile (SEC29) | ambient credentials reach child by host choice only |
| Sticky world-writable workspace root on Linux (e.g. /tmp) | admitted (SEC-12) | sticky bit mitigates entry replacement; still requires ancestor conditions |
| Temp-directory roots | supported only if ancestor-writability condition holds | otherwise refused |

## Unsupported in the initial release (explicit non-goals)

OS-enforced filesystem isolation, restricted process privileges, network isolation,
host credential isolation, hostile descendant containment, resource quotas,
container sandboxing, 32-bit/non-Win/Linux hosts, keyed-authenticated attachments.
Pilandok is **not** an OS sandbox; no exactly-once external execution guarantee.

# D-PI111 — Security configuration profiles and operational prerequisites

## Question

Can the architecture support clearly defined postures (compatibility-oriented,
hardened, restricted) without breaking changes or false guarantees?

## Assessment (source-verified)

Existing mechanisms already provide a two-point posture:

- **Compatibility-oriented**: default options — allowlist environment with
  host additions, stdin prompt, 30-minute deadline, workspace+attachment
  binding. No API change.
- **Hardened**: host supplies a fully pinned, hash-verified executable path and
  schema (`IsExecutableIdentityBound=true`), minimal `AdditionalEnvironmentVariables`,
  explicit short `MaxRunDuration`, `InheritFullEnvironment` never used. All via
  existing options; no API change.
- **Restricted**: not safely expressible as a public profile. The binding
  strength of SC-1/SC-7 depends on host OS permissions (prerequisite S1), which
  runtime validation cannot establish; simulating assurance would violate GP-05.
  Therefore **no new public "restricted" profile was added**; the prerequisite
  is documented instead (contractual, GP-03).

## Decision

No new configuration API was introduced. Adding profile types would either
duplicate existing options (complexity) or imply guarantees the library cannot
prove (false assurance). The narrowly scoped change admitted by this phase is
documentation only: docs and XML comments must not imply stronger guarantees
than SECURITY-02 established — in particular the F7 attachment must not be
described as authenticated integrity, cryptographic tamper resistance, or a MAC
(verified in `HufuExecutionAttachment.cs` XML docs and CHANGELOG; see D-PI112).

## Operational prerequisites (explicit, not simulated)

1. S1: pinned location not subordinate-writable (host OS ACL check).
2. Host resolves and pins the workspace binding independently of the library.
3. Consumers must revalidate attachment context (non-MAC, executable test in
   Hufu suite).

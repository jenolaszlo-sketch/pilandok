# D-PS106 — F2 child environment: contract and adversarial review

## Contract

`CodexProcessInvocation.Environment` is the exact environment handed to
`ProcessStartInfo`; the adapter applies it with `Environment.Clear()` and then
adds each entry, so the real child sees the allowlist and nothing else. The
default allowlist contains only platform-required variables and non-secret
configuration (for example `PATH`, `SYSTEMROOT`, `TEMP`, locale, and
`HOME`/`USERPROFILE` where the platform needs them). `AdditionalEnvironmentVariables`
is an additive, host-supplied map. `InheritFullEnvironment = true` is the
explicitly weaker compatibility mode. Malformed names or values fail fast at
adapter construction.

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| SEC27 | Synthetic credential canary in the ambient environment | absent from the invocation environment |
| SEC27r | Real child process, not just the config object | canary absent from the child's actual environment |
| SEC28 | Explicit host addition | reaches the child exactly |
| SEC28r | Real child with an explicit addition | sees the addition and not the ambient canary |
| SEC29 | Full inherit | is opt-in, named weak, and inherits only when asked |
| SEC30 | Invalid entry (`=` in name, NUL in value) | rejected at construction, before any spawn |

The independent consumer (D-PS121) repeats the real-child check through the
packed artifacts: a canary set in the consumer process is absent from the
adapter-built environment while `PATH` is present.

## Owner review questions

**Actual child environment, not invocation config.** SEC27r and the consumer
inspect the environment of a real spawned child. The config-only assertion is
not treated as sufficient by itself.

**Secure default.** Ambient secrets do not reach the child unless the host
adds them.

**Explicit host additions.** Additive and exact; the host decides, the
operation request cannot inject environment entries.

**Platform-required functionality.** `PATH` and the other platform basics are
present, so resolution and normal child operation do not break; the real child
tests exercise spawn and output.

**No unauthorized propagation.** The baseline N3 observation was 62 inherited
variables including the canary; the candidate's child sees only the allowlist
plus explicit additions.

**Unambiguous weaker mode.** `InheritFullEnvironment` is a distinct opt-in
boolean with an explicit name and documentation; it is never implied.

**No authority expansion through untrusted input.** Environment is host
configuration. Operation requests carry no environment channel.

## Residuals

- Full inherit remains available and is weaker by design; a host that enables
  it re-exposes ambient secrets.
- Filtering the environment is not filesystem credential isolation. A child
  that can read credential files still can; no sandbox claim is made.

## Verdict

Implemented and qualified. Residual is the explicit weak mode, not a defect.

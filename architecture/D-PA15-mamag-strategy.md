# D-PA15 — Mamag strategy

## Canonical identity

- Repository: `https://github.com/jenolaszlo-sketch/mamag`
- Contents: Zhinu durable engine at the root; Fuwen under `components/fuwen`.
- Inspected read-only at `D:\temp\pilandok-arch01\mamag-src`. No branch, file,
  commit or setting was modified.

## Why Mamag is relevant

Zhinu already implements the hard durable primitives the Pilandok platform needs
(leases, fencing, parked waits, external-operation handles, generations, durable
approvals). Re-implementing them would be both slower and less safe.

## Alternatives

### A — Hard dependency on the Mamag repository

Reference Zhinu directly and make it mandatory for every host.

| Criterion | Assessment |
| --- | --- |
| Reuse | maximal |
| Coupling | maximal; every host must accept Mamag's release cadence |
| Compatibility | the needed line is unpublished |
| Constraint check | violates "no mandatory Mamag dependency" |
| Verdict | **rejected** |

### B — Permanent fork or vendoring of Zhinu

Copy Zhinu into the Pilandok repository and evolve it independently.

| Criterion | Assessment |
| --- | --- |
| Reuse | starts maximal, decays |
| Maintenance | two divergent durable engines |
| Security | fixes must be ported by hand |
| Constraint check | violates "no permanent fork" |
| Verdict | **rejected** |

### C — Optional adapter behind a neutral seam (selected)

Define a durable-sink contract in Pilandok. Provide an **optional** adapter that
implements it using Zhinu as a package. A host that does not use Zhinu supplies
another sink.

| Criterion | Assessment |
| --- | --- |
| Reuse | high, when the package is available |
| Coupling | compile-time zero for Guihua/Qingniao/coordinator |
| Compatibility | adapter pinned to a chosen Zhinu version |
| Constraint check | satisfies both "no hard dependency" and "no fork" |
| Verdict | **selected** |

## Consequences

1. `Pilandok` never references `Penghou.Zhinu` from planning or execution
   libraries. Only the optional adapter package does.
2. Zhinu semantics are **mirrored by contract**, not copied by code: the sink
   interface must expose lease/fence, handle, generation and parked-wait
   concepts or the adapter must map them.
3. Upgrading Zhinu is an adapter-package decision, not a platform-wide break.
4. If Zhinu is unavailable, the platform still runs with a weaker sink and must
   state that durability is reduced.

## Non-claims

- No Zhinu code was modified.
- No unpublished Zhinu version is adopted by this commission.
- No claim that the adapter exists; it is specified, not built.

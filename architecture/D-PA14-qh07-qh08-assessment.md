# D-PA14 — QH-07 and QH-08 assessment

## QH-07 — upstream durability audit

ADR 0018 audited whether the upstream durable engine (Zhinu) provides the
primitives a durable Qingniao host requires. The audit's capability matrix,
verified against the read-only Mamag source:

| Capability needed by Qingniao | Zhinu facility | Status |
| --- | --- | --- |
| Exactly-one owner of a run | leases with fencing tokens | present |
| Safe handover between hosts | execution generations, atomic cutover | present |
| Wait without holding a worker | parked waits, resume by generation | present |
| External operation identity | external-operation handles + semantic fingerprint | present |
| Approval as a durable checkpoint | workflow authorization checkpoints | present |
| Neutral authorization seam | `Penghou.Workflow.Abstractions.IExecutionAuthorizer` | present |
| Step execution | effectively-once | present |
| Delegate calls | at-least-once | documented limitation |
| Signals | exactly-once | present |
| External effects | **no silent exactly-once** | documented limitation |

Verdict: the QH-08 entry gate — "the substrate must expose handles, parked waits
and generations" — is **satisfiable** with the `0.2.0-preview.10` line
(schema 10). It was not satisfiable at the earlier audit point.

Caveat: that version is **unpublished**. Using it requires a deliberate
dependency decision (D-PA15), not an implicit upgrade.

## QH-08 — durable host handoff

The handoff document maps Qingniao concepts onto host durability:

| Qingniao concept | Durable host responsibility |
| --- | --- |
| `DelegationId` | run identity key |
| `DelegationState` | durable run/step state |
| provider attempt | external-operation handle record |
| handle capture | atomic sink write **before** observation |
| approval checkpoint | durable authorization record, re-evaluated |
| cancellation | durable intent record, replay-safe |
| terminal result | frozen sink record |

### Sink atomicity warning (inherited, still valid)

The handle-capture sink must persist an accepted handle atomically before the
coordinator observes results. If the sink write succeeds and the observation is
lost, recovery can re-attach. If the observation happens first and the sink
write fails, the platform has an effect with no identity. Therefore the order is
non-negotiable: **handle first, observe second**.

### Crash matrix

| Crash point | Durable evidence | Correct action |
| --- | --- | --- |
| before dispatch record | nothing | safe to dispatch |
| after dispatch record, before runtime start | marker only | query runtime; `NotStarted` -> replay |
| after runtime start, before handle persisted | runtime journal may show start | reconcile, never blind replay |
| after handle persisted, before observation | handle + runtime journal | re-attach and observe |
| after observation, before terminal write | observation may be lost | re-observe; observation must be idempotent |
| after terminal write | terminal | refuse late observations |

The feasibility slice exercises the first four windows (S13a-c and S12).

## Non-claims

- The host integration is **not implemented** in this commission.
- Exactly-once external effects are **not** claimed.
- The unpublished Zhinu line is **not** adopted as a dependency here.
- The crash matrix is a design obligation, not a tested production matrix; the
  slice tests the coordinator side with deterministic fakes only.

## Disposition

QH-07: `SATISFIED (capability), ADOPTION PENDING`.
QH-08: `UNBLOCKED, NOT IMPLEMENTED`. The remaining work is a host component and
an adapter, both specified in D-PA10/D-PA19.

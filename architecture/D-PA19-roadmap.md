# D-PA19 — Roadmap (challenging the provisional order)

## The provisional order and its problem

The provisional sequence placed security work first and the playground last, but
treated the intermediate stages as a straight line of features. Two problems:

1. It put **contract freeze after feature work**, which guarantees rework.
2. It deferred the two defects that actually change the security posture
   (QH-02 refusal mapping and root substitution) to a late "security" stage,
   after the contracts that would encode the wrong assumptions.

## Proposed order

| Stage | Work | Exit gate |
| --- | --- | --- |
| 0 | Accept this architecture evidence | owner sign-off; baseline unchanged |
| 1 | **QH-02 hardening** — map refusal to `codex.workspace-refused`, decide R1/R2, pin root identity, add root-substitution test | the four skip methods are either executable or explicitly retired with a replacement |
| 2 | **Contract freeze v1** — plan, execution aggregate, sink, approval record | published contract docs; additive-only API policy |
| 3 | **Durable sink** — optional Zhinu adapter, crash matrix, handle-before-observe | crash-window tests for all six rows in D-PA14 |
| 4 | **Authority and approval integration** — Hufu adapter wiring, host approval inbox, per-attempt authorization | denial/unavailable/expiry/forgery controls under test |
| 5 | **Planning loop hardening** — `Finish` ordering bug, capability enforcement, staleness, token budget | admission and completion invariants tested |
| 6 | **Host composition** — `Pilandok.Host`, translator, two providers | end-to-end plan -> effect -> evidence with reconciliation |
| 7 | **Independent security review** — red team, environment sanitisation, argv/secret handling | findings closed or explicitly accepted |
| 8 | **Playground** — interactive surface | not started; gated on 1-7 |

## Why this is better

- The two open defects are fixed **before** contracts freeze, so the contracts
  can encode the corrected behaviour.
- Durability comes before authority integration because authority decisions must
  be durable checkpoints, not tokens (P6/P7).
- Planning hardening comes after contracts because it is independent of execution
  and can land without blocking the platform.
- The playground is last for the same reason it was last before, but it is now
  also last in dependency order: it consumes the host, which consumes everything.

## Explicit non-work

- No playground implementation in this commission.
- No Zhinu adoption without a dependency decision.
- No version bump or release.

## Estimated shape (not a schedule commitment)

Stages 1-2 are small and local. Stage 3 is the largest single piece because it is
the durable engine boundary. Stages 4-6 are integration work with deterministic
fakes first. Stage 7 is a review gate, not a feature.

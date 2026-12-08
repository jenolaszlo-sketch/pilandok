# D-PA23 — Decision log

## D1 — Integrate by contract, not by merge

- Alternatives: A merge, B shared kernel, C contract-only bridge.
- Decision: **C**.
- Rationale: preserves verified acyclicity, zero API breakage, independent
  release cadence, and satisfies "no hidden planning/execution coupling".
- Reversible: yes, and cheaply, because no package changed.

## D2 — Reuse the Guihua plan model verbatim

- Decision: `CanonicalPlan.StagePlan` **is** `PlanningStagePlan`.
- Rationale: a second plan model would drift and would make admission ambiguous.
- Consequence: execution-side facts live in a wrapper, never inside Guihua.

## D3 — Separate the plan aggregate from the delegation lifecycle

- Decision: `PlanExecutionState` (11 states) is distinct from
  `DelegationState` (9 states).
- Rationale: one plan contains many attempts; conflating them makes partial
  failure and retry unrepresentable.
- Evidence: S11/S12 require item-level and aggregate-level states to differ.

## D4 — Approval is a six-field binding, not a token

- Decision: approval binds execution, revision, work item, attempt, grantor,
  expiry.
- Rationale: P7; S06/S07/S08.
- Rejected: global approval flag, reusable bearer approval.

## D5 — Never claim exactly-once for external effects

- Decision: recovery is reconciliation with the external journal.
- Rationale: Zhinu's own semantics; X-series; S13a-c.
- Rejected: "idempotency key makes it exactly-once".

## D6 — Zhinu is an optional adapter, never a hard dependency

- Decision: durable-sink seam; optional Zhinu adapter; no fork.
- Rationale: D-PA15 alternatives A/B rejected.
- Consequence: the platform runs with a weaker sink and must say so.

## D7 — QH-02 is not LOW and is not closed

- Decision: reopen QH-02; severity MEDIUM under shared roots.
- Rationale: X5/X6/X7 and the broken exception mapping.
- Consequence: Stage 1 of the roadmap precedes contract freeze.

## D8 — No package, namespace or version change

- Decision: additive evidence only.
- Rationale: constraint "no removal of published APIs; no breaking changes".
- Consequence: convergence is a future host package.

## D9 — Playground last, gated on all prior stages

- Decision: no playground implementation; it is Stage 8.
- Rationale: it consumes the host, which consumes the platform.

## D10 — Record, do not hide, the skipped tests

- Decision: keep the three/four skips visible in every regression report.
- Rationale: acceptance of a skip without a named replacement is how the QH-02
  defect survived.

## Rejected proposals

| Proposal | Reason |
| --- | --- |
| Merge Guihua into Qingniao | cycle, coupling, API break |
| Make Zhinu mandatory | violates constraint |
| Vendor Zhinu | permanent fork |
| Treat approval as a bearer token | violates P6/P7 |
| Claim exactly-once | impossible without provider support |
| Delete the skipped tests to make the suite green | hides a defect |
| Declare QH-02 LOW and close it | contradicted by X5/X6 |

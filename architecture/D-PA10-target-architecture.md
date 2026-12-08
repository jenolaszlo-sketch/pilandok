# D-PA10 — Target component architecture

## Shape

```text
+-------------------------------------------------------------+
| Host (future: Pilandok.Host)                                |
|  - objective intake, policy, identity, workspace admission   |
|  - plan -> work-item translation                            |
|  - approval inbox, cancellation endpoint, evidence export    |
+--------------------------+----------------------------------+
                           |
        +------------------+------------------+
        |                                     |
+-------v--------+                   +--------v---------+
| Guihua         |                   | Execution        |
| planning kernel|                   | coordinator      |
| (unchanged)    |                   | (new, thin)      |
+-------+--------+                   +--------+---------+
        |                                     |
+-------v--------+                   +--------v---------+
| Baize | Zhinu  |                   | Qingniao engine  |
| adapters       |                   | (unchanged)      |
+----------------+                   +--------+---------+
                                              |
                              +---------------+---------------+
                              |               |               |
                        Codex adapter   Hufu authority   durable sink
                              |               |        (Zhinu-backed)
                        constrained OS   grant/decision   state + handles
                        process          library
```

## Components and responsibilities

| Component | Owns | Must not own |
| --- | --- | --- |
| Guihua | plan structure, catalogue, admission, artifact revisions | authorization, process spawn, approval |
| Execution coordinator | aggregate execution state, item scheduling, gates, recovery | plan validation logic, provider I/O |
| Qingniao | delegation lifecycle, revision fences, start authorization seam | durability across restarts |
| Codex adapter | one constrained process per attempt, bounded output, handle capture | policy, approval, workspace trust |
| Hufu adapter | authority derivation and per-attempt authorization | identity, policy, credentials |
| Durable sink | execution record, handles, generations, crash recovery | domain decisions |
| Host | identity, policy, workspace admission, approval UX | component internals |

## Ownership of the three truths

1. **Plan truth** — Guihua, content-addressed, immutable per revision.
2. **Execution truth** — coordinator record, durable via the sink.
3. **External truth** — the provider/runtime journal, queried during recovery.

No component may substitute one truth for another. In particular, the
coordinator's dispatch marker never substitutes for the external journal (P11).

## Seams (interfaces, not implementations)

| Seam | Purpose | Implementations |
| --- | --- | --- |
| `IRuntimeAdapter` | start/observe/query external attempt | Codex, deterministic fakes, future Zhinu |
| `IAuthorizationProvider` | per-attempt decision | Hufu adapter, deny-all |
| `IApprovalAuthority` | is approval required? | host policy |
| `IExecutionStore` | durable aggregate | file store (experiment), Zhinu sink (future) |

## Dependency direction

`Host -> coordinator -> abstractions`; `Host -> Guihua`; adapters depend on
abstractions only. There is **no** edge from Guihua to the coordinator and none
from the coordinator to Guihua's internals: the coordinator receives a
`CanonicalPlan` produced by the translator.

## Mamag boundary

Mamag/Zhinu is consumed **only** through the durable-sink seam. There is no
compile-time reference from Guihua, the coordinator or Qingniao to Zhinu in this
design. A host that does not want Zhinu can supply another sink; a host that
wants the proven semantics supplies the Zhinu adapter. This is what "no hard
Mamag dependency" means concretely.

## Failure domains

| Failure | Blast radius |
| --- | --- |
| planner model error | one plan revision; rejected by admission |
| adapter crash | one attempt; recovered by reconciliation |
| coordinator crash | one execution; recovered from sink + runtime journal |
| sink loss | execution durability lost; must fail closed |
| authority outage | dispatch denied; no effect |
| workspace escape attempt | start refused; residual TOCTOU documented |

## What is deliberately absent

- No event bus, message broker, or distributed queue.
- No cross-process locking beyond the sink's own contract.
- No UI, CLI or playground.
- No shared database schema between components.

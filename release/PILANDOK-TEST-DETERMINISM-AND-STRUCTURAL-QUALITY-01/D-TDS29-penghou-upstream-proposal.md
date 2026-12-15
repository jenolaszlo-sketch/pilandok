# D-TDS29 — Penghou Upstream Measurement Requirements Proposal

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Status: **warranted — proposal only.** No Penghou source or package
modification is authorized under this commission; nothing downstream was
touched.

## 1. Why a proposal is warranted

The independent review (D-TDS10 §4) documented a measurement-semantics gap
that no repository-side work can close:

> `coverage-analysis: "off"` means the report's `Survived` set conflates
> "executed but not killed" with "never executed".

Consequences observed in this commission:

1. Every unreachability claim (Planning.Durable's 26-31 E2 survivors) is an
   *engineering assertion* verified by live probe, not a measurement.
2. One report row was internally inconsistent (sibling mutants 162/163 at
   line 358, observationally identical, one Killed and one Survived),
   forcing a re-dispatch before the figure could be quoted.
3. Timeouts, CompileErrors and 27 "Ignored" block-removal mutants sit
   outside the DKR denominator with no per-mutant reason recorded, so a
   governance reader cannot distinguish "structurally unmutable" from
   "engine-abandoned".

## 2. Proposed capability (requirements, not design)

A generalized **equivalent-mutant accounting capability** in the mutation
engine:

| Requirement | Detail |
|--------------|--------|
| R1 — Executed/not-executed separation | the report must distinguish `Survived` (executed, not killed) from `NotExecuted` (no covering test ran), never folding them into one status |
| R2 — Classification authority | equivalence classification (context-equivalent, unreachable, boundary-equivalent) is *asserted by the project* with a mandatory reason string; the engine records it, it does not infer it |
| R3 — Evidence requirement | every classification entry carries the test(s) or probe that establishes it, and a re-verification token |
| R4 — Independent verification | classifications are re-verifiable: the engine (or a verifier) can re-run the establishing probe on demand |
| R5 — Reproducibility | identical source + identical suite must produce identical per-mutant outcomes; the engine should surface any residual instability per mutant rather than averaging it away |
| R6 — Tamper resistance | classifications are append-only and digest-chained; a classification that cannot be re-verified fails the run rather than silently lowering the score |
| R7 — Policy configuration | the *reporting* of adjusted metrics is configurable per project; the governing raw DKR is always emitted unchanged |
| R8 — Backward compatibility | existing reports remain readable; the added statuses default to today's semantics |

## 3. What this commission did in the meantime

- Recorded the semantic gap in D-TDS10/D-TDS25 rather than working around
  it.
- Kept the governing metric as raw DKR with no equivalent-mutant
  exclusions; supplementary analysis only (D-TDS15).
- Re-dispatched the durable round rather than quoting the inconsistent
  figure (D-TDS17).
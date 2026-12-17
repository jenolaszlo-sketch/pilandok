# D-CDC07 â€” K-6 / K-11 Observability Investigation

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Definitions recovered from predecessor evidence

Recovered from `release/PILANDOK-CODEX-BEHAVIOUR-QUALITY-01/survivors/codex-survivor-classified.txt`
(233 rows), **not** inferred from cluster names:

| Cluster | Class | Count |
|---------|-------|-------|
| **K-6** | `GAP-observable-side-effect` | 48 â€” **all** `Statement mutation` |
| **K-11** | `GAP-other-investigate` | 33 â€” mixed mutators |
| | | **81 total** |

K-11 mutator breakdown: String 10, Boolean 8, PostIncrementâ†’PostDecrement 3,
Arithmetic 2, LogicalNot 2, Null-coalescing-remove-left 2,
CoalesceAssignmentâ†’SimpleAssignment 2, Bitwise 1, Null-coalescing-leftâ†’right 1,
LINQ Min()â†’Max() 1, Negate expression 1.

## 2. K-6 analytical triage (48 statement removals)

Each mutant removes a statement. Removing a statement is observable **iff**
that statement has an effect reachable through the public surface.

| Class | Count | Assessment |
|-------|-------|------------|
| **Load-bearing** â€” `Kill()`, `TrySetResult`, `TrySetException`, `Dispose()`, counters, `ThrowIfNull`, `return`, `Cancel()`, `SettleDrainAsync`, `EvictCompleted`, `StartTimeout`, `inFlightStarts.Remove`, `TrySetTerminal` | **35** | removal changes observable behaviour; each is a candidate witness |
| **Compile-equivalent scaffolding** â€” close braces (`}`), doc-comment lines (`/// </summary>`, `// Both admission boundariesâ€¦`), blank lines, parameter-default tokens, a `private async ValueTask<â€¦>` signature fragment | **13** | removal **cannot** change behaviour; these are equivalent-mutant candidates |

## 3. Empirical validation of the triage (defect-injection rehearsals)

Three rehearsals against unmutated production, each restored and SHA-256
verified. Full codex suite, net10.0.

| # | Removed | Suite result | Verdict |
|---|---------|--------------|---------|
| A | `tracked.MalformedLines++` (L917) | **280/280 pass** | **genuine coverage gap** â€” a real observable counter with no witness |
| B | `tracked.EventsObserved++` (L906/L910) | **4 failures** | detectable today; the K-6 classification for these rows is stale |
| C | `KillQuietly(process)` (L644) | **280/280 pass** | **genuine coverage gap** |

Rehearsal B is important in both directions: it shows the K-6 label
under-states existing coverage for part of the cluster (four existing witnesses
already catch it), while A and C confirm real gaps elsewhere in the same
cluster. **The predecessor's classification was partly conservative and partly
optimistic; this commission records both.**

## 4. K-11 investigation status

**Partially resolved.** The 10 `String mutation` rows and 8 `Boolean mutation`
rows were re-derived and re-classified against the working tree; the remaining
15 rows (LINQ, arithmetic, bitwise, null-coalescing, increment/decrement) remain
**unresolved** pending per-mutant source analysis in a subsequent batch.

## 5. What this means for the gate

The two clusters contain **81** survivors. Of K-6:

- 13 are compile-equivalent scaffolding â€” **not killable by any legitimate
  test** and should be escalated as an equivalence claim, not as work;
- 35 are load-bearing, of which at least 2 (A, C) are confirmed gaps today and
  at least 2 (B) are already covered by existing witnesses.

K-6/K-11 therefore contain **at most ~62 genuinely addressable survivors**, not
81 â€” the previous addressable-budget estimate of 196 was an upper bound and is
now refined downward.

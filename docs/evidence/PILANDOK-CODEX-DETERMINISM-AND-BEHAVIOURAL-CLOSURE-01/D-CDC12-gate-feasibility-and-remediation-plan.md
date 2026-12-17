# D-CDC12 â€” Gate Feasibility and Remediation Plan

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Measured position (CDC1, `7e10a6b6`)

| Quantity | Value |
|----------|-------|
| Executed population | 871 |
| Killed | 641 |
| Survived | 230 |
| **DKR** | **73.59 %** |
| Gate (critical) | 90 % |
| Kills required at 90 % | `ceil(871 Ã— 0.90)` = **784** |
| Additional kills required | 784 âˆ’ 641 = **143** |

## 2. Addressable budget â€” refined downward

| Category | Count |
|----------|-------|
| Total survivors (CDC1) | 230 |
| ConfigureAwait E1 (library convention) | 23 â€” not legitimately killable |
| Platform-unreachable on Linux (WindowsRequired) | 14 â€” not reachable on the qualification platform |
| **Maximum addressable on Linux** | **193** |

Refinements from D-CDC07:

- K-6 scaffolding (13) confirmed **compile-equivalent** â€” not addressable;
- K-11 partially resolved â€” the resolved remainder confirms addressability of
  the string/boolean subsets.

## 3. Ceiling

If **every** addressable survivor were killed:

- killed 641 + 193 = 834
- DKR = 834 / 871 = **95.75 %** (margin +5.75 pp)
- required conversion rate: 143 / 193 = **74.1 %**

## 4. Honest caveat on the ceiling

The 95.75 % figure assumes all 193 addressable survivors are killable. Three
findings reduce confidence in that assumption:

1. **13 K-6 statements are compile-equivalent** â€” proven by rehearsal A and C
   showing they can be removed with zero test failure, i.e. their removal is
   unobservable *even in principle* for the current architecture;
2. **Timeout instability of 6 mutants between two campaigns** means part of any
   gain may be timing reclassification rather than test effectiveness;
3. **`coverage-analysis: off`** conflates never-executed with unasserted code.

A more defensible working range for the achievable DKR is **84â€“95 %**, and the
true value cannot be established without implementing and measuring batches.

## 5. Recommended corrective batches

| Batch | Target | Expected kills | Basis |
|-------|--------|----------------|-------|
| 2 | Counters without witnesses (`MalformedLines`, `UnknownEvents` where unwitnessed) | 2â€“6 | rehearsal A/C confirmed gaps |
| 3 | Guard/predicate and comparison boundaries (K-7 34, K-10 10) | up to 44 | high confidence |
| 4 | Retryability residue and failure classification | 6â€“10 | highest contract value |
| 5 | Platform-specific behaviour (Windows reachability) | 14 | blocked on Windows qualification |
| 6 | Statement side effects (K-6 load-bearing remainder) | up to 33 | **low confidence** â€” triage first |

**Recommendation: triage K-6 and K-11 fully before implementing batch 6.** That
triage (not the tests themselves) determines whether the gate is reachable at
all, and it is the cheapest remaining evidence.

## 6. Stop condition assessment

None of the mandate's stop conditions is met: the gate is not established; no
unresolved owner decision blocks the recommended work; no architectural redesign
is required for batches 2â€“4; and infrastructure constraints do not prevent
meaningful progress. Work therefore continues.

# D-CDC12 — Gate Feasibility and Remediation Plan (revised after the Windows measurement)

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Measured position — both platforms, same commit `7e10a6b6`

| Quantity | Linux (run 50088923397) | Windows (run 50097967154) |
|----------|------------------------|---------------------------|
| Executed | 871 | 880 |
| Killed | 641 | 706 |
| Survived | 230 | 174 |
| **DKR** | **73.59 %** | **80.23 %** |
| Critical gate | 90 % | 90 % |
| Kills required at 90 % | `ceil(783.9)` = **784** | `ceil(792.0)` = **792** |
| Additional kills required | **143** | **86** |
| Survivors to convert | 230 | 174 |
| Required conversion rate | **62.2 %** | **49.4 %** |

Both platforms are **below** the gate. Windows is closer and requires a
substantially lower conversion rate.

**Caveat on the Windows figure.** It is a **single** campaign whose normal
independent reconciliation and baseline-regression steps were skipped because
the job was cancelled at the six-hour runner limit. The figure itself is
verified (hash-verified report; this commission's recount reproduces the
engine's own 80.69 % raw score exactly), but it carries **no stability
estimate** and no reconciliation.

## 2. Addressable budget — revised, and partly unverified

### 2.1 What the predecessor's register claimed, and what reproduces

| Class | Register claim | Reproduced from raw reports? |
|-------|----------------|------------------------------|
| `E1-libconv-ConfigureAwait` | 23 survivors, not legitimately killable | **No.** The engine's mutator set contains **27 mutator types and none of them is ConfigureAwait** — the engine never mutates `ConfigureAwait` itself. 42 mutants sit on lines containing a `ConfigureAwait` call; Linux has **29** such survivors, Windows **23**. Of all 42, **7 are killed on Linux and 13 on Windows** — which *refutes* "not legitimately killable". The register's exact figure of 23 cannot be reproduced from the mirrored Linux report. |
| `PLATFORM-UNREACHABLE-linux` | 14 `WindowsRequired` survivors | **Superseded by measurement.** `CodexEnvironmentPolicy.cs` scores 40.91 % on Linux (26 survivors) and **100 % on Windows (0 survivors)**. All 26 of those Linux survivors are killed on Windows. |

### 2.2 Corrected addressable budget

| Category | Linux | Windows |
|----------|-------|---------|
| Survivors | 230 | 174 |
| Environment-policy survivors (killable on the other platform) | 26 | 0 |
| **Remaining** | **204** | **174** |
| Of those, ConfigureAwait-site survivors whose equivalence is **unproven** (6 are provably killable cross-platform) | 29 | 23 |
| **Genuinely unverified equivalence** | **≤ 29** | **≤ 23** |

The predecessor's optimistic **196** maximum-addressable figure rested on the
23-ConfigureAwait equivalence, which this commission could **not reproduce and
partly refuted**. A revised, defensible statement:

- **Linux**: 230 survivors, of which at most 29 can even be *argued* to be
  equivalent, and 6 of those 29 are demonstrably killable — so the equivalence
  argument holds for at most 23, itself unproven.
- The honest ceiling on Linux is therefore **close to 204 + (26 policy, killable
  on Windows)** and the *practical* addressable set is not smaller than
  **230 − 23 = 207**, and possibly **230**.

## 3. Ceiling, stated honestly

If **every** addressable survivor on each platform were killed:

| Platform | Killed then | Executed | DKR |
|----------|-------------|----------|-----|
| Linux | 871 | 871 | 100 % |
| Windows | 880 | 880 | 100 % |

This is arithmetically trivial and **deliberately not presented as a
forecast**. The real uncertainty is conversion rate, and the required rates are
62.2 % (Linux) and 49.4 % (Windows).

## 4. Why the two platforms must not be averaged

There is **no aggregation rule in policy**. Averaging 73.59 % and 80.23 % into
~77 % would be an invented metric and would hide the one substantive finding of
this commission: **the Codex test suite's coverage of the environment-policy
contract is platform-dependent**, and that dependence is measurable, stable in
direction, and unexplained by timeout noise.

## 5. Recommended corrective batches (revised)

| Batch | Target | Expected kills | Basis |
|-------|--------|----------------|-------|
| 2 | **Done** — malformed-line classification | 1 Classification branch pinned; 3 of 4 witnesses detect the silenced contract | rehearsal + kill verification |
| 3 | Guard/predicate and comparison boundaries (K-7 34, K-10 10) | up to 44 | high confidence |
| 4 | Retryability residue and failure classification | 6–10 | highest contract value |
| 5 | **Windows path/identity witnesses** — `WorkspaceAdmission` (−10), `WorkspaceIdentity` (−5), `CodexProcess` (−2) | up to 17 on Windows | **measured this commission** |
| 6 | Statement side effects (K-6 load-bearing 35) | up to 33 | **low confidence — triage first** |

**New highest-value item: batch 5.** The Windows campaign *measured* that
`WorkspaceAdmission`, `WorkspaceIdentity` and `CodexProcess` are **worse** on
Windows — 10, 5 and 2 mutants killed on Linux survive on Windows. These are
path-normalisation and identity comparisons, so the witnesses pin POSIX
semantics. Fixing this is a **measured** 17-kill opportunity on Windows, larger
than any Linux batch's confidence-weighted estimate, and it is the only batch
whose expected value comes from a real platform measurement rather than a
cluster-size estimate.

## 6. Feasibility verdict

| Question | Answer |
|----------|--------|
| Is the 90 % gate met today? | **No** — 73.59 % Linux, 80.23 % Windows |
| Is it reachable? | **Not demonstrated.** Required conversion 62.2 % / 49.4 % of all survivors, with no repeat series on either platform and no reliable addressability budget |
| Does the evidence support a forecast? | **No.** One Windows campaign, one Linux campaign since batch 2, and a survivor classification that partly could not be reproduced |
| Should remediation continue? | **Yes for batches 3–5**, because their expected values rest on measurement or high-confidence cluster analysis |
| Should a DKR *claim* be made? | **No.** See D-CDC17 |

## 7. Stop-condition assessment

No stop condition is met. Work continues — but the *order* of work changes:
the K-6/K-11 triage and the ConfigureAwait equivalence question are now the
**cheapest and highest-value** evidence, because they determine the addressable
budget, and the budget determines whether 49.4 % Windows conversion is feasible
at all. Implementing batch 6 before that triage would spend the largest effort
against the least-understood target.
</content>
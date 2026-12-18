# D18 — Consolidated Findings and Residual Limitations Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Finding Closure Status

| Finding | Category | Status | Closure Evidence |
|---------|----------|--------|------------------|
| F-01 | Evidence integrity | **OPEN** | Windows campaign must complete with engine manifest + reconciliation |
| F-02 | Evidence integrity | **CLOSED** | `if: always()` added to reconciliation and baseline steps |
| F-03 | Mutation infrastructure | **OPEN** | Fix deployed; Windows campaign must reach reconciliation |
| F-04 | Mutation infrastructure | **OPEN** | Fix deployed (timeout + process tree dump); needs campaign verification |
| F-05 | Survivor adjudication | **PARTIAL** | 28/42 adjudicated; 17 unresolved ConfigureAwait mutants |
| F-06 | Behavioural test | **CLOSED** | Witness corrected; platform-specific contract intentional |
| F-07 | Platform contract | **CLOSED** | Gross/net reporting in D16 |
| F-08 | Platform contract | **CLOSED** | Documented as intentional platform-specific |
| F-09 | Platform contract | **CLOSED** | `dotnet --version` captured in campaign log |
| F-10 | Assurance integrity | **CLOSED** | IA-E1 supersedes CDC E-3 |
| F-11 | Behavioural test | **OPEN** | 12/30 runs; 18 more needed per platform |
| F-12 | Behavioural test | **CLOSED** | TRX capture + upload implemented |
| F-13 | Historical governance | **OPEN** | Independent review not completed (infra failure) |

---

## 2. Residual Limitations (Open)

| Limitation | ID | Impact | Required for Closure |
|------------|----|--------|----------------------|
| Windows campaign not completed | F-01, F-03, F-04 | No Windows DKR, no reconciliation | Dispatch and complete Windows campaign |
| 17 ConfigureAwait mutants unresolved | F-05 | Cannot adjudicate equivalence/gap | Deterministic sync-context fixtures |
| Determinism series incomplete (12/30) | F-11 | Statistical confidence not established | 18 more runs per platform |
| Independent review not commissioned | F-13 | Assurance withheld | Commission fresh-context reviewer |
| Windows campaign infrastructure unverified | F-03, F-04 | Fixes deployed but not tested | Complete Windows campaign to reconciliation |

---

## 3. Adjudicated Equivalences (Closed)

| Class | Count | Verdict | Evidence |
|-------|-------|---------|----------|
| ConfigureAwait CompileError | 5 | **Equivalent** | Engine cannot mutate — CompileError both platforms |
| ConfigureAwait Timeout | 1 | **Equivalent** | Timeout both platforms |
| Statement removal (7) | 7 | **Killed** | Both platforms detect |
| POSIX permission (10) | 10 | **Platform-specific** | Unreachable on Windows by design (UnixFileMode) |
| IntPtr.Size predicate (7) | 7 | **Platform-specific** | Short-circuits on Windows |

**No blanket equivalence classes retained.** All adjudications are per-mutant.

---

## 4. Reclassified Predecessor Claims

| Predecessor Claim | This Commission | Evidence |
|-------------------|-----------------|----------|
| "ConfigureAwait not legitimately killable (23)" | **Refuted** — 6 killed on Windows | D06 per-mutant register |
| "ConfigureAwait is a mutator class" | **Refuted** — 0 ConfigureAwait mutators | Engine has 27 mutator types, none ConfigureAwait |
| "23 survivors are library convention" | **Refuted** — 14 are statement removals, 6 killed on Windows | D06 per-mutant register |
| "Windows cell never completed mutation" | **Corrected** — CDC1-WIN completed engine, hung post-engine | D13 §8 |
| "Predecessor claimed review complete" | **Refuted** — D-CBQ35 Q32 declares "commissioned but not completed" | D11, IA-E1 |

---

## 5. Gate Status

| Gate | Requirement | Status |
|------|-------------|--------|
| Linux DKR ≥ 90% | 73.59% | **FAIL** |
| Windows DKR ≥ 90% | 80.23% (unreconciled) | **FAIL / UNVERIFIED** |
| Linux reconciliation | RECONCILE-OK | **PASS** |
| Windows reconciliation | Skipped (cancelled) | **PENDING** |
| Independent review | Required | **WITHHELD** |
| Determinism ≥ 30 runs | 12 runs | **FAIL** |

---

## 6. Recommended Next Actions

| Priority | Action | Rationale |
|----------|--------|-----------|
| 1 | Dispatch Windows campaign with infrastructure fixes | Verify F-03/F-04 fixes, achieve reconciliation |
| 2 | Dispatch Linux campaign | Baseline for comparison, verify no regression |
| 3 | Develop deterministic sync-context fixtures for 17 ConfigureAwait mutants | Adjudicate remaining equivalence claims |
| 4 | Complete 30-run determinism series | Statistical confidence |
| 5 | Commission independent review | Required for disposition A/B |
| 6 | **Only then** implement behavioural witnesses for remaining survivors | F-05, F-06 triage complete |

---

## 7. Disposition

**C — Assurance withheld.**

Material numerical, provenance, and independent-review deficiencies remain. The infrastructure fixes are deployed but not yet validated by completed Windows campaign. The ConfigureAwait equivalence question remains partially unresolved. Independent review could not be completed due to infrastructure failure.
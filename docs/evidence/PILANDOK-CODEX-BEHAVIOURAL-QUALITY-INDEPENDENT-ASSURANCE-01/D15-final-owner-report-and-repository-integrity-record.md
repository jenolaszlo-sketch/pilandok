# D15 — Final Owner Report and Repository Integrity Record

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. Overall disposition

**C — Assurance withheld.**

Material numerical, provenance, comparability and independent-review
deficiencies remain. Disposition A is unavailable because the historical assurance
gap (F-13) cannot be repaired by a documentation exercise. Disposition B is
unavailable because the limitations are not merely bounding — two of them
(F-01 Windows provenance, F-05 ConfigureAwait equivalence) mean the *budget
arithmetic itself* is built on a classification this commission invalidated, so
there is no defensible bound to state.

The commission did, however, establish something durable: **every reported
numerical figure reproduces exactly from the raw evidence.** That is a real
result and it narrows what remains unknown to provenance and adjudication.

## 2. Admitted baseline and terminal revision

| | |
|---|---|
| Admitted baseline (handover claim) | `a32cd73` |
| Verified correct | **yes** |
| **Terminal revision** | recorded at the commit carrying this document |
| Branch | `commission/pilandok-codex-independent-assurance-01` |

## 3. Local and remote branch verification

`git ls-remote` was checked after every push; local and remote SHAs were equal at
each point. Working tree clean. One worktree (the registered canonical checkout).
`main` and tag `v0.1.0-preview.7` untouched. No merge, publication or tagging.

## 4. Independently established mutation results

| Metric | Linux | Windows |
|---|---:|---:|
| Total mutants | 1353 | 1353 |
| Killed | 641 | 706 |
| Survived | 230 | 174 |
| Timeout | 30 | 21 |
| Ignored | 209 | 209 |
| CompileError | 243 | 243 |
| Executed | 871 | 880 |
| **Governing DKR** | **73.59 %** | **80.23 %** |
| Engine framework score | 74.47 % | 80.69 % |
| Gate deficit at 90 % | 143 | 86 |
| Gate met | **No** | **No** |

**Every figure was recomputed from the raw per-mutant records by this
commission's own tool, qualified against 27 defect-injection controls.** Both
campaigns ran the same commit, the same production source and the same 1353-mutant
inventory, joined with 1353/1353 matches and zero unmatched records.

## 5. Confirmed and refuted predecessor claims

### Confirmed
- All headline DKR figures and both gate deficits (D05).
- The 1353-mutant inventory and its identical composition across platforms (D07).
- The K-3 (14) / K-4 (7) environment-variable split (D08 §1.1).
- The 42 ConfigureAwait-line mutants, 29/23 survivors, 7/13 kills (D09).
- That neither Codex commission performed an independent review (D11).

### Refuted
- **"Not legitimately killable"** for the ConfigureAwait class — 6 of the 23 are
  killed on Windows (D09 §4).
- That the inherited class is a *mutator* class — no ConfigureAwait mutator exists
  in the 27-type inventory (D09 §1).
- That 14 statement removals belong in a "library convention" equivalence class —
  they are ordinary statement mutants, and 7 are already killed (D09 §3).
- **The successor commission's errata E-3** — the predecessor *declared* its review
  gap in its own question 32; no correction was needed (D11 §4, IA-E1).
- **"Only the OS differed"** — executed inventory, runner image and test execution
  all differ (D06 §4).
- The interpretation that platform deltas are uniform — 26 mutants went the other
  way (D07 §3).

## 6. Cross-platform comparability conclusions

The pair is **like-for-like on provenance** (source, config, engine, toolchain,
inventory — all proven equal) and **not like-for-like on execution** (871 vs 880
executed, 30 vs 21 timeouts, different runner images, partitioned order-dependent
tests with no per-test outcome evidence). The two are different things and the
predecessor conflated them. Platform deltas are not attributable to test
effectiveness: nothing changed between the campaigns.

## 7. ConfigureAwait adjudication results

23 executed ConfigureAwait-argument mutants; 6 killed on Windows, 17 open with no
equivalence established. 5 further mutants are CompileError on both platforms. The
14 statement removals sharing those lines are a separate population. The inherited
equivalence class is invalidated and must be re-derived per mutant. **The 17 open
mutants are the single highest-value piece of remaining evidence**, because whether
`ConfigureAwait(false)` is distinguishable depends on whether any
`SynchronizationContext` exists on the test path — a question this commission
could not answer from the reports.

## 8. Windows infrastructure findings

The engine completed and wrote a complete report; the step hung for 5 h 20 m *after*
that and was cancelled at the six-hour runner limit. Proximate cause:
`Start-Process … -Wait` blocking on handles inherited by test-host grandchildren —
the same signature as the historical Windows run `49152301586`, whose documented
fix did not work. **Root cause not established**; no root cause inferred from
elapsed time. Separately, the reconciliation step lacks `if: always()`, so a failing
campaign publishes unreconciled numbers (F-02).

## 9. Historical assurance corrections

IA-E1 supersedes CDC errata E-3: the predecessor declared its review gap itself
("commissioned but not completed… declared, not concealed"), so the successor's
"correction" was unfounded and damaged the predecessor's honesty record. IA-E2 and
IA-E3 correct two further imprecisions. Two *earlier* commissions in this repository
did have genuine fresh-context subagent reviews, establishing that the precedent
existed and was not followed.

## 10. Independent reviewer outcome

Recorded in **D14**. A fresh-context read-only reviewer was commissioned to
falsify this commission's conclusions. Its record, findings and recommended
disposition are transcribed there without amendment.

## 11. Remaining blockers

| # | Blocker | Closes |
|---|---------|--------|
| 1 | Windows provenance (no engine manifest, no reconciliation) | F-01 |
| 2 | `if: always()` missing on reconciliation steps | F-02 |
| 3 | Runner hang mechanism | F-03, F-04 |
| 4 | ConfigureAwait equivalence unresolved for 17 mutants | F-05 |
| 5 | Environment-policy witness mirrors the production platform split | F-06 |
| 6 | No second campaign on either platform | F-08 |
| 7 | `dotnet --version` unrecorded | F-09 |
| 8 | Determinism series at 12 of 30 runs | F-11 |
| 9 | No per-test outcome evidence | F-12 |
| 10 | **No independent review of the Codex gate at any point** | F-13 |

## 12. Recommended next commission

**PILANDOK-CODEX-MEASUREMENT-REPAIR-AND-INDEPENDENT-REVIEW-01**, admitting only
D13 §2 steps 1–4 and 10: repair the measurement infrastructure, re-run a paired
campaign, and obtain the independent review. **No behavioural witness should be
implemented until the survivor classification is reproducible from raw reports** —
which is now impossible for the ConfigureAwait class as inherited.

## 13. Production source and behavioural test preservation

| Check | Result |
|-------|--------|
| `git diff 4637f4b..HEAD -- src` | **empty** |
| `git diff <parent>..HEAD -- tests` | **empty** |
| Files changed by this commission | **evidence and tools only**, under `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/` |
| Mutation campaigns dispatched | **none** |
| Thresholds / tiers / metric / stryker configs | **unchanged** |
| Workflows modified | **none** |
| Worktrees created / clones made | **none** |
| Merges, publications, tags | **none** |
| Historical evidence rewritten | **none** — corrections issued as errata IA-E1..E3 |

## 14. Deliverable completeness

| ID | Deliverable | State |
|----|-------------|-------|
| D01 | Baseline Admission Report | complete |
| D02 | Evidence Inventory and Provenance Manifest | complete |
| D03 | Independent Reconciliation Specification | complete |
| D04 | Reconciliation Tool and Qualification Evidence | complete — 27/27 |
| D05 | Independently Reconciled Mutation Results | complete |
| D06 | Cross-Platform Comparability Report | complete |
| D07 | Cross-Platform Mutation Transition Register | complete |
| D08 | Platform Contract Adjudication Report | complete |
| D09 | ConfigureAwait Individual Mutation Adjudication Register | complete |
| D10 | Windows Infrastructure Investigation Report | complete |
| D11 | Historical Assurance Reconciliation Register | complete |
| D12 | Consolidated Findings and Errata Register | complete — F-01..F-13 |
| D13 | Proposed Remediation Sequence and Admission Criteria | complete |
| D14 | Independent Review Record | complete — see reviewer's record |
| D15 | Final Owner Report and Repository Integrity Record | this document |

Machine-readable companions: `reconciliation/linux-reconciliation.json`,
`reconciliation/windows-reconciliation.json`,
`reconciliation/transition-register.json`,
`reconciliation/configureawait-mutants.json`,
`reconciliation/configureawait-targeting.json`,
`reconciliation/platform-discrepancies.json`.
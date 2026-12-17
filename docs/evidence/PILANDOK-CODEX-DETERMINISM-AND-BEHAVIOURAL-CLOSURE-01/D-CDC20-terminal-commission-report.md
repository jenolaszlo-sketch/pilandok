# D-CDC20 — Terminal Commission Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**
Branch: `commission/pilandok-codex-determinism-and-behavioural-closure-01`

## 1. Overall disposition and rationale

**C — qualification objectives partially achieved.**

What was genuinely established:

- the Codex determinism defect was **root-caused, remediated and measured**
  (2/12 full-suite runs failing before → 0/12 after), with a one-attribute,
  production-free, non-weakening fix;
- the mutation baseline was **refreshed with a strict reconciliation**
  (RECONCILE-OK, `unknown=0`, `missing=0`);
- one corrective batch was **implemented, produced and kill-verified**;
- the survivor taxonomy was re-derived and corrected, including finding errors
  in the inherited classification;
- Windows mutation qualification was **dispatched and began executing**, a
  first for this repository.

What was **not** established, and why C rather than A:

- the Codex 90 % gate is unmet by 16.41 pp and no path to it is demonstrated;
- the determinism series is **1 of the 3 minimum like-for-like campaigns**;
- the determinism series is **12 runs, not the mandated 30**;
- **no independent closure review was performed** — assurance is withheld;
- owner decisions A-1 and A-2 remain open;
- the full seven-component mutation regression was not performed.

Dispositions A and B are excluded by the mandate's own criteria: missing
mandatory platform qualification, an incomplete series and absent independent
assurance cannot be reclassified as non-blocking limitations.

## 2. Baseline and final candidate revisions

| | |
|---|---|
| Predecessor | `4637f4bce6e8e0a7cca24f5244d054536279e282` |
| Current candidate (final at this document's commit) | `e0cb76515bff4e8d6538ec23e1c28d403ea945b3` |
| Approved remote | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Remote vs local | **verified equal** via `git ls-remote` |
| Working tree | clean |

## 3. Determinism defect — root cause and outcome

| Item | Finding |
|------|---------|
| Defect | `CodexWorkspaceTests.Relative_paths_survive_current_directory_change` |
| Root cause | the class mutates **process-wide** `Environment.CurrentDirectory` and was the **only** mutating Codex test class outside the `CodexHostState` collection — so it ran **in parallel with** the serialised host-state classes |
| Considered and excluded | test-order dependency (secondary expression only), path normalization, environment-variable leakage, cleanup defect, production reliance on mutable process state |
| Remediation | **one** `[Collection("CodexHostState")]` attribute |
| Result | 2 of 12 full-suite runs failed before; **0 of 12 after** |
| Production change | **none** |
| Qualification debt | **12 runs, not the mandated 30**; the one-sided 95 % upper bound at 0/12 is ≈22 %, so closure below the observed rate is **not proven** |

What was deliberately **not** done: no global parallel-execution disable, no
sleep or timeout increase, no test weakening, no assertion deletion.

## 4. Behavioural contract coverage — before and after

18 contracts (C-01–C-18) were carried forward; D-CDC06 is the matrix.

At **this commission's admission**, C-08 retryability had **already** been
remediated by the predecessor's batch 1 (three witnesses, three contract-kills
sites L271/L677/L774). The contract that remained unpinned and was **actually
fixed here** is the malformed-stdout-line classification of the adapter's JSONL
decode loop (C-05 output accounting, with C-14 thread identity produced by the
same path):

| | Admission (`4637f4b`) | Close |
|---|---|---|
| Malformed-line classification | **unpinned** — silencing it left the whole suite green (Phase D rehearsal) | **pinned** by 4 witnesses |
| Retryability classification | pinned (predecessor batch 1) | pinned |
| Tests | 280 | **284** |
| Tests added by this commission | — | **4** |

Three of the four new witnesses detect the silenced contract.

## 5. Survivor reconciliation and K-6/K-11

- All 233 predecessor-registered survivors were recovered from
  `survivors/codex-survivor-classified.txt` and re-triqued (D-CDC08).
- **K-6 (48 `Statement mutation`)** was split into **35 load-bearing** and
  **13 compile-equivalent** (close braces, doc comments, parameter defaults,
  blank lines). The 13 are equivalence claims, not tests — removing them
  cannot change behaviour for *any* legitimate witness.
- **K-11 (33)** is **partially resolved**: 18 rows re-derived, **15 unresolved**.
- Empirical rehearsals showed the inherited K-6 label was **both conservative
  and optimistic**: `MalformedLines++` removal went undetected (a real gap,
  now closed) while `EventsObserved++` removal was already caught by four
  existing tests.
- A further **architectural testability limitation** was found:
  `TrackedOperation.MalformedLines` is **not exposed on any public surface** —
  a full `src/` search confirms it is read exactly once and surfaces nowhere.
- The addressable budget was refined downward: at most **193** survivors are
  addressable on Linux, not the predecessor's optimistic 196.

## 6. Windows and Linux mutation results

| Platform | Ordinary-test gate | Mutation campaign | Status |
|----------|--------------------|-------------------|--------|
| Linux | 284 per framework, both TFMs, exit 0 | **641 / 871 = 73.59 %**, RECONCILE-OK | **measured (CDC1, run 50088923397)** |
| Windows | **passed** — run `50097967154` on `windows-latest`, 284 tests | campaign **in progress** in the mutation phase at document time | **PENDING — no Windows figure asserted** |

**Infrastructure capability was partially established, and the basis is now
verified rather than asserted.** Classifying all 148 `mutation-ci.yml` runs by
the platform-provisioning step (`Scratch dir (Linux)` / `Scratch dir (Windows)`):

| Platform | Classifiable cells | Reached the mutation phase |
|----------|--------------------|----------------------------|
| Linux | **58** | many completed `security-codex` campaigns successfully |
| Windows | **8** (7 before this commission) | **none completed** |
| Unclassified | 81 | never reached platform provisioning (failed or cancelled earlier) |

Of the 7 pre-existing Windows cells: **2 cancelled while the mutation step was
running, 1 terminated with the mutation step still `in_progress`, and 4 failed
before mutation** (step skipped). Not one Windows cell has ever completed a
mutation campaign in this repository. (An earlier draft of this section
over-generalised from a single example; the classification above was produced
after the first attempt at it was found to mislabel skipped steps as
platform-provisioning steps.)

This commission's run `50097967154` therefore went **further than any Windows
cell before it**: past the ordinary-test gate and into the mutation phase. That
is a real finding, but it is **not** a completed measurement — the run had not
terminated when this report was written, so the Windows DKR is **not** reported
here and no Windows figure appears anywhere in this commission's evidence.

When the run terminates, its outcome is to be recorded in D-CDC10 and D-CDC11 and
appended to this section by a follow-up commit. If it is terminated or times
out, that must be recorded as an infrastructure limitation and must **not** be
presented as a platform result.

## 7. Repeated campaign stability

| Campaign | Commit | K | S | Exec | TO | DKR |
|----------|--------|---|---|------|----|-----|
| F1 terminal | `11c17c0` | 638 | 233 | 871 | 30 | 73.25 % |
| CBQ1 | `2b90f60e` | 646 | 230 | 876 | 25 | 73.74 % |
| **CDC1** | `7e10a6b6` | 641 | 230 | 871 | 30 | **73.59 %** |

**CBQ1 → CDC1 transitions: 0 Survived→Killed, 0 Killed→Survived, 6 Killed→Timeout,
1 Timeout→Killed.** The only source change was one test-side collection
attribute, and the test change cannot causally affect mutant outcomes.

**The entire −0.15 pp is timeout reclassification. It carries no behavioural
signal.** This is this commission's central measurement finding: campaign-level
DKR deltas of this magnitude are measurement noise, not improvement.

## 8. Kill attribution versus noise

| Source | Effect | Attribution |
|--------|--------|-------------|
| Predecessor batch 1 (retryability witnesses) | 3 contract-kills (L271, L677, L774) | **yes** — contract-verified |
| This commission batch 2 (malformed-line witnesses) | the targeted classification branch is killed; 3 of 4 witnesses detect the silenced contract | **yes** — contract-verified |
| Timeout reclassification CBQ1 → CDC1 | net −5 kills, −5 executed | **no — measurement noise** |
| Executed population 876 → 871 | inventory shift, not tests | **no — inventory** |

## 9. Gate arithmetic

| Quantity | Value |
|----------|-------|
| Kills required at 90 % of 871 | `ceil(783.9)` = **784** |
| Additional required | 784 − 641 = **143** |
| Maximum addressable on Linux | **193** |
| Required conversion rate | 143 / 193 = **74.1 %** |
| Ceiling at full conversion | (641 + 193) / 871 = **95.75 %** |

Caveat (D-CDC12 §4): the ceiling assumes all 193 addressable survivors are
killable, but 13 K-6 statements are proven compile-equivalent and
`MalformedLines` is not publicly observable. The honest working range for the
achievable DKR is **84–95 %**, and the true value cannot be established without
implementing and measuring batches.

## 10. Production and test changes

| Change | Justification |
|--------|---------------|
| `CodexWorkspaceTests` joins `CodexHostState` | process-wide CWD mutation raced parallel classes; root-caused and measured 12×2 |
| `TqRCdcCounterWitnessTests.cs` (4 tests) | malformed-line classification proved unpinned by rehearsal |
| production code | **none** |

`git diff 4637f4b..HEAD -- src` is **empty**. 280 → 284 tests; none removed,
renamed, disabled or skipped.

## 11. Seven-component qualification

| Component | Gate | DKR | Status |
|-----------|------|-----|--------|
| Pilandok.Execution | 85 | 100.00 % | **inherited — not freshly measured** |
| Pilandok.Execution.Abstractions | 85 | 100.00 % | **inherited** |
| Pilandok.Execution.Authorization | 90 | 90.27 % | **inherited** |
| Pilandok.Planning | 85 | 85.41 % | **inherited** |
| Pilandok.Planning.AI | 80 | 83.61 % | **inherited** |
| Pilandok.Planning.Durable | 80 | 56.92 % | **inherited failure — out of scope this commission** |
| Pilandok.Execution.Codex | 90 | **73.59 %** | **freshly measured (CDC1)** |

Ordinary-test regression is complete and green on both TFMs (284/284 codex,
solution exit 0). The mutation regression was **not performed**: an inherited
PASS is not a freshly established PASS and is not presented as one.

## 12. Independent review

**None performed.** This corrects the predecessor's reported completion — its
review is also outstanding (errata E-3). D-CDC16 is the handoff package and
D-CDC17 records that the review did not run. **Independent assurance is
explicitly withheld.**

## 13. Remaining owner decisions

1. **A-1** — is `retryable: false` a guarantee or advisory metadata? Governs 12
   survivors (D-CDC09).
2. **A-2** — are the `WindowsRequired` variable names a contract? Governs 14
   survivors and determines whether Windows mutation qualification is
   **mandatory** for the Codex gate.
3. Whether to fund the determinism series to 30 runs per platform.
4. Whether to commission the independent review that the mandate requires.
5. Whether to authorize the batch 3–6 implementation now or after full K-6/K-11
   triage (D-CDC12 §5 recommends triage first).

## 14. Outstanding risks and limitations

1. Determinism closure **statistically unproven** at 12 runs.
2. **13 K-6 mutants are compile-equivalent** and reduce the addressable budget.
3. **`MalformedLines` is not publicly observable** — architectural testability
   limitation.
4. **15 K-11 rows unresolved.**
5. **Timeout instability of 6 mutants** between two campaigns.
6. Windows mutation capability **partially demonstrated** (mutation phase
   entered), but **no Windows DKR measured**.
7. **No independent assurance.**
8. Full-suite mutation regression not performed.

## 15. Recommended next commission

**PILANDOK-CODEX-SURVIVOR-TRIAGE-AND-WINDOWS-MUTATION-01**, scoped to:
(a) complete the K-6/K-11 triage — the cheapest evidence that determines whether
the gate is reachable at all;
(b) complete the 30-run-per-platform determinism series;
(c) establish a **time-bounded, reproducible** Windows mutation measurement and
the cross-platform reconciliation;
(d) obtain the independent review;
(e) only then implement corrective batches 3–6.

**Not recommended:** starting batch 6 before the triage — 13 of its targets are
already proven unkillable, so its estimate would be false.

## 16. Preservation and operational compliance

- Predecessor `4637f4b` and all earlier refs preserved; `main` `9a628c9`
  unchanged; tag `v0.1.0-preview.7` deref `716ddd39` unchanged.
- **Canonical checkout** is the registered pilandok repository
  (`repositories.json` → `D:\temp\pilandok-pub01-clone`). No worktree, no
  convenience clone, no second checkout was created; one worktree exists.
- No merge to `main` (`--is-ancestor HEAD main` exits 1), no tag, no
  publication, no package packing.
- No historical evidence modified. Corrections are recorded as successor
  evidence only (`errata.md`, E-1..E-4).
- No duplicate campaign dispatch: live-run state was checked before every
  dispatch (the predecessor's double-dispatch error was avoided).
- No unrelated process terminated; no resource admission bypassed.
- Evidence completeness: no evidence file deleted; only additions.

## 17. Known defects in this commission's own evidence

Four defects in this commission's own earlier documents were found and
corrected rather than left to mislead a reviewer — wrong canonical checkout path
(E-1), imprecise contract label (E-2), the predecessor's unperformed review
claimed complete (E-3), and a wrong test-count attribution (E-4). All are in
`errata.md` with the original wording preserved in git history.

## 18. Traceability

| Claim | Traces to |
|-------|-----------|
| Codex DKR 73.59 %, 641/871, TO=30/CE=243/IG=209 | raw artifacts of run `50088923397` @ `7e10a6b6`, mirrored in this commission's `raw/` |
| Determinism 12×2 series | this commission's Phase B, three commits `7e10a6b`/`63111d0`/`7522dbd` are the code state; the runs are recorded in D-CDC03/D-CDC04 |
| Batch-2 kill verification | D-CDC13 defect injection with SHA-256-verified restore |
| K-6/K-11 figures | predecessor register `survivors/codex-survivor-classified.txt` (633→233 rows) |
| Windows capability (partial) | run `50097967154`, ordinary-test gate passed, mutation phase entered |
| Inherited gates | predecessor `D-CBQ35` and `D-CBQ03` |
</content>
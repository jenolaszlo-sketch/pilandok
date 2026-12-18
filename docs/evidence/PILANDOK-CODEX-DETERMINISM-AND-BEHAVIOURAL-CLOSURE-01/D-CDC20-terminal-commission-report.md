# D-CDC20 â€” Terminal Commission Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**
Branch: `commission/pilandok-codex-determinism-and-behavioural-closure-01`

## 1. Overall disposition and rationale

**C â€” qualification objectives partially achieved.**

What was genuinely established:

- the Codex determinism defect was **root-caused, remediated and measured**
  (2/12 full-suite runs failing before, 0/12 after), with a one-attribute,
  production-free, non-weakening fix;
- the mutation baseline was **refreshed with a strict reconciliation**
  (RECONCILE-OK, `unknown=0`, `missing=0`);
- one corrective batch was **implemented, produced and kill-verified**;
- the **first like-for-like cross-platform mutation pair** in this repository's
  history was produced and strictly verified;
- several inherited classifications were found to be **wrong or
  non-reproducible** and were recorded as errata rather than relied upon.

What was **not** established, and why C rather than A:

- the Codex 90 % gate is unmet on **both** platforms (73.59 % Linux,
  80.23 % Windows);
- the determinism series is **1 of the 3 minimum like-for-like campaigns** and
  **12 runs, not the mandated 30**;
- **no independent closure review was performed** â€” assurance is withheld;
- owner decisions A-1 and A-2 remain open;
- the full seven-component mutation regression was not performed.

Dispositions A and B are excluded by the mandate's own criteria: missing
mandatory platform qualification, an incomplete series and absent independent
assurance cannot be reclassified as non-blocking limitations.

## 2. Baseline and final candidate revisions

| | |
|---|---|
| Predecessor | `4637f4bce6e8e0a7cca24f5244d054536279e282` |
| **Final candidate** | recorded at the commit that carries this document |
| Approved remote | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Remote vs local | **verified equal** via `git ls-remote` |
| Working tree | clean |

## 3. Determinism defect â€” root cause and outcome

| Item | Finding |
|------|---------|
| Defect | `CodexWorkspaceTests.Relative_paths_survive_current_directory_change` |
| Root cause | the class mutates **process-wide** `Environment.CurrentDirectory` and was the **only** mutating Codex test class outside the `CodexHostState` collection â€” so it ran **in parallel with** the serialised host-state classes |
| Considered and excluded | test-order dependency (secondary expression only), path normalization, environment-variable leakage, cleanup defect, production reliance on mutable process state |
| Remediation | **one** `[Collection("CodexHostState")]` attribute |
| Result | 2 of 12 full-suite runs failed before; **0 of 12 after** |
| Production change | **none** |
| Qualification debt | **12 runs, not the mandated 30**; the one-sided 95 % upper bound at 0/12 is 22 %, so closure below the observed rate is **not proven** |

What was deliberately **not** done: no global parallel-execution disable, no
sleep or timeout increase, no test weakening, no assertion deletion.

## 4. Behavioural contract coverage â€” before and after

18 contracts (C-01â€“C-18) carried forward; D-CDC06 is the matrix.

At **this commission's admission**, C-08 retryability had **already** been
remediated by the predecessor's batch 1 (three witnesses, three contract-kills
at sites L271/L677/L774). The contract that remained unpinned and was **fixed
here** is the malformed-stdout-line classification of the adapter's JSONL decode
loop (C-05 output accounting, with C-14 thread identity produced by the same
path):

| | Admission (`4637f4b`) | Close |
|---|---|---|
| Malformed-line classification | **unpinned** â€” silencing it left the whole suite green (Phase D rehearsal) | **pinned** by 4 witnesses |
| Retryability classification | pinned (predecessor batch 1) | pinned |
| Tests | 280 | **284** |
| Tests added by this commission | â€” | **4** |

Three of the four new witnesses detect the silenced contract.

## 5. Survivor reconciliation and K-6/K-11

- All 233 predecessor-registered survivors recovered from
  `survivors/codex-survivor-classified.txt` and re-triqued (D-CDC08).
- **K-6 (48 `Statement mutation`)** split into **35 load-bearing** and
  **13 compile-equivalent** (close braces, doc comments, parameter defaults,
  blank lines). The 13 are equivalence claims, not tests.
- **K-11 (33)** **partially resolved**: 18 rows re-derived, **15 unresolved**.
- Rehearsals showed the inherited K-6 label was **both conservative and
  optimistic**: `MalformedLines++` removal went undetected (a real gap, now
  closed) while `EventsObserved++` removal was already caught by four existing
  tests.
- **A new architectural testability limitation** was found:
  `TrackedOperation.MalformedLines` is **not exposed on any public surface** â€” a
  full `src/` search confirms it is read exactly once and surfaces nowhere.
- The addressable budget was refined, and its basis was found to be
  partly unsound â€” see erratum E-5.

## 6. Windows and Linux mutation results â€” the first like-for-like pair

| Platform | Ordinary-test gate | Mutation campaign | Reconciliation |
|----------|--------------------|-------------------|----------------|
| Linux | 284 per framework, both TFMs, exit 0 | **641 / 871 = 73.59 %**, RECONCILE-OK | **ran** |
| Windows | **passed**, 280 tests | **706 / 880 = 80.23 %**, engine raw score 80.69 % | **skipped â€” job cancelled** |

Both campaigns ran the **same commit `7e10a6b6`**, the **same 280-test suite** and
the **same 1353-mutant inventory** (243 CompileError, 209 Ignored on both). Only
the OS differed.

### The per-file split is the substantive finding

| File | Linux K/S | Windows K/S | dKilled |
|------|-----------|-------------|---------|
| **CodexEnvironmentPolicy.cs** | 18 / 26 | 44 / **0** | **+26** |
| **CodexExecAdapter.cs** | 287 / 98 | 334 / 60 | +47 |
| WorkspacePathResolution.cs | 57 / 29 | 66 / 21 | +9 |
| **WorkspaceAdmission.cs** | 36 / 17 | 26 / 27 | **âˆ’10** |
| **WorkspaceIdentity.cs** | 12 / 14 | 7 / 19 | **âˆ’5** |
| CodexProcess.cs | 83 / 23 | 81 / 24 | âˆ’2 |
| CodexExecOptions.cs, CodexJsonlEvent.cs, ExecutableAdmission.cs | identical | identical | 0 |

The environment-policy contract scores **100 % on Windows and 40.91 % on
Linux**. This converts the predecessor's *rehearsal-based* platform
unreachability claim into a **measured fact on identical source and identical
tests**. Conversely `WorkspaceAdmission`/`WorkspaceIdentity` are **worse** on
Windows, because the witnesses pin POSIX path semantics.

**Neither platform dominates: each leaves a different residual set.**

### Windows qualification status

| Item | Status |
|------|--------|
| Windows mutation executed and produced a hash-verified report | **yes â€” first time in this repository** |
| Windows governing DKR measured | **80.23 %** (one campaign, no reconciliation step) |
| Windows stability | **unknown** â€” single campaign |
| Step conclusion | **cancelled** at the six-hour runner limit, 5 h 58 m after the engine finished |
| Cause of the post-engine hang | **unverified â€” recorded as an open infrastructure defect** |
| Windows DKR claimed as a gate verdict | **no** |

## 7. Repeated campaign stability

| Campaign | Commit | K | S | Exec | TO | DKR |
|----------|--------|---|---|------|----|-----|
| F1 terminal | `11c17c0` | 638 | 233 | 871 | 30 | 73.25 % |
| CBQ1 | `2b90f60e` | 646 | 230 | 876 | 25 | 73.74 % |
| CDC1 Linux | `7e10a6b6` | 641 | 230 | 871 | 30 | **73.59 %** |
| **CDC1-WIN** | `7e10a6b6` | **706** | **174** | **880** | **21** | **80.23 %** |

**CBQ1 to CDC1-Linux transitions: 0 Survived-to-Killed, 0 Killed-to-Survived,
6 Killed-to-Timeout, 1 Timeout-to-Killed.** The only source change was one
test-side collection attribute, which cannot causally affect mutant outcomes.

**The entire -0.15 pp is timeout reclassification. It carries no behavioural
signal.** This remains the commission's central measurement finding: campaign
DKR deltas of this magnitude are noise, not improvement.

## 8. Kill attribution versus noise

| Source | Effect | Attribution |
|--------|--------|-------------|
| Predecessor batch 1 (retryability witnesses) | 3 contract-kills (L271, L677, L774) | **yes** â€” contract-verified |
| This commission batch 2 (malformed-line witnesses) | the targeted classification branch is killed; 3 of 4 witnesses detect the silenced contract | **yes** â€” contract-verified |
| Timeout reclassification CBQ1 to CDC1 | net -5 kills, -5 executed | **no â€” measurement noise** |
| Platform (Linux to Windows) | +65 kills, -56 survived | **real, measured, like-for-like** â€” but a **platform effect**, not a test-effectiveness gain |

The last row is the honest distinction this commission draws: the Linux-to-Windows
improvement is **not** evidence that the test suite improved. Nothing was
changed between those two campaigns.

## 9. Gate arithmetic

| Quantity | Linux | Windows |
|----------|-------|---------|
| Kills required at 90 % | 784 | 792 |
| Additional required | **143** | **86** |
| Survivors to convert | 230 | 174 |
| Required conversion | **62.2 %** | **49.4 %** |

The Windows requirement is materially easier. **But** the addressability budget
that would justify a forecast is now **less** reliable than before, not more: the
23-ConfigureAwait equivalence could not be reproduced and is partly refuted
(erratum E-5), so both budgets are uncertain in *opposite* directions on the two
platforms. **No DKR forecast is offered.**

## 10. Production and test changes

| Change | Justification |
|--------|---------------|
| `CodexWorkspaceTests` joins `CodexHostState` | process-wide CWD mutation raced parallel classes; root-caused and measured 12x2 |
| `TqRCdcCounterWitnessTests.cs` (4 tests) | malformed-line classification proved unpinned by rehearsal |
| production code | **none** |

`git diff 4637f4b..HEAD -- src` is **empty**. 280 to 284 tests; none removed,
renamed, disabled or skipped.

## 11. Seven-component qualification

| Component | Gate | DKR | Status |
|-----------|------|-----|--------|
| Pilandok.Execution | 85 | 100.00 % | **inherited â€” not freshly measured** |
| Pilandok.Execution.Abstractions | 85 | 100.00 % | **inherited** |
| Pilandok.Execution.Authorization | 90 | 90.27 % | **inherited** |
| Pilandok.Planning | 85 | 85.41 % | **inherited** |
| Pilandok.Planning.AI | 80 | 83.61 % | **inherited** |
| Pilandok.Planning.Durable | 80 | 56.92 % | **inherited failure â€” out of scope** |
| Pilandok.Execution.Codex | 90 | **73.59 % Linux / 80.23 % Windows** | **freshly measured (CDC1 pair)** |

Ordinary-test regression complete and green on both TFMs (284/284 codex,
solution exit 0). The mutation regression was **not performed**: an inherited
PASS is not a freshly established PASS and is not presented as one.

## 12. Independent review

**None performed.** This corrects the predecessor's reported completion â€” its
review is also outstanding (erratum E-3). D-CDC16 is the handoff package and
D-CDC17 records that the review did not run. **Independent assurance is
explicitly withheld.**

## 13. Remaining owner decisions

1. **A-1** â€” is `retryable: false` a guarantee or advisory metadata? Governs 12
   survivors (D-CDC09).
2. **A-2** â€” are the `WindowsRequired` variable names a contract? Now backed by
   measurement: 26 environment-policy survivors on Linux, 0 on Windows.
   Determines whether Windows mutation qualification is **mandatory** for the
   Codex gate.
3. **Which platform qualifies the Codex component?** With no aggregation rule
   and two measured DKRs for one commit, this is now an owner decision, not a
   technical one.
4. Whether to fund the determinism series to 30 runs per platform.
5. Whether to commission the independent review the mandate requires.
6. Whether to fund a Windows repeat campaign â€” one campaign cannot support any
   stability claim.

## 14. Outstanding risks and limitations

1. Determinism closure **statistically unproven** at 12 runs.
2. **13 K-6 mutants are compile-equivalent** and reduce the addressable budget.
3. **`MalformedLines` is not publicly observable** â€” architectural testability
   limitation.
4. **15 K-11 rows unresolved.**
5. **Timeout instability of 6 mutants** between two Linux campaigns.
6. **Windows figure is single-campaign, unreconciled, and its job was
   cancelled** after a five-hour unexplained hang.
7. **The 23-ConfigureAwait equivalence is unreproduced and partly refuted**
   (erratum E-5) â€” the addressability budget rests on an unverified claim.
8. **Full-suite mutation regression not performed.**
9. **No independent assurance.**

## 15. Recommended next commission

**PILANDOK-CODEX-SURVIVOR-TRIAGE-AND-WINDOWS-MUTATION-01**, scoped to:
(a) **settle the equivalence question** â€” per-mutant source analysis of the
populations the register labels equivalent, starting with the 42
ConfigureAwait-site mutants. This is the cheapest evidence that determines
whether 49.4 % Windows conversion is feasible;
(b) complete the K-6/K-11 triage;
(c) complete the 30-run-per-platform determinism series;
(d) establish a **reproducible, time-bounded** Windows campaign (fix or bypass
the post-engine hang) and get a repeat;
(e) obtain the independent review;
(f) then implement corrective batches 3â€“6, with the Windows path/identity
witnesses (batch 5, measured 17-kill opportunity) ahead of batch 6.

**Not recommended:** implementing batch 6 first. 13 of its targets are already
proven unkillable and its estimate would be false.

## 16. Preservation and operational compliance

- Predecessor `4637f4b` and all earlier refs preserved; `main` `9a628c9`
  unchanged; tag `v0.1.0-preview.7` deref `716ddd39` unchanged.
- **Canonical checkout** is the registered pilandok repository
  (`repositories.json` to `D:\temp\pilandok-pub01-clone`). No worktree, no
  convenience clone, no second checkout created; one worktree exists.
- No merge to `main`, no tag, no publication, no package packing.
- No historical evidence modified. Corrections are recorded as successor
  evidence only (`errata.md`, E-1..E-5).
- No duplicate campaign dispatch: live-run state was checked before every
  dispatch.
- No unrelated process terminated; no resource admission bypassed.
- Evidence completeness: no evidence file deleted; only additions.

## 17. Known defects in this commission's own evidence

Five defects in this commission's own earlier documents were found and
corrected rather than left to mislead a reviewer â€” wrong canonical checkout path
(E-1), imprecise contract label (E-2), the predecessor's unperformed review
claimed complete (E-3), a wrong test-count attribution (E-4), and an
over-precise claim about Windows cells never completing any mutation run (E-5's
companion in D-CDC10). All are in `errata.md` with the original wording
preserved in git history.

This commission also found and fixed **three bugs in its own analysis tooling**
before they reached a conclusion: a platform classifier that treated *skipped*
steps as platform-provisioning steps and mislabelled all 148 runs as Windows; a
mutant map keyed on a per-file id that is only unique within one file; and a
basename extractor that silently produced an empty source lookup for the
Linux report's forward-slash paths. Each was caught because the recomputed
figure was cross-checked against the engine's own reported score, which
reproduces exactly (80.69 % raw, 80.23 % governing).

## 18. Traceability

| Claim | Traces to |
|-------|-----------|
| Linux DKR 73.59 %, 641/871, TO=30/CE=243/IG=209 | `raw/security-codex-CDC1-run-50088923397/`, RECONCILE-OK |
| Windows DKR 80.23 %, 706/880, TO=21 | `raw/security-codex-CDC1-WIN-run-50097967154/`, SHA-256 `f9641e16...` verified against the campaign job log |
| Per-file platform split | computed from both reports; per-file sums reconcile to 1353 with `unknown=0` on both |
| Determinism 12x2 series | Phase B, commits `7e10a6b6`/`63111d0` and later |
| Batch-2 kill verification | D-CDC13, defect injection with SHA-256-verified restore |
| Windows platform history | classification of all 148 `mutation-ci.yml` runs by step conclusion |
| ConfigureAwait analysis | mutant-level recount of both reports against current source |

# D-TDS30 — Independent Terminal Review

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Method

A fresh-context subagent, with no authorship stake in the implementation or
the acceptance assessment, was launched as the independent terminal reviewer.
It operated read-only: no file modifications, no git writes, no workflow
dispatches, no build or test probes. Its inputs were the branch at
`622b7c31d777247f76ec9477b8887043a095d31c` and the sealed evidence tree, and its
instruction was to falsify twelve specific claims adversarially — including
re-deriving every mutation figure from the mirrored reports, re-diffing the
public API surface against `v0.1.0-preview.7`, and attempting to break the
acceptance matrix.

The review ran while the final hosted campaigns were still executing; the
reviewed package was therefore the in-progress candidate. Its findings are
recorded below with the commission's disposition.

## 2. Findings the reviewer confirmed

| Item | Verdict | Evidence |
|------|---------|----------|
| Predecessor admission | CONFIRMED | `ls-remote` returns exactly `622b7c3` for the branch, `ceddaf3` for the predecessor, `9a628c9` for main and `74274c92` for the tag, all matching locally; 797 `release/` manifest rows verified (25/25 sampled rows re-hashed, 0 mismatches) |
| Governance consistency | CONFIRMED | `component-quality-baseline.json` carries critical 90 / high 85 / medium 80 and Authorization = critical; seven predecessor documents do say High/85 %, so D-TDS03's finding is correct. No gate, tier or DKR definition changed |
| Codex variance | CONFIRMED exactly | Re-derived from the mirrored reports: R8 694/177 = 79.68, F1 641/228 = 73.76, F2 647/223 = 74.37 (5.92 pp); Q2 656/228 = 74.21, Q3 644/228 = 73.85, Q4 642/229 = 73.71 (0.50 pp) |
| No test excluded | CONFIRMED | `git diff --diff-filter=DR` empty; all `stryker.*.json` unchanged with `coverage-analysis: off`; `CodexHostState` is a `CollectionDefinition` plus six attributes |
| Production changes | CONFIRMED | `git diff ceddaf3..HEAD --stat -- src` = one file, `ZhinuPlanningExecutionHost.cs`, **+4 insertions / 2 deletions**. `NumberStyles.None` forbids signs, so the deleted guard was genuinely dead; the re-baseline **lowered** the score |
| Determinism changes | CONFIRMED | all 25 hunks read; no bound loosened (60 s → 8 s, 30 s → 5 s, 15 s → 8 s); platform-conditional unreadable-file mechanism and directory-typed links preserve every assertion in both branches |
| Negative controls | CONFIRMED | five behavioural anchors exist verbatim in HEAD; five injected defects are real semantic changes; all targeted witnesses exist; all `TestExit=1`; all hash-verified |
| ApiCompat 14/14 | CONFIRMED | all 14 `PublicAPI.{Shipped,Unshipped}.txt` byte-identical to `v0.1.0-preview.7`; 0 removals, 0 additions |
| Safety | CONFIRMED | `git worktree list` shows the canonical checkout only; `merge-base --is-ancestor HEAD main` exits 1; tag not in HEAD's history; `publish.yml.disabled` still disabled |
| Acceptance matrix | CONFIRMED | all seven rows recomputed from the mirrored reports; `objectiveMet: false`; both failures reported without softening |

## 3. Findings that refuted the commission's own narrative

### B1 (blocker) — "zero ConfigureAwait survivors in Codex" is false

An early commission note asserted the Codex component had **zero**
ConfigureAwait survivors and recorded the claim as "verified mechanically
against source lines" in D-TDS04, D-TDS18 and D-TDS31 (finding C-2). The
reviewer ran that mechanical check against the commission's own Q4 mirrored
report: **23 `ConfigureAwait(false)→true` boolean survivors of 229** (18 in
`CodexExecAdapter.cs`, 5 in `CodexProcess.cs`); F2 shows 21 of 223.

Disposition: **accepted**. The claim was produced by a defective path mapping in
the commission's classification script. D-TDS04, D-TDS16, D-TDS17, D-TDS18 and
D-TDS31 are corrected; the corrected figure is 23 of 229 in Q4, and the
predecessor's "~30 ConfigureAwait-equivalent" framing is reinstated as
approximately right. This matters materially: it moves ~25 mutants from "real
remediation work" into the equivalence class, which is exactly the arithmetic
the owner needs.

### B2 (blocker) — the DUR42 kill claim was false

D-TDS17 and D-TDS16 claimed one line-358 survivor was killed by the new
`TQR_DUR42` witness. The mirrored D2 report shows both line-358/360 survivors
still `Survived`; the reviewer's R4→D2 diff shows **0 newly killed survivors**,
and the commission's own D1→D2 diff (0 newly killed, 0 newly survived, 0
removed) confirms it. The net −1 survivor is entirely the deleted mutant.

Disposition: **accepted**. D-TDS17 and D-TDS16 are corrected: the `RunError`
fallback chain is an E2-equivalent pair (for a failed run the engine error is
always present, so both fallbacks behave identically) and the witness pins the
behaviour without shifting the score. D-TDS17's earlier draft also contradicted
itself by claiming all four removed mutants "were survivors before deletion";
three were Killed.

### M3 (major) — "every assertion token preserved" is not literally true

`TQR_ADP31` now accepts the classified failure code from either ordered path
(`code ∈ {pump-failed, no-thread}`), matches the summary with `Contain` instead
of equality, and makes the receipt-side assertions conditional on a receipt
existing.

Disposition: **accepted and disclosed**. D-TDS10 is corrected to say so
explicitly. The widening was forced by an observed hosted-runner scheduling
order in a commission-authored witness (recorded as flake F-10 in D-TDS07 and
finding C-7 in D-TDS31), it **adds** an assertion (the failed drain's child must
be killed), and it is a test-side contract clarification in a test this
commission wrote — but calling it "token-preserving" was wrong, and the
commission now says what actually changed.

### m1–m3 (minor)

D-TDS26's API line total (1 533 → 2 533); D-TDS14's ceiling arithmetic (61.9 % →
61.19 %), two E2 rows without a disposition and one section counting three rows
as two; `Invoke-NegativeControls-TDS.ps1`'s NC-T08 outcome semantics. All
corrected — the NC-T08 fix changes the harness to `INVARIANT-HELD` /
`VIOLATED` for the structural control and adds the pre-injection baseline exit
code plus the restored file hash to every behavioural control's JSON record.

## 4. Findings about the package rather than the engineering

| Item | Verdict | Disposition |
|------|---------|-------------|
| M1 — five referenced deliverables absent (D-TDS22/23/24/30/35) | accepted | now produced: D-TDS22 (Linux cell), D-TDS30 (this document), D-TDS24 (requalification); D-TQR23 (Windows cell) and D-TDS35 (evidence index and manifest extension) complete at closure |
| M2 — consumer-smoke package digests referenced but not present | accepted | the consumer smoke was re-executed from scratch at the commission head; `logs/consumer/consumer-smoke-tds.log` now carries pack/build/run transcripts with per-package SHA-256 digests and `logs/consumer/nupkg-digests.txt` |
| M4 — evidence not mirrored, manifest not extended, toolkit receipt empty | accepted | executed at closure by D-TDS35 with full re-hash verification |
| D-TDS18:56 marked Q4 "pending" though it was measured | accepted | corrected |
| D-TDS25:56 cited a "D-TDS35" that did not yet exist | accepted | now true; §5a records the review-time state |

## 5. The reviewer's overall verdict and the commission's answer

The reviewer's verdict was **"not release-candidate ready"**, on the grounds of
measurement *accuracy* in the sealed narrative (B1, B2), the missing
deliverables, the un-captured consumer artifact and the unfinished mirror — not
integrity. It found no score management: the dead-condition deletion moved the
score down, the population history is machine-readable, and no operator,
ignore-comment or population shrink exists outside the documented one.

The commission accepts that verdict for the reviewed snapshot. Every blocker and
major finding is closed by correction rather than by re-dispatch, and the
corrections are visible in the documents they amend. The remaining open items
are the two honestly-reported gate failures, which no amount of documentation
can close, and the Windows cross-platform cell, which is in flight.

**Terminal-review outcome: findings accepted and remediated; the commission
proceeds to closure at owner review, reporting 5/7 at gate with the Codex and
Durable shortfalls quantified, cause-classified and routed to the owner.
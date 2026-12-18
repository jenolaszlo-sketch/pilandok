# D12 — Consolidated Findings and Errata Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Severity scale follows the repository's existing convention
(`critical / high / medium / low`) as used in `release/*/D-*` findings.

---

## Evidence integrity

### F-01 — Windows provenance is asymmetric and weaker than Linux
**Severity: high.** The Windows campaign has no engine-issued `manifest.json`
(because `run-mutation.ps1` hung before its manifest block), no workflow
reconciliation and no baseline regression check. Linux has all three. The Windows
report is bound to its commit only by a commission-authored manifest and by the
artifact ZIP digest printed in the job log.
**Evidence:** D02 §4, D10 §2.
**Impact:** No Windows DKR may be used as a gate verdict.
**Corrective action:** re-run a Windows campaign after fixing the runner hang, and
require an engine-issued manifest.
**Closure criterion:** a Windows report exists with an engine manifest whose
`reports[].sha256` and `commit` bind the report, and the reconciliation step has
run to a strict pass.

### F-02 — The reconciliation step is not `if: always()`
**Severity: high.** `.github/workflows/mutation-ci.yml` — the
`Independent reconciliation` and `Quality baseline regression check` steps lack
`if: always()`, unlike the two upload steps. Any failing campaign publishes a
report no verifier checked.
**Evidence:** D10 §5.
**Impact:** a campaign can produce an unreconciled, gate-relevant number.
**Corrective action:** add `if: always()` to both steps.
**Closure criterion:** a deliberately failing campaign still runs reconciliation.

### F-03 — The runner hang mechanism
**Severity: high.** `mutation/run-mutation.ps1` `Invoke-Engine` uses
`Start-Process … -RedirectStandardOutput … -Wait`, which blocks on inherited
handles held by test-host grandchildren. Two Windows campaigns have now hung this
way (49152301586 and 50097967154).
**Evidence:** D10 §§2–4.
**Impact:** no Windows campaign can complete to reconciliation.
**Corrective action:** replace with `-PassThru` + bounded polling, or direct
invocation with a child-scope pipeline. Add `if: always()` and a step timeout.
**Closure criterion:** a Windows campaign completes and reaches reconciliation.

## Mutation infrastructure

### F-04 — Five hours of unexplained post-engine execution
**Severity: medium.** After the engine finished at 16:53:00Z the job produced no
log output for 5 h 20 m before cancellation. The proximate cause is identifiable;
the root cause (which descendant held the handle) is **not established**.
**Evidence:** D10 §4.
**Impact:** hangs will recur; every Windows campaign will burn its full budget.
**Corrective action:** add the five instrumentation items in D10 §6.
**Closure criterion:** a hang, if it recurs, produces a process-tree dump.

### F-05 — The `ConfigureAwait` equivalence classification is invalidated
**Severity: high.** The inherited class `E1-libconv-ConfigureAwait` (23) is a
**source-location** label, not a mutator class — the engine emits 27 mutator types
and none is ConfigureAwait. Of its 42 members, 14 are statement removals that
merely share a line with a `ConfigureAwait` call, and are killed on Linux. Of the
23 executed ConfigureAwait-argument mutants, **6 are killed on Windows**, refuting
"not legitimately killable". 17 remain open with no equivalence established.
**Evidence:** D09.
**Impact:** the addressable-budget arithmetic that excluded these from both the
predecessor's 196 and the predecessor-of-this-commission's 193 rested on a claim
that is now partly refuted.
**Corrective action:** reclassify at individual-mutant level; complete source
analysis to determine whether the 17 remaining are genuinely equivalent.
**Closure criterion:** a per-mutant register with a defensible equivalence
argument for each mutant retained as equivalent.

### F-06 — The environment-policy witness mirrors the production platform split
**Severity: high** (test-portability defect). The only witness for the
required-variable contract computes `OperatingSystem.IsWindows() ? WindowsRequired
: LinuxRequired`, reproducing the production split, so it cannot detect a defect
in the other platform's list. 21 name mutations survive on the platform whose
array is not selected.
**Evidence:** D08 §1.2 — source line read directly.
**Impact:** 21 platform-unreachable-on-one-platform survivors per platform.
**Corrective action:** assert both arrays unconditionally (the defect is
detectable — a rehearsal in the predecessor's own D-CDC10 §4 caught it).
**Closure criterion:** a witness that asserts `WindowsRequired` on Linux and vice
versa.

## Platform contract specification

### F-07 — The predecessor's cross-platform presentation was net-only
**Severity: medium.** D-CDC11 reported only net per-file kill deltas. The gross
movement is 91 gained and **26 lost**; 19 mutants killed on Linux survive on
Windows and 7 killed on Linux time out on Windows. Net-only presentation conceals
the unfavourable direction.
**Evidence:** D07 §§3–4.
**Impact:** a reader would conclude the platform effect was uniformly favourable.
**Corrective action:** report gross and net; already superseded by D07.
**Closure criterion:** discharged by this register.

### F-08 — "Only the OS differed" overstates comparability
**Severity: medium.** The pair is identical in source, config, toolchain, engine
and mutation inventory — but **not** in executed inventory (871 vs 880), runtime
semantics, runner image, or test execution (280 tests each, but partitioned and
order-dependent, with no per-test outcome evidence).
**Evidence:** D06 §4.
**Impact:** platform deltas cannot be cleanly separated from execution and timing
differences.
**Corrective action:** capture per-test outcomes; treat the pair as comparable but
not controlled.
**Closure criterion:** per-test outcome manifests on both platforms.

### F-09 — The Linux manifest's `sdk` field conflicts with the job log
**Severity: medium.** Manifest records `sdk: 11.0.101`; the job log records
`.NET Core SDK with version '10.0.405' is already installed` and never captures
`dotnet --version`. One of the two is wrong, and it is not determinable.
**Evidence:** D02 §5.
**Impact:** the toolchain record for the Linux campaign is unreliable.
**Corrective action:** capture `dotnet --version` in the log (D10 §6.5).
**Closure criterion:** SDK recorded from a recorded `dotnet --version` invocation.

## Survivor adjudication

### F-10 — Erratum E-3 mischaracterised the predecessor's disclosure
**Severity: high** (assurance integrity). The predecessor **honestly declared** its
review as not completed (D-CBQ35 Q32). The successor commission's errata E-3 and
D-CDC01 commit subject assert the predecessor claimed completion, "correcting" a
disclosure that was already accurate. The error is *unfavourable to the
predecessor's honesty*.
**Evidence:** D11 §4, quoting the primary source.
**Impact:** the assurance history of the Codex chain is misrecorded.
**Corrective action:** issue an explicit erratum superseding E-3 (this commission
does so in D15); do not rewrite the original.
**Closure criterion:** an errata exists stating the correct position with the
quotation.

## Behavioural test deficiencies

### F-11 — The determinism series was 12 runs, not the mandated 30
**Severity: medium.** The governing standard's default is ≥30 executions per
platform; the commission executed 12. Its own terminal report discloses this.
**Evidence:** D01 §5 D-01.
**Impact:** determinism closure is not statistically established (0/12 gives a
one-sided 95 % upper bound of ≈22 %).
**Corrective action:** complete a 30-run series per platform.
**Closure criterion:** 30 runs per platform recorded.

### F-12 — No per-test outcome evidence exists for either campaign
**Severity: medium.** Test *counts* match (280); test *execution* is not proven
equivalent — the suite is partitioned into collections whose ordering is
platform-dependent, and no per-test outcome data was captured.
**Evidence:** D06 §5.
**Impact:** contributes to F-08.
**Corrective action:** capture per-test outcome manifests.

## Historical governance and assurance

### F-13 — The Codex gate has never been independently reviewed
**Severity: high.** No independent review exists for either Codex commission.
Two *earlier* commissions in the same repository did have genuine fresh-context
subagent reviews (D-TQR19, D-TDS30), so the precedent existed and was not
followed.
**Evidence:** D11 §§2–3.
**Impact:** the Codex 90 % gate position rests on self-measurement alone.
**Corrective action:** commission the review (D14 attempts it).
**Closure criterion:** an independent reviewer's record exists with findings.

---

## Errata issued by this commission

| ID | Supersedes | Statement |
|----|-----------|-----------|
| IA-E1 | CDC errata E-3 and the D-CDC01 commit subject | The predecessor `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01` did **not** claim its independent closure review was complete. Its own question 32 declares the review commissioned-but-not-completed and names the gap explicitly. No correction to the predecessor was required. |
| IA-E2 | D-CDC20 §6 "no Windows cell has ever completed a mutation campaign" | Imprecise. The Windows run `50097967154` did complete the mutation phase and produce a complete report; what it failed to complete was post-processing. The commission's own D-CDC10 §6 corrected this and this register records it as the position of record. |
| IA-E3 | D-CBQ11's title "Independent Survivor-Population Reconciliation" | The document is a commission-authored reconciliation of survivor populations. Its title uses "Independent" as a technical qualifier for the reconciliation method, not as a claim of an independent reviewer. Recorded so that the title is not later mistaken for reviewer evidence. |
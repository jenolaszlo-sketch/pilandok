# D-TDS21 — Negative-Control Register and Execution Evidence

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Harness: `mutation/Invoke-NegativeControls-TDS.ps1`
Raw evidence: `logs/negative-controls/negative-controls-tds.json`

## 1. Method

Behavioural controls inject one deliberate defect into the production
source, execute the targeted witness (per-control baseline: the witness
must already be green), require the suite to **fail**, then restore the
file byte-for-byte and re-verify its SHA-256 — the tree cannot be left
mutated. Structural controls verify an invariant directly. Controls
NC-T06/NC-T07 are recorded from their live CI occurrences because their
target is a gate, not a code path.

## 2. Register

| Control | Target deficiency (defect injected) | Witness | Outcome | Hash verified |
|---------|--------------------------------------|---------|----------|---------------|
| NC-T01 | Deterministic process lifecycle: real child not killed on request | `TQR_REAL04_Kill_terminates_a_running_child_promptly` | **DETECTED** | yes |
| NC-T02 | Timeout contract: constructor no longer fails fast on an invalid run deadline / child environment | `TQR_ADP36_Adapter_ctor_fails_fast_on_invalid_run_bounds` | **DETECTED** | yes |
| NC-T03 | Process-result classification: usage-limit phrase only recognized from index 1 | `TQR_ADP30_Usage_limit_classification_is_position_independent` | **DETECTED** | yes |
| NC-T04 | Durable state transition: exhaustion flag dropped when the token bound fails the run | `TQR_LP50_Token_bound_is_inclusive_and_accumulates_across_revisions` | **DETECTED** | yes |
| NC-T05 | RunError identity: engine error dropped from the failed-evidence chain | `TQR_DUR42_Failed_evidence_names_the_engine_error_verbatim` | **DETECTED** | yes |
| NC-T06 | Mutation population accounting discrepancy | live gate evidence | **RECORDED** (structural; observed live in round 49519028741) | n/a |
| NC-T07 | Incomplete/inconsistent measurement evidence | CI witness job W1-W4 | **RECORDED** (structural) | n/a |
| NC-T08 | Reintroduced shared-state test instability (host-state class outside the deterministic partition) | static membership check | **INVARIANT-HELD** (structural; the invariant holds, so the control detects instability if it is ever reintroduced) | n/a |

**Classification (re-issued after the independent terminal review, finding m3).**
NC-T01..NC-T05 are **behavioural** controls: a deliberate defect is injected
into production source, the targeted witness must fail, and the file is
restored with its SHA-256 re-checked. NC-T06..NC-T08 are **structural**
controls: they verify an invariant or a gate directly, so their outcomes are
`RECORDED` (observed live) or `INVARIANT-HELD` / `VIOLATED` — never
`DETECTED`, which is reserved for behavioural controls. Reporting NC-T08 as
"DETECTED" was a labelling defect in the earlier record; it implied a defect
had been injected and caught when none had.

**Evidence record re-captured 2026-12-15T23:40:49Z** at commission head with
the corrected harness (`mutation/Invoke-NegativeControls-TDS.ps1`). Every
behavioural control now records its pre-injection baseline exit (0 — the
witness is green before the defect exists, so a later failure proves
detection) and its restored-file hash, and NC-T08 reports `INVARIANT-HELD`.
All five behavioural controls: baseline exit 0, defect exit 1, hash verified
true. All injected files were restored in-run and their SHA-256 re-checked.

### NC-T06 detail (population accounting)

The durable round 49519028741 failed the governed baseline-regression gate
with `FAIL: Pilandok.Planning.Durable: population drift 170 -> 166 (code or
config changed; re-baseline deliberately)`, `QUALITY-BASELINE-INVALID
failures=1`, exit 1 — the gate detected the deliberate dead-condition
removal and forced a documented re-baseline rather than silently accepting
the drift.

### NC-T07 detail (evidence completeness)

The `witnesses` job (W1 malformed report → exit 1; W2 foreign fingerprint →
exit 2; W4 missing component → exit 3) runs on every push and proves the
independent reconciler rejects incomplete or inconsistent measurement
evidence in strict mode.

## 3. Predecessor controls preserved and re-verified

- NC-01..NC-14 (Authorization component) continue to run green on every
  push; no Authorization production code was touched by this commission.
- NC-R01..NC-R07 (predecessor remediation controls) remain in
  `mutation/Invoke-NegativeControls-Remediation.ps1`; the commission's
  diff does not alter the files they target except
  `ZhinuPlanningExecutionHost.Increment` (NC-R06's file), which changed by
  the approved dead-condition deletion — the control's anchor was
  re-verified against the new file (the catalog `Append(record)` anchor is
  unaffected; `Increment` is not an NC-R target).

## 4. Non-retention attestation

Negative controls are harness-only: no control remains active in the
terminal production candidate (every injection is restored and
hash-verified within the same run; the harness writes no source changes).
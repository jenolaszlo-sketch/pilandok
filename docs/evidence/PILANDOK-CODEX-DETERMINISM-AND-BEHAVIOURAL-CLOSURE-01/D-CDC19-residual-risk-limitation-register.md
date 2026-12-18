# D-CDC19 â€” Residual Risk and Limitation Register

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Residual quality gaps

| # | Gap | Position |
|---|-----|----------|
| Q-1 | Codex below the critical 90 % gate | 73.59 % (641/871, CDC1); gap âˆ’16.41 pp; 143 kills required |
| Q-2 | K-6/K-11 not fully triaged | 48 + 33 survivors, of which 13 K-6 are proven compile-equivalent |
| Q-3 | Determinism series incomplete | 1 of 3 minimum campaigns for the frozen candidate |
| Q-4 | Windows mutation qualification | dispatched, outcome pending at document time |
| Q-5 | Baseline provenance refresh | deferred (D-CDC05 Â§5) |

## 2. Residual measurement risks

| # | Risk | Mitigation |
|---|------|------------|
| M-1 | Timeout reclassification â€” 6 mutants swung Killedâ†’Timeout between CBQ1 and CDC1 with zero tests changed | D-CDC05 Â§4; never counted as improvement |
| M-2 | Executed population varies 869â€“884 on near-identical source | recomputed per campaign; never assumed |
| M-3 | `coverage-analysis: off` conflates executed and unasserted survivors | recorded; K-6 triage is the remedy |
| M-4 | One campaign's ordinary-test gate passed but the mutation campaign was terminated by this commission's own double dispatch (predecessor, disclosed) | avoided here by checking for live runs before every dispatch |

## 3. Determinism qualification debt

The mandate's default is â‰¥30 executions of the affected witness per platform.
This commission ran **12** full-suite runs per platform-available locally.

| | Pre | Post |
|---|---|---|
| Full codex suite, 12 runs | 2 failures (16.7 %) | **0 failures** |

One-sided 95 % upper bound at 0/12 is â‰ˆ22 %, so **12 runs do not prove closure
below the observed rate**. This is recorded as an outstanding qualification debt,
not as a closed defect.

## 4. Assurance gaps

- **No independent closure review of this commission's work.** The predecessor's
  review remains outstanding, and this commission's own review has not run.
- D-CDC16 (reviewer handoff package) is prepared but D-CDC17 (findings) cannot
  exist without a review.

## 5. Platform limitation

Cross-platform mutation equivalence is **unestablished**. If owner decision A-2
resolves as interpretation 1, this becomes a **blocking** limitation rather
than a residual one.

## 6. CORRECTION â€” appended after the paired cross-platform measurement

Additional residual risks now on the record:

| # | Risk | Position |
|---|------|----------|
| R-6 | Windows DKR is **single-campaign, unreconciled and cancelled** | 80.23 % measured but the reconciliation step was skipped and no repeat exists; **not** a stability claim |
| R-7 | The Windows job **hung 5 h 58 m** after the engine finished | cause unverified; any future Windows campaign will hit the same six-hour limit unless this is fixed |
| R-8 | The addressability budget rests on an **unverified equivalence class** | the 23-ConfigureAwait claim is unreproduced and partly refuted; no forecast relies on it |
| R-9 | Which platform qualifies the component is **an owner decision** | no aggregation rule exists; one commit has two measured DKRs |
| R-10 | Three bugs were found and fixed in **this commission's own analysis tooling** before any figure was published | each was caught only because figures were cross-checked against the engine's own reported score, which reproduces exactly |

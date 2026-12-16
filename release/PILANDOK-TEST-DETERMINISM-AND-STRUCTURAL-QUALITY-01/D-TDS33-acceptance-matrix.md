# D-TDS33 — Machine-Readable Acceptance Matrix

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Machine-readable: `acceptance-matrix.json` (generated from the mirrored
`reconciliation.json` of the F1 Linux full campaign; regenerable by the
commission's tooling).

## 1. Authoritative measurement

The terminal candidate is measured by the **F1 Linux full campaign**, run
`49533562432`, workflow conclusion `success` at commit
`11c17c01ffbfde6c38e9dfa335bf8e29e26122c8`:

| Gate | Result |
|------|--------|
| Ordinary tests before mutation | success |
| Mutation campaign (full) | success |
| Independent reconciliation | success — `complete=true`, `missingComponents=0`, `unknownStatuses=0`, `manifestCommit == expectedCommit` |
| Quality baseline regression check | success — no population drift |

Tool `dotnet-stryker 5.2.0`, SDK `11.0.100`, `Ubuntu 26.04.1 LTS`, config
`mutation/stryker.full.json`. Mirrored to
`logs/mutation/rounds/full-F1-linux-run-49533562432/` (per-round manifest,
reconciliation and all seven reports).

The F1 Windows full campaign (run `49661890042`) is recorded in D-TQR23: the
ordinary-test gate passed, the mutation campaign was terminated after ~6 h
without a conclusion, and no Windows measurement exists. It is not re-dispatched
(re-dispatch is permitted for gate flakes, not for measurement that was never
produced), so the Linux cell is the single authoritative qualification.

Source and tests are byte-identical between the two dispatch points
(`git diff 11c17c0 622b7c3 -- src tests` is empty), so the two cells measure the
same program; the Windows cell is a cross-platform determinism sample, not a
different candidate.

## 2. Component acceptance at the terminal candidate

| Component | Tier | Gate | Executed | Killed | Survived | DKR | Margin | Verdict |
|-----------|------|------|----------|--------|----------|-----|--------|---------|
| Pilandok.Execution | high | 85 | 2 891 | 2 891 | 0 | 100.00 % | +15.00 pp | **PASS** |
| Pilandok.Execution.Abstractions | high | 85 | 1 744 | 1 744 | 0 | 100.00 % | +15.00 pp | **PASS** |
| Pilandok.Execution.Authorization | critical | 90 | 113 | 102 | 11 | 90.27 % | +0.27 pp | **PASS** |
| Pilandok.Planning | high | 85 | 1 097 | 937 | 160 | 85.41 % | +0.41 pp | **PASS** |
| Pilandok.Planning.AI | medium | 80 | 421 | 352 | 69 | 83.61 % | +3.61 pp | **PASS** |
| Pilandok.Planning.Durable | medium | 80 | 130 | 74 | 56 | 56.92 % | −23.08 pp | **FAIL** |
| Pilandok.Execution.Codex | critical | 90 | 871 | 638 | 233 | 73.25 % | −16.75 pp | **FAIL** |

## 3. Portfolio

- **5 of 7 components at their governing gates.** Two fail: Codex (critical) and
  Durable (medium).
- **Determinism established** for Execution.Codex. Comparable post-remediation
  samples on identical source: 74.21 % (Q2, 49512471135), 73.85 % (Q3,
  49516846796), 73.71 % (Q4, 49524318527) and the terminal full run 73.25 %
  (F1, 49533562432). At a fixed software state the spread is 0.50 pp
  (Q2/Q3/Q4); across the four software states it is 0.96 pp, the extra
  0.46 pp being the four mutants the intervening TQR_ADP31 rewrite moved
  (see D-TDS22 §5 for the comparability analysis). Pre-remediation spread:
  5.92 pp (79.68 / 74.37 / 73.76), root cause documented in
  D-TDS05/D-TDS06/D-TDS12.
- No component regressed below its predecessor measurement except the
  documented Planning.Durable population/DKR change explained per-mutant in
  D-TDS17 (170 → 166 population, 57.46 % → 56.92 %, caused by the approved
  dead-condition deletion and recorded in `populationHistory`).
- The Codex figure quoted here (73.25 %) is the terminal-candidate full-run
  value. It is lower than the Q2/Q3/Q4 single-component values; both readings
  are recorded in D-TDS18 so no reader has to choose the flattering one.

## 4. Pending at document time

- F1 Windows full campaign (run `49661890042`) — recorded in D-TQR23 as **not
  achieved**: the ordinary-test gate passed, the mutation campaign was
  terminated after ~6 h without a conclusion, and no Windows measurement
  exists. Not re-dispatched, per commission protocol.
- D-TDS22 (Linux cell), D-TQR23 (Windows cell), D-TDS24 (seven-component
  qualification), D-TDS30 (terminal review), D-TDS34 (owner-review report),
  D-TDS35 (evidence index and manifest extension) are produced at closure.

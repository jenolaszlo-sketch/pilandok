# D-TDS33 — Machine-Readable Acceptance Matrix

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Machine-readable: `acceptance-matrix.json` (generated from the mirrored
measurements; regenerable by the commission's tooling).

## 1. Component acceptance (at the terminal candidate)

| Component | Tier | Gate | Executed | Killed | Survived | DKR | Verdict | Measurement |
|-----------|------|------|----------|--------|----------|-----|---------|-------------|
| Pilandok.Execution | high | 85 | 2 888 | 2 888 | 0 | 100 % | **PASS** | baseline f3feb8e (unchanged) |
| Pilandok.Execution.Abstractions | high | 85 | 1 744 | 1 744 | 0 | 100 % | **PASS** | baseline f3feb8e (unchanged) |
| Pilandok.Execution.Authorization | critical | 90 | 113 | 102 | 11 | 90.27 % | **PASS** | baseline f3feb8e (unchanged) |
| Pilandok.Planning | high | 85 | 1 097 | 937 | 160 | 85.41 % | **PASS** | R7 49400609680 |
| Pilandok.Planning.AI | medium | 80 | 421 | 352 | 69 | 83.61 % | **PASS** | R6 49403649808 |
| Pilandok.Planning.Durable | medium | 80 | 130 | 74 | 56 | 56.92 % | **FAIL** | D2 49522911688 (population 166 after the approved dead-condition deletion) |
| Pilandok.Execution.Codex | critical | 90 | 871 | 642 | 229 | 73.71 % | **FAIL** | Q4 49524318527 (conservative; samples 74.21/73.85/73.71) |

## 2. Portfolio

- **5 of 7 components at their governing gates.** Two fail (Codex critical,
  Durable medium).
- Determinism: **established** for Execution.Codex (repeated-measurement
  spread 5.92 pp → 0.50 pp).
- No component regressed below its predecessor measurement except the
  documented durable population/DKR change explained per-mutant in D-TDS17.

## 3. Pending at document time

- F1 Linux full campaign (49533562432) and F1 Windows full campaign
  (49529174862) — recorded in D-TDS22/D-TDS23/D-TDS24 on completion.
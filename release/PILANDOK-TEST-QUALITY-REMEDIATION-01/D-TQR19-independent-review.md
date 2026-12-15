# D-TQR19 — Independent Review Record

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Reviewer: independent review subagent (read-only; git commands read-only; no
files modified; no campaigns dispatched).
Review frontier: `1623908` (the review saw HEAD move three times during its
work; findings are stated against `1623908`).

## 1. Review verdicts

| Task | Verdict |
|------|---------|
| 1. Evidence integrity (arithmetic, manifest digests, register row counts across 24 rounds) | **PASS** — 23/24 rounds exactly re-derived; 24/24 manifest commits match; 25/25 register row counts match |
| 2. Test quality (7 witness files read + assertion-profile sweep of 26 files / 374 `TQR_*` methods) | **PASS** — observable contracts pinned; negative/boundary cases pervasive; no private-state assertions |
| 3. Production change discipline | **PASS** — exactly two production files changed; the diff matches D-TQR05; `TQR_ADM12` would fail under the predecessor (independently confirmed by NC-R01 DETECTED); population-neutral (1353 = 1353) |
| 4. Governance (negative controls, restore hashes, no threshold/tier/claims) | **PASS** — 7/7 controls DETECTED; all 7 restored hashes re-verified against the live tree |
| 5. Gate math and honesty | **PASS with findings** — arithmetic re-derived; failures honestly reported |
| 6. Safety (main/tag/workflows/worktrees) | **PASS** — main is an ancestor; single worktree; tag untouched; only `mutation-ci.yml` changed; publish workflows disabled |
| 7. Disposition input | **ACCEPT WITH CONDITIONS** for owner review |

## 2. Findings and their disposition

| # | Finding | Severity | Disposition |
|---|---------|----------|-------------|
| F-1 | D-TQR06 and D-TQR18 advertised in commit subjects but absent from the tree | blocking (claim vs. evidence) | **Fixed** — both documents recreated and committed (`51111ad`) |
| F-2 | D-TQR10 mislabeled the Planning round: the gate-deciding 85.41 % row was absent and 929/168 was attached to the wrong run | blocking (authoritative log) | **Fixed** — R6-planning row added (run 49392505406 @ a275f2b4, 929/168, 84.69 %) and R7-planning row corrected (run 49400609680 @ 2a2651ce, 937/160, 85.41 %) |
| F-3 | D-TQR09's durable ceiling was circular (`E2 ≈ 32` was simply 57−25) and one E2 example was contradicted by the commission's own witnesses | blocking (ceiling derivation) | **Fixed** — full per-mutant classification produced (`survivors/register-R4-durable-...-classified.csv`: E1=25, E2=31, E3=1, killable=0) and the ceiling restated as (134−25−31−1)/134 = 57.46 %; the ForkPoint clarification added (the method is exercised; only its defensive fallbacks are unreachable) |
| F-4 | D-TQR12..D-TQR15 absent; F1 rows were placeholders | blocking (final qualification) | **Pending** — to be written from the F1 campaign cells (see D-TQR12/D-TQR15) |
| F-5 | D-TQR10 codex R7 delta recorded −24 survivors instead of −36 | non-blocking | **Fixed** |
| F-6 | Two orphaned empty registers and two empty round directories | non-blocking | **Fixed** — pruned |
| F-7 | Flake register under-reported five predecessor-era events | non-blocking | **Fixed** — §1a added |
| F-8 | One tautological assertion (`TQR_ID05` platform-OS check that cannot fail) | non-blocking | **Fixed** — replaced with the real identity contract (existing file resolves a token; missing file resolves null) |
| F-9 | D-TQR03 codex "executable population 867" vs implied 866 | non-blocking | **Not a defect** — 508 + 359 = 867; the baseline row is internally consistent. R8's executed population is 871 (coverage classification differs by 4 NoCoverage mutants between rounds); noted in D-TQR09 |
| F-10 | Full per-mutant itemization missing for the other three regressed components | non-blocking | Open item O-6 (D-TQR26) |

## 3. Independent confirmation carried into the closure record

- The reviewer independently re-derived every headline DKR used in this
  closure (79.68 %, 90.27 %, 100 %, 100 %, 85.41 %, 83.61 %, 57.46 %).
- The reviewer independently confirmed the production diff scope
  (two files), the NC restore-hash integrity (7/7), and the git safety
  invariants (no merge, single worktree, tag untouched, publish workflows
  disabled).
# D-TDS25 — Independent Mutation Reconciliation Report

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Method

Every campaign round was downloaded as a workflow artifact and reconciled
locally with `mutation/Verify-MutationResults.ps1 -LogDir <dir>
-ExpectedCommit <sha> -Strict` (pwsh 7). A round is accepted only at exit 0
with `RECONCILE-OK`, `unknown=0`, `missing=0`, and the manifest's recorded
commit equal to the intended source revision. The verifier's own witness
suite (W1-W5) runs on every push and independently proves the reconciler
rejects malformed reports, foreign fingerprints, missing components and
baseline drift.

## 2. Rounds reconciled under this commission

| Round | Run | Commit | Mode | Result | Verdict |
|-------|-----|--------|------|--------|---------|
| Q1 | 49501750872 | 91c7f8d7 | security-codex | K634/S236 = 72.87 % | RECONCILE-OK |
| Q2 | 49512471135 | 34c07624 | security-codex | K656/S228 = 74.21 % | RECONCILE-OK |
| Q3 | 49516846796 | e8286c6 | security-codex | K644/S228 = 73.85 % | RECONCILE-OK |
| Q4 | 49524318527 | 89e315b | security-codex | K642/S229 = 73.71 % | RECONCILE-OK |
| D1 | 49519028741 | e893e90 | project-planning-durable | K74/S56 = 56.92 % | RECONCILE-OK (baseline gate failed → deliberate re-baseline → D2) |
| D2 | 49522911688 | 97badd5 | project-planning-durable | K74/S56 = 56.92 % | RECONCILE-OK |
| F1-Linux | **49533562432** | 11c17c0 | full | **K6738/S529 = 92.72 %** | **RECONCILE-OK** (complete, 0 missing, 0 unknown) - D-TDS22 |
| F1-Windows | 49661890042 | 622b7c3 | full | **not achieved** (campaign terminated after ~6 h; no measurement) | **FAILED - infrastructure/time-budget loss** - D-TQR23 |
| F1-Linux (superseded) | 49529158559 | 96b002d | full | - | failed the ordinary-test gate on TQR_ADP31 (D-TDS07 F-10) |
| F1-Windows (superseded) | 49529174862 | 96b002d | full | - | cancelled after ~6 h in the mutation phase |

## 3. Arithmetic re-derivation (independent)

Each accepted round's DKR was re-derived from the mirrored
`mutation-report.json` mutant statuses:

- Q2: 656 / (656+228) = 74.21 % ✓
- Q3: 644 / (644+228) = 73.85 % ✓
- Q4: 642 / (642+229) = 73.71 % ✓
- D2: 74 / (74+56) = 56.92 % ✓
- Inherited: Planning R7 937/1 097 = 85.41 %; Planning.AI R6 352/421 =
  83.61 %; Codex F2 647/870 = 74.37 % (pre-remediation sample)

## 4. Population accounting

- Execution.Codex: 1 353 generated in every sample (CompileError 243,
  Ignored 209, Timeout 30-32) — population stable across the determinism
  remediation.
- Planning.Durable: 170 → 166 after the approved dead-condition deletion;
  the drift was detected by the governed baseline gate (NC-T06) and
  re-baselined deliberately with the reason, round and commit recorded in
  `quality/component-quality-baseline.json` (`populationHistory`).

## 5. Manifest and digest integrity

Mirrored per-round manifests record tool (`dotnet-stryker 5.2.0`), SDK, OS
and source revision; report files are retained with their SHA-256 digests
computed by the retention step.

## 5a. Status note (terminal review, finding M1)

**Status note (historical record, terminal-review finding M1 — now resolved).**
At the time the independent terminal review read this tree, the closure
deliverables had not yet been produced and the two final full campaigns were
still running; this document therefore recorded the per-round reconciliation
of the measured cells only. All are now produced and this note is retained as
the record of that intermediate state: D-TDS22 (Linux full campaign),
D-TQR23 (Windows cell), D-TDS24 (seven-component requalification), D-TDS30
(terminal review), D-TDS34 (owner review), D-TDS35 (evidence index) and
`closure-reconciliation-record.md` (governance and manifest state).

The authoritative qualification measurement is the F1 Linux full campaign
`49533562432` at `11c17c0`, reconciled RECONCILE-OK with 0 missing and
0 unknown components; its reconciliation appears in the table above. The F1
Windows cell (`49661890042` at `622b7c3`) passed its ordinary-test gate but
its mutation campaign was terminated without a conclusion and is recorded in
D-TQR23 as not established.
The evidence mirror to `D:\projects\pilandok\release` and the append-only
`INTEGRITY-MANIFEST.md` extension are executed by the closure deliverable
(D-TDS35) and are verified there by full re-hash.
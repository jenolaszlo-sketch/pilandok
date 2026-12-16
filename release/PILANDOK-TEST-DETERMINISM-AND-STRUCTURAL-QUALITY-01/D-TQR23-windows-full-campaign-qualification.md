# D-TQR23 — Hosted Windows Full-Campaign Qualification

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Cell

| Property | Value |
|----------|-------|
| Run | **49661890042** (workflow `mutation-ci.yml`, mode `full`, os `windows-latest`) |
| Branch / commit | `commission/pilandok-test-determinism-and-structural-quality-01` @ `622b7c31d777247f76ec9477b8887043a095d31c` |
| Window | started 2026-12-15T22:20:06Z, last update 2026-12-16T04:15:09Z (~6 h) |
| Conclusion | **failure** |
| Source identity | `git diff 11c17c0 622b7c3 -- src tests` is empty, so this cell measures the same program as the Linux cell |

## 2. What completed

| Step | Conclusion |
|------|------------|
| Set up job / checkout / setup .NET | success |
| Scratch dir (Windows) | success |
| **Ordinary tests before mutation** | **success** — the full suite, both TFMs, on `windows-latest` |
| Mutation campaign (full) | **no conclusion — the step was terminated** |
| Upload raw mutation reports | not reached |
| Upload engine scratch fallback | not reached |
| Independent reconciliation | not reached |
| Quality baseline regression check | not reached |

## 3. What this means, stated plainly

**There is no Windows mutation measurement.** The campaign step ran for roughly
six hours and was terminated without reporting a conclusion; the downstream
upload, reconciliation and gate steps therefore never ran, and the run produced
no measurement that could be verified. This is an **infrastructure and time-budget
loss**, not a result.

Per commission protocol a re-dispatch is permitted only for a *gate flake on a
test*, never as remediation for measurement that was never produced — and never
to manufacture a number. The Windows cell is therefore recorded as failed and
**not re-dispatched**. No figure in any other document of this commission is
derived from it.

## 4. What this does and does not invalidate

**Unaffected.** The authoritative qualification measurement is the Linux full
campaign `49533562432` (D-TDS22), which is complete, reconciled with zero
missing components and zero unknown statuses, and which ran on byte-identical
source. Codex requires ≥1 of the 7 components measured at a critical/90 gate on
a deterministic basis, and the determinism claim rests on four comparable
samples of which all four are Linux-hosted samples — so the Windows cell adds a
cross-platform *confidence* datum, not a required input. Nothing in D-TDS24's
verdict table and nothing in `acceptance-matrix.json` changes.

**Affected, and disclosed.** The commission's cross-platform determinism claim
was always the weaker half of its evidence, and it is now limited: the
post-remediation Codex samples are Q2 (74.21 %), Q3 (73.85 %), Q4 (73.71 %) and
F1 Linux (73.25 %) — **all Linux**. The hosted-Windows ordinary-test gate
passing (D-TDS07 F-10 and the PHYS04 repair, D-TDS19) shows the test suite runs
green on Windows, but no Windows *mutation* sample exists to bound
platform-dependent kill behaviour. Any residual platform variance between the
Windows and Linux engines is therefore **unbounded by measurement** and is
carried as residual risk R-4 in D-TDS32, now with its magnitude stated.

## 5. The predecessor's Windows history, for context

The predecessor's hosted-Windows cells failed their ordinary-test gate
repeatedly on real-process witnesses (D-TDS07 F-1..F-10), and one earlier
attempt in this commission (`49529174862`) reached ~6 h into the mutation phase
and was **cancelled** for the same reason this one failed. The Windows cell is
the one part of the campaign where the hosted runner's time budget has
repeatedly been insufficient for a full seven-component mutation sweep; the
Linux runner completes it in ~7 h. This is a workflow-configuration limit
(`timeout-minutes` / runner class), not a defect in the code under test.

## 6. Recommended owner disposition

Record the Windows cell as **not achieved** and accept the Linux cell as the
single authoritative qualification measurement, with the unbounded
platform-variance risk recorded in D-TDS32 R-4 and the owner decision in
D-TDS34. Closing it would require either a longer job timeout or a Windows
runner with a larger time budget — a tooling change, explicitly out of scope
for this commission.
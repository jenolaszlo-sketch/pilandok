# D-CDC10 â€” Windows Mutation Qualification Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Campaign dispatched

| Property | Value |
|----------|-------|
| Run | **50097967154** (`mutation-ci.yml`, mode `security-codex`, os `windows-latest`) |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Ordinary-test gate | **success** â€” 280 tests on `windows-latest`, both TFMs |
| Mutation campaign | **in progress** at document time |
| Reconciliation / baseline gate | not reached |

No duplicate dispatch was made (the process error recorded by the predecessor
was avoided by checking for live runs before dispatch).

## 2. Infrastructure qualification status

**Established so far:** the qualified Penghou harness and `dotnet-stryker 5.2.0`
toolchain **do** execute the registered Windows mutation campaign â€” the run
progressed past the ordinary-test gate and into the mutation phase, which the
predecessor's earlier Windows cells did not achieve.

**Not yet established:** whether the campaign **completes** within the runner
budget and reconciles. The predecessor's experience is that a full seven-component
Windows campaign exceeds the runner's time budget; a single-component campaign
may not.

## 3. Outcome

Recorded on completion in D-CDC11 (cross-platform reconciliation). Until then
this document records the Windows mutation outcome as **PENDING** and no figure
is asserted.

## 4. What Windows qualification would establish

Under owner decision A-2 (D-CDC09), 14 survivors on `WindowsRequired` literals
are unreachable on Linux. A Windows campaign would measure whether legitimate
behavioural witnesses can kill them â€” the predecessor already proved by rehearsal
that the equivalent mutation on the array the platform reads **is** detected by
three existing witnesses.

## 2A. Windows history â€” verified classification (added after the fact)

Section 2 above was written while the run was early in its mutation phase and
relied on a remembered predecessor observation. The full run history has since
been classified directly, and it **confirms** the narrative: every
`mutation-ci.yml` run was classified by its platform-provisioning step
(`Scratch dir (Linux)` / `Scratch dir (Windows)`). A *skipped* step reports
`status=completed` with `conclusion=skipped`, so classification used the step
**conclusion** â€” an earlier attempt at this classification used `status` and
mislabelled every run as Windows.

| Platform | Classifiable runs | Mutation phase |
|----------|-------------------|----------------|
| Linux | 58 | many `security-codex` campaigns completed successfully |
| Windows | 8 (7 before this commission) | **none ever completed** |
| Unclassified | 81 | never reached platform provisioning |

Of the 7 prior Windows cells:

| Run | Outcome | Mutation step |
|-----|---------|---------------|
| `49661890042` | failure | terminated with the step still `in_progress` |
| `49529174862` | cancelled | `cancelled` while running |
| `49152301586` | cancelled | `cancelled` while running |
| `49050538965` | cancelled | `cancelled` while running |
| `49437364530` | failure | skipped â€” failed before mutation |
| `49436120787` | failure | skipped â€” failed before mutation |
| `49420258868` | failure | skipped â€” failed before mutation |

**No Windows cell has completed a mutation campaign in this repository.** The
Linux side has completed `security-codex` campaigns many times, so the
Windows outcome is a platform-specific infrastructure limitation, not a
general one.

This is the substantive basis for treating Windows mutation qualification as a
material requirement: without it, the 14 `WindowsRequired` survivors cannot be
measured at all, and under owner decision A-2 that makes the Codex gate
**unprovable on Linux alone**.

## 3. OUTCOME â€” recorded 2026-12-18

### 3.1 What actually happened

| Property | Verified value |
|----------|----------------|
| Run | `50097967154` |
| Ordinary-test gate | **success** â€” 280 tests, both TFMs |
| Mutation phase | **entered at 16:15:50Z** |
| Engine completed | **16:53:00Z**, elapsed `00:37:09` |
| Engine result | Killed 706, Survived 174, Timeout 21, Errors 0 |
| Engine raw score | **80.69 %** (timeout counted as a kill) |
| Step conclusion | **cancelled** |
| Job conclusion | **cancelled** at `22:13:33Z` â€” the GitHub Actions **six-hour job limit** (`##[error]The operation was canceled.`) |
| Independent reconciliation step | **skipped** â€” never ran |
| Quality baseline regression step | **skipped** â€” never ran |

### 3.2 The five-hour gap, stated plainly

The mutation engine finished at **16:53:00Z**, but the step did not return. The
campaign job log contains **no output whatsoever between 16:15:49Z and
22:13:33Z** â€” five hours and fifty-eight minutes of silence, terminated by the
runner's job limit.

**This commission does not know why the step hung after the engine finished.**
The engine's own log and the hash-verified report prove the mutation run itself
completed; what occupied the remaining time is unverified and is recorded as an
open infrastructure defect, not explained away.

### 3.3 The Windows figure

| Quantity | Value |
|----------|-------|
| Total mutants | 1353 |
| CompileError | 243 |
| Ignored | 209 |
| Timeout | 21 |
| **Executed** (Killed + Survived) | **880** |
| Killed | 706 |
| Survived | 174 |
| **Governing DKR** (`K/(K+S)`) | **80.23 %** |
| Engine raw score (Timeout as kill) | 80.69 % |

Cross-check: the engine reported **80.69 %**; recomputing
`(706+21)/(706+174+21) = 727/901 = 80.69 %` reproduces it exactly, which
confirms the recount.

### 3.4 Evidence chain

| Artifact | Bytes | SHA-256 |
|----------|-------|---------|
| `mutation-campaign-scratch-50097967154` (contains the report) | 530365 | `f9641e168f48dec1c0ae3d66010bbc6c4ebae7cc8c1204f929127b8ffce4bae2` â€” **verified against the digest printed in the campaign job log** |
| `mutation-campaign-security-codex-50097967154` (engine logs + mirrored rounds) | 9506581 | recorded in `raw/.../manifest.json` |

The report was parsed **by this commission from the mirrored JSON**, not taken
from a workflow reconciliation, because the reconciliation step was skipped. The
parse reproduces the engine's own raw score exactly and the per-file sums
reconcile to 1353 mutants with `unknown=0`.

### 3.5 What is and is not established

**Established:**
- Windows mutation **executes and completes** â€” for the first time in this
  repository's history, with a hash-verified report.
- The inventory is identical to Linux (1353 mutants, 243 CE, 209 IG).
- The per-file platform split is measured (D-CDC11 Â§3).
- The Codex 90 % gate is **not met on Windows either** (80.23 % < 90 %).

**Not established:**
- **One campaign only.** No repeat, so no stability estimate.
- **No independent reconciliation** â€” the step was skipped.
- **No Windows baseline-regression check.**
- The cause of the post-engine hang.

**Therefore no Windows qualification is claimed and no Windows DKR is used as a
gate verdict.** The 80.23 % is a **measured observation from a single,
hash-verified campaign whose normal reconciliation never ran.**

### 3.6 The prior claim, corrected

Â§2 above states that no Windows cell has ever completed a mutation campaign.
That is imprecise in this run's case: this cell **completed the mutation run**
and produced a report; what it failed to complete was the *post-processing*
(reconciliation and regression), because the job hit the six-hour limit. The
accurate statement is:

> **No Windows cell has ever completed the full qualification pipeline
> (mutation + reconciliation + regression). This one completed the mutation
> phase for the first time.**

Recorded as erratum E-5.

# D01 — Baseline Admission Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. Authoritative identity

| Property | Verified value | Method |
|----------|----------------|--------|
| Canonical checkout | `D:\temp\pilandok-pub01-clone` | registered `id: pilandok` in `workstation-toolkit/state/governance/repositories.json` |
| Approved remote | `https://github.com/jenolaszlo-sketch/pilandok.git` | `git remote get-url origin` |
| Commission branch | `commission/pilandok-codex-independent-assurance-01` | created from the reported terminal revision |
| Branch HEAD | `a32cd730e7ded35940f577aaf75520bb8ba01dfc` | `git rev-parse HEAD` |
| Local vs remote (predecessor branch) | **equal** | `git ls-remote` |
| Working tree at admission | **clean** | `git status --porcelain` = 0 |
| Worktrees | **1** (this checkout) | `git worktree list` |
| `main` | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` | unchanged |
| Tag `v0.1.0-preview.7` | deref `716ddd39e71df4becacf9ae7ccb0198a917fdac0` | unchanged |

**Handover statement confirmed.** The reported terminal revision `a32cd73` and the
reported campaign candidate `7e10a6b6` are both real objects in this repository.

## 2. Mutation candidate provenance

| Property | Value |
|----------|-------|
| Campaign candidate commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Position | ancestry: `4637f4b` (predecessor terminal) ← `7e10a6b6` ← `63111d0` ← `d5eb3e1` ← `7522dbd` ← `e0cb765` ← `b0c3387` ← `a32cd73` |
| `7e10a6b6` is an ancestor of the commission branch HEAD | verified |
| Production source at `7e10a6b6` vs `4637f4b` | **no difference** (`git diff --stat -- src` empty) |

Both campaigns therefore ran against byte-identical production source. This is a
precondition for any cross-platform comparison and it holds.

## 3. Governing qualification policy

Read from the repository, not from any commission narrative:

| Property | Value |
|----------|-------|
| Primary metric | `definitiveKillRatio` = `killed / (killed + survived)` |
| Framework score | `(killed + timeout) / (killed + timeout + survived)` |
| Consequence tiers | critical **90**, high 85, medium 80 |
| `Pilandok.Execution.Codex` tier | **critical** |
| **Codex gate** | **90 % of the executed denominator** |
| Engine | `dotnet-stryker` **5.2.0**, runner `mtp`, target `net10.0` |
| Codex stryker config | `mutation/stryker.security-codex.json`, `mutate: **/*.cs`, `mutation-level: Standard`, `concurrency: 4`, `coverage-analysis: off`, `thresholds high 90 / low 85 / break 85` |

Two consequences confirmed:

1. **The 90 % gate is applicable as stated** and is applied to
   `killed / (killed + survived)`, not to the engine's raw score.
2. **Timeout is excluded from the governing denominator.** The engine's own
   reported score (74.47 % Linux / 80.69 % Windows) is *not* the gate metric.

## 4. Evidence locations

| Commission | Path | Contents |
|------------|------|----------|
| `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01` | `release/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01/` | D-CBQ01/03/10/11/15/28/34/35, `survivors/codex-survivor-classified.txt` (233 rows), `behavioural-contract-matrix.json`, CBQ1 raw run |
| `PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01` | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/` | D-CDC01..D-CDC20, `errata.md` E1..E5, `terminal-qualification.json` |
| …raw Linux | `raw/security-codex-CDC1-run-50088923397/` | engine manifest + report + reconciliation |
| …raw Windows | `raw/security-codex-CDC1-WIN-run-50097967154/` | report + logs + **commission-authored** manifest (see D02 §4) |
| …historical rounds | `release/*/logs/mutation/rounds/` | 13 earlier component campaigns |

## 5. Discrepancies found at admission

| # | Discrepancy | Detail |
|---|-------------|--------|
| D-01 | **The reported "30 runs" default was 12** | Determinism series ran 12 times, not the mandated 30. Recorded in D-CDC03/D-CDC19, but the handover did not state it. |
| D-02 | **Windows provenance lacks the engine-format manifest** | `run-mutation.ps1` never reached its manifest block on Windows, so the Windows evidence carries a commission-authored manifest instead of an engine-issued one. Linux has the engine manifest. Asymmetric provenance. |
| D-03 | **The Linux manifest's `sdk` field conflicts with the job log** | Manifest records `sdk: 11.0.101`; the campaign job log records `.NET Core SDK with version '10.0.405' is already installed` and no `dotnet --version` output is captured. Unresolved. |
| D-04 | **Runner images differ between the paired campaigns** | Linux `20261214.36.1`, Windows `20261213.340.1` (Windows Server 2025). Expected under a platform comparison, but it means the pair is not environment-identical. |
| D-05 | **No independent review artifact exists in either commission** | See D11. |

## 6. Admission verdict

The repository state is admissible for an assurance review. The campaign
candidate is genuine, the production source is identical across both campaigns,
and the governing policy is unambiguous. Five discrepancies are recorded and
carried into the finding register (D12).
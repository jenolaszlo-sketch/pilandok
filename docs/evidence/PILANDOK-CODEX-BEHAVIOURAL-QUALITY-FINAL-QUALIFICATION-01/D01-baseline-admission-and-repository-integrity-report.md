# D01 — Baseline Admission and Repository Integrity Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

## 1. Admitted predecessor

| Property | Value |
|----------|-------|
| Predecessor commission | `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01` |
| Predecessor branch | `commission/pilandok-codex-behavioural-quality-corrective-closure-01` |
| Predecessor terminal revision | `a3edfca8361d115bfa2c6dc6f2537f85b48c26d4` |
| Predecessor disposition | **C — Assurance withheld** |
| Independent assurance predecessor | `7e69c53fe1520f7a788b62fa21a160edefff9dda` (PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01) |
| Reported canonical main | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` |
| Reported published release | `v0.1.0-preview.7` (`716ddd39e71df4becacf9ae7ccb0198a917fdac0`) |

## 2. This commission

| Property | Value |
|----------|-------|
| Commission | `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01` |
| Branch | `commission/pilandok-codex-behavioural-quality-final-qualification-01` |
| Created from | `a3edfca8361d115bfa2c6dc6f2537f85b48c26d4` (corrective closure terminal) |
| Campaign candidate | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` (same as all predecessors) |

## 3. Repository integrity verification

| Check | Result |
|-------|--------|
| Canonical checkout | `D:\temp\pilandok-pub01-clone` (registered `id: pilandok`) |
| Approved remote | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Current branch | `commission/pilandok-codex-behavioural-quality-final-qualification-01` |
| Branch HEAD | `a3edfca8361d115bfa2c6dc6f2537f85b48c26d4` |
| Local vs remote (predecessor branch) | **equal** (`git ls-remote` verified) |
| Working tree | **clean** (`git status --porcelain` = 0) |
| Worktrees | **1** (the registered canonical checkout) |
| `main` | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` (unchanged) |
| Tag `v0.1.0-preview.7` | `716ddd39e71df4becacf9ae7ccb0198a917fdac0` (unchanged) |
| `src` diff vs predecessor terminal | **empty** (`git diff --stat -- src` empty) |
| `src` diff vs `7e10a6b6` | **empty** (production source unchanged) |
| `src` diff vs `4637f4b` | **empty** |
| `tests` diff vs predecessor | **empty** (no test changes yet in this commission) |
| Ancestry check | `7e10a6b6` is ancestor of `a3edfca8` ✓ |

## 4. Campaign candidate integrity

| Property | Value |
|----------|-------|
| Campaign candidate commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Verified in repository | **yes** (`git cat-file -t` succeeds) |
| Production source at candidate | identical to predecessor terminal |
| Predecessor campaign runs | Linux: `50088923397` (CDC1), Windows: `50097967154` |
| Linux run status | completed, RECONCILE-OK |
| Windows run status | completed, **cancelled at 6h limit** (engine completed, reconciliation skipped) |

## 5. Admitted baseline figures (from predecessor D18)

| Metric | Linux | Windows |
|--------|-------|---------|
| Total mutants | 1353 | 1353 |
| Killed | 641 | 706 |
| Survived | 230 | 174 |
| Timeout | 30 | 21 |
| Ignored | 209 | 209 |
| CompileError | 243 | 243 |
| Executed | 871 | 880 |
| **Governing DKR** | **73.59 %** | **80.23 %** |
| Gate deficit at 90 % | 143 | 86 |
| Gate met | **No** | **No** |

*Both campaigns at commit `7e10a6b6`, same 284-test suite, same 1353-mutant inventory.*

## 6. Predecessor findings admitted (F-01..F-13)

| ID | Title | Status | Category |
|----|-------|--------|----------|
| F-01 | Windows provenance asymmetric/weaker than Linux | **OPEN** | Evidence integrity |
| F-02 | Reconciliation step not `if: always()` | **CLOSED** | Evidence integrity |
| F-03 | Runner hang mechanism (`Start-Process -Wait`) | **OPEN** | Mutation infrastructure |
| F-04 | Five hours unexplained post-engine execution | **OPEN** | Mutation infrastructure |
| F-05 | `ConfigureAwait` equivalence classification invalidated | **PARTIAL** | Survivor adjudication |
| F-06 | Environment-policy witness mirrors production platform split | **CLOSED** | Behavioural test deficiencies |
| F-07 | Cross-platform presentation was net-only | **CLOSED** | Platform contract specification |
| F-08 | "Only the OS differed" overstates comparability | **CLOSED** | Platform contract specification |
| F-09 | Linux manifest `sdk` field conflicts with job log | **CLOSED** | Platform contract specification |
| F-10 | Erratum E-3 mischaracterised predecessor's disclosure | **CLOSED** | Survivor adjudication |
| F-11 | Determinism series was 12 runs, not 30 | **OPEN** | Behavioural test deficiencies |
| F-12 | No per-test outcome evidence | **CLOSED** | Behavioural test deficiencies |
| F-13 | Codex gate has never been independently reviewed | **OPEN** | Historical governance |

## 7. Governing qualification policy (unchanged)

| Property | Value |
|----------|-------|
| Primary metric | `definitiveKillRatio` = `killed / (killed + survived)` |
| Framework score | `(killed + timeout) / (killed + timeout + survived)` |
| Consequence tiers | critical **90**, high 85, medium 80 |
| `Pilandok.Execution.Codex` tier | **critical** |
| **Codex gate** | **90 % of the executed denominator** |
| Engine | `dotnet-stryker` **5.2.0**, runner `mtp`, target `net10.0` |
| Codex stryker config | `mutation/stryker.security-codex.json`, `mutate: **/*.cs`, `mutation-level: Standard`, `concurrency: 4`, `coverage-analysis: off`, `thresholds high 90 / low 85 / break 85` |

## 8. Admission verdict

The repository state is **admitted** for final qualification. The predecessor's evidence is complete and verified. The campaign candidate `7e10a6b6` is genuine and the production source is byte-identical across all campaigns. All 13 predecessor findings are admitted for final closure.

## 9. Evidence locations

| Content | Path |
|---------|------|
| Predecessor corrective closure (D01–D18) | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01/` |
| Independent assurance (D01–D15) | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/` |
| Raw Linux campaign (CDC1) | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-run-50088923397/` |
| Raw Windows campaign | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-WIN-run-50097967154/` |
| Qualified tools | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` |
| This commission's evidence | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01/` |
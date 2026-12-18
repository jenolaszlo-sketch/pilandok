# D01 — Baseline Admission and Repository Integrity Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

## 1. Admitted predecessor

| Property | Value |
|----------|-------|
| Predecessor commission | `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01` |
| Predecessor branch | `commission/pilandok-codex-independent-assurance-01` |
| Predecessor terminal revision | `7e69c53fe1520f7a788b62fa21a160edefff9dda` |
| Predecessor disposition | **C — Assurance withheld** |
| Predecessor campaign candidate | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Predecessor deliverables | D01–D15 (all present and verified) |

## 2. This commission

| Property | Value |
|----------|-------|
| Commission | `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01` |
| Branch | `commission/pilandok-codex-behavioural-quality-corrective-closure-01` |
| Created from | `7e69c53fe1520f7a788b62fa21a160edefff9dda` (predecessor terminal) |
| Campaign candidate | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` (same as predecessor) |

## 3. Repository integrity verification

| Check | Result |
|-------|--------|
| Canonical checkout | `D:\temp\pilandok-pub01-clone` (registered `id: pilandok`) |
| Approved remote | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Current branch | `commission/pilandok-codex-behavioural-quality-corrective-closure-01` |
| Branch HEAD | `7e69c53fe1520f7a788b62fa21a160edefff9dda` |
| Local vs remote (predecessor branch) | **equal** (`git ls-remote` verified) |
| Working tree | **clean** (`git status --porcelain` = 0) |
| Worktrees | **1** (the registered canonical checkout) |
| `main` | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` (unchanged) |
| Tag `v0.1.0-preview.7` | `716ddd39e71df4becacf9ae7ccb0198a917fdac0` (unchanged) |
| `src` diff vs predecessor | **empty** (`git diff --stat -- src` empty) |
| `src` diff vs `7e10a6b6` | **empty** (production source unchanged) |
| `src` diff vs `4637f4b` | **empty** |
| `tests` diff vs predecessor | **empty** (no test changes yet) |
| Ancestry check | `7e10a6b6` is ancestor of `7e69c53` ✓ |

## 4. Campaign candidate integrity

| Property | Value |
|----------|-------|
| Campaign candidate commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Verified in repository | **yes** (`git cat-file -t` succeeds) |
| Production source at candidate | identical to predecessor terminal |
| Predecessor campaign runs | Linux: `50088923397` (CDC1), Windows: `50097967154` |
| Linux run status | completed, RECONCILE-OK |
| Windows run status | completed, **cancelled at 6h limit** (engine completed, reconciliation skipped) |

## 5. Admitted baseline figures (from predecessor D05/D15)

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

These figures were independently reconciled by the predecessor (D05) and are admitted as the baseline for this commission.

## 6. Predecessor findings admitted (F-01..F-13)

| ID | Title | Severity | Category |
|----|-------|----------|----------|
| F-01 | Windows provenance is asymmetric and weaker than Linux | high | Evidence integrity |
| F-02 | The reconciliation step is not `if: always()` | high | Evidence integrity |
| F-03 | The runner hang mechanism (`Start-Process -Wait`) | high | Mutation infrastructure |
| F-04 | Five hours of unexplained post-engine execution | medium | Mutation infrastructure |
| F-05 | `ConfigureAwait` equivalence classification invalidated | high | Survivor adjudication |
| F-06 | Environment-policy witness mirrors production platform split | high | Behavioural test deficiencies |
| F-07 | Cross-platform presentation was net-only | medium | Platform contract specification |
| F-08 | "Only the OS differed" overstates comparability | medium | Platform contract specification |
| F-09 | Linux manifest `sdk` field conflicts with job log | medium | Platform contract specification |
| F-10 | Erratum E-3 mischaracterised predecessor's disclosure | high | Survivor adjudication |
| F-11 | Determinism series was 12 runs, not 30 | medium | Behavioural test deficiencies |
| F-12 | No per-test outcome evidence | medium | Behavioural test deficiencies |
| F-13 | Codex gate has never been independently reviewed | high | Historical governance |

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

The repository state is **admitted** for corrective remediation. The predecessor's evidence is complete and verified. The campaign candidate `7e10a6b6` is genuine and the production source is byte-identical across both campaigns. All 13 predecessor findings are admitted for corrective closure.

## 9. Evidence locations

| Content | Path |
|---------|------|
| Predecessor evidence (D01–D15) | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/` |
| Raw Linux campaign | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-run-50088923397/` |
| Raw Windows campaign | `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-WIN-run-50097967154/` |
| Qualified tools | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` |
| This commission's evidence | `docs/evidence/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01/` |
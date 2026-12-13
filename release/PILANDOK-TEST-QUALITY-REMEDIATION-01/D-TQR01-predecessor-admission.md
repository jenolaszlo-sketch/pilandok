# D-TQR01 - Predecessor admission and reconciliation (Phase A)

**Commission:** PILANDOK-TEST-QUALITY-REMEDIATION-01 · **Date:** 2026-12-13 (UTC)

## 1. Predecessor state admitted

| Item | Value | Verified how |
|---|---|---|
| Predecessor commission | PILANDOK-TEST-QUALITY-01, terminal disposition **C** | `D-TQ29-terminal-disposition.md`, `D-TQ30-final-report.md` in `release/PILANDOK-TEST-QUALITY-01/` |
| Sealed branch | `commission/pilandok-test-quality-01` | `git ls-remote origin` = `2f4bc721a3f2e5b82ab78cda04c4b4e38015dc00` (matches local HEAD at admission) |
| Canonical main | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` | `git ls-remote origin main` |
| Published tag | `v0.1.0-preview.7` = `74274c92...` (peels to `716ddd3`) | `git ls-remote origin refs/tags/v0.1.0-preview.7` |
| Evidence mirror | `D:\projects\pilandok\release\PILANDOK-TEST-QUALITY-01` (154 files) | INTEGRITY-MANIFEST.md verify line: checked=572 mismatches=0 INTEGRITY-VERIFY-OK |
| Successor branch | `commission/pilandok-test-quality-remediation-01` @ `2f4bc72` (created from the sealed predecessor, pushed, ls-remote verified) | single successor branch; no worktree, no clone, no history rewrite |

Independent re-verification performed at admission (not taken on trust):

- `quality/component-quality-baseline.json` re-validated by `mutation/Test-QualityBaseline.ps1` (exit 0 expected; arithmetic, tier thresholds and status all recomputed from raw counts).
- Baseline campaign reconciliation files re-read from `release/PILANDOK-TEST-QUALITY-01/logs/mutation/baseline/<mode>/reconciliation.json`; population sums re-added (9 385 total; CompileError sum 598) and match D-TQ11.
- Authorization remediation series (4 runs at identical 162-mutant population, final 90.27 % DKR) re-read from `logs/mutation/remediation/security-authorization/`; `git diff 9a628c9..2f4bc72 -- src` confirmed **empty** (test-only remediation).
- Survivor registers present for all five below-threshold components + authorization (`survivors/register-*.csv`), counts match baseline (codex 359, planning 614, planning-ai 259, planning-durable 94, authorization 11).
- Toolkit: run registered (`state/PILANDOK-TEST-QUALITY-REMEDIATION-01.json`), preflight **allowed=true** (D: 143.6 GB free, C: 33.9 GB; RAM advisory noted - local Stryker remains infeasible, campaigns stay on hosted CI; no threshold reclassified).

## 2. What this commission inherits as authoritative

- Component identities, tiers and thresholds: `quality/component-quality-baseline.json` (critical ≥ 90, high ≥ 85, medium ≥ 80; DKR = killed/(killed+survived); framework score reported alongside).
- Measurement/evidence machinery: Stryker 5.2.0 (pinned, SHA-256 recorded), 8 configs, `mutation/run-mutation.ps1`, `mutation/Verify-MutationResults.ps1` (exit 0/1/2/3), `mutation/Test-QualityBaseline.ps1`, `mutation/Invoke-NegativeControls.ps1`, `.github/workflows/mutation-ci.yml` tiers.
- The Authorization remediation methodology as the reference implementation (26 contract witnesses + 14 executable negative controls, 4 measured rounds, zero production changes).

## 3. Governance compliance at admission

- Single canonical checkout `D:\temp\pilandok-pub01-clone`; run workspace `D:\temp\PILANDOK-TEST-QUALITY-REMEDIATION-01` (registered temporary paths only).
- No worktrees, no parallel clones, no overlapping commissions, no destructive git operations, no force-push.
- No merge to main, no NuGet publication, no release, no publication-workflow activation; `publish.yml.disabled` untouched.
- Penghou repository untouched; the reconciliation contract (manifest + native reports + reconciliation.json) remains the admission interface.

## Verdict

Predecessor admission: **COMPLETE**. The successor starts from the exact sealed commit `2f4bc72`; all claims relied upon were re-verified against primary artifacts.

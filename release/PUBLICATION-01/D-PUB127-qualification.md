# D-PUB127 — Full qualification of frozen source vs IDENTITY-01 baseline (Phase E step E5)

**Date:** 2026-12-11 (UTC) · Source: `main` @ `947a2d4` · Baseline: sealed IDENTITY-01 qualification @ `50c0300` (D-ID1xx)

| Check | Baseline (IDENTITY-01, `50c0300`) | Frozen main (`947a2d4`) | Result |
|---|---|---|---|
| Build (slnx, Release) | 0 warnings / 0 errors | **0 warnings / 0 errors**, exit 0 | MATCH |
| Tests | 1,341 passed / 0 failed / 0 skipped | **1,341 / 0 / 0** (467×2 Execution, 134×2 Codex, 29×2 Authorization, 55+20+6 Planning/AI/Durable per TFM runs) | MATCH |
| Public API diff (pack vs sealed IDENTITY-01 pack, net10.0, MetadataLoadContext dump) | 3,572 lines | **3,572 lines, diff = 0** | MATCH (API-equivalent) |
| Identity checker (285 files scanned) | 0 residuals, 0 old-identity dirs, PASS | **285 / 0 / 0, RESULT: PASS, exit 0** | MATCH |
| Identity tokens preserved | `qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context` | present unchanged (contract strings; checker KEEP-class) | MATCH |
| Hosted CI | 4 runs success on identity branch | main runs 48784268337 (`4970c39`) + **48868403262 (`947a2d4`) success**; PR-head run 48790507278 success | PASS |

Test detail (log `phaseE-test.log`): per-assembly lines `Failed: 0, Passed: 467/134/29/55/20/6 per TFM`; aggregate **failed=0 passed=1341 skipped=0**.

## Verdict
E5 PASS — frozen main is build/test/API/identity-equivalent to the qualified IDENTITY-01 candidate; Phases C–D introduced zero functional change.

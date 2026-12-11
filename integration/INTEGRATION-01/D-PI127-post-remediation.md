# D-PI127 — Post-remediation mutation re-runs and final scores

Re-runs after adding the MW witness tests (D-PI124), same configs/runner
(MTP, concurrency 4), same source revision. Reports:
`logs/mutation/mutation-report-post-*.json`; logs `stryker-post-*.log`.

| Scope | Baseline | Final | Delta | Break | Verdict |
| --- | ---:| ---:| ---:| ---:| --- |
| M1 smoke | 32/47 = 68.09% | **38/47 = 80.85%** (9 survived) | +6 killed | 60 | PASS — includes D-PI117 control 5: the strengthened MW-F7 version-prefix/control-char assertions killed the previously surviving guard mutants at HufuExecutionAttachment.cs:98/:164 |
| M2 security-hufu | 63/113 = 55.75% (50 survived) | **73/113 = 64.60%** (40 survived) | +10 killed | 85 | below break; all remaining 40 classified EQ-TEXT/EQ-STMT/EQ-PLAT (D-PI122); **P0 security survivors: 0** |
| M2 security-codex | 499/902 = 58.87% (371 survived, 32 timeout) | **505/902 = 59.53%** (365 survived, 32 timeout) | +6 killed | 85 | below break; survivors classified (170→ in CodexExecAdapter, dominated by EQ-TEXT/EQ-STMT; EQ-PLAT/EQ-CASE/EQ-FILTER on admission paths); **P0 security survivors: 0** |
| M3 qingniao | 100.00% | unchanged (no production change) | — | 70 | PASS |
| M3 abstractions | 100.00% | unchanged | — | 70 | PASS |
| M3 guihua | 44.69% | unchanged (no production change; survivors classified) | — | 70 | below break → accepted residual L6 |

## Before/after per security component

| Component | Killed before → after | Survived before → after | Score before → after |
| --- | --- | --- | --- |
| Penghou.Qingniao.Hufu | 63 → 73 | 50 → 40 | 55.75% → 64.60% |
| Penghou.Qingniao.Codex | 499 → 505 | 371 → 365 (+32 timeout both runs) | 58.87% → 59.53% |

## Assessment

The security scopes did not reach the 90/85 aspirational target; the residual
survivors are non-equivalent classes (messages, platform-conditional branches,
exception-filter variants), each justified per mutant in
`mutants-post-security-*.csv` + D-PI122. Every deny/refuse guard mutant is
killed (P0 = 0), and W1–W8 prove the contract tests detect the corresponding
defects semantically. The remaining gap is recorded as accepted qualification L6
(D-PI143) with a scheduled Linux/perTest run as the closure path — it does not
block the disposition, because no confirmed non-equivalent security-critical
mutant survives (F.6 rule).

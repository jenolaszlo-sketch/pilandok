# D-PI108 — Pre-mutation functional and coverage baseline (integration branch)

Executed at `1ce8d29` (code identical to SECURITY-02 head `be6f1a8`/`d6f6f16`)
before any mutation-testing change, per GP-01 and B.3.

## Ordinary suite (`dotnet test Pilandok.slnx -c Release`)

Log: `integ-full-solution.log` (scratch `D:\temp\pilandok-sec02\logs\`).

| Suite | net8.0 | net10.0 |
| --- | ---:| ---:|
| Penghou.Qingniao.Codex.Tests | 127 passed | 127 passed |
| Penghou.Qingniao.Tests | 467 passed | 467 passed |
| Penghou.Qingniao.Hufu.Tests | 22 passed | 22 passed |
| Penghou.Guihua.Tests | — | 55 passed |
| Penghou.Guihua.Baize.Tests | — | 20 passed |
| Penghou.Guihua.Zhinu.Tests | — | 6 passed |

**Total 1,313 executions, 0 failed, 0 skipped** — identical to the accepted
SECURITY-02 comparison values; no unexplained difference. `test-exit=0`.

## Coverage gates (7/7 scopes pass, thresholds unchanged from CI)

| Scope | Line | Branch | Method | Threshold (line,branch) | Result |
| --- | ---:| ---:| ---:| --- | --- |
| guihua-core | 84.02% | 72.84% | 94.33% | 70,70 | pass |
| guihua-baize | 76.64% | 55.33% | 85.23% | 50 | pass |
| guihua-zhinu | 87% | 47.67% | 86.95% | 45 | pass |
| abstractions | 91.17% | 75.82% | 91.44% | 70 | pass |
| runtime | 83.73% | 70.06% | 88.57% | 65,65 | pass |
| codex | 89.53% | 81.06% | 97.64% | 70,70 | pass |
| hufu | 86.24% | 72.22% | 100% | 70,70 | pass |

`coverage-runs-failed=0`. Codex/Hufu values match the sealed SECURITY-02
baseline (89.53/81.06 and 86.24/72.22).

## Comparison with SECURITY-02 accepted values

| Measure | SECURITY-02 | INTEGRATION-01 baseline | Δ |
| --- | ---:| ---:| --- |
| Test executions | 1,313 | 1,313 | 0 |
| Failed / skipped | 0 / 0 | 0 / 0 | 0 |
| Coverage scopes passing | 7 | 7 | 0 |
| Packages | 7 | 7 | 0 |
| Consumer checks | 13 | re-executed at Phase H (D-PI138) | — |

No differences requiring explanation.

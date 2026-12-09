# MUTATION_REPORT — PILANDOK-INTEGRATION-01 (receipt artifact, workstation policy ANDIRIT-MCP-PROD-01-R1)

Tool: Stryker.NET 5.2.0 (pinned `.config/dotnet-tools.json`), MTP test runner,
concurrency 4, Windows 11, .NET 10 SDK. Full per-mutant registers:
`../logs/mutation/mutants-<scope>.csv`. Policy targets: new code ≥60%,
commission targets: security scopes 90 high / 85 break, general 80/70.

## Baseline (pre-remediation) → final (post-remediation MW witnesses)

| Scope | Tested | Killed | Survived | Timeout | Score baseline | Score final | Target break | Met |
| --- | ---:| ---:| ---:| ---:| ---:| ---:| ---:| --- |
| M1 smoke (Hufu attachment) | 47 | 32 → 38 | 15 → 9 | 0 | 68.09% | **80.85%** | 60 | yes |
| M2 security-hufu | 113 | 63 → 73 | 50 → 40 | 0 | 55.75% | **64.60%** | 85 | **no — classified residual, see below** |
| M2 security-codex | 902 | 499 → pending | 371 → pending | 32 | 58.87% | pending | 85 | pending |
| M3 project-qingniao | 2,892 | 2,892 | 0 | 0 | **100.00%** | 100.00% | 70 | yes |
| M3 project-abstractions | 1,744 | 1,744 | 0 | 0 | **100.00%** | 100.00% | 70 | yes |
| M3 project-guihua | 1,098 | 485 | 615 | 12 | 44.69% | 44.69% (no production change; classified) | 70 | **no — accepted residual L6** |

## Interpretation (GP-04/GP-06 — no metric manipulation)

- Scores are killed/(killed+survived+timeout+runtimeError); timeouts count as
  not-killed. Exit code 2 below break was treated as fail-closed evidence, not
  hidden.
- The 100% scopes mean every generated mutant in scope was detected — not that
  the code is defect-free.
- Security-scope survivors after remediation are classified per mutant
  (D-PI122): EQ-PLAT (Linux-only branches, not executable on the Windows
  runner), EQ-CASE, EQ-FILTER, EQ-TEXT, EQ-STMT. **Confirmed non-equivalent
  security-critical (P0) survivors: 0** — all deny/refuse guard mutants were
  killed by ordinary tests or by MW-F2/MW-F4/MW-F7 witnesses.
- Remediation added tests only; no production code changed in Phase F.
- VsTest runner under xUnit v3 produced 0 kills (mutant activation not
  propagated); all valid runs use MTP (D-PI114/D-PI117). NaN-score runs are
  invalid evidence.
- M4 full-repository campaign and M5 incremental: NOT EXECUTED in this bounded
  session (D-PI118/D-PI143 L1); draft workflow prepared but never activated.

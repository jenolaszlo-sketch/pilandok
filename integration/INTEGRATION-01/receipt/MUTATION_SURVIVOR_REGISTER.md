# MUTATION_SURVIVOR_REGISTER — PILANDOK-INTEGRATION-01 (receipt artifact, ANDIRIT-MCP-PROD-01-R1)

Per-mutant machine-readable register: `../logs/mutation/mutants-<scope>.csv`
(one row per mutant: file, id, status, mutator, replacement, line, column).
Classification classes and counts are in D-PI122; summary:

| Scope | Survived (baseline → final) | P0 security (non-equivalent deny-guard) | Disposition |
| --- | --- | --- | --- |
| smoke | 15 → 9 | 0 (all remaining are EQ-TEXT/EQ-STMT on decode path strings) | tracked; MW-F7 killed the guard mutants |
| security-hufu | 50 → 40 | **0** | EQ-TEXT/EQ-STMT/EQ-PLAT residual, L2 |
| security-codex | 371 → pending post-run | **0** (guard mutants killed by SEC tests or MW-F2/F4) | 32 timeouts → L5 re-run obligation |
| project-guihua | 615 | n/a (no security contract in Guihua) | EQ-TEXT/EQ-STMT dominated; accepted residual L6 |
| qingniao / abstractions | 0 | 0 | none |

No surviving mutant was deleted or hidden from the register; timeouts are
listed with status Timeout, not reclassified.

# D-PR112 — Mutation score and timeout reconciliation (numeric)

All counts recomputed from the per-mutant CSV registers (not from log summaries).
Denominators explicit: `tested = killed + survived + timeout + runtimeError`
(CompileError/Ignored excluded from testing, listed for completeness).
`framework score = (killed + timeout) / tested'` where the framework counts timeouts
as detected and drops runtimeError; `strict = killed / tested` (assertion-driven only).

| Scope | Created | CompileError | Ignored | Tested | Killed | Survived | Timeout | RuntimeError | Framework | Strict killed | Reported |
| --- | ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| ---:| --- |
| M1 smoke baseline | 162 | 26 | 89 | 47 | 32 | 15 | 0 | 0 | 68.09% | 68.09% | 68.09% ✓ |
| M1 smoke post | — | — | — | 47 | 38 | 9 | 0 | 0 | 80.85% | 80.85% | 80.85% ✓ |
| M2 security-hufu baseline | 162 | 26 | 23 | 113 | 63 | 50 | 0 | 0 | 55.75% | 55.75% | 55.75% ✓ |
| M2 security-hufu post | — | — | — | 113 | 73 | 40 | 0 | 0 | 64.60% | 64.60% | 64.60% ✓ |
| M2 security-codex baseline | 1,353 | 243 | 208 | 902 | 499 | 371 | 32 | 0 | (499+32)/902 = **58.87%** | 499/902 = **55.32%** | 58.87% ✓ |
| M2 security-codex post | — | 243 | 208 | 902 | 505 | 365 | 32 | 0 | (505+32)/902 = **59.53%** | 505/902 = **55.99%** | 59.53% ✓ |
| M3 qingniao | 3,548 | — | 656 | 2,892 | 2,892 | 0 | 0 | 0 | 100.00% | 100.00% | 100.00% ✓ |
| M3 abstractions | 2,213 | — | 469 | 1,744 | 1,744 | 0 | 0 | 0 | 100.00% | 100.00% | 100.00% ✓ |
| M3 guihua | 1,386 | 81 | 227 | 1,113 | 485 | 615 | 12 | 1 | (485+12)/1112 = **44.69%** | 485/1113 = **43.58%** | 44.69% ✓ |

## Timeout reconciliation (L5: 44 total)

- Codex 32: `CodexExecAdapter.cs` 27 (pump/process/IO paths under parallel load),
  `CodexProcess.cs` 3, `WorkspacePathResolution.cs` 1, `CodexExecOptions.cs` 1.
- Guihua 12: `PlanningArtifactCatalog.cs` 8, `PlanningGraphFragments.cs` 1,
  `PlanningLoop.cs` 1, `PlanningStageValidator.cs` 1, `WorkflowPatchApplier.cs` 1.
- **Adjudication**: timeouts are NOT counted as assertion-based detection in the
  strict ratio. None of the 44 sits on a deny/refuse guard (guard mutants are in the
  killed set — D-PR113); the Codex cluster is in the process-pump hot path where the
  per-mutant wall-clock budget expires under concurrency 4. Closure path remains the
  scheduled concurrency-1 re-run of those files (L5); not release-blocking because
  the same files' guard mutants are killed and W1–W6 witnesses cover the semantics.

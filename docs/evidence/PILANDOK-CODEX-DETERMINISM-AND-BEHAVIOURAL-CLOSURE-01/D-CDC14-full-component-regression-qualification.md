# D-CDC14 â€” Full-Component Regression Qualification

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Ordinary-test regression (complete)

Full solution suite at `63111d0`, both TFMs:

| Assembly | net8.0 | net10.0 |
|----------|--------|---------|
| Pilandok.Execution.Tests | 467 | 467 |
| Pilandok.Execution.Codex.Tests | **284** | **284** |
| Pilandok.Execution.Authorization.Tests | 55 | 55 |
| Pilandok.Planning.Tests | â€” | 227 |
| Pilandok.Planning.AI.Tests | â€” | 152 |
| Pilandok.Planning.Durable.Tests | â€” | 53 |

Solution exit 0. Codex population 280 â†’ 284 (+4 batch-2 witnesses); no test
removed, renamed, disabled or skipped.

## 2. Mutation regression (not performed)

The seven-component full campaign was **not** re-run. This commission's
measurements are Codex-only.

## 3. Inherited results â€” explicitly not freshly established PASSes

| Component | Gate | DKR | Status |
|-----------|------|-----|--------|
| Pilandok.Execution | 85 | 100.00 % | **inherited** |
| Pilandok.Execution.Abstractions | 85 | 100.00 % | **inherited** |
| Pilandok.Execution.Authorization | 90 | 90.27 % | **inherited** |
| Pilandok.Planning | 85 | 85.41 % | **inherited** |
| Pilandok.Planning.AI | 80 | 83.61 % | **inherited** |
| Pilandok.Planning.Durable | 80 | 56.92 % | **inherited â€” known failure** |
| Pilandok.Execution.Codex | 90 | 73.59 % | **freshly measured** (CDC1, `7e10a6b6`) |

An inherited PASS is not a freshly established PASS and is not presented as one.

## 4. Public API and compatibility

`git diff v0.1.0-preview.7 HEAD -- '*PublicAPI*'` is **empty**: 14 files, 0
removals, 0 additions. The ApiCompat basis from the predecessor's D-CDC15 holds.

## 5. Preservation verification

| Check | Result |
|-------|--------|
| `src` diff vs predecessor | **empty** â€” no production change |
| Tests deleted/renamed | **none** |
| Stryker configs | unchanged |
| W5 gate script | unchanged |
| `quality/` diff | empty (the amendment was the predecessor's) |
| No merge to main | `merge-base --is-ancestor HEAD main` exits 1 |
| Tag `v0.1.0-preview.7` | deref `716ddd39`, unchanged |
| Worktrees | 1 (canonical checkout) |

## 6. Verdict

Ordinary-test regression: **complete and green**. Mutation regression: **not
performed**. Durable: **inherited failure, out of scope**.

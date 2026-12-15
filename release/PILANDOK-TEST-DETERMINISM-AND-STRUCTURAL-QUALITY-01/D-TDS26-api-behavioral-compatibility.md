# D-TDS26 — API and Behavioral Compatibility Report

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Baselines: published `v0.1.0-preview.7` and the admitted predecessor
candidate `ceddaf3`.

## 1. Public API compatibility

Machine check: every `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`
entry at the tag vs the commission head (14 files, 7 packages).

| Package | Shipped lines | Unshipped lines | Removals | Additions |
|---------|--------------|-----------------|----------|-----------|
| Pilandok.Execution | 84 | 278 | 0 | 0 |
| Pilandok.Execution.Abstractions | 714 | 64 | 0 | 0 |
| Pilandok.Execution.Authorization | 0 | 14 | 0 | 0 |
| Pilandok.Execution.Codex | 0 | 213 | 0 | 0 |
| Pilandok.Planning | 0 | 860 | 0 | 0 |
| Pilandok.Planning.AI | 0 | 300 | 0 | 0 |
| Pilandok.Planning.Durable | 0 | 6 | 0 | 0 |

**Result: 14/14 identical (2 533 API lines), 0 removals, 0 additions —
`APICOMPAT-TDS=PASS`.** Raw data: `logs/apicompat/apicompat-tds.json`.

## 2. Production diff vs the tag

`git diff v0.1.0-preview.7..HEAD -- src` shows exactly two files:

1. `src/Pilandok.Execution.Codex/ExecutableAdmission.cs` (predecessor
   commission's launch-time schema verification fix — internal type).
2. `src/Pilandok.Planning.Durable/ZhinuPlanningExecutionHost.cs` (this
   commission's dead-condition deletion in `Increment` — internal behavior).

Both are internal; no public API, package dependency, or consumer-visible
signature changed.

## 3. Behavioral compatibility

| Area | Evidence |
|------|----------|
| Execution and planning contracts | full solution suite green on net8.0 + net10.0 (exit 0), including the predecessor's 1 220 contract witnesses |
| Authorization boundaries | Authorization suite green; no production change; DKR preserved at 90.27 % (baseline) |
| Durable persistence and recovery | recovery/version/increment witnesses (TQR_DUR20-24) green; the deleted condition is provably dead (`NumberStyles.None` forbids signs), so increment behavior is unchanged for every reachable input |
| Cancellation/exception semantics | codex cancel/deadline witnesses green; only test-side timing bounds changed |
| Diagnostic behavior | message/format witnesses unchanged; `TQR_DUR42` newly pins the engine-error identity |
| Windows/Linux behavior | cross-platform unreadable-file mechanism and directory-typed symlink chains verified on the developer Windows host and on hosted Linux; the Windows full-mutation cell is in qualification (D-TDS22) |
| Downstream package consumers | isolated consumer smoke green against packages packed from this head (D-TDS27) |

## 4. Verdicts against the acceptance criteria

- Public API additions/removals: **none** (as required — any would need an
  explicit owner decision).
- Behavioral compatibility: **preserved**; no contract regressed.
- Internal abstractions: one dead condition removed under the independent
  review's approval; no restructuring that adds complexity.
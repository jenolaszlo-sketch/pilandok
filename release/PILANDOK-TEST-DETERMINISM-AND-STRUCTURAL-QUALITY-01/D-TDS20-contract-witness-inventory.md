# D-TDS20 — Contract Witness Inventory and Coverage Ledger

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Inventory by component (inherited + this commission)

| Component | Inherited witnesses | This commission | Total (net10.0) |
|-----------|--------------------|-----------------|------------------|
| Execution | 467 | 0 | 467 |
| Execution.Codex | 269 | 8 (phase-F batch 9) + determinism partition | 277 |
| Execution.Authorization | 55 | 0 | 55 |
| Planning | 221 | 0 | 221 |
| Planning.AI | 152 | 0 | 152 |
| Planning.Durable | 48 | 5 (batch 5) | 53 |
| **Solution total** | | | 1 225 |

Both target frameworks run in CI (net8.0 + net10.0); the codex and durable
projects are multi-targeted and green on both.

## 2. Phase-F batch 9 (Execution.Codex, commit 34c07624)

| Witness | Coverage area |
|---------|---------------|
| TQR_ADP35 ctor null options | construction guards |
| TQR_ADP36 ctor fail-fast run bounds | timeout/deadline contract at construction |
| TQR_ADP37 operation guards + precancelled resume | argument preservation; cancellation |
| TQR_ADP38 schema launch classification | admission/rejection semantics, exact reason |
| TQR_ADP39 executable launch classification | admission/rejection semantics, exact reason |
| TQR_ADP40 no-thread messages (2 cases) | process-result interpretation |
| TQR_ADP41 terminal counters | diagnostics counters |

## 3. Planning.Durable batch 5 (commit e893e90)

| Witness | Coverage area |
|---------|---------------|
| TQR_DUR41 non-loop-managed version guards (4 cases) | durable state-transition guards |
| TQR_DUR42 engine error identity in failed evidence | durable evidence contract |

The version-`0` boundary was investigated and documented as unreachable
through the public surface (the host always registers "1" first and
`RegisterAsync` requires an existing run) — the reason the dead sign guard
was deleted rather than defended with a test.

## 4. Coverage-ledger rules (attestation)

- No witness asserts a private implementation detail; every assertion is on
  a public/internal contract surface (reason tokens, exact messages,
  parameter names, counters, state transitions, orderings, boundary
  inclusivity).
- No meaningful integration coverage was replaced by mocks: the real
  sqlite engine (durable), the real filesystem catalog (planning), the real
  child processes (codex) and the real Penghou compiler/admission chain are
  retained; mocks are confined to the model-facing boundaries.
- No aggregate result is substituted for an individual contract.
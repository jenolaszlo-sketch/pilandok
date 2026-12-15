# D-TDS28 — Architectural Complexity and Maintainability Assessment

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Net complexity added by this commission

| Change | Complexity effect |
|--------|-------------------|
| `TestCollections.cs` (one xUnit collection definition + six attributes) | test-only; removes a nondeterminism class rather than adding indirection |
| Bounded real-process children (8 s/5 s) | strictly less resource usage than the previous 30-60 s leases |
| Cross-platform unreadable-file mechanism | one platform branch, replacing a mechanism that silently did not work on Unix |
| Directory-typed symlink chain | correct reparse-point type; no new abstraction |
| Immediate CWD restore | one line; shrinks a global-state window |
| Phase-F batch 9 witnesses (8 tests) | test-only |
| Durable dead-condition deletion | **net reduction** (one dead branch removed) |
| Re-baseline record (`populationHistory`) | one auditable field |

**No production abstraction, framework, dependency, or indirection was
added.** The independent review explicitly rejected the three proposed
production restructurings as test-serving (D-TDS08/D-TDS10).

## 2. Maintainability

- The determinism partition is self-documenting (`CodexHostState` carries
  its rationale in the collection definition) and guarded by a negative
  control (NC-T08) so a future host-state class cannot silently rejoin the
  parallel partition.
- The re-baseline is auditable in the same file the gate reads; the
  population history names the reason, the round and the commit.
- The phase-F witnesses follow the established witness-file pattern and
  assert contract surfaces, so they survive refactoring.

## 3. Residual complexity risks

- The real-process partition remains the suite's slowest and most
  environment-sensitive part; its bounds are now explicit and bounded.
- If a future `repeat` construct reaches the durable host's DSL support,
  the retained `Flatten` branch becomes live (it is currently unreachable
  and documented as such, D-TDS14/D-TDS16).
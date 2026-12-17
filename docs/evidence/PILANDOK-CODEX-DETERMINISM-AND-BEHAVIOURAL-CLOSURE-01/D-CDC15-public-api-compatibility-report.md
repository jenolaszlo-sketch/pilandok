# D-CDC15 — Public API and Compatibility Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Method

```
git diff v0.1.0-preview.7 HEAD -- '*PublicAPI*'
git diff 4637f4bce6e8e0a7cca24f5244d054536279e282 HEAD -- src
```

The first establishes that the shipped public surface is byte-identical from the
published tag to the terminal candidate. The second establishes that this
commission changed **no production code at all**, which makes the first
guarantee trivially necessary rather than merely observed.

## 2. Results

| Check | Result |
|-------|--------|
| `PublicAPI*` diff, tag `v0.1.0-preview.7` → HEAD | **empty** (14 files, 0 removals, 0 additions) |
| `src/` diff, `4637f4b` → HEAD | **empty** |
| Tag `v0.1.0-preview.7` | derefs `716ddd39e71df4becacf9ae7ccb0198a917fdac0`, unchanged |
| NuGet package feed | not touched; nothing published |

## 3. Files changed by this commission in full

| Path | Kind |
|------|------|
| `tests/Pilandok.Execution.Codex.Tests/CodexWorkspaceTests.cs` | **modified** — one `[Collection("CodexHostState")]` attribute |
| `tests/Pilandok.Execution.Codex.Tests/TqRCdcCounterWitnessTests.cs` | **added** — four behavioural witnesses |
| `docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/**` | evidence only |

Nothing else. No consumer package, no sample, no example, no integration host,
no workflow, no stryker configuration, no gate script.

## 4. Compatibility conclusion

- **Binary and source compatibility preserved.** The public surface is unchanged
  from the published package, so no consumer can observe a breaking change from
  this branch.
- **Behaviour compatibility preserved by construction**, because no production
  file was modified.
- **Test-only compatibility:** the codex test population grew 280 → 284.
  No test was deleted, renamed, disabled, skipped or `[Fact(Skip=…)]`-ed.
- **Contract semantics:** no contract was reinterpreted. The two open
  ambiguities A-1 and A-2 are recorded in D-CDC09 and remain **owner
  decisions**; this commission did not choose an interpretation to manufacture
  kills.

## 5. Explicitly not claimed

- No ApiCompat tool run was **freshly executed** this commission; the evidence
  used is the `git diff` above plus the predecessor's mirrored apicompat logs at
  `release/PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01/logs/apicompat`.
- No new package version was built, packed or published.
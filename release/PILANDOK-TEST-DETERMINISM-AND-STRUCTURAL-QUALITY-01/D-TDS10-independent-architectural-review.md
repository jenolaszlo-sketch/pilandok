# D-TDS10 — Independent Pre-Implementation Architectural Review

Commission: PIPILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Reviewer: fresh-context subagent, read-only (no file modifications, no git
writes, no workflow dispatches). Inputs: branch source at the review
frontier, the mirrored Stryker report for Planning.Durable, the classified
survivor register, the full test suite, and live probes against the real
assemblies.

## 1. Method

The reviewer (1) re-derived the register integrity against the raw report,
(2) adjudicated each of the 57 durable survivors independently rather than
trusting the recorded class, (3) probed live behavior (engine error shapes,
compiler capability manifests, fork-point branch execution), and (4)
assessed the Codex boundaries for both separation quality and any warranted
production restructuring.

## 2. Verdicts (verbatim substance of the review)

### Planning.Durable
- **E1 (25 ConfigureAwait) — upheld.** Equivalence is context-relative:
  correct for this host's synchronization profile; removing the arguments
  is rejected as measurement gaming with a real deadlock cost.
- **E2/E3 — 55 of 57 upheld; 1 dead-code deletion approved; 1 reclassified
  as killable.**
- Totals: keep 55, delete dead code 1 (line 273), materially restructure 0,
  reclassify 1 (line 358 id 163, a report artifact).

### Execution.Codex
- **RETAIN — no production restructuring warranted.** The clock is already
  injected, the process factory is a pure seam, the JSONL parser is total,
  the byte-framer is parameterized, the filesystem seam exists, and the
  environment read is correctly ambient. All proposed restructurings
  (clock abstraction, environment reader, process framework) were rejected.

## 3. Approved changes (implemented this commission)

| Change | Kind | Status |
|--------|------|--------|
| Delete dead `|| number < 0` in `Increment` | production (dead-condition removal) | **implemented** (e893e90) |
| Version-`0` boundary witness | test | **superseded** — the boundary is provably unreachable through the public surface; documented instead |
| Non-loop-managed version guard re-witness (DUR41) | test | **implemented** |
| Engine-error identity in failed evidence (DUR42) | test | **implemented** |
| Re-dispatch the durable round before quoting 57.46 % | measurement | **executed** (see D-TDS17) |

## 4. Measurement-hygiene findings carried into the terminal record

1. Sibling mutants 162/163 at line 358 are observationally identical; one
   row is a report artifact — resolved by re-measurement (D-TDS17).
2. `coverage-analysis: "off"` means `Survived` conflates "executed but not
   killed" with "never executed"; every unreachability claim is therefore
   an engineering assertion, verified here by live probe, and applied
   uniformly.
3. DKR denominator excludes timeouts/compile-errors/ignored; the tool's own
   score is higher, the strictest reading lower; no threshold or gate was
   changed and no public test deleted — the HEAD diff touches only the
   dead condition, collection attributes, bounded sleeps, tightened
   timeouts and cross-platform mechanisms, preserving every assertion token.
4. No `// stryker ignore` / disable comments exist anywhere in `src/`
   (grep-verified): the 27 ignored mutants are a Stryker-internal artifact,
   not suppression.
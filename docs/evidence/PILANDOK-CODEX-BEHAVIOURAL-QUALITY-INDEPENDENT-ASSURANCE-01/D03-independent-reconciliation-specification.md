# D03 — Independent Reconciliation Specification

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. Why this tool exists

The predecessor's figures were produced by `mutation/Verify-MutationResults.ps1`,
a script that is part of the system under review and that was never independently
qualified. This commission therefore wrote its **own** reconciliation tool from
the raw engine reports. It does not import, call, wrap or reuse any predecessor
script.

Tool: `tools/Reconcile-MutationReport.ps1`
Comparison: `tools/Compare-MutationCampaigns.ps1`
Qualification: `tools/Test-ToolQualification.ps1`

## 2. Parsing specification

`mutation-report.json` from Stryker.NET 5.2.0 has this shape:

```
{ "schemaVersion": …, "files": { "<path>": { "mutants": [ … ] } }, "thresholds": {…} }
```

| Field | Handling |
|-------|----------|
| `files` | an **object keyed by absolute path**, not an array. Enumerated via `.PSObject.Properties`. |
| path separators | Linux emits `/…/`, Windows emits `D:\…\`. Attribution uses `[IO.Path]::GetFileName` so **both forms attribute identically**. |
| `mutants[]` | array of `{ id, mutatorName, replacement, location{start{line,column},end{line,column}}, status, static, coveredBy, killedBy }` |

## 3. Mutant identity scheme — the load-bearing decision

The engine's `id` field is **unique only within one file**. Using it as a global
key silently merges distinct mutants from different files. This commission
therefore uses:

```
identity = fileName | mutatorName | replacement | startLine:startColumn - endLine:endColumn
```

**Suitability proof, not assertion:**

| Test | Linux | Windows |
|------|-------|---------|
| Mutants parsed | 1353 | 1353 |
| Distinct identities | 1353 | 1353 |
| Duplicate identities | **0** | **0** |
| Cross-platform join: matched | **1353** | — |
| Cross-platform join: unmatched on either side | **0** | **0** |

The scheme is injective within each report and total across both platforms, so
the join is sound and no record is silently dropped.

## 4. Denominator and rounding specification

| Quantity | Definition | Value (Linux / Windows) |
|----------|------------|-------------------------|
| Governing denominator | `killed + survived` | 871 / 880 |
| Framework denominator | `killed + timeout + survived` | 901 / 901 |
| **Governing DKR** | `round(100 × killed / (killed + survived), 2)` | **73.59 / 80.23** |
| Engine framework score | `round(100 × (killed+timeout) / frameworkDenominator, 2)` | 74.47 / 80.69 |

Explicitly excluded from the governing denominator: `Timeout`, `NoCoverage`,
`Ignored`, `CompileError`, `RuntimeError`. Each is counted and reported
separately; none is ever folded into another.

Rounding is banker's-free two-decimal `[Math]::Round(x, 2)`, matching the engine.

## 5. Structural validation performed on every run

| Control | Behaviour on failure |
|---------|----------------------|
| Report file exists | exit 2 (hard, not `-Strict`-dependent) |
| Report is valid JSON | exit 2 |
| `files` is an object keyed by path | exit 2 |
| Every mutant has `mutatorName`, `replacement`, `location.start{line,column}`, `status` | recorded as a malformed record |
| `status` ∈ known set of 7 | recorded as an unrecognised status |
| Identity uniqueness within the report | recorded as a duplicate identity |
| `parsed == sum(all statuses)` | internal-inconsistency error |
| Manifest binding (when supplied) | `reports[].sha256` vs the actual file hash; `commit` vs expected |
| Per-file sums | recomputed from the same pass, never taken from the engine's own table |

## 6. What this tool deliberately does not do

- It does not infer platform from path shape or from any heuristic. Platform is an
  explicit parameter. (Control T6 proves swapping the labels swaps the result.)
- It does not reuse the engine's summary table as its source of truth. It
  recomputes every figure from per-mutant records and cross-checks against the
  engine's own reported score as a consistency check only.
- It does not assume the engine's `id` is globally unique.
- It does not treat a missing artifact as verified.
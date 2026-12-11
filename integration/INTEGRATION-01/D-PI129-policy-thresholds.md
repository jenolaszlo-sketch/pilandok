# D-PI129 — Mutation quality policy and threshold rationale

## Owner-directed targets (commission G.1, authoritative for this commission)

| Scope | Target | Minimum release qualification |
| --- | ---:| ---:|
| General eligible production code | 80% | 70% |
| Security-sensitive components (Codex, Hufu) | 90% | 85% |
| Explicit security contract witnesses | 100% | 100% |
| Confirmed non-equivalent security-critical survivors | 0 | 0 |
| Unexplained mutation exclusions | 0 | 0 |
| Unexplained mutation infrastructure failures | 0 | 0 |

Rationale: security-sensitive decision paths carry the F1–F7 contracts, so
their mutation score must exceed the general bar and any surviving
security-critical mutant blocks release readiness regardless of aggregate
score. Witnesses (manual semantic mutations) are held at 100% because each is a
documented defect class that must be detected.

## Workstation policy cross-reference (ANDIRIT-MCP-PROD-01-R1)

The workstation-level Test Quality Policy mandates Stryker.NET against modified
assemblies, negative controls per boundary, and receipt artifacts
(`MUTATION_REPORT.md`, `NEGATIVE_CONTROL_REPORT.md`,
`MUTATION_SURVIVOR_REGISTER.md`, `TEST_INVENTORY_LEDGER.md`) with targets
≥60% (new) / ≥40% (modified). This commission's owner-directed targets are
stricter and govern qualification; the receipt artifacts are produced under
`integration/INTEGRATION-01/receipt/` in addition to the D-PI deliverables.
Where the two policies overlap, both are satisfied by the same executed
evidence.

## Application rules

- Thresholds apply to meaningful, valid, executed scopes only; unexecuted scopes
  are reported as not executed (GP-01), never as 0 survivors or 100%.
- Timeout-only detection is reported separately from assertion-driven kills.
- Thresholds are never lowered without explicit owner approval; shortfalls are
  reported with actual values and a risk-based disposition.
- No metric manipulation (GP-06): no exclusions without justification, no
  suppressed survivors, no denominator inflation, no unexecuted mutants counted
  as detected.

# D-TDS01 — Commission Charter and Authority Register

Commission: **PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01**
Branch: `commission/pilandok-test-determinism-and-structural-quality-01`
Created from: predecessor candidate `ceddaf3` (branch
`commission/pilandok-test-quality-remediation-01`)
Canonical checkout: `D:\temp\pilandok-pub01-clone` (registered canonical id
`pilandok`, resolved from Git facts: common directory + approved remote;
`state\governance\repositories.json`)
Workspace: `D:\temp\PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01`

## 1. Mandate (as commissioned)

Resolve the engineering and measurement deficiencies preventing Pilandok from
satisfying its governed component-level quality requirements: the
Execution.Codex measurement variance and the Planning.Durable quality ceiling.
Targeted production restructuring is authorized where supported by
architectural analysis, contractual evidence, independent review and
demonstrated engineering value. The intended outcome is a deterministically
measurable, architecturally sound, independently qualified release candidate.

## 2. Authority register (sources of obligation, in precedence order)

| # | Authority | What it governs | Where verified |
|---|-----------|-----------------|-----------------|
| A-1 | Commission mandate (this document's tasking) | scope, phases, deliverables, terminal questions, dispositions | this file |
| A-2 | Repository engineering standards (`AGENTS.md`, ANDIRIT-MCP-PROD-01-R1 test-quality policy) | mutation testing, negative controls, required evidence artifacts | loaded at commission start; enforced by CI (W1-W5, NC jobs) |
| A-3 | Workstation repository lifecycle standard v1.0.0 | canonical identity, no worktrees/clones, destructive-op prohibition, evidence preservation, checkpointing | `workstation-toolkit/standard/WORKSTATION-REPOSITORY-LIFECYCLE-STANDARD-v1.0.0.md` |
| A-4 | Quality baseline `quality/component-quality-baseline.json` (commission PILANDOK-TEST-QUALITY-01, W5-validated) | **component tiers and thresholds** (critical 90 / high 85 / medium 80), DKR definition, populations | `mutation/Test-QualityBaseline.ps1` |
| A-5 | Original scope register D-TQ06 (PILANDOK-TEST-QUALITY-01) | tier *rationale* per component | `release/PILANDOK-TEST-QUALITY-01/D-TQ06-scope-register.md` |
| A-6 | Predecessor remediation evidence (D-TQR01..D-TQR27) | admitted predecessor state, open items O-1..O-8 | this branch (inherited) |
| A-7 | Penghou published packages | admitted mutation tooling and execution engine | `mutation-ci.yml`, `stryker.*.json` |

## 3. Prohibited (restated for execution discipline)

Lowering gates; redefining DKR; removing mutants to improve scores; disabling
mutation operators; weakening assertions/timeouts/admission controls; replacing
integration coverage with mocks; test-only production branches; unnecessary
dependencies/abstractions; modifying downstream repos or Penghou.

## 4. Governing metric

`DKR = K / (K + S)` (definitive kill ratio). Supplementary
actionable-mutant accounting may be researched and reported but never
substitutes for the governing DKR and cannot claim a passing gate.

## 5. Phase plan and stop conditions

Phases A-K per the commission mandate. Stops only at a genuine owner decision,
unresolved architectural blocker, resource-admission restriction without a
qualified alternative, or a requirement needing an unauthorized policy change.
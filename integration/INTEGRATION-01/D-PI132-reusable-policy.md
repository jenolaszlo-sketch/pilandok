# D-PI132 — Reusable Penghou test-quality policy

**Location**: `docs/penghou-test-quality-policy.md` (committed on
`commission/pilandok-integration-01`).

## Content summary

- Scope/applicability incl. native, generated, interop and non-.NET components
  (managed decision logic is mutation-tested; native components use semantic
  witnesses and fault injection, recorded explicitly).
- Mandatory [M] vs recommended [R] requirements.
- Baseline discipline: tests green first, pinned tool manifest, no
  missing-evidence-as-passing.
- Test requirements for new/changed behavior incl. security negative controls.
- Mutation testing rules: scope rules, survivor risk triage, exclusions,
  timeout-vs-assertion reporting, equivalent-mutant justification, report
  retention, score-regression disposition, no mutated code in release
  branches, bounded execution.
- Security semantic mutation witness corpus with the 7-step execution protocol.
- Release qualification and exception governance.
- Adaptable AGENTS.md section template.

## Verification

- Contains no Pilandok-specific package names (grep for `Penghou|Pilandok`
  returns zero hits — verified at writing).
- No other Penghou repository was modified under this commission (withhold
  respected); adoption elsewhere is an owner decision.

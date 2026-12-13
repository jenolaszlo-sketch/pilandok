# Mutation testing (Stryker.NET)

Framework: `dotnet-stryker` 5.2.0, pinned in `.config/dotnet-tools.json`
(`dotnet tool restore` installs it; no global tool dependency).

## Modes

| Mode | Config | Scope |
| --- | --- | --- |
| M1 smoke | `stryker.smoke.json` | one file (`HufuExecutionAttachment.cs`) — toolchain validation |
| M2 security | `stryker.security-codex.json`, `stryker.security-authorization.json` | all Codex / Authorization sources (F1–F7 trust boundaries) |
| M3 project | `stryker.project-execution.json`, `stryker.project-execution-abstractions.json`, `stryker.project-planning.json`, `stryker.project-planning-ai.json`, `stryker.project-planning-durable.json` | runtime+Abstractions; Planning core, AI, Durable (AI/Durable added by PILANDOK-TEST-QUALITY-01) |
| M4 full | all seven component configs, executed sequentially by the runner (`-Mode full`) | aggregate across every production component (expensive; scheduled/release only) |
| M5 incremental | any config + `--since:<committish>` | changed files only; never report as full qualification |

`-Mode project-planning-ai` / `-Mode project-planning-durable` are per-project configs added by PILANDOK-TEST-QUALITY-01 (they previously had no mutation scope). `-Mode full` executes the seven component configs sequentially and retains one report set per component (solution-wide mutate filtering produced an empty population under Stryker.NET 5.2.0; the verifier rejects empty populations). Publish/report path is selectable with `-Commission <ID>` (default `IDENTITY-01`); the runner writes a machine-readable `manifest.json` (commit, tool/SDK/OS fingerprint, per-report SHA-256) for independent reconciliation.

## Result reconciliation

Every campaign result must be reconciled by `mutation/Verify-MutationResults.ps1` (manifest/source binding, JSON well-formedness, status arithmetic, verbatim native statuses, component completeness). Exit codes: 0 reconciled · 1 integrity/arithmetic/malformed · 2 source-binding mismatch · 3 incomplete population. See `.github/workflows/mutation-ci.yml` (activated for mutation campaigns only; never publishes).

## Run

```powershell
dotnet tool restore
powershell -File mutation/run-mutation.ps1 -Mode smoke
powershell -File mutation/run-mutation.ps1 -Mode security-codex
```

Requires `TEMP`/`TMP` writable (the runner points them at a scratch dir).
Concurrency is fixed at 4 per config (measured resource ceiling).
Reports land in `StrykerOutput/` and are copied+hashed into
`release/IDENTITY-01/logs/mutation/` by the runner.

## Rules (see AGENTS.md "Test Quality, Negative Controls and Mutation Testing")

- Ordinary tests must pass before any mutation run.
- Never suppress survivors or exclude code without documented justification.
- Timeout-only detection is reported separately from assertion-driven kills.
- Deliberately mutated code must never enter canonical or release branches.
- Publication remains prohibited unless separately authorized.

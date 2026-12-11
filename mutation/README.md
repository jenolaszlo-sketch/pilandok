# Mutation testing (Stryker.NET)

Framework: `dotnet-stryker` 5.2.0, pinned in `.config/dotnet-tools.json`
(`dotnet tool restore` installs it; no global tool dependency).

## Modes

| Mode | Config | Scope |
| --- | --- | --- |
| M1 smoke | `stryker.smoke.json` | one file (`HufuExecutionAttachment.cs`) — toolchain validation |
| M2 security | `stryker.security-codex.json`, `stryker.security-authorization.json` | all Codex / Authorization sources (F1–F7 trust boundaries) |
| M3 project | `stryker.project-execution.json`, `stryker.project-execution-abstractions.json`, `stryker.project-planning.json` | runtime+Abstractions; Planning core |
| M4 full | `stryker.full.json` | all seven production projects (expensive; scheduled/release only) |
| M5 incremental | any config + `--since:<committish>` | changed files only; never report as full qualification |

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

# Examples

Runnable, **package-reference-only** examples for the published `Pilandok.*` packages (`0.1.0-preview.7`).
Every project uses `PackageReference` against nuget.org — no project references, no production code added.

| Example | Packages | Scenario |
|---------|----------|----------|
| `execution-delegate` | `Pilandok.Execution` | Delegate → pump → terminal result with an in-memory provider |
| `execution-fail-closed-authz` | `Pilandok.Execution.Authorization` | Missing gate fails closed; unknown binding denies; fresh authority decision permits |
| `codex-admission` | `Pilandok.Execution.Codex` | Workspace containment admission; out-of-root workspace refused |
| `planning-design-patch` | `Pilandok.Planning` | Design fingerprint → pinned patch → deterministic reassembly → artifact catalog |
| `planning-ai-prompts` | `Pilandok.Planning.AI` | Scriban prompt-template rendering from a prompt pack (no model call); path escape refused |
| `planning-durable-surface` | `Pilandok.Planning.Durable` | Zhinu durable host API surface smoke |
| `composition-plan-then-delegate` | `Pilandok.Planning` + `Pilandok.Execution` | Plan a design, then delegate its top step |

```bash
# from the repo root, after the packages are on nuget.org:
dotnet run --project examples/execution-delegate
dotnet run --project examples/execution-fail-closed-authz
dotnet run --project examples/codex-admission
dotnet run --project examples/planning-design-patch
dotnet run --project examples/planning-ai-prompts
dotnet run --project examples/planning-durable-surface
dotnet run --project examples/composition-plan-then-delegate
```

Each example exits `0` on success and prints the verified outcome.

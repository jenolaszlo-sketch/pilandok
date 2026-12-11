# D-PUB117 — Scenario inventory (Phase D)

| # | Example project | Scenario | Packages | Verified behavior |
|---|---|---|---|---|
| 1 | `examples/execution-delegate` | Delegate → pump → terminal result (in-memory provider) | Pilandok.Execution | Completed + result summary (exit 0) |
| 2 | `examples/execution-fail-closed-authz` | Missing gate → Unavailable; unknown binding → Denied `qingniao.start-binding-unknown`; known binding + fresh permit → Permitted (1 authority call) | Pilandok.Execution.Authorization | all three outcomes asserted (exit 0) |
| 3 | `examples/codex-admission` | Workspace containment admission; out-of-root workspace refused with ArgumentException | Pilandok.Execution.Codex | admitted + refused (exit 0) |
| 4 | `examples/planning-design-patch` | Design → fingerprint → pinned patch → deterministic reassembly → artifact publish/read | Pilandok.Planning | fingerprints printed, billing descriptor v2, payload round-trip (exit 0) |
| 5 | `examples/planning-ai-prompts` | Scriban prompt render from FilePromptLoader pack; `../` escape refused (PromptTemplateException) | Pilandok.Planning.AI | rendered + refused (exit 0) |
| 6 | `examples/planning-durable-surface` | Zhinu durable host API surface smoke (IPlanningExecutionHost: EnsureWorkflowAsync/ExecuteRevisionAsync/ObserveAsync/RegisterAsync) | Pilandok.Planning.Durable | surface present (exit 0) |
| 7 | `examples/composition-plan-then-delegate` | Plan a design, delegate its top step, reach terminal result | Pilandok.Planning + Pilandok.Execution | fingerprint + Completed (exit 0) |

All examples are console projects with `PackageReference` only (no `ProjectReference`), `IsPackable=false`, not added to `Pilandok.slnx` (CI build scope unchanged = 15 projects).

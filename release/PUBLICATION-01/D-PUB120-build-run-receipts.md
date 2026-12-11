# D-PUB120 — Example build/run receipts (Phase D, 2026-12-11)

Environment: Windows, .NET SDK 10.0.401, isolated package cache `D:\temp\pilandok-pub01\nuget-examples-cache`, TEMP/TMP under workspace. Restore sources: `https://api.nuget.org/v3/index.json` + sealed local feed `D:\temp\pilandok-id01\feed` (pre-publication stand-in for nuget.org; Phase G re-runs from nuget.org only). Sequential builds (no concurrent dotnet builds).

| Example | Restore | Build | Run exit | Observed output (abridged) |
|---|---|---|---|---|
| execution-delegate | OK | 0 warn / 0 err | **0** | `accepted … in state Queued` → `terminal state: Completed` → result summary |
| execution-fail-closed-authz | OK | 0/0 | **0** | missing gate → `Unavailable (qingniao.start-authority-not-configured)`; unknown binding → `Denied (qingniao.start-binding-unknown)`; known binding+permit → `Permitted (authority.permit)`, authority calls: 1 |
| codex-admission | OK | 0/0 | **0** | workspace admitted (identity bound, WorkspaceWrite); out-of-root workspace refused (`ArgumentException`) |
| planning-design-patch | OK | 0/0 | **0** | design fingerprint → updated fingerprint, billing descriptor `2`, `published contracts/billing@1`, `current payload: billing-v2` |
| planning-ai-prompts | OK | 0/0 | **0** | `rendered: Hello Pilandok! This plan has 3 step(s).`; `../outside.sbn` refused (PromptTemplateException: path escapes prompt root) |
| planning-durable-surface | OK | 0/0 | **0** | host implements `IPlanningExecutionHost`; public methods EnsureWorkflowAsync/ExecuteRevisionAsync/ObserveAsync/RegisterAsync |
| composition-plan-then-delegate | OK | 0/0 | **0** | plan fingerprint printed; `delegation terminal: Completed` with result |

Machine-readable results: `D:\temp\pilandok-pub01\phaseD\examples-results.json`.

Example-only fixes during bring-up (no production code touched): (a) Scriban `size` function is unavailable in the engine's bare context → example passes `step_count` in the model instead; (b) durable-surface required-method list corrected to the actual public surface. Both recorded in the Phase H debt register.

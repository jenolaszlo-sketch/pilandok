# D-PUB119 — Traceability matrix (Phase D)

| Capability | Implementation | Tests | Docs | Example |
|---|---|---|---|---|
| Delegation lifecycle (Queued→…→terminal), budgets, idempotency | `src/Pilandok.Execution` + `src/Pilandok.Execution.Abstractions` | `tests/Pilandok.Execution.Tests` | `docs/agent-execution.md`, `docs/decisions/0003/0009` | `execution-delegate`, `composition-plan-then-delegate` |
| Provider-start authority gate (fail-closed) | `src/Pilandok.Execution` (`IProviderStartAuthorizer`, `FailClosedProviderStartAuthorizer`) | `tests/Pilandok.Execution.Tests` | `docs/decisions/0012/0020` | `execution-fail-closed-authz` |
| Hufu derived-authority preflight | `src/Pilandok.Execution.Authorization` | `tests/Pilandok.Execution.Authorization.Tests` | `docs/hufu-integration.md` | `execution-fail-closed-authz` |
| Codex process isolation + workspace containment | `src/Pilandok.Execution.Codex` | `tests/Pilandok.Execution.Codex.Tests` | `docs/codex-protocol-support.md`, `docs/decisions/0019` | `codex-admission` |
| Planning records, fingerprint-pinned patches, artifact catalog | `src/Pilandok.Planning` | `tests/Pilandok.Planning.Tests` | `docs/initial-workflow.md`, `docs/decisions/0007` | `planning-design-patch` |
| Model-backed authoring, prompt packs (Scriban/Baize) | `src/Pilandok.Planning.AI` | `tests/Pilandok.Planning.AI.Tests` | `docs/decisions/0016/0017` | `planning-ai-prompts` |
| Durable planning revisions over Zhinu | `src/Pilandok.Planning.Durable` | `tests/Pilandok.Planning.Durable.Tests` | `docs/qh08-durable-host-handoff.md`, `docs/decisions/0010/0018` | `planning-durable-surface` |
| Supervision/intervention, evidence | `src/Pilandok.Execution.Abstractions` + `Execution` | `tests/Pilandok.Execution.Tests` | `docs/decisions/0004/0005/0008` | (covered by `execution-delegate` terminal outcome) |

Every published package has ≥1 test project, ≥1 doc, and ≥1 example. Contract strings (`qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context`) are exercised by the authorization tests and visible in `execution-fail-closed-authz` output.

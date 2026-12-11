# D-PUB114 — Documentation coverage matrix (Phase C)

| Area | Doc(s) | Package(s) covered |
|------|--------|--------------------|
| Package catalogue & install | `docs/packages.md`, README §3–§5 | all 7 |
| Architecture & boundaries | `docs/architecture.md`, `docs/protocol-boundaries.md`, `docs/agent-execution.md` | Execution*, Planning* |
| Codex adapter | `docs/codex-protocol-support.md`, example `examples/codex-admission` | Pilandok.Execution.Codex |
| Hufu authorization | `docs/hufu-integration.md`, `docs/decisions/0020-host-owned-authority-preflight.md`, example `examples/execution-fail-closed-authz` | Pilandok.Execution.Authorization |
| Planning kernel | example `examples/planning-design-patch`, `docs/initial-workflow.md` | Pilandok.Planning |
| Model-assisted planning | example `examples/planning-ai-prompts`, `docs/decisions/0016/0017` | Pilandok.Planning.AI |
| Durable planning execution | example `examples/planning-durable-surface`, `docs/qh08-durable-host-handoff.md`, `docs/decisions/0010` | Pilandok.Planning.Durable |
| Composition | example `examples/composition-plan-then-delegate` | Planning + Execution |
| Identity migration | `docs/migration/identity-01-pilandok-rename.md`, README §10 | all (identity) |
| Licensing | `docs/decisions/0022-licensing-unification-apache-2.0.md`, NOTICE | all |
| Decisions | `docs/decisions/0001–0022` | platform-wide |
| History | `docs/history/guihua/` | guihua lineage |
| Process/quality | `docs/penghou-test-quality-policy.md`, `release/*/`, `INTEGRITY-MANIFEST.md` | governance |
| Roadmap/direction | `docs/roadmap.md`, `docs/product-direction.md`, `docs/ideas.md`, `docs/spec-review.md`, `docs/dependency-release-plan.md`, `docs/implementation-handoff-plan.md` | planning |

Gap note: no dedicated doc for budget/supervision tuning knobs beyond the ADR set — acceptable for preview; flagged in the Phase H debt register (D-PUB140).

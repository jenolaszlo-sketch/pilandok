# D-PUB112 — README rewrite: 13 sections + Mermaid (Phase C)

`README.md` restructured to exactly 13 numbered sections:

1. **Pilandok** — title, CI/license/NuGet badges, one-line product statement, two-half table
2. **Architecture** — `mermaid` flowchart (Planning subgraph: design → patch → artifact catalog, AI, durable; Execution subgraph: abstractions → runtime → codex/authorization; artifacts flow into the runtime)
3. **Packages** — 7-row table with per-package NuGet links, description, dependencies
4. **Installation** — `dotnet add package ... --version 0.1.0-preview.7` for all 7 + `PackageReference` snippet; note that all external deps resolve from nuget.org
5. **Quick start** — compilable delegation snippet against the public surface + pointer to examples
6. **Examples** — table of the 7 `examples/` scenarios + run commands
7. **Documentation** — map to docs/ (packages, architecture, decisions, migration, history, release evidence)
8. **Qualification status and known limitations** — build/tests/coverage/packaging/API/consumer/publication table + known limitations (junction-privilege tests, preview churn, documented mutation debt)
9. **Releases and publication** — `0.1.0-preview.7`, tag `v0.1.0-preview.7`, pre-release, manual one-time push, publish workflow remains disabled, legacy IDs unchanged
10. **Identity and migration** — legacy `Penghou.Qingniao*`/`Guihua*` mapping, preserved contract strings (`qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context`), NU1102 mixed-identity negative control, licensing history
11. **Repository history** — consolidation + identity commissions, history preserved
12. **Security** — SECURITY.md pointer + fail-closed design summary
13. **License, copyright and related repositories** — Apache-2.0, NOTICE, copyright, related repos, build/test-from-source commands

Mermaid diagram validated (```mermaid fenced block, flowchart LR with two subgraphs and a labeled edge). No functional code changed by this deliverable.

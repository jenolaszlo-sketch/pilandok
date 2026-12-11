# D-ID126 — publish.yml.disabled rewrite (Phase F) — STILL DISABLED

`.github/workflows/publish.yml.disabled` rewritten 2026-12-11 for the
Pilandok identity. **The file keeps the `.disabled` extension: it triggers on no
events and was NOT activated** (hard withhold).

Changes vs the predecessor:

- Availability check now loops over **all 7 new IDs**:
  `pilandok.execution.abstractions`, `pilandok.execution`,
  `pilandok.execution.codex`, `pilandok.execution.authorization`,
  `pilandok.planning`, `pilandok.planning.ai`, `pilandok.planning.durable`
  against `api.nuget.org/v3-flatcontainer` (same fully-published short-circuit).
- Pack step packs all 7 projects from their new `src/Pilandok.*/` paths in
  **dependency order**: Abstractions → Execution → Codex → Authorization →
  Planning → Planning.AI → Planning.Durable.
- New **artifact integrity step**: asserts the 7 expected nupkg names exist,
  asserts exactly 7 nupkg, and writes `SHA256SUMS.txt` over nupkg+snupkg before
  any push.
- Version resolution, tag handling, OIDC login, `--skip-duplicate`, nupkg+snupkg
  push steps unchanged in behavior.

Local dry-run of the decision logic + negative controls: D-ID129.

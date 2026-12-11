# D-ID118 — Tooling & workflow normalization record (Phase D)

## CI workflow `.github/workflows/ci.yml` (remains the only ACTIVE workflow)

- Test project paths now `tests/Pilandok.*/Pilandok.*.csproj` (were
  `tests/Penghou.*` and `components/guihua/tests/...`).
- Coverlet `Include` filters now `[Pilandok.Planning]*`, `[Pilandok.Planning.AI]*`,
  `[Pilandok.Planning.Durable]*`, `[Pilandok.Execution.Abstractions]*`,
  `[Pilandok.Execution]*%2c-[Pilandok.Execution.Abstractions]*`,
  `[Pilandok.Execution.Codex]*`, `[Pilandok.Execution.Authorization]*`.
- Step names and coverage artifact dirs renamed:
  `coverage-planning-core/`, `coverage-planning-ai/`, `coverage-planning-durable/`,
  `coverage-execution-abstractions/`, `coverage-execution/`, `coverage-codex/`,
  `coverage-authorization/` (upload path block updated to match).
- Thresholds, TFMs, matrix OS, pack step (`dotnet pack Pilandok.slnx ...`) unchanged.

## Disabled workflows (remain disabled — withhold respected)

- `.github/workflows/publish.yml.disabled` — paths and lowercase package IDs
  rewritten to `src/Pilandok.Execution*/...` and `pilandok.execution.*`; full
  7-package rewrite with dependency ordering happens in Phase F (D-ID126–131).
  Still `.disabled`; triggers on no events.
- `.github/workflows/mutation.yml.disabled` — matrix modes renamed to
  `security-codex, security-authorization, project-execution,
  project-execution-abstractions, project-planning`; report path now
  `release/IDENTITY-01/logs/mutation/`; header now references PILANDOK-IDENTITY-01.
  Still fully commented out / `.disabled`.

## Mutation tooling (`mutation/`)

- Config files renamed via `git mv`:
  `stryker.project-abstractions.json → stryker.project-execution-abstractions.json`,
  `stryker.project-qingniao.json → stryker.project-execution.json`,
  `stryker.project-guihua.json → stryker.project-planning.json`,
  `stryker.security-hufu.json → stryker.security-authorization.json`;
  `stryker.security-codex.json` and `stryker.smoke.json` keep their names (Codex
  adapter identity is honest by design).
- Config contents: `"project"` now `Pilandok.*.csproj`, `"solution": "Pilandok.slnx"`;
  thresholds/reporters/concurrency unchanged.
- `run-mutation.ps1`: modes renamed (+ new `project-execution-abstractions` mode),
  synopsis now PILANDOK-IDENTITY-01, and **log dir retargeted from
  `integration/INTEGRATION-01/logs/mutation` to `release/IDENTITY-01/logs/mutation`**
  so sealed INTEGRATION-01 evidence is never touched.
- `mutation/README.md` updated to the new config names and log dir.

## Root build files

- `Directory.Build.props`: `Authors` → `Pilandok contributors`; version stays
  `0.1.0-preview.7` (D-ID110), license Apache-2.0, SourceLink/package-validation
  settings unchanged.
- Removed `components/guihua/Directory.Build.props` settings were **ported into
  the three planning csproj** (`Pilandok.Planning`, `.Planning.AI`,
  `.Planning.Durable`): `Microsoft.CodeAnalysis.PublicApiAnalyzers` 5.6.0
  (PrivateAssets=all) + `NoWarn CS1591` + baseline comment. The vestigial
  `PublicApiAnalyzerEnabled` property is kept as-is (consumed nowhere).
- `AGENTS.md`: M2 security scope paths → `src/Pilandok.Execution.Codex/**`,
  `src/Pilandok.Execution.Authorization/**`; policy content unchanged.
- `.config/dotnet-tools.json`: unchanged (tool pin `dotnet-stryker` 5.2.0).

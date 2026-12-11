# D-ID120 — README rewrite (Phase E)

`README.md` rewritten 2026-12-11 for the Pilandok identity:

- Positioning line: **"Pilandok — adaptive AI agent planning, orchestration,
  delegated execution and supervision for .NET."**
- "Components" section now describes the two halves (Planning / Execution) with
  the new `Pilandok.*` package table and `src/Pilandok.*` locations; no
  `components/guihua/` references remain in current-facing sections.
- Package versions table + `dotnet add package` commands use the seven new
  `Pilandok.*` IDs at `0.1.0-preview.7`, with an explicit identity note that the
  legacy `Penghou.Qingniao*`/`Penghou.Guihua*` IDs remain on NuGet unchanged and
  link to the migration guide.
- Capabilities split into Planning / Execution halves; qualification boundaries
  updated to the new coverage artifact names (Planning 70/50/45%, Execution
  65–70%); publication row still states the publish workflow is **disabled**.
- Repository history section records both PILANDOK-CONSOLIDATION-01 (historical,
  preserved docs under `docs/history/guihua/`) and PILANDOK-IDENTITY-01.
- Quick start keeps `Pilandok.slnx` build/test/pack commands and adds the two
  runnable samples (verified in D-ID123).
- License (Apache-2.0), copyright, and related-repository links unchanged.

The only remaining old-identity mentions in README are the deliberate two lines
of the identity note that name the legacy IDs as the mapping source.

# D-ID128 — Package inspection + canary (Phase F)

Each nupkg was extracted and inspected (`logs/feed-inspect-20261211.log`):

- **IDs**: all 7 are `Pilandok.*`; version `0.1.0-preview.7` everywhere;
  license expression `Apache-2.0` everywhere; embedded `README.md` starts
  `# Pilandok` (the Phase E rewrite).
- **Titles/tags**: new Pilandok titles; tags carry `pilandok` + honest adapter
  tags (`codex`, `hufu`, `baize`, `zhinu`, `fuwen`).
- **Assemblies**: `lib/net8.0` + `lib/net10.0` each contain exactly
  `Pilandok.*.dll` (+ xml docs) — no `Penghou.*` assembly inside any package.
- **Dependencies**: internal deps use the new IDs
  (e.g. `Pilandok.Execution` → `Pilandok.Execution.Abstractions 0.1.0-preview.7`;
  `Pilandok.Planning.AI` → `Pilandok.Planning` + external
  `Penghou.Baize* 0.3.0-preview.6`, `Penghou.Fuwen.Compiler 0.1.0-preview.11`,
  `Scriban 7.2.5`; `Pilandok.Execution.Authorization` → `Penghou.Hufu
  0.1.0-preview.10`). External dependency IDs are unchanged, as required.
- **Canary**: nuspec text scanned for `Penghou.(Qingniao|Guihua)` — **0 hits**;
  ID/version/license assertions — all pass. `CANARY RESULT: PASS (0 failures)`.

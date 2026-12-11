# D-ID122 — Migration guide (Phase E)

Published in-repo at `docs/migration/identity-01-pilandok-rename.md`:

- Package ID mapping table (all 7 old → new IDs) with before/after
  `dotnet add package` commands.
- Namespace prefix mapping (including the note that
  `Pilandok.Execution.Abstractions` keeps root namespace `Pilandok.Execution`).
- Project/directory mapping for source consumers (`src/`, `tests/`, `samples/`).
- Explicit "what did NOT change" section: external dependency names
  (`Penghou.Fuwen/Baize/Zhinu/Hufu`, Scriban), honest adapter names, and all
  persisted contract strings (`qingniao.*`, `codex.*`, `hufu-context-v2`,
  `penghou.hufu.authority-context`, workflow name `"qingniao"`, `.qingniao-case-*`)
  — so persisted data needs no migration.
- Version continuity (`0.1.0-preview.7`) and license continuity (Apache-2.0).

Linked from README's identity note.

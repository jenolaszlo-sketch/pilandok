# D-ID113 — Mechanical identity replacement record (Phase D)

Two ordered regex passes over the migrated scope
(`src, tests, samples, experiments, mutation, .github, .config` + root
`Pilandok.slnx` + root `Directory.Build.props`; excluding `obj/`, `bin/`, and the
historical trees `release/, docs/, integration/, architecture/, security/`):

Rules (longest-first, identifier boundaries `(?<![A-Za-z0-9_])…( ?![A-Za-z0-9_])`):

| Old | New |
| --- | --- |
| `Penghou.Qingniao.Abstractions` | `Pilandok.Execution.Abstractions` |
| `Penghou.Qingniao.Codex` | `Pilandok.Execution.Codex` |
| `Penghou.Qingniao.Hufu` | `Pilandok.Execution.Authorization` |
| `Penghou.Qingniao` | `Pilandok.Execution` |
| `Penghou.Guihua.Baize` | `Pilandok.Planning.AI` |
| `Penghou.Guihua.Zhinu` | `Pilandok.Planning.Durable` |
| `Penghou.Guihua` | `Pilandok.Planning` |
| `components/guihua/{src,tests,samples}/` (both slash styles) | `{src,tests,samples}/` |
| lowercase `penghou.qingniao[.abstractions|.codex|.hufu]` | `pilandok.execution[.abstractions|.codex|.authorization]` |
| lowercase `penghou.guihua[.baize|.zhinu]` | `pilandok.planning[.ai|.durable]` |

Plus: root `Directory.Build.props` `Authors` → `Pilandok contributors`;
`AGENTS.md` M2 security scope paths → `src/Pilandok.Execution.Codex/**`,
`src/Pilandok.Execution.Authorization/**`.

## Execution record

- Pass 1 (`phaseD-replace.ps1`): 262 files scanned, 195 changed, self-reported
  residual 0.
- **Tooling defect found and corrected:** pass 1 deduplicated the file list with
  `Select-Object -Unique` on `FileInfo` objects, which silently dropped 22
  same-named files in different directories (e.g. all `PublicAPI.*.txt`, several
  `Program.cs`), so their contents were never rewritten. Detected by an independent
  full-tree scan (`scan-residual.ps1`), which found 11 in-scope files still carrying
  old identity tokens.
- Pass 2 (`phaseD-replace3.ps1`, dedupe by `FullName` via `Group-Object`): **284
  files scanned, 11 changed, residual 0** for
  `Penghou.(Qingniao|Guihua)|penghou.(qingniao|guihua)|components[\\/]guihua`.
- Files written as UTF-8 without BOM.

## Residual classification

All remaining old-identity strings in the migrated scope are the deliberate
KEEP-class contract strings and external adapter names — inventoried with file
locations in D-ID116. No `Penghou.Qingniao*` / `Penghou.Guihua*` / `components/guihua`
token remains anywhere in the migrated scope (re-checked by
`tools/check-identity.ps1`, D-ID115: 285 files, 0 residuals).

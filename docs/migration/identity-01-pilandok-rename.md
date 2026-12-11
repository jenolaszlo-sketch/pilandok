# Identity migration: Penghou.Qingniao*/Penghou.Guihua* → Pilandok.* (PILANDOK-IDENTITY-01)

Effective with `0.1.0-preview.7`, Pilandok's public identity is the `Pilandok.*`
package / assembly / namespace family. The legacy `Penghou.Qingniao*` and
`Penghou.Guihua*` packages remain on NuGet **unchanged** (including their persisted
contract strings) — they are not deprecated by deletion, they are superseded by
identity.

## Package ID mapping

| Old package ID | New package ID |
| --- | --- |
| `Penghou.Qingniao.Abstractions` | `Pilandok.Execution.Abstractions` |
| `Penghou.Qingniao` | `Pilandok.Execution` |
| `Penghou.Qingniao.Codex` | `Pilandok.Execution.Codex` |
| `Penghou.Qingniao.Hufu` | `Pilandok.Execution.Authorization` |
| `Penghou.Guihua` | `Pilandok.Planning` |
| `Penghou.Guihua.Baize` | `Pilandok.Planning.AI` |
| `Penghou.Guihua.Zhinu` | `Pilandok.Planning.Durable` |

```bash
# before
dotnet add package Penghou.Qingniao --version 0.1.0-preview.7
# after
dotnet add package Pilandok.Execution --version 0.1.0-preview.7
```

## Namespace mapping

| Old namespace prefix | New namespace prefix |
| --- | --- |
| `Penghou.Qingniao.Abstractions` | `Pilandok.Execution.Abstractions` |
| `Penghou.Qingniao.Codex` | `Pilandok.Execution.Codex` |
| `Penghou.Qingniao.Hufu` | `Pilandok.Execution.Authorization` |
| `Penghou.Qingniao` | `Pilandok.Execution` |
| `Penghou.Guihua.Baize` | `Pilandok.Planning.AI` |
| `Penghou.Guihua.Zhinu` | `Pilandok.Planning.Durable` |
| `Penghou.Guihua` | `Pilandok.Planning` |

Note: `Pilandok.Execution.Abstractions` keeps the root namespace
`Pilandok.Execution` for its types (as `Penghou.Qingniao.Abstractions` kept
`Penghou.Qingniao`); only the package/assembly identity gained the `.Abstractions`
suffix.

## Project / directory mapping (source consumers)

| Old path | New path |
| --- | --- |
| `src/Penghou.Qingniao(.Abstractions/.Codex/.Hufu)` | `src/Pilandok.Execution(.Abstractions/.Codex/.Authorization)` |
| `components/guihua/src/Penghou.Guihua(.Baize/.Zhinu)` | `src/Pilandok.Planning(.AI/.Durable)` |
| `tests/Penghou.*.Tests`, `components/guihua/tests/...` | `tests/Pilandok.*.Tests` |
| `samples/...` | `samples/Pilandok.Execution.Sample`, `samples/Pilandok.Planning.Sample` |

## What did NOT change (compatibility surface)

- External dependencies keep their names: `Penghou.Fuwen`, `Penghou.Fuwen.Compiler`,
  `Penghou.Fuwen.Zhinu`, `Penghou.Baize*`, `Penghou.Zhinu`, `Penghou.Hufu`, `Scriban`.
- Adapter names stay honest: Codex = Codex CLI, Authorization = Hufu,
  AI = Baize, Durable = Zhinu.
- **Persisted contract strings keep their values**: `qingniao.start-*` preflight
  codes, `qingniao-inmemory-v1`, `qingniao-inmemory-session:*`,
  `qingniao-runtime-budget-v1`, the `"qingniao"` workflow name, `.qingniao-case-*`,
  all `codex.*` codes, `hufu-context-v2`, `penghou.hufu.authority-context`.
  Data written by the old packages remains readable; no migration of persisted
  state is required.
- Version line continues at `0.1.0-preview.7`; license stays Apache-2.0.

## Repository metadata

CI/test paths, coverage artifact names and mutation modes follow the new identity
(`Pilandok.*`, `coverage-execution/`, `coverage-planning-core/`,
`stryker.project-execution.json`, ...). The publish and mutation workflows remain
**disabled** (`*.disabled`) pending the owner gate.

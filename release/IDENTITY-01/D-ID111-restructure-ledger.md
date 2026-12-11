# D-ID111 — Phase C restructure ledger (history-preserving moves)

Branch `commission/pilandok-identity-01` at sealed head `1ac6addc71313426cecff26a0882c48d459cb1cf`.
All moves are `git mv` (rename detection preserved; no history rewrite, no force-push).
Executed by `D:\temp\pilandok-id01\phaseC-moves.ps1` on 2026-12-11.

## Directory moves (16)

| # | Old path | New path |
| --- | --- | --- |
| 1 | `src/Penghou.Qingniao.Abstractions` | `src/Pilandok.Execution.Abstractions` |
| 2 | `src/Penghou.Qingniao.Codex` | `src/Pilandok.Execution.Codex` |
| 3 | `src/Penghou.Qingniao.Hufu` | `src/Pilandok.Execution.Authorization` |
| 4 | `src/Penghou.Qingniao` | `src/Pilandok.Execution` |
| 5 | `components/guihua/src/Penghou.Guihua.Baize` | `src/Pilandok.Planning.AI` |
| 6 | `components/guihua/src/Penghou.Guihua.Zhinu` | `src/Pilandok.Planning.Durable` |
| 7 | `components/guihua/src/Penghou.Guihua` | `src/Pilandok.Planning` |
| 8 | `tests/Penghou.Qingniao.Codex.Tests` | `tests/Pilandok.Execution.Codex.Tests` |
| 9 | `tests/Penghou.Qingniao.Hufu.Tests` | `tests/Pilandok.Execution.Authorization.Tests` |
| 10 | `tests/Penghou.Qingniao.Tests` | `tests/Pilandok.Execution.Tests` |
| 11 | `components/guihua/tests/Penghou.Guihua.Baize.Tests` | `tests/Pilandok.Planning.AI.Tests` |
| 12 | `components/guihua/tests/Penghou.Guihua.Zhinu.Tests` | `tests/Pilandok.Planning.Durable.Tests` |
| 13 | `components/guihua/tests/Penghou.Guihua.Tests` | `tests/Pilandok.Planning.Tests` |
| 14 | `samples/Penghou.Qingniao.Sample` | `samples/Pilandok.Execution.Sample` |
| 15 | `components/guihua/samples/Penghou.Guihua.Sample` | `samples/Pilandok.Planning.Sample` |
| 16 | `components/guihua/docs` | `docs/history/guihua` (rescued before component removal) |

## Project-file renames (15)

Every `*.csproj` inside the moved directories was renamed to the new project name
(e.g. `src/Pilandok.Execution/Penghou.Qingniao.csproj` → `src/Pilandok.Execution/Pilandok.Execution.csproj`).
Assembly names follow the project file name by default, so assemblies are
`Pilandok.*.dll` (verified in the build log, D-ID114).

## Removals

- `git rm -r components/guihua` — component subtree removed after its `docs/` were
  rescued to `docs/history/guihua/` (historical record preserved).
- `git rm Penghou.Qingniao.slnx` — legacy solution file removed; `Pilandok.slnx`
  (already the root solution name) now references the new project paths directly.

## Resulting shape

```
src/     Pilandok.Execution.Abstractions, Pilandok.Execution, Pilandok.Execution.Codex,
         Pilandok.Execution.Authorization, Pilandok.Planning, Pilandok.Planning.AI,
         Pilandok.Planning.Durable
tests/   Pilandok.{Execution,Execution.Codex,Execution.Authorization,Planning,Planning.AI,Planning.Durable}.Tests
samples/ Pilandok.{Execution,Planning}.Sample
```

`components/` no longer exists. Staged change-set at end of Phase C/D: 256 paths
(14 deletions, 211 renames, 19 modifications, 10 added evidence files, 2 untracked
tool/log files staged in Phase D) — see `git status` at the Phase C/D commit.

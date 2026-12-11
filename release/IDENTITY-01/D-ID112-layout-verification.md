# D-ID112 — Normative layout verification (Phase C exit)

Verified 2026-12-11 in `D:\temp\pilandok-id01\pilandok` after the moves:

| Check | Command | Result |
| --- | --- | --- |
| `components/` gone | directory listing | **absent** |
| guihua docs preserved | `docs/history/guihua` | **present** (rescued from `components/guihua/docs`) |
| 7 library dirs under `src/` | listing | all `Pilandok.*` (Execution.Abstractions, Execution, Execution.Codex, Execution.Authorization, Planning, Planning.AI, Planning.Durable) |
| 6 test dirs under `tests/` | listing | all `Pilandok.*.Tests` |
| 2 sample dirs under `samples/` | listing | `Pilandok.Execution.Sample`, `Pilandok.Planning.Sample` |
| Root solution | `Pilandok.slnx` | 15 projects, all paths `src|tests|samples/Pilandok.*/Pilandok.*.csproj`; old `Penghou.Qingniao.slnx` deleted |
| Nested props | `Directory.Build.props` search | only the root file remains; component-level props content ported into the 3 planning csproj (D-ID118) |
| Dominant namespace per project | first `.cs` per project | matches mapping (D-ID117) |

Note: `git status` rename *pairing* for the tiny, content-identical
`PublicAPI.Shipped.txt` files (`#nullable enable` only) is arbitrary similarity
detection; the actual on-disk directory mapping was verified directly per directory
(above) and by the checker in D-ID115 — it is correct.

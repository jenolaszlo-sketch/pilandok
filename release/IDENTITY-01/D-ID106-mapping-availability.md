# D-ID106 — Approved identity mapping and NuGet availability report

Normative mapping (owner-approved, commission §3) and availability (queried
`https://api.nuget.org/v3-flatcontainer/<id>/index.json`, 2026-12-10):

| Old package ID | New package ID | New assembly / root namespace | NuGet status |
| --- | --- | --- | --- |
| Penghou.Qingniao.Abstractions | `Pilandok.Execution.Abstractions` | Pilandok.Execution.Abstractions | **FREE (404)** |
| Penghou.Qingniao | `Pilandok.Execution` | Pilandok.Execution | **FREE (404)** |
| Penghou.Qingniao.Codex | `Pilandok.Execution.Codex` | Pilandok.Execution.Codex | **FREE (404)** |
| Penghou.Qingniao.Hufu | `Pilandok.Execution.Authorization` | Pilandok.Execution.Authorization | **FREE (404)** |
| Penghou.Guihua | `Pilandok.Planning` | Pilandok.Planning | **FREE (404)** |
| Penghou.Guihua.Baize | `Pilandok.Planning.AI` | Pilandok.Planning.AI | **FREE (404)** |
| Penghou.Guihua.Zhinu | `Pilandok.Planning.Durable` | Pilandok.Planning.Durable | **FREE (404)** |

Also checked `pilandok` (404, free). **No conflicts; no identity decision needs to stop.**

Adapter-name honesty (commission §3): `Pilandok.Planning.AI` = Baize-backed model
integration; `Pilandok.Planning.Durable` = Zhinu integration;
`Pilandok.Execution.Authorization` = Hufu-backed authorization;
`Pilandok.Execution.Codex` = Codex CLI adapter. These implementation dependencies are
documented in package descriptions and D-ID121; no generalized provider abstractions
introduced. External packages Penghou.Fuwen/Baize/Zhinu/Hufu are NOT renamed.

# D-ID121 — NuGet package metadata normalization (Phase E)

`Title` / `Description` / `PackageTags` rewritten in all 7 packable csproj
(`PackageId` was already renamed in Phase D; version stays `0.1.0-preview.7`,
license Apache-2.0, SourceLink + package validation unchanged):

| PackageId | Title | PackageTags |
| --- | --- | --- |
| `Pilandok.Execution.Abstractions` | Pilandok Execution Abstractions | `pilandok;delegation;supervision;agents;workflow;ai;abstractions` |
| `Pilandok.Execution` | Pilandok Execution | `pilandok;delegation;supervision;agents;workflow;ai;execution` |
| `Pilandok.Execution.Codex` | Pilandok Execution Codex | `pilandok;delegation;supervision;agents;codex;execution;provider;ai` |
| `Pilandok.Execution.Authorization` | Pilandok Execution Authorization | `pilandok;delegation;authority;hufu;preflight` |
| `Pilandok.Planning` | Pilandok Planning | `pilandok;workflow;planning;fuwen;mutation;artifacts;ai;automation` |
| `Pilandok.Planning.AI` | Pilandok Planning AI | `pilandok;workflow;planning;fuwen;llm;baize;ai;automation` |
| `Pilandok.Planning.Durable` | Pilandok Planning Durable | `pilandok;workflow;planning;fuwen;zhinu;durable;ai;automation` |

Descriptions now reference the Pilandok identity and keep the adapter honesty
notes (Codex CLI adapter, Hufu preflight, Baize authoring, Zhinu durable hosting).
Old `penghou;qingniao` / `guihua` tags replaced by `pilandok`; adapter tags
(`codex`, `hufu`, `baize`, `zhinu`, `fuwen`) kept.

External `PackageReference`s (`Penghou.Fuwen*`, `Penghou.Baize*`, `Penghou.Zhinu*`,
`Penghou.Hufu`, `Scriban`) intentionally unchanged.

Verification: full `dotnet build Pilandok.slnx -c Release` after the metadata
edit — **0 warnings / 0 errors** (`logs/id-build-release-phaseE-20261211.log`).
The packed nuspec metadata is asserted in Phase F (D-ID127–129) against the
local feed.

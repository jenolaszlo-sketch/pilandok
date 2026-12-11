# D-ID136 — Mutation config renames + smoke run + continuity register (Phase G)

## Config/runner renames (Phase D, verified here)

`mutation/stryker.project-execution-abstractions.json`,
`stryker.project-execution.json`, `stryker.project-planning.json`,
`stryker.security-authorization.json` (renamed via `git mv` from the
`project-abstractions / project-qingniao / project-guihua / security-hufu`
names); `stryker.security-codex.json` and `stryker.smoke.json` unchanged
(Codex adapter name stays honest). `run-mutation.ps1` modes renamed
(+`project-execution-abstractions`) and its log dir retargeted to
`release/IDENTITY-01/logs/mutation/` so sealed INTEGRATION-01 evidence is never
touched. Thresholds, reporters, concurrency unchanged.

## M1 smoke run on the migrated tree (2026-12-11)

`powershell -File mutation/run-mutation.ps1 -Mode smoke` from the repo root
(scopes `**/HufuExecutionAttachment.cs` in `Pilandok.Execution.Authorization`):

```
Killed: 38   Survived: 9   Timeout: 0   Errors: 0
final mutation score: 80.85 %      exit=0 (break=0 for smoke)
```

**Identical to the RELEASE-01 smoke result (80.85%)** — toolchain + renamed
configs + retargeted logging all work on the new layout. Runner log + hashed
report copies: `release/IDENTITY-01/logs/mutation/` (stryker-smoke-*.log,
reports-smoke/).

## Continuity register (mutation debt transfer)

| RELEASE-01 scope | Score | IDENTITY-01 scope | Disposition |
| --- | --- | --- | --- |
| smoke (HufuExecutionAttachment) | 80.85% (9 survived) | same file, `Pilandok.Execution.Authorization` | reproduced exactly, 80.85% |
| security-hufu | 64.60% | `stryker.security-authorization.json` | same config content, new name; debt unchanged |
| security-codex | 59.53% (32 timeouts) | `stryker.security-codex.json` | same file name + content; debt unchanged |
| project-qingniao / project-abstractions | 100% | `stryker.project-execution.json` / `stryker.project-execution-abstractions.json` | debt unchanged |
| project-guihua | **44.69% (12 timeouts)** | `stryker.project-planning.json` (`Pilandok.Planning.csproj`) | **debt transfers to the Pilandok.Planning scope unchanged**; carried forward as an admitted qualification (R/L-series), not discharged by this identity-only commission |

P0 = 0 (no mutation score below break on qualified scopes). Full M2/M3/M4
campaigns are out of scope for an identity-only commission; the configs are
ready for them under the new names.

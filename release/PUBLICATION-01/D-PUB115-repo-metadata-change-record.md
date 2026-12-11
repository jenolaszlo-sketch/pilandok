# D-PUB115 — Repository metadata change record (Phase C, 2026-12-11)

Authorized change: repo description/topics (+ homepage pointer). Visibility, license, default branch untouched.

| Field | Before | After |
|-------|--------|-------|
| `description` | "Pilandok is a reusable .NET platform for adaptive agent planning, delegated execution, supervision, intervention and workflow evolution." | "Pilandok — adaptive AI agent planning, orchestration, delegated execution and supervision for .NET. Seven Pilandok.* NuGet packages (0.1.0-preview.7, Apache-2.0, net8.0+net10.0)." |
| `topics` | `[]` | `agent-orchestration, ai-agents, csharp, delegated-execution, dotnet, nuget, planning, preview, supervision, workflow` |
| `homepage` | `""` | `https://www.nuget.org/packages/Pilandok.Execution/` |
| `visibility` | `public` | `public` (unchanged) |
| `license` | `Apache-2.0` | `Apache-2.0` (unchanged) |

Mechanism: `gh api -X PATCH repos/jenolaszlo-sketch/pilandok` (description/homepage) + `gh api -X PUT repos/jenolaszlo-sketch/pilandok/topics` with `{"names": [...]}` (initial PATCH silently dropped the array-shaped `topics`; corrected via the dedicated topics endpoint). Verified by GET after each call.

# D-ID124 — Proposed GitHub repository metadata (PROPOSED ONLY — NOT APPLIED)

Hard withhold: no repository visibility/metadata changes without owner
authorization. The following is a proposal for the owner gate only; **nothing was
applied** via API or UI (verified: no `gh api` repo PATCH calls were made in
this commission).

| Field | Current | Proposed |
| --- | --- | --- |
| Repository description | (legacy qingniao text) | `Pilandok — adaptive AI agent planning, orchestration, delegated execution and supervision for .NET (NuGet: Pilandok.Planning*, Pilandok.Execution*)` |
| Topics | (legacy) | `pilandok`, `dotnet`, `csharp`, `ai-agents`, `agent-orchestration`, `workflow`, `planning`, `delegation`, `supervision`, `nuget` |
| Homepage | — | `https://github.com/jenolaszlo-sketch/pilandok` (unchanged) |

Rationale: after PILANDOK-IDENTITY-01 the repo description still names the old
product family; the proposal aligns search/discovery with the new package IDs
without touching visibility, branch protection, or PR state.

Owner decision requested at the Phase H gate (recorded in D-ID143 readiness
register).

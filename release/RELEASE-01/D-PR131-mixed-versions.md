# D-PR131 — Upgrade and mixed-version compatibility vs published previews

Executed probes (`logs/rel01-mixed-summary.log`, `rel01-mixed-hufu.log`,
`rel01-mixed-published-restore.log`):

1. **Published-set restore (no forced upgrade)**: a consumer pinning all 7 packages at
   their published versions (Qingniao .6, Guihua .2) restores from nuget.org alone —
   exit 0. `0.1.0-preview.7` does not disturb existing consumers.
2. **Mixed candidate/published**: `Penghou.Qingniao.Hufu 0.1.0-preview.6` (nuget.org)
   + `Penghou.Qingniao(.Abstractions) 0.1.0-preview.7` (local feed) restores and runs —
   exit 0; Abstractions unifies to the higher `0.1.0-preview.7`
   (`0.1.0-preview.7+6628216…` at runtime, SourceLink commit embedded). The published
   Hufu .6 still emits **v1** (unbound) attachment values
   (`v1-value-starts-with-v2=False`), and the candidate side **refuses v1, never
   upgrades** (unit test `Legacy_unbound_encoding_is_refused_not_upgraded`, witness W8,
   D-PI126) — so a mixed old-producer/new-consumer deployment fails closed, not open.
3. **No downgrade/injection path**: NuGet versions are immutable; `0.1.0-preview.7`
   is semver-greater than all published previews and was verified free on all 7 IDs
   (D-PR118), so resolution always prefers the qualified candidate when requested.

Conclusion: no insecure mixed-version resolution is reachable through normal NuGet
semantics. The only breaking surface is the documented Hufu v1→v2 attachment API
change (D-PR120) and the deliberate Codex behavioral hardening; both are fail-closed
directions. Migration guidance: D-PR137.

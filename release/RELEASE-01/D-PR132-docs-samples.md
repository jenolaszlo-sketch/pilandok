# D-PR132 — Documentation and sample qualification

- README updated for the candidate (D-PR123): version table + install commands →
  `0.1.0-preview.7` for all 7; test count → 1,341; publication status honestly marked
  **disabled pending owner gate**; AGPL→Apache-2.0 license-change note added; local
  workstation path removed (would have shipped inside every nupkg).
- CHANGELOG: `## 0.1.0-preview.7 (release candidate; NOT yet published)` section.
- **Doc/sample compile + run against the candidate packages only**: the two in-repo
  samples (`samples/Penghou.Qingniao.Sample`, `components/guihua/samples/
  Penghou.Guihua.Sample`) were rebuilt as package-only projects against the isolated
  feed at `0.1.0-preview.7` (source-mapping config) and **executed**: both exit 0
  (`logs/rel01-docsample-*.log`) — Qingniao sample reaches terminal `Completed`;
  Guihua sample completes design fingerprint → patch → artifact publish.
- In-repo samples also compile as part of the solution build (D-PR128 build).
- No doc overclaim found: README/SECURITY.md/CHANGELOG consistent with D-PR108/109
  (no sandbox / exactly-once / MAC claims).

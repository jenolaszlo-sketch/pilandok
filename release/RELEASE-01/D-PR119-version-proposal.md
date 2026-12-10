# D-PR119 — Unified release version proposal

**Proposal: `0.1.0-preview.7` for all seven packages (unified).**

Rationale:

- Semver preview increment over the highest published preview in each family
  (preview.6 for Qingniao family, preview.2 for Guihua family); `0.1.0-preview.7`
  is free on all seven IDs (D-PR118), so no collision with immutable published
  versions.
- Unified versioning matches the actual dependency architecture: internal
  project references pack as same-version package dependencies, so one coordinated
  version gives a consistent closure (Abstractions 0.1.0-preview.7 → Qingniao/Codex/
  Hufu → Guihua → Zhinu/Baize).
- The release contains security-required behavioural changes (D-PR120) but no
  stable-API break; preview designation is appropriate and is not treated as a
  security exemption (commission §5).
- No version is reserved, tagged or published by this proposal.

Alternative considered: per-family versions (Qingniao .preview.7, Guihua
.preview.3) — rejected: the packages form one platform release and unified
versioning simplifies dependency closure and consumer guidance.

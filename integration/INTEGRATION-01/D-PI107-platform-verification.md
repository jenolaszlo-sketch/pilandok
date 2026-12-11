# D-PI107 — Platform architecture and dependency verification

Executed at integration branch head `1ce8d29` (code identical to `be6f1a8`).

## Package projects (7/7 packable, verified)

| Project | Path | TFMs | Packable |
| --- | --- | --- | --- |
| Penghou.Qingniao | src/Penghou.Qingniao | net8.0;net10.0 | yes |
| Penghou.Qingniao.Abstractions | src/Penghou.Qingniao.Abstractions | net8.0;net10.0 | yes |
| Penghou.Qingniao.Codex | src/Penghou.Qingniao.Codex | net8.0;net10.0 | yes |
| Penghou.Qingniao.Hufu | src/Penghou.Qingniao.Hufu | net8.0;net10.0 | yes |
| Penghou.Guihua | components/guihua/src/Penghou.Guihua | net8.0;net10.0 | yes |
| Penghou.Guihua.Baize | components/guihua/src/Penghou.Guihua.Baize | net8.0;net10.0 | yes |
| Penghou.Guihua.Zhinu | components/guihua/src/Penghou.Guihua.Zhinu | net8.0;net10.0 | yes |

## Dependency graph

- `Penghou.Qingniao.Codex` → `Penghou.Qingniao` (runtime) → `Penghou.Qingniao.Abstractions`.
- `Penghou.Qingniao.Hufu` → `Penghou.Qingniao.Abstractions` (data-only authority seam; no dependency on Codex).
- Guihua family (`Guihua`, `Guihua.Baize`, `Guihua.Zhinu`) is independent of the Qingniao family.
- Test projects reference their corresponding production project only; samples reference packages by project reference.
- Verified by building `Pilandok.slnx` (restore + build exit 0) — no cycles, no missing references.

## Repository-level configuration

- Version `0.1.0-preview.6` for all packages (`Directory.Build.props`); `TreatWarningsAsErrors`, `Deterministic`, SourceLink, symbol packages (`snupkg`), package validation enabled.
- License `Apache-2.0` (LIFECYCLE-01 Amendment 01) on all packable projects.
- `Penghou.Qingniao.Hufu` public API is entirely unshipped (preview API); the
  SECURITY-02 `Encode`/`Decode`/`TryResolve` change is a documented
  preview-breaking change (CHANGELOG).
- CI: `ci.yml` active; `publish.yml.disabled` present and disabled (triggers on
  `v*` tags / workflow_dispatch only; not activated).
- No nested `AGENTS.md` anywhere; root `AGENTS.md` created in Phase G (D-PI131).

## Inconsistencies introduced by integration

None — the integration base is a linear descendant of `main`; `git diff main..HEAD`
contains only SECURITY-01/SECURITY-02 work plus this commission's additions.
Nothing inherited from accepted predecessors was altered.

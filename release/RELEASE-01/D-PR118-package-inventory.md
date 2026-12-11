# D-PR118 — Public package inventory and version availability (re-verified 2026-12-10)

Direct queries against `https://api.nuget.org/v3-flatcontainer/`:

| Package ID | Published versions | Latest | `0.1.0-preview.7` free? |
| --- | --- | --- | --- |
| Penghou.Qingniao | preview.1–6 | 0.1.0-preview.6 | **yes** |
| Penghou.Qingniao.Abstractions | preview.1–6 | 0.1.0-preview.6 | **yes** |
| Penghou.Qingniao.Codex | preview.3–6 | 0.1.0-preview.6 | **yes** |
| Penghou.Qingniao.Hufu | preview.4–6 | 0.1.0-preview.6 | **yes** |
| Penghou.Guihua | preview.1–2 | 0.1.0-preview.2 | **yes** |
| Penghou.Guihua.Zhinu | preview.1–2 | 0.1.0-preview.2 | **yes** |
| Penghou.Guihua.Baize | preview.1–2 | 0.1.0-preview.2 | **yes** |

External dependencies pinned in csproj all resolve publicly at ≤ latest
(Fuwen preview.11 ≤ preview.20; Hufu preview.10 ≤ preview.11; Zhinu preview.14 ≤
0.2.0-preview.10; Baize preview.6 ≤ preview.7; Scriban 7.2.5 ≤ 7.6.1). No package is
deprecated/unlisted. Repository tags v0.1.0-preview.1–6 exist; no GitHub releases.
Ownership: single GitHub account (jenolaszlo-sketch); publication prerequisites are
the owner's NuGet API key + the (currently disabled) publish workflow — not inspected
further per withhold.

# D-PR103 — Canonical and candidate baseline report

## Verified remote baseline (2026-12-10)

| Item | Verified value |
| --- | --- |
| Remote | `https://github.com/jenolaszlo-sketch/pilandok` |
| Visibility / default branch / license | public / `main` / Apache-2.0 |
| `main` | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` |
| commission/pilandok-security-01 | `366fe2d…` |
| commission/pilandok-security-02 | `be6f1a8…` |
| commission/pilandok-integration-01 | `6628216…` (sealed) |
| commission/pilandok-architecture-01 | `eb04cd9…` |
| RELEASE-01 branch | `commission/pilandok-release-01` created at `6628216`, clean tree |
| PRs | #1, #2, #3 open drafts (unchanged) |
| Tags / releases | v0.1.0-preview.1–6 + guihua tags; no GitHub releases |
| Active workflows | `ci.yml` only; `publish.yml.disabled`, `mutation.yml.disabled` present but inactive |
| NuGet public state | Qingniao + Abstractions preview.1–6; Codex preview.3–6; Hufu preview.4–6; Guihua/Zhinu/Baize preview.1–2; **`0.1.0-preview.7` free on all seven IDs** |
| External deps resolvable | Fuwen preview.11, Fuwen.Compiler preview.11, Fuwen.Zhinu preview.11, Hufu preview.10, Zhinu preview.14, Baize* preview.6, Scriban 7.2.5 — all ≤ latest published |
| Repo content | LICENSE, NOTICE, COPYRIGHT, README.md, SECURITY.md, CHANGELOG.md, AGENTS.md, PublicAPI.Shipped/Unshipped per package, samples/, docs/, mutation/ governance |

## Change since INTEGRATION-01 sealing

None detected: remote heads, tags, PRs, workflows, releases and NuGet inventory are
exactly the state recorded in D-PR102/D-PI145. The only new object is the RELEASE-01
branch itself.

## Recoverable starting baseline

- Branch point: `6628216` (immutable, on remote).
- Recovery path: fresh clone + checkout branch (proven by INTEGRATION-01 D-PI139);
  repeated in Phase F.7 for the RELEASE-01 head.
- Evidence mirrors under `D:\projects\pilandok\` with verified hashes.

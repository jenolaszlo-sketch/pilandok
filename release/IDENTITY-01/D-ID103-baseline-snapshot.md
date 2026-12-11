# D-ID103 — Repository and recoverable baseline snapshot (2026-12-10)

| Item | Value |
| --- | --- |
| Remote | `https://github.com/jenolaszlo-sketch/pilandok` |
| Visibility / default branch / license | public / `main` / Apache-2.0 (unchanged; not modified by this commission) |
| `main` | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` |
| Sealed RELEASE-01 branch (NOT modified) | `commission/pilandok-release-01` @ `1ac6addc71313426cecff26a0882c48d459cb1cf` |
| New commission branch | `commission/pilandok-identity-01` created at `1ac6add…` in fresh clone `D:\temp\pilandok-id01\pilandok` (clean tree) |
| Other branches | security-01 `366fe2d`, security-02 `be6f1a8`, integration-01 `6628216`, architecture-01 `eb04cd9`, `codex/aaaw-m1-qingniao`, `guihua/main` — all untouched |
| PRs | #1 `366fe2d`, #2 `be6f1a8`, #3 `6628216`, #4 `1ac6add` — all open drafts, base `main`, untouched |
| Tags / releases | `v0.1.0-preview.1–6`, `guihua/v0.1.0-preview.1–2`; zero GitHub releases — unchanged |
| Workflows | `.github/workflows/ci.yml` active; `publish.yml.disabled`, `mutation.yml.disabled` inactive; legacy `components/guihua/.github/workflows/*.disabled` inactive |
| Branch protection | none configured (HTTP 404) — unchanged |
| NuGet | old IDs published (Qingniao .1–6 etc.); **all 7 new Pilandok IDs return 404 = free** (D-ID106) |
| Version in tree | `0.1.0-preview.7` (root + guihua props) |
| Working-tree baseline | build exit 0 (0 errors); test exit 0 — 467×2 Qingniao, 134×2 Codex, 29×2 Hufu, 55+20+6 Guihua = **1,341 passed, 0 failed** |

Recovery path: fresh clone + checkout branch (proven in RELEASE-01 D-PR134; branch is pushed only after Phase H seal — until then the branch exists locally and the sealed head `1ac6add` on the remote is the recoverable base).

# D-ID119 — Phase C/D gate summary (G-ID03, G-ID04)

| Gate item | Evidence | Result |
| --- | --- | --- |
| G-ID03 restructure is history-preserving, normative layout reached | D-ID111, D-ID112 | **PASS** — 16 `git mv` dir moves + 15 csproj renames + 2 removals; `components/` gone; guihua docs rescued to `docs/history/guihua/` |
| G-ID03 build green after restructure | D-ID114 | **PASS** — 0 warnings / 0 errors, Release, both TFMs |
| G-ID03 tests equal baseline | D-ID114 | **PASS** — 1,341/0/0, identical per-assembly distribution to RELEASE-01 |
| G-ID04 no residual old identity in migrated scope | D-ID113, D-ID115 | **PASS** — 285 files scanned, 0 residuals; 0 old-identity directories; checker exits 0 |
| G-ID04 residuals are classified KEEP | D-ID116 | **PASS** — contract strings (`qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.*`) + external deps (`Penghou.Fuwen/Baize/Zhinu/Hufu`, Scriban) inventoried with locations |
| G-ID04 per-project identity correct | D-ID117 | **PASS** — PackageId/assembly/namespace table verified; PublicAPI baselines rewritten and analyzer-clean |
| G-ID04 tooling/workflows normalized, disabled ones stay disabled | D-ID118 | **PASS** — ci.yml paths/filters/dirs; publish/mutation `.disabled` untouched in activation; mutation configs renamed; runner logs retargeted to `release/IDENTITY-01/logs/mutation` |
| Withholds respected in C/D | D-ID101 §withholds | **PASS** — sealed branch untouched, no push yet, no publish/tag/PR actions, no workflow activation, no functional changes (diff is moves + mechanical replacement only) |

Phase C/D complete. Committed as the Phase C/D commit on
`commission/pilandok-identity-01`. Next: Phase E (D-ID120–125, docs/metadata).

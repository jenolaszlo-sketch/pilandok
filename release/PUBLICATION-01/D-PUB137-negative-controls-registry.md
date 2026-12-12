# D-PUB137 — Negative controls + registry/metadata inspection (Phase G)

**Date:** 2026-12-12 (UTC) · All negative controls use nuget.org-only `NuGet.config` + isolated cache.

## Negative controls (must fail)
| Control | Project refs | Expected | Result |
|---|---|---|---|
| NC-G1 legacy ID at new version | `Penghou.Qingniao 0.1.0-preview.7` | restore fails NU1102 | **PASS** — `error NU1102: Unable to find package Penghou.Qingniao (>= 0.1.0-preview.7); Found 6 version(s) in nuget.org [Nearest: 0.1.0-preview.6]`, exit 1 (`phaseG-nc-g1.log`) |
| NC-G2 mixed old+new identity | `Pilandok.Execution 0.1.0-preview.7` + `Penghou.Qingniao.Abstractions 0.1.0-preview.7` | restore fails NU1102 | **PASS** — `NU1102` on the legacy ID, exit 1 (`phaseG-nc-g2.log`) |
| NC-POS positive control | `Pilandok.Execution 0.1.0-preview.7` alone | restore succeeds | **PASS** — exit 0 (`phaseG-nc-pos.log`) |

NC-G1/NC-G2 prove: no silent version substitution for legacy identities (legacy `penghou.qingniao*` remains at preview.6 max — untouched), and mixing identities fails explicitly by design.

## Registry metadata inspection (2026-12-12 ~20:30 UTC)
- Registration catalog leaf per ID (`registration5-gz-semver2/{id}/0.1.0-preview.7.json` → catalogEntry): **all 7 `listed=true`**, `published=2026-12-12T19:13:08–11Z` (exactly the run-49014662547 push window), `version=0.1.0-preview.7`.
- Flatcontainer: all 7 `index.json` = `["0.1.0-preview.7"]`; nuspec HTTP 200 (D-PUB134).
- nuget.org package pages `https://www.nuget.org/packages/Pilandok.Execution/` and `.../Pilandok.Planning.Durable/` → HTTP 200.
- Observation (accepted, non-blocking): azuresearch `q=Pilandok&prerelease=true` still returned totalHits=0 at check time — search-index lag after publish; flatcontainer/registration/downloads are the authoritative listing proofs. Re-checked at Phase H (D-PUB143).

## Verdict
G-PUB-07 verification leg PASS — negative controls behave exactly as designed; registry metadata consistent with the single publish run.

# D-ID131 — Phase F gate summary (G-ID06)

| Gate item | Evidence | Result |
| --- | --- | --- |
| publish.yml.disabled rewritten for 7 new IDs, dependency order, availability + integrity steps | D-ID126 | **PASS** — still `.disabled`, triggers on nothing |
| 7 nupkg + 7 snupkg packed at 0.1.0-preview.7 into isolated feed, hashed | D-ID127 | **PASS** — 14 artifacts, SHA-256 recorded |
| nuspec/assembly/license canary clean; internal deps new IDs; external deps unchanged; README embedded | D-ID128 | **PASS** — 0 canary failures |
| Dry-run + negative controls NC-F1..F3 | D-ID129 | **PASS** — legacy IDs absent, integrity guard fires, count guard holds |
| Reproducibility: content-level identical (differ=0); byte-level = zip metadata only, same as RELEASE-01 baseline | D-ID130 | **PASS** |
| Withholds | D-ID101 | **PASS** — no publish, no tags, no releases, no workflow activation, no NuGet network writes |

Phase F complete. Next: Phase G (D-ID132–140, full requalification).

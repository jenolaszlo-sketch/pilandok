# D-ID140 — Phase G gate summary (G-ID07)

| Gate item | Evidence | Result |
| --- | --- | --- |
| Full test, both TFMs, vs 1,341 baseline | D-ID132 | **PASS** — 1,341/0/0, identical per-assembly distribution (3rd consecutive green run) |
| API equivalence old(sealed head) vs new under mapping | D-ID133 | **PASS** — 0/3,572 diff lines; 7/7 assembly headers map 1:1 |
| Package-only consumers vs isolated new feed, both TFMs | D-ID134 | **PASS** — 24/24 per TFM, exit 0; all assemblies report 0.1.0-preview.7 |
| Negative controls: legacy IDs unresolvable, mixed identity fails explicitly | D-ID134 NC-G1/NC-G2 | **PASS** — NU1102, restore exit 1 |
| Security-scope equivalence + contract strings | D-ID135 | **PASS** — 29×2 / 134×2 unchanged; `hufu-context-v2` round-trip proven; experiments build clean |
| Mutation configs renamed + M1 smoke + debt continuity | D-ID136 | **PASS** — 80.85% identical to RELEASE-01; guihua 44.69% debt → Pilandok.Planning scope |
| Branch pushed + draft PR + hosted CI both OS | D-ID137 | **PASS** — run 48738365191 success; check-runs 149824242023/149824242595 success |
| Fresh-clone recovery | D-ID138 | **PASS** — clone @92fb979, checker PASS, build 0/0, tests 1,341/0 |
| Withholds | D-ID139 | **PASS** — sealed branch, PRs #1–#4, disabled workflows, no publish/tags all untouched |

Phase G complete at commit `92fb979`. Next: Phase H (D-ID141–D-ID145) — owner gate, seal, mirror, manifest extension, stop.

# D-PR104 — Release acceptance traceability plan

| # | Mandatory requirement | Admitted predecessor evidence | New verification in RELEASE-01 | Acceptance criterion |
| --- | --- | --- | --- | --- |
| 1 | Predecessor evidence admitted + integrity | D-PR102, manifest re-verify 138/138 | D-PR103 | all hashes match; qualifications carried, not discharged |
| 2 | Canonical topology intact | D-PI104, D-PR103 | remote re-verify at seal | main/PRs/tags unchanged |
| 3 | Consolidated architecture, no stale contradictions | D-PA*, D-PS18–20, D-PI109–112 | D-PR105–110 (Phase B) | one coherent spec; freeze-eligibility recommendation issued (not executed) |
| 4 | Execution profiles defined; weaker configs distinguishable | D-PI111, D-PS… security docs | D-PR108 | S1 qualified profile + explicit compat modes; no silent inheritance of S1 claims |
| 5 | Hufu trust contract honest (no MAC claim) | D-PS F7 tests, D-PI126 W8, non-MAC test | D-PR109 | properties list matches implementation; keyed auth = unsupported |
| 6 | Mutation evidence adjudicated | D-PI119–128 | D-PR111–116 (Phase C) | numeric reconciliation incl. 44 timeouts; P0=0 independently reviewed; MUT disposition |
| 7 | Governance intact | AGENTS.md, policy, mutation/ | D-PR117 | all artifacts present on branch; workflows disabled |
| 8 | Public API/package compat | PublicAPI files, D-PI134 | D-PR118–122 (Phase D) | changes classified; version 0.1.0-preview.7 free; dependency closure verified |
| 9 | Immutable candidate packages at public version | D-PI137 (.local pack) | D-PR123–126 (Phase E): pack at 0.1.0-preview.7 into isolated feed | 7 packages, hashes, content inspection, reproducibility classified |
| 10 | Cross-platform + full regression | D-PI135/136/139, D-PI108 | D-PR127–129, F.6 CI | Windows local + ubuntu hosted CI green; counts recorded |
| 11 | Package-only consumers at public version | D-PI138 (.local) | D-PR130: fresh consumers vs 0.1.0-preview.7 feed, net8+net10 | 13/13-style checks pass, isolated cache |
| 12 | Upgrade/mixed-version compat | — | D-PR131 | no insecure mixed resolution; documented boundaries |
| 13 | Docs/examples qualified | README, docs/ | D-PR132, D-PR135–137 | examples compile/run against candidate packages |
| 14 | Recovery | D-PI139 | D-PR134: fresh clone of pushed RELEASE-01 head | identity + tests + suppression verified |
| 15 | Release ops plans reviewable | D-PI142 | D-PR138–142 | promotion/publication/post-pub plans prepared, NOT executed |
| 16 | Seal + integrity | D-PI145 procedure | D-PR143–145 | mirror + manifest recompute-verify OK |

Minimum new experimental work: one version-bump build+pack, consumer runs, CI run,
fresh-clone recovery, targeted probes only where Phase B/C find contradictions.

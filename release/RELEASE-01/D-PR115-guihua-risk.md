# D-PR115 — Guihua survivor risk assessment (44.69% scope)

615 survivors, classified by architectural relationship (per-mutant register:
INTEGRATION-01 mirror `mutants-project-guihua.csv`):

| Category | Count (approx.) | Examples | Risk |
| --- | ---:| --- | --- |
| Non-critical formatting/diagnostics (EQ-TEXT/EQ-STMT) | ~380 | planning-loop messages, log strings, status text in `PlanningLoop.cs` (158), `PlanningGraphSummary.cs` (54) | low — cosmetic |
| Platform-conditional (EQ-PLAT) | ~20 | OS-specific branches | low — covered by Ubuntu CI |
| Persistence-integrity-adjacent | ~120 | `CanonicalJsonContentHash.cs` 46 survivors incl. `OrderBy→OrderByDescending`, boolean/equality/arithmetic variants in canonicalization and byte counting; `FileSystemArtifactRepository.cs` 63 mostly statement-level; `PatchPreservationValidator.cs` 32 | **medium test debt**: not confirmed defects — killed mutants around the same files pin the core write/read/verify paths, and deterministic-output tests pass — but the hash canonicalization ordering variants deserve a scheduled perTest re-run |
| State-transition / error handling | ~80 | `PlanningArtifactCatalog.cs` 59 (incl. 8 timeouts), planning-loop status branches | low-medium — planning is not a security/execution boundary |

**Determination**: no release-blocking persistence, authorization, security or
execution-contract weakness is evidenced: Guihua performs planning only; the
security/execution contracts live in Qingniao/Codex/Hufu (P0=0, D-PR113). The
survivors are preview-acceptable test-quality debt, explicitly tracked (D-PR142
roadmap: perTest re-run of hash/repository files, concurrency-1 timeout re-run).
100%-score pursuit is explicitly not required (§6).

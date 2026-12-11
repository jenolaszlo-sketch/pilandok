# D-PR142 — Maintenance roadmap and carried obligations

Carried from INTEGRATION-01 acceptance (NOT discharged; owner-acknowledged):

| Obligation | Source | Target |
| --- | --- | --- |
| R1–R5 security residuals (host ACL prerequisite, verify→spawn TOCTOU, bare-name weak case, non-MAC attachment, keyed F7) | SECURITY-02 acceptance | keyed attachment (R5) is the next security milestone; untrusted attachment profile unsupported until then |
| L5: concurrency-1 re-run of the 44 timeout mutants (32 codex pump/IO, 12 guihua catalog) | D-PR112 | next mutation cycle |
| L6: security scopes below 90/85 targets (64.60% / 59.53% framework; P0=0) | D-PR116 | standing targets unchanged; preview exception is one-time, owner-approved |
| Guihua 44.69% mutation score; perTest re-run of hash/repository files | D-PR115 | next mutation cycle |
| L1: M4 full-repo mutation campaign | D-PR116 | scheduled |
| L2: Linux mutation leg (ubuntu runner) | D-PR116 | future capability; not claimed now |
| Mutation CI activation (prepared draft `mutation.yml.disabled`) | D-PR117 | owner decision H.5 #16 |
| Publish workflow scope fix (7 packages) | D-PR139 | before activation |
| Post-publish verification | D-PR141 | within 24h of publish |

Support policy for the preview: security issues via private channel (SECURITY.md);
breaking changes only via next preview with migration notes (D-PR137 pattern);
no LTS commitment at preview stage.

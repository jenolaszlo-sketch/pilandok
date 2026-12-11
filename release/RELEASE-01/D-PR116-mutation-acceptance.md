# D-PR116 — Mutation limitations and preview acceptance proposal

## Adjudicated limitations

| ID | Limitation | Release adjudication |
| --- | --- | --- |
| L1 | M4 full-repo campaign not executed (M1/M2/M3 executed) | acceptable for preview: every package has an executed scope; M4 remains a scheduled obligation, not claimed as passed |
| L2 | Mutation runs Windows-only; Linux covered by ordinary CI only | acceptable: EQ-PLAT mutants classified, not hidden; Linux mutation run is a future capability; **no Linux mutation qualification is claimed** |
| L5 | 44 timeout mutants (32 codex pump/IO, 12 guihua catalog) | counted as not-killed in strict ratios (D-PR112); none on a deny-guard; concurrency-1 re-run scheduled |
| L6 | Security scopes 64.60%/59.53% framework (strict 64.60%/55.99%) below 90/85 targets; P0=0 | **preview exception, explicit**: targets remain visible and unchanged; exception is risk-based (all guard mutants killed; W1–W8 semantic detection 8/8; EQ-class residuals with per-mutant rationale) and requires owner approval (H.5 #6) |
| Guihua 44.69% | D-PR115 | preview-acceptable test debt, tracked |

## Proposal (for owner decision, not self-executing)

MUT-B: risk-based preview qualification with the above explicit debt register.
The 90/85 targets are preserved as the standing requirement for future scopes;
this preview exception does not redefine them.

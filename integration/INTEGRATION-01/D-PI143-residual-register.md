# D-PI143 — Consolidated residual risk and deferred obligation register

## Carried from accepted SECURITY-02 Disposition B (contractual, GP-03)

| ID | Obligation / residual | Owner of closure | Closure path |
| --- | --- | --- | --- |
| R1 | S1: pinned-location permissions (host OS ACL; not runtime-verifiable) | deploying host owner | host hardening checklist in D-PI140 |
| R2 | Verify→spawn TOCTOU window | library + host | future: spawn with inherited handle / procfs-style pinning |
| R3 | Bare-name resolution weak case (`IsExecutableIdentityBound=false`) | host | always supply pinned absolute path |
| R4 | F7 attachment is not a MAC; consumers must revalidate context | consumer | executable test keeps this honest |
| R5 | Keyed F7 design (host-owned key, rotation, domain separation) | future commission | explicit design + executable evidence |

## New limitations admitted by INTEGRATION-01 itself

| ID | Limitation | Impact | Closure path |
| --- | --- | --- | --- |
| L1 | M4 full-repository mutation campaign not executed in this bounded session; M2 (Codex, Hufu) and M3 (Qingniao, Abstractions, Guihua) executed instead | aggregate-repo score not measured; security scopes measured | run `mutation/run-mutation.ps1 -Mode full` on a scheduled runner when authorized (workflow draft prepared, not activated) |
| L2 | Mutation runs executed on Windows + net10.0 only (MTP runner); Linux leg covered by CI smoke (D-PI136) | platform-specific mutants (e.g., case-sensitivity) classified platform-equivalent on Windows | run M2 on ubuntu-latest when the draft workflow is authorized |
| L3 | `coverage-analysis: off` in mutation configs (perTest too slow on this suite) | survivors include possibly-uncovered mutants; reported via statuses, not hidden | enable perTest for M2 scopes in scheduled runs |
| L4 | Stryker VsTest runner incompatible with xUnit v3 mutant activation (0 kills); MTP runner used instead | none after switch; recorded as tool limitation | upstream fix stryker-net#3920/#3094 |
| L5 | 32 timeout mutants in security-codex scope | reported separately from assertion-driven kills (E.2); investigated: cluster in process/IO paths under parallel load, not evidence of assertion strength | re-run those files with concurrency 1 in scheduled qualification |
| L6 | Hufu/Codex security scopes below the 90% target after baseline (55.75% / 58.87%); Phase F kills recorded in D-PI127 | residual survivors classified in D-PI122; none confirmed security-critical after remediation (owner to verify) | full M4 + perTest scheduled runs |

## Withholds (all enforced)

No publication, deployment, tagging, merge to main, PR promotion, workflow
activation, branch-protection change, evidence disposal, other-repo
modification, or successor commission.

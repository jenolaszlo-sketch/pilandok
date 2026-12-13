# D-TQ08 — Mutation execution architecture and CI strategy (Phase D, G-TQ04)

**Date:** 2026-12-13 (UTC)

## Architecture
```
.github/workflows/mutation-ci.yml   (ACTIVE — mutation only; never publishes)
  job gate:      on push/PR (paths: src/tests/mutation/slnx/props/this workflow)
    smoke job:   ordinary tests (1,341) -> `run-mutation.ps1 -Mode smoke`
                 -> upload artifact -> verify (exit-code propagated)
    witnesses:   W1 truncated JSON -> exit 1; W2 foreign commit -> exit 2;
                 W3 committed ledger -> exit 0; W4 missing component -> exit 3
  job campaign:  workflow_dispatch only: inputs {mode, os}
                 ordinary tests -> `run-mutation.ps1 -Mode <mode>`
                 -> upload artifact -> verify (exit-code propagated)
mutation/
  stryker.*.json          per-component pinned configs (7 + full)
  run-mutation.ps1        deterministic runner + manifest fingerprinting
  Verify-MutationResults.ps1  independent reconciliation (exit 0/1/2/3)
  README.md               modes + reconciliation contract
fixtures/mutation/sample-mutation-report.json   malformed-witness source
release/PILANDOK-TEST-QUALITY-01/logs/mutation/  committed evidence (manifests, logs, reports)
```

## Why this shape
- **Existing ownership**: the repository already owned native Stryker configs + a runner (IDENTITY-01); this commission extends them (missing configs, manifest, verifier, CI). No second harness, no orchestration framework added.
- **Tiering** (Phase J): Tier-1 = `ci.yml` unchanged (build/format/test/coverage/pack); Tier-2 = the `gate` jobs (smoke + 4 integrity witnesses) on every qualifying PR/push; Tier-3 = `campaign` job, owner/schedule dispatched, per component.
- **Bounded parallelism**: per-mode concurrency groups (`mutation-ci-<ref>-<mode>`) let the 7 component campaigns run as independent hosted jobs while serializing repeat runs of the same mode; `cancel-in-progress: false` keeps every run's evidence.
- **Artifacts**: every run uploads `release/PILANDOK-TEST-QUALITY-01/logs/mutation/**` (report JSON/MD/HTML, stryker log, manifest) with a deterministic name `mutation-<smoke|campaign>-<mode>-<run_id>`; selected final results are additionally **committed** to the branch (tamper-evident via git + manifest hashes + LF pinning).
- **Failure semantics**: any reconciliation failure fails the job (after the `c460126` fix removing an errant `exit 0`; see D-TQ07 §4 incident record). Ordinary-test precondition failure stops the campaign before mutation.
- **No publication coupling**: the workflow contains no push steps, no NuGet credentials, no tag handling. `publish.yml.disabled` remains disabled; workflow inventory on main unchanged.

## Baseline campaign plan (execution order dispatched concurrently)
modes: security-codex, security-authorization, project-execution, project-execution-abstractions, project-planning, project-planning-ai, project-planning-durable, full — all at commission-branch HEAD with `-Commission PILANDOK-TEST-QUALITY-01`; OS ubuntu-latest (a windows-latest verification campaign for security-codex is dispatched separately for the Phase I OS-matrix mutation leg).

## Post-remediation strategy
Re-dispatch only the affected component modes after test/implementation changes; the manifest commit binds each result to its source; comparability is asserted per component (D-TQ19).
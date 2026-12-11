# D-PI105 — Recoverable baseline and rollback procedure

## Recorded state at branch creation (2026-12-09)

| Item | Value |
| --- | --- |
| Integration branch | `commission/pilandok-integration-01` created at `be6f1a8c30674ad7095a5def43b6c4350e9d14af` |
| Original heads | main `0303e55…`, security-01 `366fe2d…`, security-02 `be6f1a8…` |
| Remote state | security-02 pushed at `be6f1a8`; integration branch pushed as new remote branch; PR #3 opened draft as qualification vehicle |
| Selected base | `be6f1a8` (tip of security-02) — linear ancestry, see D-PI104 |
| Package versions | `0.1.0-preview.6` for all seven (Directory.Build.props) |
| Workflow state | `ci.yml` active; `publish.yml.disabled` disabled |
| Working tree | clean at creation except new untracked `integration/INTEGRATION-01/` and `.config/dotnet-tools.json` |
| Tooling | .NET SDK 10.0.401; runtimes 8.0.31/9.0.20/10.0.12; dotnet-stryker 5.2.0 pinned in `.config/dotnet-tools.json` |

## Recovery procedure

1. Any commit on `commission/pilandok-integration-01` can be abandoned with
   `git reset --hard be6f1a8` (local) — the base commit is immutable on the
   remote security-02 branch.
2. If the remote integration branch must be discarded:
   `git push origin --delete commission/pilandok-integration-01`, then recreate
   from `be6f1a8`. Predecessor branches (`security-01`, `security-02`, `main`)
   are never force-pushed or deleted.
3. Disposable state under `D:\temp\pilandok-int01\` can be recreated from
   scratch; durable evidence is mirrored to `D:\projects\pilandok\integration\INTEGRATION-01\`
   and hash-bound in the manifest (D-PI145), so no evidence depends on temp.
4. Rollback of a pushed evidence commit: revert commit on the integration
   branch only; sealed predecessor evidence is never rewritten (GP-02).

## Pre-mutation baseline executed on this branch

`dotnet test Pilandok.slnx -c Release` at `be6f1a8` (integration branch head):
**1,313 executions, 0 failed, 0 skipped** — identical to the accepted
SECURITY-02 comparison values (Codex 127×2, Qingniao 467×2, Hufu 22×2, Guihua
55/20/6). Log `integ-full-solution.log` (D-PI108).

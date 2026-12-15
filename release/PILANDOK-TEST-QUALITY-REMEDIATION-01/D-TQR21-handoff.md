# D-TQR21 — Handoff Record

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Canonical identity

- Canonical repository (resolved from Git facts: common directory + remote
  `github.com/jenolaszlo-sketch/pilandok`): the registered checkout
  `D:\temp\pilandok-pub01-clone`.
- Workspace: `D:\temp\PILANDOK-TEST-QUALITY-REMEDIATION-01`.
- Branch: `commission/pilandok-test-quality-remediation-01`.
- HEAD at closure: see D-TQR25 (evidence commit log); every commit is pushed
  and `git ls-remote`-verified.
- Working tree at closure: clean (no uncommitted modifications, no untracked
  evidence files; `TEMP` redirects are outside the repository).

## 2. Preservation

- Remote branch ref matches the local HEAD exactly at every checkpoint
  (verified after each push); nothing valuable exists exclusively locally —
  the campaign artifacts are additionally mirrored under the evidence tree in
  the repository and under `D:\projects\pilandok\release/...`.
- `main` untouched; tag `v0.1.0-preview.7` untouched; publish workflow
  untracked/disabled; no worktrees or clones created by this commission;
  predecessor evidence trees inherited unchanged.

## 3. Registered environments

- Hosted mutation campaigns: GitHub Actions runner (ubuntu-latest and
  windows-latest cells) via `mutation-ci.yml` `workflow_dispatch`.
- Local: Windows host, .NET SDK 10.0.401, pwsh 7 for reconciliation scripts,
  `TEMP=D:\temp\tqr-tmp` for local test runs.

## 4. What the next owner must do

1. Decide the two open gate findings (Execution.Codex below the Critical
   gate; Planning.Durable below the Medium gate with a provable test-only
   ceiling) — see D-TQR09/D-TQR14/D-TQR24.
2. If proceeding: continue the codex survivor remediation (D-TQR13 lists the
   remaining killable set), and either authorize a production restructuring
   for durable's unreachable guards or accept a tier reclassification with
   owner authorization.
3. Only then consider preview.8 (D-TQR22) — not before, and never on this
   branch without a fresh commission.
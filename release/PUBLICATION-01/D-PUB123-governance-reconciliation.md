# D-PUB123 — Workstation lifecycle-governance reconciliation (WRLS v1.0.0)

**Date:** 2026-12-11 (UTC) · Standard: `D:\workstation-ops\workstation-toolkit\standard\WORKSTATION-REPOSITORY-LIFECYCLE-STANDARD-v1.0.0.md` (read in full, reconciled with this commission)

## Actions taken via toolkit mechanical controls (pwsh 7)
1. `RepositoryGovernance.ps1 -Mode repo-admit` on all three pilandok checkouts:
   - `D:\temp\pilandok-pub01-clone` → admitted (remote matches approved `https://github.com/jenolaszlo-sketch/pilandok.git`)
   - `D:\temp\pilandok-id01\pilandok`, `D:\temp\pilandok-rel01\pilandok` → `UnregisteredCheckout` at admit time (expected; resolved by exception below)
2. `register-canonical -Id pilandok` → canonical checkout registered as **`D:\temp\pilandok-pub01-clone`** (registry total 10). Canonical identity taken from git facts (common dir + approved remote), not directory names.
3. `register-exception -RuleRef WRLS-C1-4` (no convenience clones / no persistent side workspaces) for the two sealed predecessor checkouts, both read-only reused this commission, preservation = do-not-delete, lifetime = until PUBLICATION-01 closes:
   - `EX-195e43dd` → `D:\temp\pilandok-id01\pilandok` (IDENTITY-01 sealed workspace: feed/consumers/apidump/verify scripts)
   - `EX-26df72b2` → `D:\temp\pilandok-rel01\pilandok` (RELEASE-01 sealed workspace: patterns/scripts)
4. Run registration: `WorkspaceLifecycle.ps1 -Mode Register -Id PILANDOK-PUBLICATION-01 -Manifest D:\temp\PILANDOK-PUBLICATION-01\manifest.json` → **Registered**, receipt dir `D:\workstation-ops\workstation-toolkit\state\receipts\PILANDOK-PUBLICATION-01`. Workspace path normalized to the uppercase RUN-ID convention `D:\temp\PILANDOK-PUBLICATION-01` (schema requires `^D:\temp\[A-Z0-9][A-Z0-9-]{0,79}$`); the clone lives at the canonical-registered path `D:\temp\pilandok-pub01-clone` and is referenced by absolute path in the manifest.
5. `-Mode Preflight -Id PILANDOK-PUBLICATION-01` → **allowed=true, reasons=[]**, policy=Monitor, C floor 16.1 GB, sample: C 41.0 GB free / D 96.9 GB free / physical 2.93 GB / commit 8.89 GB. Budget declared in manifest: peak C 2 GiB, peak D 10 GiB, physical 512 MiB, commit 1 GiB, maxProcesses 12, timeout 7200 s, workers 1, class Ordinary.

## Compliance notes
- No git worktrees created anywhere; no `worktree add/prune/remove`; no `clean`/`reset --hard`/`gc`/`reflog expire`/branch deletion; no disposal invoked (`Dispose` mode is ManualOnly by design and was not used).
- All clones under `D:\temp\` per the D:-for-disposable convention; durable evidence sealed in the repo + `D:\projects\pilandok\release\PUBLICATION-01` mirror + manifest.
- Checkpoint pushes at phase boundaries verified by `git ls-remote` SHA equality (push exit code not used as evidence).
- No worktree exceptions were needed; the only exceptions registered are the two predecessor-checkout reuse exceptions above, recorded in `state\governance\governance-exceptions.json`.

## Verdict
Commission execution is registered and preflighted under WRLS v1.0.0; canonical pilandok identity = `D:\temp\pilandok-pub01-clone` ↔ `github.com/jenolaszlo-sketch/pilandok`.

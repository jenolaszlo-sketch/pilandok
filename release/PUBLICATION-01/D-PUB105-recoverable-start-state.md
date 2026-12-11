# D-PUB105 — Recoverable start state

Recorded 2026-12-11 at Phase A admission. Any interruption can be recovered from this state without remote mutation.

## 1. Workspace

- Workspace: `D:\temp\pilandok-pub01\` (scratch TEMP/TMP redirected under it during builds: `$env:TEMP=$env:TMP="D:\temp\pilandok-pub01\tmp"`)
- Clone: `D:\temp\pilandok-pub01\pilandok`, origin `https://github.com/jenolaszlo-sketch/pilandok.git`
- Branch: `commission/pilandok-publication-01` created at `main` = `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` (clean tree)
- Git identity (local config): `jenol <jenolaszlo-sketch@users.noreply.github.com>`
- Push success criterion: `git ls-remote origin` ref equals local HEAD (push output contains benign RemoteException noise).

## 2. Reusable predecessor assets (read-only)

- `D:\temp\pilandok-id01\pilandok` — IDENTITY-01 clone @ `50c0300` (qualified source), incl. `release/IDENTITY-01/`
- `D:\temp\pilandok-id01\feed` — 14 sealed artifacts (D-PUB104 §3)
- `D:\temp\pilandok-id01\consumers` — consumer harness (NuGet.config + net80/net100 + 24 checks)
- `D:\temp\pilandok-id01\apidump` — public API dump tool
- `D:\temp\pilandok-id01\verify-prefixed.ps1` — manifest recompute-verify (D-PUB103)
- `D:\temp\pilandok-rel01\` — RELEASE-01 workspace patterns (verify-all, mirror, extend-manifest, withhold-check, ci-evidence)
- Canonical evidence store: `D:\projects\pilandok` (loose tree, not a git repo): `INTEGRITY-MANIFEST.md`, `release/RELEASE-01/`, `release/IDENTITY-01/`

## 3. Environment at admission

- gh CLI authenticated (`jenolaszlo-sketch`, scopes incl. `repo`, `workflow`) — verified 2026-12-11.
- .NET SDK 10.0.401 only; runtimes 8.0.31 + 10.0.12. Never run concurrent dotnet builds. PowerShell 5.1 (script files only; `2>$null` misroutes; no `&&`).
- Disk: C: 22.0 GB free, D: 91.7 GB free. No concurrent campaigns: only idle MSBuild worker nodes (`/nodeReuse:true`) present.
- WSL2: distros `Ubuntu` and `docker-desktop` (v2, Stopped) — `Ubuntu` reserved for the Phase G independent Linux consumer leg (`wsl -d Ubuntu ...`).
- Network: nuget.org flatcontainer reachable (probes in D-PUB104).

## 4. Open item carried to Phase E/F

- **NuGet API key mechanism** (see D-PUB101 §7): no persisted key exists on this machine (bounded redacted hunt, file-names only). Expected mechanism: owner-provided `NUGET_API_KEY` process env at push time. If absent when gate G-PUB-05 is evaluated → mandatory stop ("unavailable credentials") → disposition-C path with continuation record. Key is never printed, logged, or committed; receipts show `--api-key ***`.

## 5. Recovery procedure

1. `git clone https://github.com/jenolaszlo-sketch/pilandok.git D:\temp\pilandok-pub01\pilandok` (or reuse existing clone; `git fetch origin`).
2. `git checkout commission/pilandok-publication-01` (or recreate at `main` @ `0303e55e` if the branch was never pushed).
3. Re-verify predecessors: `git ls-remote origin` vs D-PUB102 §1; `verify-prefixed.ps1` vs D-PUB103.
4. Remote state at admission is unmutated by this commission: no pushes, no PR changes, no tag/release, no workflow changes yet (Phase B performs the authorized integration).

# D-PS133 — Durable mirror procedure

## Why mirror

The candidate repository is under `D:\temp\pilandok-g5\pilandok`, a disposable
working clone. Evidence that exists only there or only under
`D:\temp\pilandok-sec02` is not durable for the owner. The durable mirror is the
existing owner-visible tree at `D:\projects\pilandok\security\` (the SECURITY-01
evidence lives there).

## Procedure

1. Create `D:\projects\pilandok\security\SECURITY-02\`.
2. Copy every `D-PS1xx-*.md` from the candidate
   `security/SECURITY-02/` to the mirror.
3. Copy the key observation logs to
   `D:\projects\pilandok\security\SECURITY-02\logs\` with their original names.
4. Copy the evidence manifest section and the package/log hashes into
   `D:\projects\pilandok\INTEGRITY-MANIFEST.md`.
5. Recompute SHA-256 for every mirrored file and compare with the manifest.
6. Write files as UTF-8 **without BOM**; verify by reading the first bytes.

## What is not mirrored

- The candidate source tree (it is the branch itself; cloning/fetching is the
  way to obtain it).
- Disposable build output, `bin`/`obj`, NuGet caches.
- The baseline worktree (removed; the commit is reachable from `main`).
- Intermediate failed-run logs that are not cited as evidence.

## Ownership

The mirror is owner-visible and must not be deleted as part of cleanup. The
temp working clone and `D:\temp\pilandok-sec02` remain execution-owned
disposable state (D-PS134).

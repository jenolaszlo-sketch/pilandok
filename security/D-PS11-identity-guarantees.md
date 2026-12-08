# D-PS11 — Actual platform guarantees (Phase E)

What the remediation can and cannot rely on, per platform. These are the
guarantees actually provided by the OS calls used — not aspirations.

## Windows

- Identity token: `win32:<volumeSerialNumber>:<fileIndexHigh/Low>` from
  `GetFileInformationByHandle` on a handle opened with
  `FILE_READ_ATTRIBUTES | FILE_FLAG_BACKUP_SEMANTICS`, share
  read/write/delete (no delete-sharing needed for later cleanup; SEC-19
  proves handles are disposed).
- On **NTFS**, volume serial + file index uniquely and stably identify a
  directory object; delete+recreate at the same path changes the file index
  (S-TARGET detection), and a junction/symlink at the path resolves through
  to the target's identity (S-ALIAS/S-WORKSPACE detection).
- On filesystems that do not maintain file indices (some FAT/exFAT
  configurations), the call may succeed with a zero/unstable index. The code
  does not detect this case explicitly; such a root is therefore **not**
  trustworthy for identity and hosts should use NTFS/ReFS roots. This is a
  recorded limitation, not a silent weakening: identity comparison still
  runs, and containment re-resolution still runs.
- Junction creation is unprivileged (`mklink /J`); symlink creation requires
  privilege/developer mode on this host (X1) — junctions are the realistic
  adversary vector and are covered.
- Path comparison is ordinal-ignore-case, matching NTFS semantics.
- No handle-relative spawn exists: `STARTUPINFO.lpCurrentDirectory` is a
  path; .NET exposes no handle-based CWD. Residual TOCTOU documented (D-PS07).

## Linux / Ubuntu

- Identity token: `unix:<st_dev>:<st_ino>` from `stat(2)` via libc P/Invoke;
  the first 16 bytes of `struct stat` are `st_dev` then `st_ino` on
  linux-x64 and linux-arm64 for both glibc and musl (verified empirically:
  S-TARGET detection passes under WSL2 Ubuntu, D-PS04).
- `st_dev`+`st_ino` uniquely identify a directory object on the same mount;
  bind mounts of the same inode share identity (acceptable: same object),
  and a delete+recreate at the same path changes the inode.
- Symlink creation is unprivileged; covered as the link vector.
- Path comparison is ordinal (case-sensitive), matching ext4 semantics.
- Admission additionally rejects a non-sticky world-writable root
  (`File.GetUnixFileMode`, SEC-12) — the POSIX-enforceable half of profile S1.
- 32-bit Linux (`IntPtr.Size != 8`) is unsupported → fails closed.
- Residual TOCTOU between verification and `exec` is not closed; profile S1
  governs it (D-PS07).

## Unsupported hosts

Any host where `WorkspaceIdentity.IsSupported` is false, or where identity
cannot be obtained for the root/workspace at admission, fails closed with
`PlatformNotSupportedException` (SEC-13, SEC-14). There is no path-only
fallback.

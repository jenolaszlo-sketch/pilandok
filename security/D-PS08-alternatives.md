# D-PS08 — Alternatives evaluation and selection (Phase D)

| Alt | Idea | Verdict | Reason |
| --- | --- | --- | --- |
| A | Path-only containment at launch (status quo plus re-resolve of stored paths) | **Rejected** | Negative control S-ALIAS/S-ROOT/S-ANCESTOR/S-TARGET spawn on baseline; path text is not identity |
| B | Refuse all temp/non-persistent roots | **Rejected** | Breaks the existing suite and legitimate hosts; does not stop substitution of an admitted root |
| C | Handle-relative process launch (spawn with a directory handle as CWD) | **Unavailable on Windows**; possible on Linux via `fchdir` before exec only in native code, not via .NET `ProcessStartInfo` | `STARTUPINFO.lpCurrentDirectory` is path-based; .NET exposes no handle-relative spawn. Residual documented in D-PS07 |
| D | OS sandbox (job object + ACL-restricted root, seccomp/landlock on Linux) | **Out of scope for Stage 1** | Requires infrastructure/privilege decisions and a separate authorization; not a bounded production-source change |
| E | Bounded combination: refusal-classification fix + retained original inputs + re-resolution + identity pinning (root, ancestors, workspace) + validated path used for launch + documented residual/profile | **Selected** | Closes all five demonstrated substitution classes on both platforms (D-PS04), fails closed on unsupported hosts, additive-only public API, no new dependencies |

## Selection per platform

- **Windows**: E with identity = volume serial number + file index
  (`GetFileInformationByHandle`), plus `mklink /J` junctions as the link
  vector (unprivileged). Case-insensitive path comparison.
- **Ubuntu/Linux**: E with identity = `st_dev` + `st_ino` (`stat` via libc,
  linux-x64/arm64, glibc and musl), symlinks as the link vector, plus the
  world-writable non-sticky root admission rule (SEC-12). Case-sensitive
  comparison.

Both platforms share the same admission/verification code path; only the
identity source differs (`WorkspaceIdentity`).

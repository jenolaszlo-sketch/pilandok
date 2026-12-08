# D-PS07 — Supported execution profiles (Phase C)

## Profile S1 (supported)

- The approved root is a **real, existing directory**, not a filesystem root.
- Root identity is pinned at admission together with its existing ancestor
  chain; workspace identity is pinned when the workspace exists at admission.
- **The approved root and all its ancestors are not writable by the
  subordinate process or by untrusted local users** other than through the
  root's own intended contents. Under this assumption, a substituted
  directory cannot be installed inside the residual verify→spawn window.
- Temp-directory roots are **not** blanket-refused (that would break the
  existing host usage and test suite); they are supported only if they satisfy
  the ancestor-writability condition. On Linux this is enforced at admission:
  a non-sticky world-writable root is rejected (`ArgumentException`,
  SEC-12); a sticky world-writable root (e.g. `/tmp`-style) is admitted
  because the sticky bit prevents replacing others' entries.
- A workspace that did not exist at admission may be created before launch;
  a workspace that existed and was deleted/recreated requires a fresh
  `CodexExecOptions` (its identity pin no longer holds — refused).

## Residual limitation (explicit)

The check→spawn TOCTOU window is **not** closed by the adapter and no OS
guarantee closes it for a path-based spawn on Windows (no handle-relative
spawn exists in .NET; `STARTUPINFO.lpCurrentDirectory` is a path). Profile S1
is the documented mitigation: with ancestors non-writable by the subordinate,
no substitution can occur inside the window. Any deployment that cannot meet
S1 is outside the supported profile and must use an OS-level boundary
(sandbox/VM/container), which is a separate commission.

## Unsupported hosts

- 32-bit Linux, non-Windows/non-Linux OSes, or a filesystem that cannot yield
  directory identity: admission **fails closed**
  (`PlatformNotSupportedException`, SEC-13/SEC-14). The adapter never falls
  back to path-only verification on such hosts.

# D-PS05 — Filesystem execution security contract (Phase C)

Normative contract for the Codex adapter's filesystem execution boundary.
This is a **containment and identity contract**, not a sandbox.

## Contract statements

1. **Admission.** `CodexExecOptions` construction admits a workspace only if
   the canonicalized workspace resolves physically to a path at or beneath
   the canonicalized approved root, with every path component resolved
   (junctions, symlinks, mount points included). Violation: `ArgumentException`
   at construction.
2. **Retention of original inputs.** The admission record privately retains
   the caller-supplied workspace and root *texts* (canonicalized once at
   admission) in addition to the resolved paths. Launch-time validation never
   re-resolves only the stored resolved path.
3. **Identity pinning.** At admission, if the approved root exists, the OS
   object identity of the root **and of every existing ancestor component**
   is captured. If the workspace exists, its identity is captured. If the host
   cannot establish identity, admission fails closed
   (`PlatformNotSupportedException`); identity is never silently skipped.
4. **Pre-launch verification.** Immediately before every spawn
   (`StartAsync` and `ResumeAsync`), the adapter re-runs admission from the
   retained original inputs and compares (a) resolved workspace/root paths
   against the admitted paths, and (b) current identities against the pinned
   identities. Any mismatch or unresolvable path is a refusal:
   `UnauthorizedAccessException` from `ValidateWorkspaceBeforeLaunch`, mapped
   by the adapter to `ExternalOperationFailure(Transport,
   "codex.workspace-refused", retryable: false)`. **No process is spawned on
   refusal.**
5. **Launch uses the validated path.** Both the `-C` argument and
   `ProcessStartInfo.WorkingDirectory` are set from the workspace returned by
   the pre-launch verification, not from any stored string.
6. **Failure classification.** Only `UnauthorizedAccessException` from the
   verification is treated as a workspace refusal. All other exceptions
   propagate unmasked. A refusal is never reported as a caller argument
   error.
7. **Scope.** The contract bounds *where* the child process starts. It does
   not confine what the child does afterwards; the child is an untrusted
   subordinate and the approved root must be writable by it by design
   (sandbox mode `workspace-write`). Filesystem isolation is **not** claimed
   from path validation.

## Explicit non-claims

- No race-freedom: the interval between verification and the OS process launch
  is not closed by the adapter (see D-PS07 for the profile that governs it).
- No handle-relative launch on Windows: `STARTUPINFO.lpCurrentDirectory` is
  path-based and .NET exposes no handle-relative spawn; the residual is
  documented, not hidden.
- No claim that identity pinning detects substitution inside the residual
  window; it detects every substitution that happened before verification.

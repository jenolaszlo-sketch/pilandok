# D-PS09 — Production-source remediation design (Phase E)

Commit `b676878` on `commission/pilandok-security-01`. Production files
changed (all under `src/Penghou.Qingniao.Codex/`):

| File | Change |
| --- | --- |
| `WorkspaceIdentity.cs` (new) | OS directory identity: Windows `CreateFileW(FILE_READ_ATTRIBUTES, FILE_FLAG_BACKUP_SEMANTICS)` + `GetFileInformationByHandle` → `win32:<volumeSerial>:<fileIndex>`; Linux `stat` P/Invoke → `unix:<st_dev>:<st_ino>` (first 16 bytes of `struct stat`, valid on linux-x64/arm64 glibc+musl). `IsSupported` gate; null on failure so callers fail closed |
| `WorkspaceAdmission.cs` (new) | `IWorkspaceIdentitySource` seam; `WorkspaceAdmission.Create` (resolve+validate, Linux world-writable-non-sticky root rule, ancestor-chain capture, workspace identity capture, fail-closed `PlatformNotSupportedException`); `VerifyBeforeLaunch` (re-resolve retained original inputs, compare admitted paths, compare pinned identities, `UnauthorizedAccessException` on mismatch) |
| `CodexExecOptions.cs` | Retains an admission record; canonicalizes and retains original inputs; exposes resolved `WorkspaceDirectory`/`ApprovedWorkspaceRoot` as before; adds **additive** `IsWorkspaceIdentityBound`; `ValidateWorkspaceBeforeLaunch()` now verifies containment **and** identity from the original inputs and refuses with `UnauthorizedAccessException` |
| `CodexExecAdapter.cs` | `EnsureWorkspaceForLaunch` now returns the validated workspace and catches **only `UnauthorizedAccessException`** → `codex.workspace-refused` (Transport, non-retryable); called inside the launch critical section in `ResumeAsync` and in `RunStartAsync` before `BuildInvocation`; `BuildInvocation(resumeThreadId, workspace)` uses the validated workspace for both `-C` and `CodexProcessInvocation.WorkingDirectory` |
| `WorkspacePathResolution.cs` | `SplitComponents` widened `private`→`internal` (no behavior change) |
| `PublicAPI.Unshipped.txt` | one additive entry: `CodexExecOptions.IsWorkspaceIdentityBound.get` |

## Behavior contract after remediation

- Construction-time validation semantics unchanged (`ArgumentException` for
  bad paths/escapes) — existing construction-time tests unaffected.
- Launch-time refusal type unchanged in name (`UnauthorizedAccessException`
  from `ValidateWorkspaceBeforeLaunch`), now actually produced for identity
  and alias mismatches; the adapter classifies it precisely (D-PS10).
- No constructor parameters added; no existing API removed; package
  validation (`EnablePackageValidation`) passes (D-PS13).

## Test surface

- `CodexWorkspaceTests.cs`: the five historical skip methods replaced by real,
  cross-platform tests (D-PS17).
- `CodexExecAdapterTests.cs`: the architectural skip stub replaced by
  `StartAsync_refuses_workspace_that_escaped_after_admission`, asserting
  `codex.workspace-refused` + zero spawns + no handle capture.
- `CodexWorkspaceSecurityTests.cs` (new): SEC-01…SEC-20 (D-PS15).
- `experiments/security-01/`: negative-control harness + runner (D-PS04).

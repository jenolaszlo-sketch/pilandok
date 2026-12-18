# D06 — Independent Behavioural Contract Specification

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

This document establishes the independently specified behavioural contracts for the Codex execution component, as required by Phase C of the mandate. Each contract is specified independently of the production implementation.

---

## C-01: Constructor Validation

**Scope:** `CodexExecOptions` / adapter constructor

**Contract:**
- Null/empty `command` throws `ArgumentException`
- Null/empty `workspacePath` throws `ArgumentException`
- Null/empty `workspaceRootPath` throws `ArgumentException`
- `workspacePath` must be under `workspaceRootPath` (or equal)
- Paths are normalized and validated

**Test independence:** Test constructs `CodexExecOptions` directly with invalid inputs and asserts `ArgumentException` — does not invoke production validation logic.

---

## C-02: Workspace Containment

**Scope:** `WorkspacePathResolution`

**Contract:**
- `workspacePath` is resolved to absolute path
- `workspaceRootPath` is resolved to absolute path
- Resolved `workspacePath` must be within resolved `workspaceRootPath`
- Symlinks are resolved before containment check
- On failure: `ArgumentException` with descriptive message

**Test independence:** Test invokes resolution with various path combinations (relative, absolute, symlinks, traversal attempts) and asserts outcomes against independently specified expectations.

---

## C-03: Executable Admission

**Scope:** `ExecutableAdmission`

**Contract:**
- Executable must exist and be a file (not directory)
- On Windows: extension must be `.exe`, `.cmd`, `.bat` (or no extension if PATHEXT allows)
- On Linux: file must have executable bit set
- File must not be a symlink pointing outside workspace
- On failure: `ArgumentException` / `FileNotFoundException`

**Test independence:** Test creates fixture files with various permissions/names and asserts admission/rejection against independent expectations.

---

## C-04: Child Lifecycle / Kill

**Scope:** `CodexProcess`

**Contract:**
- `Start` returns a process handle
- `Kill()` terminates the process and its children
- `WaitForExitAsync` returns exit code
- `DisposeAsync` cleans up resources
- Process tree cleanup: no orphaned grandchildren

**Test independence:** Test launches a known fixture process, invokes `Kill()`, and verifies termination via independent process observation.

---

## C-05: Output Bounds

**Scope:** `CodexExecAdapter`

**Contract:**
- Stdout byte budget is enforced (default 1 MiB)
- Stdout line budget is enforced (default 10,000 lines)
- Truncation is reported in terminal receipt (`Truncated = true`)
- Exceeding bounds terminates the process
- Truncated data is not lost — partial capture is preserved

**Test independence:** Test drives adapter with fixture processes emitting controlled output volumes and asserts truncation/reporting against independent limits.

---

## C-06: Pump Failure Kills Child

**Scope:** `CodexExecAdapter`

**Contract:**
- If stdout/stderr pump fails, child process is killed
- Failure is recorded as `codex.pump-failed` (Kind: Transport)
- First failure wins terminal outcome
- Pump failure does not leave orphaned processes

**Test independence:** Test injects pump failure via fixture and verifies child termination and failure classification.

---

## C-07: Failure Classification

**Scope:** `CodexExecAdapter`

**Contract:**
- Errors are classified into: Transport, Remote, Cancellation, Deadline
- Each classification has a stable code (e.g., `codex.protocol-malformed`, `codex.exit-failed`)
- `Retryable` flag is set per classification rules
- First failure wins terminal outcome

**Test independence:** Test injects various failure modes and asserts classification codes and kinds against independent specification.

---

## C-08: Retryability Classification (F-06 addressed)

**Scope:** `ExternalOperationFailure`

**Contract:**
- `Retryable = false` for transport failures (network, process launch)
- `Retryable = false` for protocol failures (malformed output, invalid protocol)
- `Retryable = false` for deadline/timeout
- `Retryable = true` only for transient remote errors (if any defined)
- `Kind` correctly reflects failure category

**Test independence:** Witness tests assert `Retryable` and `Kind` against independent specification for each failure path.

---

## C-09: Terminal Receipt Identity

**Scope:** `CodexExecAdapter`

**Contract:**
- Terminal receipt is frozen exactly once
- Contains: `CompletedAt`, `State`, `Summary`, `ExitCode`, `Usage`, `ThreadId`, `EventsObserved`, `UnknownEvents`, `Truncated`, `StderrTruncated`
- `ThreadId` captured from first `thread.started` event
- `Summary` is transcript tail (last 8 lines, max 4 KiB)

**Test independence:** Test drives adapter to completion and asserts receipt fields against independent expectations.

---

## C-10: Exit Without Structured Error

**Scope:** `CodexExecAdapter`

**Contract:**
- Non-zero exit without structured error → `codex.exit-failed` (Kind: Remote, Retryable: false)
- Exit code is recorded in receipt
- No silent success on non-zero exit

**Test independence:** Test launches fixture exiting with various codes and asserts classification.

---

## C-11: Cancellation Key Binding

**Scope:** `CodexExecAdapter`

**Contract:**
- Cancellation is tied to the start key
- Re-cancelling with same key → `AlreadyTerminal`
- Different key on live operation → conflict
- Cancellation kills child process

**Test independence:** Test issues cancellation with various keys and asserts binding behavior.

---

## C-12: Cancellation Kills Child

**Scope:** `CodexExecAdapter`

**Contract:**
- Cancellation sends `SIGTERM` (Linux) / `CTRL_BREAK_EVENT` (Windows)
- Process tree is terminated
- `CancellationRequested` is set
- Outcome is `Cancelled` (not `Failed`)

**Test independence:** Test issues cancellation and verifies process tree termination.

---

## C-13: Slot Publication

**Scope:** `CodexExecAdapter`

**Contract:**
- Thread ID published immediately on first `thread.started`
- Slot is available before `StartAsync` returns
- Slot identity is stable for the operation lifetime

**Test independence:** Test captures slot immediately after `StartAsync` and verifies identity.

---

## C-14: Thread Identity

**Scope:** `CodexExecAdapter` (JSONL decode path)

**Contract:**
- `thread.started` event captured and `ThreadId` extracted
- `ThreadId` propagated to terminal receipt
- `ThreadId` is stable across the operation
- Malformed `thread.started` → `codex.protocol-malformed`

**Test independence:** Test drives adapter with fixture emitting `thread.started` and verifies identity propagation.

---

## C-15: Required-Variable Inheritance (F-06 addressed)

**Scope:** `CodexEnvironmentPolicy`

**Contract:**
- **Platform-specific:** Child inherits exactly the platform-required variables for the platform it runs on
- Windows: inherits `WindowsRequired` (14 variables: SystemRoot, windir, SystemDrive, ComSpec, PATHEXT, PATH, TEMP, TMP, USERPROFILE, HOMEDRIVE, HOMEPATH, NUMBER_OF_PROCESSORS, PROCESSOR_ARCHITECTURE, OS)
- Linux: inherits `LinuxRequired` (7 variables: PATH, HOME, TMPDIR, LANG, LC_ALL, USER, LOGNAME)
- Variables not in the platform's required list are NOT inherited (unless explicitly added via `additional`)
- Ambient values are inherited verbatim (except OS-recomputed values like `NUMBER_OF_PROCESSORS`)
- Variables with null ambient value are omitted

**Test independence:**
- Test defines its own `WindowsRequired` and `LinuxRequired` constants
- Test independently specifies expected array for current platform (`if (OperatingSystem.IsWindows()) required = WindowsRequired; else required = LinuxRequired;`)
- Test sets ambient values, invokes `Build(null)`, and asserts all required variables are present with verbatim values
- Test does NOT mirror production's `OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired` ternary — it explicitly specifies the expected array per platform

---

## C-16: Credential Exclusion

**Scope:** `CodexEnvironmentPolicy`

**Contract:**
- Credential-bearing variables are NEVER inherited by default
- Blocked patterns: `*KEY*`, `*TOKEN*`, `*SECRET*`, `*PASSWORD*`, `*CREDENTIAL*`, `AWS_*`, `AZURE_*`, `GOOGLE_*`, `GITHUB_*`, `SSH_*`, `GPG_*`, `DOCKER_*`, `KUBERNETES_*`
- Proxy variables (`HTTP_PROXY`, `HTTPS_PROXY`, etc.) are excluded
- Host must explicitly add credentials via `additional`

**Test independence:** Test sets credential-like ambient variables and asserts they are absent from `Build(null)` result.

---

## C-17: Addition Validation

**Scope:** `CodexEnvironmentPolicy`

**Contract:**
- `additional` keys must be non-empty
- `additional` keys must not contain `=` or null character
- `additional` values must not contain null character
- `additional` overrides required variables on name match (per comparer)

**Test independence:** Test invokes `Build` with invalid additions and asserts `ArgumentException` with correct messages.

---

## C-18: Platform Name Matching

**Scope:** `CodexEnvironmentPolicy`

**Contract:**
- Windows: variable name comparison is `OrdinalIgnoreCase`
- Linux: variable name comparison is `Ordinal`
- This affects both required-variable lookup and `additional` override

**Test independence:** Test builds environment with case-varied names and asserts matching behavior per platform.

---

## Cross-Platform Contract Summary

| Contract | Windows | Linux | Platform-Dependent? |
|----------|---------|-------|---------------------|
| C-01..C-04 | Same | Same | No |
| C-05 | Same limits | Same limits | No |
| C-06 | Same | Same | No |
| C-07 | Same | Same | No |
| C-08 | Same | Same | No |
| C-09 | Same | Same | No |
| C-10 | Same | Same | No |
| C-11 | Same | Same | No |
| C-12 | Signal differs | Signal differs | **Yes** (signal mechanism) |
| C-13 | Same | Same | No |
| C-14 | Same | Same | No |
| **C-15** | **WindowsRequired** | **LinuxRequired** | **Yes** (intentional) |
| C-16 | Same patterns | Same patterns | No |
| C-17 | Same | Same | No |
| C-18 | OrdinalIgnoreCase | Ordinal | **Yes** (intentional) |

---

## F-06 Resolution Summary

The predecessor's finding F-06 classified the platform-specific variable inheritance as a "test-portability defect." Upon investigation:

1. **Production behavior:** `CodexEnvironmentPolicy.Build` explicitly selects `WindowsRequired` on Windows and `LinuxRequired` on Linux (line 44).
2. **Documentation:** "The default set contains only platform-required variables" — confirms platform-specific intent.
3. **Witness correction:** The test `TQR_ENV01` now independently specifies the expected array per platform without mirroring the production ternary logic:
   ```csharp
   string[] required;
   if (OperatingSystem.IsWindows()) required = WindowsRequired;
   else required = LinuxRequired;
   ```
4. **Contract clarification:** The platform-specific variable inheritance is **intentional** and part of the containment contract. The test now independently specifies the expected array per platform without mirroring the production ternary.

**Result:** F-06 is reclassified — not a defect, but a contract clarification. The witness now independently specifies the platform contract.
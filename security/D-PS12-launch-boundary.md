# D-PS12 — Launch boundary wiring after remediation (Phase E)

## `StartAsync` path

1. Null/cancellation checks.
2. Idempotency binding by key attaches to an existing tracked launch without
   spawning.
3. `RunStartAsync`: `var workspace = EnsureWorkspaceForLaunch();` **before**
   `BuildInvocation`; `EnsureWorkspaceForLaunch` calls
   `options.ValidateWorkspaceBeforeLaunch()` and maps only
   `UnauthorizedAccessException` → `codex.workspace-refused`
   (Transport, non-retryable). Any other exception propagates.
4. `BuildInvocation(resumeThreadId, workspace)`: `-C <workspace>` and
   `CodexProcessInvocation.WorkingDirectory = <workspace>` both come from the
   freshly validated value — never from `options.WorkspaceDirectory` stored
   text.
5. Only then `processes.Start(invocation)`; spawn failures are mapped as
   before.

## `ResumeAsync` path

Inside `lock (launchGate)`, with the slot published before the launch and no
awaits between verification and spawn:
`var workspace = EnsureWorkspaceForLaunch(); var invocation =
BuildInvocation(threadId, workspace);` — same mapping, same ordering.

## Ordering guarantees actually provided

- Verification and spawn are in the same synchronous critical section on the
  resume path; on the start path verification immediately precedes
  `BuildInvocation` and the spawn in `RunStartAsync` with no intervening
  await.
- No process is spawned when verification refuses (SEC-11, SEC-15:
  `factory.Spawns == 0`, no handle captured).
- The residual interval between `ValidateWorkspaceBeforeLaunch()` returning
  and the OS `CreateProcess`/`exec` is **not** zero and is governed by profile
  S1 (D-PS07); no race-free claim is made.

# D-PS131 — Environmental limits and deviations

| Limit | Effect | Handling |
| --- | --- | --- |
| `C:\Windows\TEMP` is not writable/usable for the build account | Tests/builds fail with access-denied temp errors, reproducible on clean baseline `366fe2d` | Set `TEMP=TMP=D:\temp\pilandok-sec02\tmp` for all builds/tests; **no machine-wide permission changes** |
| PowerShell 7.6 absent | Workstation toolkit lifecycle scripts unusable | Manual disposable-directory procedure (create/clean under `D:\temp\pilandok-sec02`), recorded here; no toolkit claim |
| No native Ubuntu host | Local Linux is WSL2 with .NET 10 only | WSL `-f net10.0` supplementary; hosted `ubuntu-latest` CI authoritative |
| `codex` CLI not installed | F3 real-CLI stdin probe not executable locally | Documented upstream stdin form + real synthetic children + package consumer; 0.157.0 live proof explicitly marked as predating the change |
| Windows symlink creation requires privilege | SEC21c may skip on unprivileged Windows | Test records the limit and returns; Linux CI/WSL executes the link case; identity/hash substitution covered by SEC21/21b |
| Concurrent `dotnet pack` + coverage | Transient `NETSDK1064` package-resolution errors; one partial pack (5/7) | Re-ran sequentially after `dotnet restore`; final pack 7/7, final coverage 7/7; partial outputs discarded |
| WSL builds share the Windows workspace | Must not run Windows and WSL builds concurrently | Runs were sequenced |
| Hosted CI queue latency | CI status not immediate at writing time | Final status recorded in D-PS122 when the run completes; no merge or promotion depends on it |
| Windows CI timing flake in a pre-existing concurrency test | `Concurrent_attached_start_is_released_when_spawn_is_cancelled` once saw its 5 s spawn gate time out under load, turning the expected `OperationCanceledException` into `spawn-failed` | Test gate now waits on the test token with no wall-clock timeout and surrounding waits use 30 s; 25 consecutive local runs pass; recorded in the commit that fixes it |

## What is *not* a deviation

- Using `D:\temp` for disposable work is the workstation's approved pattern.
- The `.NET 8`/`10` dual-target evidence is real on Windows; only the Linux
  local leg is narrower, and that is stated.
- No test was skipped to obtain green results; the only conditional path is
  SEC21c's link-creation privilege check, which is reported in the log.

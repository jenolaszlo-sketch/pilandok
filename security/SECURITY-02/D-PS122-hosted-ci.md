# D-PS122 — Integrated qualification: hosted CI (both operating systems)

## Vehicle

Draft PR #2 (`PILANDOK-SECURITY-02: adjacent execution-boundary findings F1-F7
(qualification vehicle; do not merge)`), base `main`, head
`commission/pilandok-security-02`. It is the hosted-CI vehicle only; it is not
merged, and PR #1 is untouched.

## Workflow

`.github/workflows/ci.yml`: matrix `ubuntu-latest` and `windows-latest`, .NET 8
and .NET 10, repository-provided temp preparation, build, test, coverage,
pack, and the same gates used locally.

## Result at the final head

Final head `d6f6f16353237b78185889869872af6f500efb1d`, CI run
`https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48253779185`:

| Job | Result |
| --- | --- |
| `build-test-pack (ubuntu-latest)` | success (all build/test/coverage/pack steps green) |
| `build-test-pack (windows-latest)` | success (all build/test/coverage/pack steps green) |

## Run history (recorded for transparency)

| Head | Run | Outcome |
| --- | --- | --- |
| `0f2f9df` | 48250326233 | success, both OSes |
| `21f49b4` | 48251433869 | ubuntu success; windows failure in the pre-existing concurrency control `Concurrent_attached_start_is_released_when_spawn_is_cancelled` — its 5-second spawn gate timed out under CI load, turning the expected `OperationCanceledException` into a spawn-failed provider exception. Test-timing defect, not a product regression. |
| `067b466` | 48252279730 | success, both OSes, after the concurrency control was hardened in `446a71e` (no wall-clock gate; 30-second surrounding waits; 25 consecutive local runs pass) |
| `446a71e` | 48252960207 | ubuntu success; windows run was cancelled mid-test because the continuous-output control `SEC37b` pumped with `Task.Yield` and starved the deadline watchdog on the small runner. The control was paced (2 ms delay) in `d6f6f16`; assertion semantics unchanged. |
| `d6f6f16` (final) | 48253779185 | success, both OSes |

Both failures above were test-harness timing issues under CI load, fixed by
hardening the controls themselves; no product code was changed in either fix,
and every fix was re-qualified locally (full solution 1,313 executions,
0 failed) and by the final green run.

## What this establishes

- The authoritative Linux gate (hosted Ubuntu with both SDKs) is green at the
  final head.
- Windows CI runs the same 1,313-execution suite, coverage, and pack as the
  local qualification, green at the final head.
- The final head is qualified on both operating systems, not just locally.

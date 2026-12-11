# D-PS110 — F6 bounded run duration

## Contract

`CodexExecOptions.MaxRunDuration` (default 30 minutes,
`CodexExecOptions.DefaultMaxRunDuration`) bounds the whole run. It is validated
at adapter construction: null uses the default; zero or negative throws
`ArgumentOutOfRangeException`. The budget is measured monotonically with
`Stopwatch` from `TrackedOperation.LaunchedAt`, captured **immediately before
the OS spawn**.

On expiry the watchdog records `codex.deadline-exceeded` **first** (first
failure wins), requests the kill, and cancels the run token. Because the token
also bounds the startup thread wait and both drains, an uncooperative child
cannot hold the pump open. Retried starts attach to the same tracked operation
and cannot extend the budget. An operation whose termination was not observed
reports `KillRequestedUnconfirmed`, never success.

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| SEC37 | Silent/hung child after `thread.started` | `Unknown`, `codex.deadline-exceeded`, terminal well under the 20 s test bound; child killed; retry is `Existing` with no second spawn; report `KillRequestedUnconfirmed` |
| SEC37b | Continuous stdout/stderr, no exit | `Unknown`, `codex.deadline-exceeded`; kill requested; after terminalization the pumps stop (line counter frozen) |
| SEC38 | Zero deadline | rejected at construction |

Existing F3 control SEC31b supplies the blocked-stdin case: a child that never
reads stdin cannot block the observable start, and the run remains bounded.

## Owner review questions

**Continuous output.** SEC37b: output volume cannot extend a deadline measured
from launch.

**Silent hang.** SEC37.

**Blocked stdin.** SEC31b plus the deadline's independence from I/O progress.

**Blocked stdout/stderr.** Both pipes are drained concurrently and the run
token cancels both; a child that stops reading/writing cannot park the pump.

**Unsuccessful termination.** SEC36 + SEC37: the operation reports
`codex.deadline-exceeded`/`codex.kill-failed` with `Unknown`, and the
termination report stays unconfirmed.

**Cleanup overrun.** Terminalization requires the drains to settle and the
process to be disposed; SEC37/SEC37b assert the observable operation ends
within the test bound.

**Cancellation racing the deadline.** Both paths cancel the run token; the
first recorded failure wins, and the terminal state is recorded once
(`TrySetTerminal`). A cancellation that lands first yields `Cancelled`; a
deadline that lands first yields `codex.deadline-exceeded`. Neither can yield
success.

**No unbounded background tasks/resources.** The watchdog is released at pump
end, drains are settled, the run source is disposed, and SEC37b checks that
output production stops after terminalization.

**Deadline start point.** `LaunchedAt` is captured immediately before spawn, so
resolution/admission time is not silently subtracted and the bound covers the
externally observable operation from the moment the child exists.

## Baseline contrast

N7 observed that the predecessor had no run-deadline option: after two seconds
a hung child was still `Running`, with no failure, and only an external cancel
ended it.

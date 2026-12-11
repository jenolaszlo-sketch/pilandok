# D-PS109 — F5 termination, kill failure, and termination reporting

## Contract

`Kill()` is a request, never a confirmation. `GetTerminationReportAsync`
returns a `CodexTerminationReport` with:

- `ProcessTermination`: `Running`, `ExitObserved`, or
  `KillRequestedUnconfirmed`;
- `KillRequested`;
- `DescendantTerminationConfirmed`, which is **always false** because no
  platform-verified tree confirmation is performed;
- `Note`, a human-readable statement of what was and was not confirmed.

Cancellation does not equate kill with observed exit. A non-exit-race kill
failure is recorded at the adapter as `codex.kill-failed` and leaves the
operation `Unknown` with `KillRequestedUnconfirmed`, rather than escaping as an
unclassified exception or silently reporting success.

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| SEC35 | Natural exit racing cancellation | state `Cancelled`; report `KillRequested=true`, `ExitObserved`, descendants **not** confirmed |
| SEC36 | Kill fails with access denied / platform error, child never exits | `Unknown`, `codex.kill-failed`; report `KillRequestedUnconfirmed`; descendants not confirmed |
| SEC37 | Deadline kills an uncooperative child | `KillRequestedUnconfirmed` (exit never observed), not "terminated" |
| SEC37b | Continuous-output child | kill requested; pumps stop after terminalization |

## Owner review questions

**Natural exit racing cancellation.** SEC35 shows the report distinguishes an
observed exit from a requested kill; cancellation is still `Cancelled`, but
the report does not claim a confirmed tree kill.

**Kill failure and access-denied termination.** SEC36: classified as
`codex.kill-failed`; the operation does not pretend it stopped the child.

**Unconfirmed termination.** `KillRequestedUnconfirmed` is the honest outcome;
the deadline (F6) remains the backstop so an unkillable child cannot hold the
operation forever.

**Descendants outliving the parent.** Never claimed confirmed. The report's
`DescendantTerminationConfirmed` is always false; the adapter cannot verify
descendant termination on any supported platform, and the `Note` says so.

**Blocked readers.** Both pipes are drained concurrently; a faulted drain
kills the child so its sibling drain cannot wedge. Settling each drain is
awaited before disposal.

**Repeated termination requests.** Cancellation is routed through the tracked
operation and is safe to request repeatedly; the terminal outcome is recorded
once (`TrySetTerminal`), so a second request cannot flip state or rewrite the
receipt.

**Resource cleanup.** The pump kills, settles both drains, freezes the receipt,
completes the tracked operation, cancels and disposes the run source, then
disposes the process. SEC37b asserts the pumps stop after terminalization.

**Review of the report API.** `CodexTerminationReport` is a record with an
explicit `ProcessTermination` enum and a boolean that is structurally incapable
of claiming descendant confirmation. The API makes the weak claim impossible
to express by accident.

## Baseline contrast

N6 in the Phase B controls reproduces the predecessor: a non-exit-race kill
failure escaped as `Win32Exception`, the operation was still `Running`, and no
failure code was recorded. The candidate classifies and records it.

# D-TDS11 — Approved Remediation Design and Architecture Decisions

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## ADR-TDS-01 — Test determinism is fixed in the test layer, not production

**Context:** Execution.Codex mutation scores fluctuated ±6 pp on identical
source; root cause was test-side (wall-clock bounds against long-lived real
children; process-global state shared across parallel xUnit classes).
**Decision:** introduce the `CodexHostState` xUnit collection (sequential
execution of env-mutating and real-process classes), bound real-process
children (8 s/5 s leases), cross-platform unreadable-file mechanisms,
directory-typed symlink chains, and immediate current-directory restore.
**Consequences:** no production behavior change; real-process coverage
retained inside mutation qualification; campaign wall time reduced.
**Rejected alternatives:** excluding real-process tests from mutation
qualification (hidden instability); sleeps/retries (not root cause).

## ADR-TDS-02 — No production restructuring in Execution.Codex

**Context:** the variance raised the question whether the component's
boundaries needed restructuring.
**Decision:** retain the existing boundaries; the independent review found
them correctly separated and all proposed abstractions test-serving.
**Consequences:** the Codex quality gap is closed by contract witnesses
against the existing seams (phase F), not by restructuring.

## ADR-TDS-03 — Planning.Durable: delete the one dead condition, retain the guards

**Context:** 57 survivors; 31 classified unreachable; the review verified
25 ConfigureAwait equivalences, 26 unreachable guards as justified
fail-closed behavior, and one genuinely dead condition.
**Decision:** delete `|| number < 0` in `Increment`; retain every guard;
record the version-0 boundary as unreachable-by-construction.
**Consequences:** honest population reduction of one dead condition
(D-TDS17); the 80 % gate remains unreachable without a governed
measurement-policy evolution — reported, not worked around.

## ADR-TDS-04 — Governing metric and reporting rules

**Decision:** DKR = K/(K+S) remains the sole governing metric;
supplementary actionable-mutant accounting is reported only as analysis;
conservative (lowest comparable) measurements are used for gate
evaluation; no "best observed" value may claim a gate.
**Consequences:** the terminal reports quote conservative values and show
the full sample history.

## ADR-TDS-05 — Flake remediation requires root cause, not re-dispatch

**Decision:** every flake in the register (D-TDS07) carries a mechanism,
root cause, corrective action and requalification; re-dispatching a failed
hosted job is explicitly not remediation.
**Consequences:** eight predecessor flakes adjudicated; nine register rows;
one (hosted Windows PHYS04) test-corrected; the Windows cell pending.
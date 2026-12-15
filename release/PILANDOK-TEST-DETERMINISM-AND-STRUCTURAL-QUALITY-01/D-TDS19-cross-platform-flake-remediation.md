# D-TDS19 — Cross-Platform Flake Remediation Report

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Detailed register: D-TDS07. This report states the cross-platform position.

## 1. Reconstruction

All eight predecessor-recorded flakes were reconstructed from the sealed
evidence and re-adjudicated (D-TQR08/D-TQR10); each is carried with its
mechanism, root cause, corrective action and requalification state. Nothing
was closed by re-dispatch alone.

## 2. Root causes found (summary)

| Root cause | Flakes | Fix |
|------------|--------|-----|
| Cross-class process-global state races (environment variables; current directory held for the whole test body) | F-6, F-8 | `CodexHostState` collection (serialization of the six mutating classes) + immediate CWD restore |
| Wall-clock bounds sized against long-lived children (60 s/30 s leases against 5-15 s bounds) | F-1, F-2, F-5 | bounded children (8 s/5 s) with proportionally tightened bounds |
| Platform-dependent observability of an unreadable file (advisory locks on Unix) | TQR_ADM02/08 family | exclusive handle on Windows, permission bits on Unix, applied after admission |
| Wrong reparse-point type in a physical symlink chain | F-7 (deterministic on hosted Windows) | directory-typed links |
| Real-process throughput under mutation-suite load | F-9 | retained as the real-process partition; host-state serialization reduces contention; quantified residual in D-TDS13 |

## 3. Requalification

- Local: 15/15 unchanged-source runs clean after remediation (before: 3
  failed tests in a single run).
- Hosted Linux: Q1 passed its ordinary-test gate on the first attempt; the
  pre-remediation codex rounds flaked the gate 4 of 6 times.
- Hosted Windows: the full-mutation cell was blocked by F-7; the test
  correction is in and the cell has been re-dispatched (D-TDS22).

## 4. Remaining uncertainty (explicit)

A real-process throughput witness inside a 900-execution mutation suite is
inherently load-sensitive. The post-remediation samples (Q2/Q3/Q4: 74.21 /
73.85 / 73.71 %) show a 0.50 pp residual spread attributable to that
partition; the register-level variance analysis is maintained per sample. If
the owner requires tighter bounds, the sanctioned options are (a) a
demonstrated-equivalence exclusion of the throughput witness with the
equivalence argued against the byte-framer's unit partition, or (b)
re-platforming the witness onto the existing `ICodexProcessFactory` seam
with a pipe-simulating fake — both require an explicit decision and are
recorded in D-TDS32 rather than assumed.
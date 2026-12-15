# D-TDS12 — Deterministic Testing Infrastructure Implementation Report

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Commit: `91c7f8d7` (infrastructure) and `34c07624` (phase-F witnesses).

## 1. Test partition taxonomy (executed)

| Partition | Content | Parallelism | Mutation-qualification |
|-----------|---------|-------------|------------------------|
| 1. Deterministic unit tests | `BoundedLineReader` against memory streams, `CodexEnvironmentPolicy` contract tests, `CodexJsonlEvent` parsing, message/format golden vectors | parallel | yes |
| 2. Deterministic orchestration/contract tests | `CodexExecAdapter` against the scripted `ICodexProcessFactory` seam (batch 1-9), workspace resolution against the fake filesystem | parallel | yes |
| 3. Real-process integration | `ProcessCodexProcessFactory` witnesses: stdin prompt/EOF, kill, dispose backstop, over-cap discard, exact child environment, physical symlink resolution | serialized (`CodexHostState`) | yes — retained, not excluded |
| 4. Platform-specific operational qualification | cross-platform unreadable-file mechanism (exclusive handle vs permission bits), directory-typed symlink chains, hosted Windows/Linux cells | serialized | yes |

No test was removed or excluded from mutation qualification. The partition
changes only *execution isolation*, never coverage.

## 2. Changes made

1. **`TestCollections.cs`** — defines the `CodexHostState` xUnit v3 collection
   (sequential execution) applied to the six classes that mutate process-wide
   state or spawn real children: `TqR2CodexWitnessTests`,
   `TqR2CodexEnvPolicyWitnessTests`, `TqR2CodexProcessEnvWitnessTests`,
   `CodexSecurity02Tests`, `CodexProcessIOTests`, `TqR2CodexPathWitnessTests`.
   Root cause addressed: cross-class environment-variable and
   current-directory interference under xUnit's default class parallelism.
2. **Bounded real-process children** — `sleep 60`/`ping -n 60` → `sleep 8`/
   `ping -n 8` (kill/dispose witnesses) and `sleep 30`/`ping -n 30` →
   `sleep 5`/`ping -n 5` (kill races), with the outer bounds proportionally
   tightened (disposal < 4 s against the 8 s lease; kill wait ≤ 8 s against
   the 5 s lease; flood/huge-line outer bounds 60 s → 15 s). This removes
   both the flake surface (wall-clock bounds against long leases) and the
   campaign wall-time cost of leasing long-lived children.
3. **Cross-platform unreadable-file mechanism** — `TQR_ADM02`/`TQR_ADM08`
   now use an exclusive `FileShare.None` handle on Windows and permission
   bits (`File.SetUnixFileMode(..., UnixFileMode.None)`) on Unix, applied
   **after** admission so the launch check is the observable behavior. Root
   cause: Unix does not enforce advisory `FileShare` locks, so the previous
   single mechanism was platform-dependent.
4. **Directory-typed symlink chains** — `TQR_PHYS04` creates both links of
   the chain as directory links. Root cause: a file-typed reparse point
   aimed at a directory target throws inside `ResolveLinkTarget` on hosted
   Windows (deterministic failure there, tolerated on the developer host).
5. **Immediate current-directory restore** — the relative-path witness now
   restores the process CWD immediately after the construction under test
   instead of at test end, shrinking the global-state window to one
   synchronous call.
6. **Phase-F contract witnesses** (batch 9, `TqR2CodexAdapterWitnessTests4.cs`) —
   8 witnesses for the adapter's construction guards, operation guards,
   launch-time admission classification (exact reason tokens and summaries),
   missing-thread-identity messages and the per-stream event counters.

## 3. Boundaries justification

Every boundary introduced represents a genuine production responsibility:
the process factory (already a production seam), the filesystem seam
(already a production seam), time (the adapter's `Func<DateTimeOffset>`
clock, already a production seam). No new abstraction, framework, or
dependency was introduced; no production behavior changed.

## 4. Validation

- Local: full codex suite green on net8.0 and net10.0 (277 tests);
  **15/15 repeated unchanged-source runs clean** (pre-remediation
  single-run failure rate measured at 3 failed tests in one run and 8
  hosted gate flakes — D-TDS07).
- Kill verification of the phase-F witnesses by defect-injection rehearsal
  (hash-verified restore): the ctor guard, the cancel guard and the
  `EventsObserved` counter each detected by the new witnesses.
- Hosted: Q1 passed its ordinary-test gate on the first attempt.
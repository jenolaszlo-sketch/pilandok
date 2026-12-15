# D-TDS08 — Execution.Codex Architectural Assessment

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Reviewer: independent architectural review (D-TDS10), fresh context,
read-only, with live probes against the real assemblies.

## 1. Boundary inventory and verdicts

| Boundary | Production seam | Assessment | Verdict |
|----------|-----------------|------------|---------|
| Execution orchestration | `CodexExecAdapter` | Single-flight launch slots, first-failure-wins drain coordination, frozen terminal receipts. Responsibilities are already separated; the launch gate takes no awaits. | **retain** |
| Process creation/lifecycle | `CodexProcess` / `ProcessCodexProcessFactory` behind `ICodexProcessFactory` | Pure seam: no clock, no config, no policy. `Kill` documents itself as a request, not a confirmation, with a narrow `when` swallow-list (:332-336). | **retain** |
| Executable admission | `ExecutableAdmission` / `WorkspaceAdmission` | Identity + SHA-256 pinning, reason tokens never paths. Fail-closed on every substitution shape. | **retain** |
| Result interpretation | `CodexJsonlEvent` / `BoundedLineReader` | `TryParse` is total (never throws); the reader is a pure byte-framer with the cap supplied as a parameter. Deterministic by construction. | **retain** |
| Time | `Func<DateTimeOffset>? clock` ctor parameter | Used for every timestamp; deadline budgeting uses a **monotonic** `Stopwatch` from launch. The correct split. | **retain** |
| Cancellation/timout | `WatchRunDeadlineAsync` + run cancellation token | Deterministic-by-construct (witnessed: a scripted child that can never finish, 150 ms budget). | **retain** |
| Filesystem interaction | `IWorkspaceFileSystem` | Real seam; tests supply a fake filesystem. | **retain** |
| Environment/config | `CodexEnvironmentPolicy` / `CodexExecOptions` | Ambient reads are correct for production; the measured cross-class races were an isolation defect in tests, fixed by the `CodexHostState` collection (test layer, no production change). | **retain** |

## 2. Explicitly rejected restructuring proposals

1. A clock/timeout abstraction over `WatchRunDeadlineAsync` — a real
   wall-clock guarantee that tests could only exercise through a fake:
   pure test-serving indirection. The injected `now` already covers what a
   test can legitimately control.
2. An environment-reader abstraction for `CodexEnvironmentPolicy` /
   `ResolveExecutable` — the ambient read is the production contract; the
   race was a test-isolation problem.
3. Any general process-management framework or dependency hierarchy —
   would add complexity without engineering value, which the commission
   prohibits.

## 3. Variance attribution

The measured variance (79.68 / 74.37 / 73.76 % on identical source) is
**test-side**: wall-clock witnesses against real children
(`SEC31b`'s spawn/dispose bounds, `TQR_REAL05`'s disposal bound) whose
outcome flips under mutation-campaign load. Production boundaries show no
nondeterminism; the deadline path itself is deterministic-by-construct.
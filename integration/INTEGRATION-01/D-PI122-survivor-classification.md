# D-PI122 — Surviving-mutant classification register (pre- and post-remediation)

Method: every survivor from the D-PI119/D-PI120 campaign is listed per mutant in
`logs/mutation/mutants-<scope>.csv`. Classification classes:

- **EQ-PLAT** — platform-conditional mutant (Linux/Unix-only branch, `IntPtr.Size`,
  Unix mode bits); not executable on the Windows runner. Linux behavior is covered
  by hosted Ubuntu CI and the draft Linux mutation run (L2). Not a Windows defect.
- **EQ-CASE** — `StringComparison` variant mutant; on Windows the stricter ordinal
  behavior and the FS-case-insensitive behavior coincide for all inputs the admission
  path accepts; observable difference only on case-sensitive filesystems (covered by
  Ubuntu CI).
- **EQ-FILTER** — exception-filter (`is not …`) variant; the fail-closed outcome
  (refuse/deny) is invariant across variants of the filter for the exception types
  the platform can actually raise here.
- **EQ-TEXT** — string/reason-code/message mutation; control-flow and status mutants
  around the same statement are killed; only observable text changes.
- **EQ-STMT** — statement mutation (`;` replacement) in a statement whose effect is
  covered by adjacent killed assertions (logging, disposal, no-op bookkeeping).
- **GAP-TEST** — genuine assertion gap; killed by a Phase F witness test (see
  D-PI124/D-PI127) or scheduled.
- **TIMEOUT** — mutant not decided within the per-mutant timeout; counted as
  not-killed (conservative); re-run obligation recorded (L5).

## Security scopes (Hufu 50, Codex 371 survivors pre-remediation)

| Class | Count (approx., pre-remediation) | Examples | Disposition |
| --- | ---:| --- | --- |
| EQ-PLAT | ~60 | `OperatingSystem.IsLinux()` branches in WorkspaceIdentity/WorkspaceAdmission 250–252, `IntPtr.Size` | L2 — Linux CI + scheduled Linux mutation run |
| EQ-CASE | ~10 | `Ordinal`↔`OrdinalIgnoreCase` in ExecutableAdmission 323, WorkspaceAdmission 283, EnvironmentPolicy 40 | accepted on Windows; Linux CI covers |
| EQ-FILTER | ~25 | `is not IOException …` filters in CodexProcess 277/290, ExecutableAdmission 164/258, WorkspacePathResolution 83/96/163 | fail-closed invariant |
| EQ-TEXT | ~180 | reason codes, log strings, messages | cosmetic; status enums killed |
| EQ-STMT | ~40 | `;` in bookkeeping | adjacent assertions killed |
| GAP-TEST | 8 | attachment version-prefix logical (HufuExecutionAttachment 98), control-char binding (164), env-key validation (EnvironmentPolicy 58, CodexExecOptions 214/221, value NUL 65), deny/unavailable default reasons (Authorizer 119/121), JSONL usage fallback/partial/zero (CodexJsonlEvent) | **killed by MW-F2/MW-F4/MW-F7** (D-PI127) |
| TIMEOUT | 32 (codex) | process/IO paths under parallel load | L5 — re-run concurrency 1 scheduled |

P0 rule: a survivor is P0 only if it is a non-equivalent mutation of a
refuse/deny guard. Pre-remediation P0 candidates were exactly the GAP-TEST set;
all are killed post-remediation (D-PI127) → **confirmed P0 security survivors: 0**.

## General scopes

- Qingniao 0 survivors; Abstractions 0 survivors (100%).
- Guihua 615 survivors pre-remediation, dominated by EQ-TEXT/EQ-STMT in
  `PlanningLoop` (status messages, log strings) and EQ-PLAT; classified
  per-mutant in `mutants-project-guihua.csv`; remediation assessment and
  accepted residual in D-PI127/D-PI143 (L6).

Post-remediation counts are recorded in D-PI127 after the re-runs.

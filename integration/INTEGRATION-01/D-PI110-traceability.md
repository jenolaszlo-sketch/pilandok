# D-PI110 — F1–F7 traceability matrix

Findings → implementation → regression tests → negative controls → mutation scope.

| Finding | Implementation (source) | Regression tests (executed, green) | Historical negative controls (baseline defects reproduced at `366fe2d`) | Mutation scope (Phase D/E) |
| --- | --- | --- | --- | --- |
| F1 executable substitution | `ExecutableAdmission.cs` | SEC21, SEC21b, SEC21c, SEC21d, SEC22, SEC22b, SEC23, SEC24, SEC25, SEC26, SEC26b | N1 (PATH shim swap), N2 (unvalidated caller path) | M2 `stryker.security-codex.json` (mutate `src/Penghou.Qingniao.Codex/**`) |
| F2 environment leakage | `CodexEnvironmentPolicy.cs`, `CodexExecOptions.cs` | SEC27, SEC27r, SEC28, SEC28r, SEC29, SEC30 | N3 (62 vars incl. canary inherited) | M2 codex scope |
| F3 prompt in argv | `CodexExecAdapter.cs`, `CodexExecOptions.cs` | SEC31, SEC31r, SEC31b, SEC32 | N4 (prompt as argv element) | M2 codex scope |
| F4 malformed protocol | `CodexJsonlEvent.cs`, `CodexExecAdapter.cs` | SEC33, SEC34, SEC39, SEC40, SEC41, SEC42 | N5 (malformed → success), N5b (throw) | M2 codex scope |
| F5 kill/termination honesty | `CodexProcess.cs`, `CodexTerminationReport.cs` | SEC35, SEC36 | N6 (kill failure escapes; stays Running) | M2 codex scope |
| F6 run deadline | `CodexExecOptions.cs`, `CodexExecAdapter.cs` | SEC37, SEC37b, SEC38 (+SEC31b) | N7 (no deadline) | M2 codex scope |
| F7 workspace/attachment binding | `HufuProviderStartAuthorizer.cs`, `HufuExecutionAttachment.cs` | Hufu suite (15 controls incl. workspace mismatch ordinal, v2 binding, v1 refusal, non-MAC test) | N8 (mismatch permitted), N9 (v1 resolves unbound) | M2 `stryker.security-hufu.json` |

Test inventory detail: D-PS132 (SECURITY-02). Security regression re-execution
under this commission: D-PI113. Mutation results: D-PI119–D-PI122 (baseline),
D-PI127/D-PI128 (post-remediation).

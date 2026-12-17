# D-CDC03 â€” Determinism Defect Root-Cause Analysis

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. The defect

`CodexWorkspaceTests.Relative_paths_survive_current_directory_change` fails
intermittently. The predecessor reported approximately one failure in eight runs
and recorded it as a pre-existing flake, not introduced by its own tests.

## 2. Root cause â€” established

The test mutates **process-wide** `Environment.CurrentDirectory` at three sites
(L174, L181, L190 of `tests/Pilandok.Execution.Codex.Tests/CodexWorkspaceTests.cs`).

That class was the **only** Codex test class that mutates process-wide state
without declaring `[Collection("CodexHostState")]`. Six other classes carry the
attribute; this one did not.

xUnit therefore ran it **in parallel** with the serialised host-state classes.
Even though the test restores the directory immediately after construction
(L181, inside the `try`), the window between L174 (`= root`) and L181
(`= previous`) is a real interval in which any concurrently executing test that
resolves a relative path observes the wrong directory.

## 3. Confirming measurement (net10.0, full codex suite, 12 runs)

| Population | Failures |
|------------|----------|
| Pre-remediation (`4637f4b`) | **2 of 12** |
| Post-remediation (`7e10a6b`) | **0 of 12** |

Both pre-remediation failures were the exact test named above.

## 4. Candidate causes considered and excluded

| Candidate | Verdict |
|-----------|---------|
| Concurrent test execution | **CONFIRMED** â€” cause |
| Test order dependency | secondary expression of the same race |
| Incorrect path normalization | excluded â€” the production containment logic is correct and separately witnessed |
| Ambient state leakage beyond CWD | excluded â€” the class mutates CWD only; env-var mutation is in other, partitioned classes |
| Cleanup/restoration defect | excluded â€” restoration is immediate and correct; the defect is the *window*, not the restore |
| Production reliance on mutable process state | excluded â€” `CodexExecOptions` canonicalises at construction and holds the canonical path |

## 5. Production correctness

The defect is **test-side**. Production canonicalises the workspace at
construction (`options.WorkspaceDirectory` is absolute from construction; the
witness asserts `ValidateWorkspaceBeforeLaunch()` returns the same canonical
path). No production code was changed.

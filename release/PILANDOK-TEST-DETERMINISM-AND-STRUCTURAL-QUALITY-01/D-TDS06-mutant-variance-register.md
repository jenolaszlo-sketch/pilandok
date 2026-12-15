# D-TDS06 — Mutant-Level Variance Register (Execution.Codex)

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Machine-readable register:
`survivors/variance-register-codex-R8-F1-F2.csv` (103 non-stable mutants, one
row each, with mutant identity, file/line, mutator, replacement text, the
three sample statuses, the variance class, and the top killing tests of the
highest sample).

## 1. Method

Three hosted Stryker.NET runs of identical source (D-TDS05 §1) were compared
mutant-by-mutant on the engine's stable mutant identity (`file + mutantId`).
83 unique killers were attributed for the flipped cohort from the reports'
`killedBy` fields (mapped from hashes to test names via each report's test
registry).

## 2. Results

| Variance class | Count | Meaning |
|---|---|---|
| stable Killed (R8=F1=F2) | 623 | deterministic kills |
| stable Survived | 150 | deterministic survivors |
| stable CompileError / Ignored / Timeout | 243 / 209 / 25 | stable non-executed |
| **Killed→Survived→Survived** | **60** | R8 kills were load-dependent (timing-bound) kills; both later runs agree |
| Survived→Survived→Killed | 16 | later-run kills under the same mutant |
| Survived→Killed→Survived | 11 | genuinely unstable |
| Killed↔Timeout flips | 12 | engine timeout boundary |

The 60-mutant systematic group is concentrated in `CodexExecAdapter` (17),
`WorkspacePathResolution` (11), `WorkspaceAdmission` (8), `WorkspaceIdentity`
(7), `CodexProcess` (6), `ExecutableAdmission` (6), `CodexJsonlEvent` (1),
`CodexExecOptions` (1).

## 3. Top driver tests (killers of the flipped cohort in R8)

| Test | Flipped mutants attributed |
|---|---|
| `CodexProcessIOTests.Real_child_huge_newline_free_stdout_stays_bounded` | 34 |
| `TQR_PHYS07_Real_escaping_symlink_is_refused_end_to_end` | 17 |
| `CodexWorkspaceTests.Missing_workspace_under_existing_root_accepted` | 17 |
| `TQR_PHYS03_Dangling_link_reports_target_and_is_refused_end_to_end` | 16 |
| `TQR_ADP13_Default_options_emit_the_minimal_vector` / `TQR_ADP14_Resume_argv...` | 16 each |
| `CodexWorkspaceTests.Relative_paths_survive_current_directory_change` | 15 |
| `TQR_ADM02_Executable_unreadable_at_launch_is_refused` | 15 |
| `CodexWorkspaceTests.Accepts_case_variant_spelling_on_insensitive_fs` | 15 |
| `TQR_PHYS04_Final_target_follows_a_link_chain_to_the_end` | 15 |

## 4. Reproduction evidence (defect-injection rehearsal, hash-verified restore)

Local rehearsals for flipped mutants (each: inject the exact mutant → run the
whole codex suite → record the failing tests → restore the file → verify its
SHA-256):

| Mutant | Local detection | Failing tests |
|--------|-----------------|----------------|
| `WorkspacePathResolution.cs:253` `break;` removal | detected | SEC31b, TQR_ENV01, TQR_REAL02 |
| `WorkspacePathResolution.cs:228` null-coalesce removal | detected | 10 tests incl. SEC31b, PATH03, PATH05, REAL01, REAL02, REAL07, WorkspaceTests |
| `WorkspacePathResolution.cs:274` `GetPathRoot ??` removal | detected | 112 tests |

Conclusion: the flipped mutants are detectable; the hosted "Survived" results
for the 60-mutant group are load-dependent timing artifacts (D-TDS05 §3-§4).
The rehearsal scripts and their outputs are preserved under
`D:\temp\...\flakes\` (killsets-before-remediation.txt, variance-repro-codex.json).
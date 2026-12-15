# D-TDS05 — Execution.Codex Measurement Variance Investigation

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Observed variance

Three hosted measurements of **identical source** (`src/**` unchanged across
all three commits; verified by `git diff`):

| Sample | Run | Commit | K | S | DKR | Engine's own score |
|---|---|---|---|---|---|---|
| R8 | 49416690651 | c8412443 | 694 | 177 | 79.68 % | 80.36 % |
| F1-codex | 49420243227 | 934115ca | 641 | 228 | 73.76 % | — |
| F2 | 49430626371 | c89150ef | 647 | 223 | 74.37 % | 75.25 % |

Spread: **5.92 pp**. A fourth earlier sample (R7, 49388172082) measured 75.32 %.
Populations: CompileError 243, Ignored 209, Timeout 30-32 in every sample —
the executed population is stable; only the Killed/Survived split moves.

## 2. Investigation of candidate causes (per the commission list)

| Candidate | Finding | Verdict |
|-----------|---------|---------|
| Real-process lifecycle behavior | 7 real-process witnesses spawn `cmd.exe`/`/bin/sh` children with **fixed 30-60s natural lifetimes** and **wall-clock bounds** (5s/10s/15s/60s). Their outcomes under load are scheduling-dependent. | **Primary cause** |
| Process startup/termination, async completion/cancellation | `Kill_exit_and_dispose_races` issues 50 concurrent kills; correctness depends on OS process teardown timing. | Contributing |
| Process-output collection, stdout/stderr ordering | `Real_child_huge_newline_free_stdout_stays_bounded` pipes 900 KB through a real pipe and asserts discard byte counts; under mutation-suite load (901 full-suite executions, concurrency 4) pipe buffering and the child's throughput vary. | Contributing |
| Filesystem timing/cleanup, temp isolation | Physical-symlink witnesses (PHYS03/04/07) create real link chains; on hosted Windows a file-typed reparse point aimed at a directory target throws inside `ResolveLinkTarget` (deterministic Windows failure), and on Linux the same chain works. | Contributing (deterministic per-platform, but wrong link type) |
| File-lock behavior | `TQR_ADM02`/`TQR_ADM08` make a file "unreadable" with `FileShare.None`; Unix does not enforce advisory locks, so observability depends on the platform. | Contributing |
| Environment inheritance | `TQR_ENV01`-family tests **mutate process-wide environment variables** (PATH, HOME, ComSpec, TQR_AMBIENT_SECRET, ...) and restore them in `finally`. xUnit runs test *classes* in parallel, so two env-mutating classes interleaved: one set a sentinel while the other read the same variable. | **Primary cause** |
| Test parallelism / shared fixture state | `Relative_paths_survive_current_directory_change` changes the process current directory and restores it only at test end — a long global-state window. | Contributing |
| Mutation-engine timeout/test-selection | **Ruled out**: `mutation/stryker.security-codex.json` sets `coverage-analysis: off`, so every mutant runs the **whole suite**; test registries are identical across the three samples (241 distinct tests, 0 missing); timeouts are stable (30-32); both R8 and F2 tested exactly 901 mutants. | Not the cause |
| Runner load | The three samples ran at different times/load; real-process timing bounds are load-sensitive. | Amplifier |

## 3. Mutant-level resolution

The full mutant-level register is D-TDS06. Summary of the 1 353-mutant × 3-sample
comparison:

- 623 Killed→Killed→Killed (stable), 150 Survived→Survived→Survived (stable),
  243 CompileError, 209 Ignored, 25 Timeout — all stable.
- **60 mutants: Killed in R8, Survived in BOTH F1 and F2** (systematic, not noise).
- 16 mutants: Survived→Survived→Killed; 11: Survived→Killed→Survived.
- 5 mutants flip between Killed and Timeout.

Local reproduction (defect-injection rehearsal, hash-verified restore) proves the
60-mutant group **is detectable**: e.g. mutant 1328 (`WorkspacePathResolution.cs`
line 253, `break;` removal) fails 3 tests locally (SEC31b, TQR_ENV01, TQR_REAL02);
mutant 274 (`GetPathRoot(...) ?? DirectorySeparatorChar` removal) fails 112 tests
locally. Therefore the later runs' "Survived" is an artifact of **load-dependent
timing assertions passing on the unmutated-but-perturbed assembly under a
mutant**, not of undetectable mutants.

## 4. Root-cause statement

The variance is **test-side, not engine-side and not production-behavior-side**:
(1) wall-clock bounds in real-process witnesses and (2) process-global state
shared across parallel test classes. Under mutation-suite load those two
mechanisms flip mutant outcomes by ±6 pp.

## 5. Remediation implemented (detail in D-TDS12)

- Deterministic partitioning: `CodexHostState` xUnit collection serializes the
  six classes that mutate environment variables, the current directory, or spawn
  real children; all other classes remain parallel and deterministic by
  construction.
- Bounded children: 60s/30s sleeps → 8s/5s, with proportionally tightened
  bounds (disposal < 4s against an 8s child; kill wait ≤ 8s against a 5s child).
- Cross-platform unreadable-file mechanism (exclusive handle on Windows,
  permission bits on Unix, applied after admission so the launch check is the
  observable).
- Directory-typed symlink chains in `TQR_PHYS04` (correct reparse-point type on
  every platform; hosted Windows no longer throws inside `ResolveLinkTarget`).
- Immediate current-directory restore in the relative-path witness.

## 6. Evidence

- Local flake rehearsal after remediation: **15/15 unchanged-source runs clean**
  (before: a single run failed 3 tests; hosted gates flaked 8 times — see
  D-TDS07).
- Hosted three-sample determinism qualification: in progress (D-TDS13).
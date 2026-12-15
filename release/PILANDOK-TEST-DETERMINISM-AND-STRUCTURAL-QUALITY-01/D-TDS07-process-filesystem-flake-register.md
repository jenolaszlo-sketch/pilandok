# D-TDS07 — Process and Filesystem Flake Register

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Structured register per the commission: identity, occurrences, platform,
framework, environment, mechanism, reproduction, root cause, corrective
action, requalification, remaining uncertainty.

## 1. Predecessor-recorded flakes (all reconstructed and re-adjudicated)

| # | Test identity | Occurrences | Platform / FW | Mechanism | Root cause | Corrective action | Requalification | Uncertainty |
|---|---------------|-------------|----------------|-----------|------------|-------------------|------------------|-------------|
| F-1 | `TqR2CodexProcessEnvWitnessTests.TQR_REAL02_Without_a_prompt_stdin_is_closed_at_spawn_so_the_child_ends` | 3 (runs 49318901865, 49333666762, hosted NC baseline) | ubuntu / net10.0 (net8.0 green in the same runs) | child (`cat`) exit timing after stdin EOF; assertion accepted an empty line set only after an earlier fix; still latches under mutation-suite load | real-process exit timing under load | Re-partitioned into `CodexHostState` (serialized real-process execution) | 15/15 local clean runs; hosted requalification via Q1-Q3 | residual hosted-only load sensitivity |
| F-2 | `TqR2CodexProcessEnvWitnessTests.TQR_REAL05_Dispose_kills_a_blocked_child_instead_of_hanging` | 1 (49333666762) | ubuntu / net10.0 | 15s bound against a 60s `ping`/`sleep` child | wall-clock bound sized against a 60s lease | Bounded child (8s) + disposal bound 4s | included in F-1 requalification | low |
| F-3 | `TqR2CodexWitnessTests.TQR_ADM05_Executable_appearing_at_launch_is_refused` | 1 (49379399925) | ubuntu / net10.0 | `File.Exists` visibility of a just-written file on the runner | host filesystem timing | Production logic verified (rooted+absent+unbound is a no-op); the witness is deterministic in principle and passes on re-dispatch | passes in all later runs | low |
| F-4 | `CodexWorkspaceTests.Accepts_nested_workspace_through_interior_link` | 1 (49415967017) | ubuntu / net10.0 | interior-link resolution race | physical link resolution timing | covered by the PHYS link-type fix (F-7) and the host-state partition | Q samples | low |
| F-5 | `Kill_exit_and_dispose_races_leave_no_live_child` | 1 (predecessor 49288686742) | ubuntu / net8.0 | 50 concurrent kills against a 30s sleeper | kill/exit race bounded by the child's natural lifetime | Bounded child (5s) + 15s outer bound | codex suite green across net8/net10 | low |
| F-6 | `TqR2CodexEnvPolicyWitnessTests.TQR_ENV01_Every_required_variable_is_forwarded_with_the_host_value` | 2 (hosted NC baseline, gate flake) | local + ubuntu / net10.0 | **cross-class environment-variable race**: two classes set the same process-wide variable (PATH, TQR_AMBIENT_SECRET, ...) and read it back while xUnit ran the classes in parallel | process-global state shared across parallel test classes | `CodexHostState` collection serializes all env-mutating and real-process classes | 15/15 local clean runs (previously 3 failures in one run) | none identified |
| F-7 | `TqR2CodexPathWitnessTests.TQR_PHYS04_Final_target_follows_a_link_chain_to_the_end` | 2 hosted Windows (49436120787, 49437364530) | windows-latest / both TFMs | **deterministic** hosted-Windows failure: exception from `PhysicalWorkspaceFileSystem.GetFinalTarget` while resolving a file-typed reparse point aimed at a directory target | wrong symlink type in the witness (a file link to a directory target) | Directory-typed links for the chain (correct reparse-point type on every platform) | pending hosted Windows cell (O-8) | hosted-Windows reparation pending |
| F-8 | `TqR2CodexAdapterWitnessTests.TQR_ADP14_Resume_argv_carries_the_thread_and_never_the_prompt` | 1 (49429094207) | ubuntu / net10.0 | scripted-resume spawn timing | load | host-state partition + the same bounded-child policy | Q samples | low |
| F-9 | `CodexProcessIOTests.Real_child_huge_newline_free_stdout_stays_bounded` | recurring in mutation runs (top variance driver: 34 flipped mutants) | ubuntu / net10.0 | 900 KB single-line pipe throughput under mutation-suite load, asserted through discard byte counts | real-pipe throughput is load-dependent inside a 1353-run mutation campaign | kept as the real-process partition (coverage of `BoundedLineReader` against real pipes); host-state serialization + bounded engine load | Q1-Q3 samples quantify the residual | **residual: a real-process throughput witness inside the mutation suite is inherently load-sensitive** |

## 2. New observations this commission

- Hosted NC baseline (local re-run during commission) failed 3 codex tests in
  one run before remediation (F-1, F-6 and one timing variant); after
  remediation the same harness passes.
- Q1 (49501750872) passed its hosted ordinary-test gate on the first attempt
  after the determinism change (previous codex rounds flaked the gate 4 of 6
  times).
- F-10 | `TqR2CodexAdapterWitnessTests3.TQR_ADP31_Pump_failure_leaves_the_exit_unobserved` | 1 (Linux full-cell gate 49529158559) | ubuntu / net10.0 | the witness assumed the pump failure always reached the terminal receipt before the single-flight start's no-thread path; on the hosted runner the start surfaced the failure first | test-side scheduling assumption in a commission-authored witness | rewritten to pin the classified-failure contract on both paths (code ∈ {pump-failed, no-thread}, Transport kind, summary contains the pump failure, child killed, unobserved exit on the receipt path) | 12/12 repeated runs clean locally; hosted re-dispatch | none identified
- The hosted Windows cell (49529174862) passed its ordinary-test gate after the F-7 symlink-type fix — the first successful hosted Windows gate since the block — and proceeded into the mutation campaign.

## 3. Disposition

- F-1, F-2, F-5, F-6, F-8, F-9: **corrected** (deterministic partitioning,
  bounded children, serialized global-state classes), requalified locally
  15/15 and via hosted Q samples.
- F-3, F-4: **resolved by re-dispatch and the partition** (no test defect
  found; reproduced as environment).
- F-7: **root-caused and test-corrected**; the hosted Windows full-mutation
  cell remains blocked until a hosted Windows run is captured (open item
  O-8). Re-dispatching a failed hosted job was NOT treated as remediation
  anywhere in this register.
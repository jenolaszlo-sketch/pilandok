# D-TQR08 — Infrastructure Flake and Loss Register

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01

## 1. Ordinary-test gate flakes on the hosted single runner (no measurement taken)

All campaign dispatches run an "Ordinary tests before mutation" gate
(`dotnet test Pilandok.slnx --configuration Release`) before mutation. The
following dispatches lost the gate to flaky pre-existing real-process /
filesystem tests; **no mutation measurement was taken and none was
manufactured** — each was re-dispatched per protocol.

| Run | Component | Commit | Flaky test (pre-existing) | Note |
|-----|-----------|--------|---------------------------|------|
| 49333666762 | security-codex | c0800f6 | `TQR_REAL05_Dispose_kills_a_blocked_child_instead_of_hanging` | net10.0 only; net8.0 passed in the same run |
| 49379399925 | security-codex | 362720a7 | `TQR_ADM05_Executable_appearing_at_launch_is_refused` | no `File.Exists` visibility at launch; production logic confirms rooted+absent+unbound is a no-op, so the witness file was invisible on the runner |
| 49415967017 | security-codex | 3a8f920a | `CodexWorkspaceTests.Accepts_nested_workspace_through_interior_link` | interior-link resolution on the hosted runner |
| 49429094207 | security-codex | f166eb21 | `TQR_ADP14_Resume_argv_carries_the_thread_and_never_the_prompt` | green locally (both TFMs) and on re-dispatch; hosted-runner scripted-process resume flake |
### 1b. Deterministic hosted-Windows failure (blocked cell)

`TqR2CodexPathWitnessTests.TQR_PHYS04_Final_target_follows_a_link_chain_to_the_end`
fails **deterministically** on the hosted `windows-latest` runner (two
attempts: 49436120787, 49437364530), in both target frameworks, with an
exception thrown from `PhysicalWorkspaceFileSystem.GetFinalTarget`
(`WorkspacePathResolution.cs:49-60`) while resolving a file-symlink ->
directory-symlink -> directory chain. The same test passes on the developer
Windows host (both TFMs). This is an environment-specific behavior of
symlink creation/resolution on the hosted runner, in a predecessor-owned
physical-filesystem witness, and it blocks the Windows full-campaign cell
(every campaign job runs the whole-suite ordinary gate before mutation).
No measurement was taken from either failed run. Registered as open item
O-8 (D-TQR26).
| 49420258868 | full | 934115ca | TqR2CodexPathWitnessTests.TQR_PHYS07-family | ordinary-test gate of the second F1 cell; no measurement taken; re-dispatched as the windows cell 49436120787 |
| 49318901865 | project-planning-durable | 9da24f3 | `TQR_REAL02_Without_a_prompt_stdin_is_closed_at_spawn_so_the_child_ends` | net10.0 only; net8.0 passed in the same run |

### 1a. Earlier events recorded during the predecessor phase (carried forward)

These were recorded in the predecessor-era rounds log and are carried into
this register for completeness; all were re-dispatched, and no measurement was
taken from a failed gate.

| Run | Component | Flaky test / loss | Note |
|-----|-----------|-------------------|------|
| 49179077236 | campaign | runner SIGTERM (143) | engine log lost; re-dispatched |
| 49195695127 / 49195692861 | campaign | missing log blob (404) | job log lost; recorded as infra loss, no evidence reconstructed |
| 49284792194 | campaign | `TQR_PHYS07` net10.0 flake | the `response is null`-style guards are unreachable via the Baize streaming extension (E2, D-TQR09) |
| 49288686742 | push smoke | `Kill_exit_and_dispose_races` net8.0 flake | push-gate only; no measurement affected |

Each flake was observed in exactly one target framework or one test per run,
with the rest of the 1 400+ test solution green in the same run; the same runs
pass on re-dispatch (runs 49388172082, 49416690651, 49324516534,
49324523936, and the durable R4 round 49398359961).

## 2. Local-host observations of the same class

- The same real-process tests (`TQR_REAL02`, `TQR_REAL05`,
  `TQR_ENV01`-family) flake on the local Windows host under parallel load.
- The commission negative-control harness therefore uses a **per-control
  baseline** (each witness proven green immediately before its own injection)
  rather than a whole-suite baseline, so an unrelated flake cannot either
  block or fake the control evidence (D-TQR07).

## 3. Earlier infrastructure losses (predecessor + this commission, recorded)

| Event | Loss | Handling |
|-------|------|----------|
| Runner SIGTERM (143) on a hosted campaign | engine log lost | re-dispatched |
| Missing log blob (404) for a failed job | log lost | recorded as infra loss; no evidence reconstructed |
| Run 49152301586 | per-mutant report lost | workflow hardened (`mutation-campaign-scratch-<run>` artifact) |
| Windows run 49152301586 | reconciled at engine-aggregate level only | documented in D-TQR02; Windows re-measurement deferred to Phase D/E |

## 4. Non-chased items

- `TQR_REAL02`/`TQR_REAL05` timing hardening was evaluated and not pursued:
  they are predecessor-owned real-process witnesses whose contract is
  unchanged; the flakes are environmental and resolve on re-dispatch.
- The guarded `response is null` paths in the Baize streaming adapters remain
  E2 (unreachable through `CompleteStreamingAsync`, which always returns a
  response); they are classified, not chased.
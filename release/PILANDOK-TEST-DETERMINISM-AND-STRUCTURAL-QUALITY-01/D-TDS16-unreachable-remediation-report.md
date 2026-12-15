# D-TDS16 — Unreachable-Code and Structural Remediation Report

Commission: PIPILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Method

Every unreachable survivor was adjudicated against the four dispositions the
commission enumerates: **eliminate** (dead), **simplify** (redundant),
**restructure** (reorganize), or **retain** (justified defensive behavior).
The independent review's live probes were used where static reading was
insufficient (engine error shapes, compiler capability manifests, fork-point
branch execution).

## 2. Per-cluster dispositions

| Cluster | Mutants | Disposition | Justification |
|---------|---------|-------------|---------------|
| `ConfigureAwait(false)` arguments | 25 | **retain** | Library convention; equivalence is context-relative and deletion would introduce a deadlock hazard (D-TDS15) |
| Engine-throws-first status guards (lines 72-77, 116, 176, 179-180) | 8 | **retain** | Fail-closed backstop against an engine contract change; the engine throws inside `WaitForCompletionAsync` before these checks run. |
| Compile-failure guard (line 220) | 1 | **retain** | The compiler suppresses `Plan` when `!Succeeded`, so the disjunction is perfectly correlated in the observed direction — defensive against a compiler contract change. |
| Admission-failure branch (lines 231-235) | 5 | **retain** | Probed: the compiler-inferred capability manifest is empty for this DSL grammar, so the empty grant policy never refuses. The branch is live if a capability-declaring construct reaches the grammar (external Penghou grammar), and it is the host's only fail-closed path in that case. |
| Fork-point fallbacks (lines 293-312) | 9 | **retain** | Cover an external nullable `ExecutionOrder`; cheap fail-fast guards over data this component does not own. |
| `Increment` sign guard (line 273) | 1 (population) | **ELIMINATED** | Dead under `NumberStyles.None`; the version-`0` boundary is unreachable through the public surface because the host always registers version "1" first and `RegisterAsync` requires an existing run. Deletion approved by the review (D-TDS10). |
| `RunError` fallback chain (line 358, 360 after deletion) | 2 | **retain (both)** | id 164 confirmed unreachable (failed runs always carry an engine error); the sibling row is observationally identical for failed runs — both fallbacks are dead whenever an error exists. **Correction (terminal-review finding B2):** an earlier draft claimed the new `TQR_DUR42` witness killed one of these survivors; the D1→D2 diff (0 newly killed) proves it did not — the witness pins the behaviour without shifting the score. |
| Recovered fingerprint sentinel / fork actor (lines 167, 210) | 2 | **retain** | Neither value influences an observable outcome; deleting the sentinel string would silently degrade the run record's attribution. |
| Repeat-body traversal (line 334) | 1 | **retain** | Live once the DSL gains a repeat construct; no test plan uses it today. |
| Evidence "null" literal (line 346) | 1 | **retain** | Diagnostic sentinel for an unreachable null output. |

## 3. Production changes made

| Change | Scope | Behavioral effect |
|--------|-------|-------------------|
| Delete `|| number < 0` in `Increment` | one condition | none (the condition could never be false after a successful parse); population 170 → 166 |

No other production structure was changed. No public API changed. No
assertion, timeout, admission control, or contract was weakened.

## 4. Preserved invariants (attestation)

- External contracts: unchanged (ApiCompat re-verified, D-TDS26).
- Defensive invariants: all guards retained except the proven-dead one.
- Cancellation/exception semantics: unchanged.
- Durable state correctness: unchanged (recovery and persistence witnesses
  TQR_DUR20-24 re-run green).
- Compatibility with previously supported persistence and recovery:
  unchanged; no store schema change.
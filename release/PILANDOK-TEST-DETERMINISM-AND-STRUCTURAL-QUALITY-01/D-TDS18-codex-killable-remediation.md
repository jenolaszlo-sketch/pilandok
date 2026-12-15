# D-TDS18 — Execution.Codex Killable-Mutant Remediation Report

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01

## 1. Corrected survivor picture

**Correction (independent terminal review, finding B1):** an earlier draft of
this commission's evidence claimed the Codex component had **zero**
ConfigureAwait survivors; that claim was produced by a defective path mapping
in the commission's classification script and is **false**. The corrected
measurement against the commission's own Q4 mirrored report
(`security-codex-Q4-codex-run-49524318527`):

- 229 survivors total;
- **23 are `ConfigureAwait(false)` → `ConfigureAwait(true)` boolean flips**
  (18 in `CodexExecAdapter.cs`, 5 in `CodexProcess.cs`); Q2 shows 22 of 228.
- The predecessor's "~30 ConfigureAwait-equivalent" figure was therefore
  approximately right, and the E1 framing is reinstated for this component.

Remaining survivor distribution after the E1 correction (Q4):

| File | Survivors (F2 basis) | of which ConfigureAwait E1 (Q4) |
|------|--------------------|--------------------------------|
| CodexExecAdapter.cs | 96 | 18 |
| CodexEnvironmentPolicy.cs | 24 | 0 |
| CodexProcess.cs | 23 | 5 |
| WorkspacePathResolution.cs | 28 | 0 |
| WorkspaceAdmission.cs | 16 | 0 |
| ExecutableAdmission.cs | 15 | 0 |
| WorkspaceIdentity.cs | 13 | 0 |
| CodexJsonlEvent.cs | 5 | 0 |
| CodexExecOptions.cs | 3 | 0 |

## 2. Phase-F batch 9 witnesses (commit 34c07624)

Eight contract witnesses added against the scripted-factory seam:

| Witness | Kills |
|---------|-------|
| `TQR_ADP35_Adapter_ctor_rejects_null_options` | ctor guard (line 83) |
| `TQR_ADP36_Adapter_ctor_fails_fast_on_invalid_run_bounds` | ctor-time validation of the run deadline and child environment |
| `TQR_ADP37_Operation_guards_carry_exact_parameter_names` | Start/Cancel/Resume null guards + precancelled resume (lines 481, 503-505) |
| `TQR_ADP38_Schema_refused_at_launch_is_classified_transport_with_the_reason` | schema-refused classification and message (lines 364-366) |
| `TQR_ADP39_Executable_refused_at_launch_is_classified_transport_with_the_reason` | executable-refused classification and message (lines 370-372) |
| `TQR_ADP40_Missing_thread_identity_messages_are_exact` (2 cases) | no-thread message selection (lines 670-676) |
| `TQR_ADP41_Terminal_counters_are_exact_per_event_class` | EventsObserved / UnknownEvents counters (lines 906, 910) |

Kill verification by defect-injection rehearsal (hash-verified restore):
ctor guard, cancel guard and `EventsObserved` counter each detected by the
new witnesses; not-detected mutants (the single-diagnostic join separators,
the boundary-equivalent summary truncations, the internal `MalformedLines`
counter which no public surface exposes, and the once-only receipt
assignment) were classified and left as E2/E3 rather than chased with
meaningless assertions.

## 3. Measurements

| Sample | Run | Commit | K | S | DKR |
|--------|-----|--------|---|---|-----|
| Pre-remediation (variance set) | 49416690651 / 49420243227 / 49430626371 | - | 694 / 641 / 647 | 177 / 223 / 228 | 79.68 / 73.76 / 74.37 % |
| Q1 (post-determinism infra) | 49501750872 | 91c7f8d7 | 634 | 236 | 72.87 % |
| Q2 (post batch 9) | 49512471135 | 34c07624 | 656 | 228 | 74.21 % |
| Q3 (post batch 9) | 49516846796 | e8286c6 | 644 | 228 | 73.85 % |
| Q4 (post batch 9) | 49524318527 | 89e315b | 642 | 229 | 73.71 % |

## 4. Remaining work to the 90 % gate

Codex needs ≥ 780 kills of ~871 executed (about +125 from the Q2/Q3 level).
The remaining killable population is concentrated in `CodexExecAdapter`
(timer/deadline boundary witnesses against the scripted clock, the launch
fence and slot paths, cancellation message variants), `CodexProcess`
(reader construction guards), and `WorkspacePathResolution` (case-probe and
link-cycle edges). Each requires a genuine contract witness; the estimate is
recorded in D-TDS32 as the quantified residual.
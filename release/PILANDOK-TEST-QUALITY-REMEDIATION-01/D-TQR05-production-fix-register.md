# D-TQR05 — Production Fix Register

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Branch: `commission/pilandok-test-quality-remediation-01`

## 1. Scope of production change under this commission

Two production/CI files changed relative to the sealed predecessor
(`commission/pilandok-test-quality-01` @ `2f4bc72`):

| # | File | Change | Failing-first witness |
|---|------|--------|-----------------------|
| P-01 | `src/Pilandok.Execution.Codex/ExecutableAdmission.cs` | `VerifyBeforeLaunch` re-establishes the executable pin for rooted resolutions and lets an unresolved bare name fall through to the launch-time schema verification instead of returning early (previously a bare-name CLI skipped the schema re-check entirely) | `TQR_ADM12_Schema_is_verified_at_launch_even_for_a_bare_unresolved_cli` (`tests/Pilandok.Execution.Codex.Tests/TqR2CodexWitnessTests.cs`) |
| P-02 | `.github/workflows/mutation-ci.yml` | Campaign/gate steps that execute PowerShell run under `shell: pwsh` (the workflow-dispatch inputs are consumed correctly) | every campaign reconciliation step (`RECONCILE-OK`, exit 0) |

No other production source file was modified by this commission. All other
commission work is test-only additions (see D-TQR06).

## 2. Failing-first evidence for P-01

- The witness `TQR_ADM12` admits a **bare** (non-rooted) CLI name with an
  output schema, deletes the schema, and requires
  `ValidateExecutableBeforeLaunch()` to refuse with `SchemaRefusedException`
  / reason `schema-missing`.
- Under the predecessor behavior the bare-name path returned before the schema
  check, so the deleted schema was not detected: the witness failed first.
- The fix (P-01) makes the rooted/unrooted branch fall through, and the witness
  passes.
- Negative control **NC-R01** re-injects the early-return defect and requires
  the witness to fail again: DETECTED (see D-TQR07).

## 3. Back-compat statement

- The public surface of every package is unchanged by P-01 and P-02:
  `ExecutableAdmission` is `internal`; the workflow change touches CI only.
- ApiCompat vs `v0.1.0-preview.7` is verified in D-TQR16.

## 4. Prohibited-practice attestation

- No threshold was lowered, no tier reclassified, no survivor excluded, no
  population shrunk, no test asserts only happy paths, no assertion is
  implementation-coupled, no failure suppressed, and no evidence manufactured.
- Equivalence-class survivors are classified, not hidden (D-TQR09), and are
  still counted in every DKR numerator/denominator in D-TQR12.
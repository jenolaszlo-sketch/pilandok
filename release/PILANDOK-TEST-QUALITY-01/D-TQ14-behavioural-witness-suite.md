# D-TQ14 — Behavioural witness suite and negative controls (Phase G, G-TQ06)

**Date:** 2026-12-13 (UTC) · **Component:** `Pilandok.Execution.Authorization` (Critical tier) · **Files:** `tests/Pilandok.Execution.Authorization.Tests/TqContractWitnessTests.cs` (14), `TqRemediationWitnessTests.cs` (12), `mutation/Invoke-NegativeControls.ps1` (14 controls)

## 1. What a witness has to be

A witness is a test that exists because a consumer relies on the behaviour, not because a mutant exists. Every test below asserts something a host, an operator, or a downstream component acts on: a fail-closed status, a machine-readable reason token, a bounded input, or a diagnostic that names its cause. No test asserts an internal representation, and none was written by reading a mutant and writing an assertion for its replacement string — that would produce tests that die with the implementation and prove nothing about the contract.

The population was measured *before* the tests were written (D-TQ10), so the tests target behaviour that was demonstrably unasserted, not a hypothetical.

## 2. The 26 witnesses

| Test | Contract asserted | Mutants it targets |
|---|---|---|
| `TQ_A1` | A Hufu `Deny` propagates its reason code to the caller | decision reason branches |
| `TQ_A2` | An `Unavailable` decision propagates its reason code (not folded into deny) | decision reason branches |
| `TQ_A3` | A pre-cancelled token refuses **before** any binding resolution occurs | cancellation check |
| `TQ_A4` | A blank tenant identity is refused at construction | tenant guard |
| `TQ_A5` | All four host seams are mandatory (null rejected) | constructor guards |
| `TQ_A6` | A null preflight context throws before the store is touched | context guard |
| `TQ_A7` | A child-context factory returning null denies with its reason | factory null path |
| `TQ_A8` | An unbounded host child context denies with its reason | context validation |
| `TQ_A9`/`TQ_A10` | Documented default tokens `qingniao.start-denied` / `start-unavailable` are kept when Hufu supplies no reason | default token arms |
| `TQ_A11`/`TQ_A12` | Unknown scope kind / null requested authority cannot be constructed; the mapper guard is defence-in-depth | documented as unreachable (E2), asserted as contract precondition |
| `TQ_A13` | `TryResolve` fails closed on a *decodable but invalid* context | validity guard |
| `TQ_A14` | `Encode` refuses an empty context field and names it | field guard + message |
| `TQ_R1` | Authority action names are case-sensitive (`readfile` ≠ `ReadFile`) | `ignoreCase: false` |
| `TQ_R2` | Binding-resolver failure ⇒ `Unavailable` + `qingniao.start-binding-unavailable` | reason token |
| `TQ_R3` | A non-canonical provider is denied with `qingniao.start-request-invalid` | canonicalization + token |
| `TQ_R4` | Authority failure ⇒ `Unavailable` + `qingniao.start-authority-unavailable` | reason token |
| `TQ_R5` | A malformed derivation command is denied with its cause, never sent to the store | malformed-command path |
| `TQ_R6`–`TQ_R11` | Attachment decode/encode diagnostics: missing value, unsupported shape, foreign binding, unbounded binding, non-base64, empty decoded field | 6 diagnostic tokens |
| `TQ_R12` | Blank tenant identity rejected with its reason at the authorizer | tenant diagnostic |

Two of these (`TQ_A11`, `TQ_A12`) are explicitly *not* credited with a kill: they document why the mapper's default arm is unreachable. They exist so the next reader does not re-derive it, and D-TQ12 records the corresponding mutants as E2 rather than claiming credit.

## 3. Negative controls — 14/14 detected, executed

A witness that cannot fail is not evidence. `mutation/Invoke-NegativeControls.ps1` injects a deliberate defect into the production source, runs the targeted test, requires it to fail, then restores the file and re-checks its SHA-256. The baseline suite (55 tests) is executed first and must be green.

Raw evidence: `logs/negative-controls/` (`negative-controls.json`, `negative-controls.md`, one log per control, `baseline-tests.log`).

| Control | Test | Injected defect | Result |
|---|---|---|---|
| NC-01 | `TQ_A3` | cancellation check removed | detected (exit 1) |
| NC-02 | `TQ_R2` | binding-unavailable token → generic unavailable token | detected |
| NC-03 | `TQ_R4` | authority-unavailable token → generic unavailable token | detected |
| NC-04 | `TQ_R3` | request-invalid token → generic deny token | detected |
| NC-05 | `TQ_R1` | action mapping made case-insensitive | detected |
| NC-06 | `TQ_R12` | blank tenant silently substituted | detected |
| NC-07 | `TQ_A13` | context-validity check inverted | detected |
| NC-08 | `TQ_R8` | delegation/generation binding comparison removed | detected |
| NC-09 | `TQ_A14` | empty-field guard removed | detected |
| NC-10 | `TQ_R5` | malformed-command diagnostic loses its stable wording | detected |
| NC-11 | `TQ_A6` | null-context guard removed | detected |
| NC-12 | `TQ_R3` | provider canonicalization removed | detected |
| NC-13 | `TQ_R9` | binding guard removed | detected |
| NC-14 | `TQ_R7` | encoding version/arity check weakened to a no-op | detected |

Each failure was inspected to confirm it was the *intended assertion* failing, not a build error: e.g. NC-05 log shows `Expected decision.Status to be Deny … because Hufu authority action names are canonical; … but found Permit`. The distinction matters — a compile error would "fail" every control trivially.

The control set is wired into CI as a Tier‑1 job (`mutation-ci.yml` → `negative-controls`), so it re-runs on every qualifying push/PR rather than existing only as a one-off. Executed locally on Windows/pwsh 7 (`NEGATIVE-CONTROLS-OK`, 14/14) and on the hosted Linux runner.

## 4. Cross-framework and cross-OS execution of the witness suite

| Cell | Result |
|---|---|
| Local Windows, `net8.0` | 55/55 pass |
| Local Windows, `net10.0` | 55/55 pass |
| Hosted `ubuntu-latest`, `net8.0` + `net10.0` (run 49050895120) | 55/55 each |
| Hosted `windows-latest`, `net8.0` + `net10.0` (run 49050895120) | 55/55 each |

The same tests also run under mutation analysis with the MTP runner (D-TQ17), which is a *third* execution mode: that they kill mutants there, and pass here, is what makes them witnesses rather than assertions about the runner.

## 5. Verdict

G-TQ06 witness suite: **COMPLETE for the Authorization component.** 26 contract-faithful tests, 14 executable negative controls all detected, no production change required, cross-framework and cross-OS green.

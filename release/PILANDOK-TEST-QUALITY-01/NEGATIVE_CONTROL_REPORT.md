# NEGATIVE_CONTROL_REPORT.md - PILANDOK-TEST-QUALITY-01

**Required by:** workstation test-quality policy (ANDIRIT-MCP-PROD-01-R1) · **Date:** 2026-12-13 (UTC) · **Harness:** `mutation/Invoke-NegativeControls.ps1` · **Commission record:** D-TQ14 §3

## Method

For each control the harness: (1) runs the full Authorization witness suite and requires it green; (2) injects exactly one deliberate defect into production source; (3) runs the targeted test and requires a non-zero exit; (4) restores the file and re-checks its SHA-256; (5) records the defect, the test, the exit code and the failure line. It exits non-zero unless every control is detected, so it cannot silently pass as a no-op.

## Results - 14/14 detected

| Control | Test | Defect injected | Exit | Detected |
|---|---|---|---:|---|
| NC-01 | `TQ_A3` | cancellation check removed from `AuthorizeAsync` | 1 | yes |
| NC-02 | `TQ_R2` | binding-failure reason token replaced by generic unavailable token | 1 | yes |
| NC-03 | `TQ_R4` | authority-failure reason token replaced by generic unavailable token | 1 | yes |
| NC-04 | `TQ_R3` | request-invalid token replaced by generic deny token | 1 | yes |
| NC-05 | `TQ_R1` | action mapping made case-insensitive | 1 | yes |
| NC-06 | `TQ_R12` | blank tenant identity silently substituted | 1 | yes |
| NC-07 | `TQ_A13` | `TryResolve` context-validity check inverted | 1 | yes |
| NC-08 | `TQ_R8` | delegation/generation binding comparison removed | 1 | yes |
| NC-09 | `TQ_A14` | empty context-field guard removed | 1 | yes |
| NC-10 | `TQ_R5` | malformed-command diagnostic loses its stable wording | 1 | yes |
| NC-11 | `TQ_A6` | null-context guard removed | 1 | yes |
| NC-12 | `TQ_R3` | provider canonicalization removed | 1 | yes |
| NC-13 | `TQ_R9` | binding guard removed | 1 | yes |
| NC-14 | `TQ_R7` | encoding version/arity check weakened to a no-op | 1 | yes |

Baseline suite before injection: 55/55 pass. Tree restored and hash-verified after every control (`git status` clean).

## Failure quality (not just "something failed")

Each failure line was inspected to confirm the intended assertion fired. Examples:

- NC-05: `Expected decision.Status to be Deny ... because Hufu authority action names are canonical ... but found Permit.`
- NC-01: the resolver was invoked although the token was already cancelled.
- NC-08: `Decode` returned a context for a foreign delegation instead of throwing.

A compile error would also produce a non-zero exit, so "detected" alone is not sufficient; the recorded logs contain the assertion text.

## Correlation with mutation survivors

The controls are the inverse of the mutation campaign: Stryker removes a behaviour and asks whether the suite notices; a control re-introduces a behaviour-level defect and asks the same question with a named test. The tests that carry them were justified by the baseline survivor set (D-TQ12) - each targets a contract behaviour that was unasserted before this commission - rather than being written to raise a kill count.

## Where controls are enforced

- Locally: `pwsh -File mutation/Invoke-NegativeControls.ps1` (evidence in `logs/negative-controls/`).
- CI: Tier-1 job `negative-controls` in `.github/workflows/mutation-ci.yml` on every qualifying push/PR, artifact `negative-controls-<sha>`.

## Residual gap

Controls exist only for the Authorization component. Codex and Planning have no negative-control set yet; their open S1/S2 weaknesses (D-TQ13) are the reason (the behaviours are not yet asserted at all, so there is nothing to control). Recorded in D-TQ25.

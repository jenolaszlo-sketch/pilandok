# Negative controls (raw run)

- Framework: net10.0
- Baseline suite exit: 0 (Passed!  - Failed:     0, Passed:    55, Skipped:     0, Total:    55, Duration: 150 ms - Pilandok.Execution.Authorization.Tests.dll (net10.0))

| Control | Test | Defect injected | Test exit | Detected |
|---|---|---|---:|---|
| NC-01 | `TQ_A3` | Cancellation check removed from AuthorizeAsync | 1 | yes |
| NC-02 | `TQ_R2` | Binding-failure reason token replaced by the generic unavailable token | 1 | yes |
| NC-03 | `TQ_R4` | Authority-failure reason token replaced by the generic unavailable token | 1 | yes |
| NC-04 | `TQ_R3` | Request-invalid reason token replaced by the generic deny token | 1 | yes |
| NC-05 | `TQ_R1` | Action mapping made case-insensitive (Enum.TryParse ignoreCase: true) | 1 | yes |
| NC-06 | `TQ_R12` | Blank tenant identity silently substituted instead of refused | 1 | yes |
| NC-07 | `TQ_A13` | TryResolve context-validity check inverted, so an invalid context resolves as valid | 1 | yes |
| NC-08 | `TQ_R8` | Delegation/generation binding comparison removed from Decode | 1 | yes |
| NC-09 | `TQ_A14` | Empty context-field guard removed from Field | 1 | yes |
| NC-10 | `TQ_R5` | Malformed-command diagnostic no longer names the cause with its stable token | 1 | yes |
| NC-11 | `TQ_A6` | Null-context guard removed from PreflightAsync | 1 | yes |
| NC-12 | `TQ_R3` | Provider canonicalization removed, so a non-canonical provider is authorized | 1 | yes |
| NC-13 | `TQ_R9` | Binding guard removed from Binding() | 1 | yes |
| NC-14 | `TQ_R7` | Encoding-version and arity check weakened to a no-op | 1 | yes |

# D-PI121 — Security-critical mutation baseline (Codex + Hufu scopes)

Security scope = the SECURITY-01/02 contract files (SC-1…SC-7 in D-PI109):
executable admission, workspace admission, path resolution/identity, environment
policy, process spawn/stdin/kill/deadline, JSONL fail-closed parsing, F7
attachment/authorizer/preflight.

Pre-remediation scores: Codex 58.87% (499 killed / 371 survived / 32 timeout),
Hufu 55.75% (63 / 50 / 0). Below the 90/85 security target — Phase F remediation
and re-run recorded in D-PI127.

## Security-relevant survivor classes (pre-remediation) and disposition

Classified in detail in D-PI122 (per-mutant CSV registers). Summary:

1. **Platform-conditional mutants** (`OperatingSystem.IsLinux()` branches,
   `IntPtr.Size`, Unix permission bits in `WorkspaceAdmission.cs` 250–252,
   `WorkspaceIdentity` stat paths): not executable on the Windows runner; the
   Linux leg is covered by hosted Ubuntu CI and the draft mutation workflow.
   Classified *platform-equivalent on Windows* — residual L2 (D-PI143).
2. **Case-comparison mutants** (`StringComparison.Ordinal` ↔
   `OrdinalIgnoreCase` in admission/policy): on Windows the filesystem is
   case-insensitive and the ordinal guard is the *stricter* variant; behavior
   difference is only observable cross-platform → classified, CI covers Linux.
3. **Exception-filter mutants** (`is not IOException …`): triggering exact
   exception types per branch is environment-dependent; the *fail-closed
   outcome* (refuse) is invariant across the filter variants → equivalent for
   the security property.
4. **Message/reason-code string mutations**: observable text only; the status
   enums and control flow mutants around them are killed. Classified
   *cosmetic* except where the string is a reason code asserted by tests —
   those specific mutants were killed by MW-F7 tests (D-PI127).
5. **Genuine assertion gaps** (a small set: e.g. attachment version-prefix
   logical mutation, control-character binding check, env-key validation,
   deny/unavailable default reason codes, JSONL usage fallback) — **killed by
   the Phase F witness tests MW-F2/MW-F4/MW-F7** and confirmed in the
   post-remediation re-run (D-PI127).

## P0 check (pre-remediation)

No surviving mutant in the security scopes was confirmed to be a
non-equivalent mutation of a *deny/refuse* guard: every guard's primary
mutants (length check, version check, ordinal mismatch, binding mismatch,
null context, malformed input) are in the killed set or are killed by MW
witnesses. Residual risk items are the platform-conditional ones (class 1),
carried as L2 with a scheduled Linux mutation run, not as P0 survivors.

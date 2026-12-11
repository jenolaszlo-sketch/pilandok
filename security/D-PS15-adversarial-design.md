# D-PS15 — Adversarial programme design SEC-01…SEC-20 (Phase G)

All cases run against the **production** `CodexExecOptions`/`CodexExecAdapter`
(`tests/.../CodexWorkspaceSecurityTests.cs`); the scripted process factory is
test-only — the production `ProcessCodexProcessFactory` is untouched. All
fixtures are synthetic under the disposable temp root. No real workstation
files, no network, no credentials, no untrusted binaries.

| Id | Attack / property | Expectation |
| --- | --- | --- |
| SEC-01 | Admitted existing workspace is identity-bound and stable | `IsWorkspaceIdentityBound == true`, verify returns workspace |
| SEC-02 | Workspace outside root | `ArgumentException` at construction |
| SEC-03 | `..` traversal | `ArgumentException` |
| SEC-04 | Leaf symlink redirect | `ArgumentException` |
| SEC-05 | Intermediate link redirect (escape through interior component) | `ArgumentException` |
| SEC-06 | Nested (multi-level) redirect | `ArgumentException` |
| SEC-07 | Alias retarget after admission | `UnauthorizedAccessException` from verify |
| SEC-08 | Admitted workspace replaced by link to outside | refused |
| SEC-09 | Approved root replaced by junction (containment still passes textually) | refused via root identity |
| SEC-10 | Ancestor of root replaced | refused via ancestor identity |
| SEC-11 | Substitution at the last host-controlled moment, then `StartAsync` | `codex.workspace-refused`, **0 spawns**, no handle capture |
| SEC-12 | Shared/subordinate-writable root | Linux: non-sticky world-writable root rejected at admission; Windows: identity binding present as the enforcement point |
| SEC-13 | Host cannot establish identity | admission fails closed (`PlatformNotSupportedException`) |
| SEC-14 | Identity unobtainable for existing dirs / root deleted after admission | fail closed / refused |
| SEC-15 | Genuine refusal classification through `StartAsync` | Transport + `codex.workspace-refused` + non-retryable + 0 spawns |
| SEC-16 | Unexpected identity-provider error | **not** masked as refusal (propagates) |
| SEC-17 | Cancellation before launch | `OperationCanceledException`, 0 spawns |
| SEC-18 | 50-way concurrent verification | all return the admitted workspace |
| SEC-19 | No leaked directory handles (200 verifications, then delete works) | delete succeeds |
| SEC-20 | Refusal diagnostics disclose no paths | message contains neither root nor parent |

## Deterministic races and negative controls

- "Deterministic race": SEC-11/SEC-15 substitute the workspace immediately
  before the launch call — the last point the host controls — and prove the
  spawn never happens. A true in-window race cannot be made deterministic
  without OS guarantees and is therefore **not claimed closed** (D-PS07);
  the supported profile is the documented mitigation.
- Negative control: the same scenarios compiled against `eb04cd9` must (and
  do) spawn — D-PS04/D-PS16. This proves the tests bite.

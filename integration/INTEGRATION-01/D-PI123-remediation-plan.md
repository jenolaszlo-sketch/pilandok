# D-PI123 — Phase F remediation plan (risk-ranked)

Ranked by security impact, then coverage leverage:

1. **P0 — F7 attachment decoding guards** (`HufuExecutionAttachment.cs`):
   version-prefix logical mutant (line 98), control-character binding check
   (line 164, both logical and `Any→All` variants), statement/string mutants
   on the decode path. → witness tests `MW_F7_*` in `HufuMutationWitnessTests.cs`.
2. **P0 — authorizer fail-closed reasons** (`HufuProviderStartAuthorizer.cs`):
   null-context guard (line 52), default deny/unavailable reason codes
   (119/121). → `MW_F7_Null_authorization_context…`, `MW_F7_Deny/Unavailable_without_decision_reason…`.
3. **P1 — child environment validation** (`CodexEnvironmentPolicy.cs` 58,
   `CodexExecOptions.cs` 214/221): malformed env keys (`=`, NUL) and values
   (NUL) must be rejected at construction. → `MW_F2_*` theory tests.
4. **P1 — protocol parser totality** (`CodexJsonlEvent.cs`): non-object
   `usage` must not shadow flat token fields; partial usage preserved; zero
   counts valid. → `MW_F4_*` tests.
5. **P2 — guihua 44.69%**: survivor classes are predominantly EQ-TEXT/EQ-STMT
   (planning-loop messages/logging) and EQ-PLAT; no security contract lives in
   Guihua. Remediation = classification + accepted residual (L6), plus targeted
   tests only where a non-equivalent behavioral mutant was found (none
   confirmed in the survivor sample reviewed; per-mutant register retained).
6. **P3 — timeout mutants (codex 32, guihua 12)**: not assertion failures;
   re-run obligation at concurrency 1 recorded (L5).

Remediation executed by adding tests only — **no production code changed in
Phase F** (GP-05 fail-closed: the candidate keeps the SECURITY-02 semantics;
the defects N1–N9/W1–W8 demonstrate live only in isolated clones/worktrees).

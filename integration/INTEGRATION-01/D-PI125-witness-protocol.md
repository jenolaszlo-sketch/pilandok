# D-PI125 — Semantic mutation witness protocol (W1–W8)

Purpose (GP-04 "test the tests"): prove that the SECURITY-01/02 contract tests
detect each documented defect class semantically, not just statistically.

## Isolation rule (GP-05 fail-closed)

Witnesses run **only** in an isolated local clone
(`D:\temp\pilandok-int01\witness-clone`, cloned from the candidate repo at the
qualified head). No defect is ever applied to
`commission/pilandok-integration-01`. The clone is deleted after evidence
admission; the candidate's `git status` is verified clean of defects before
sealing (D-PI144).

## Protocol per witness (7 steps)

1. Verify clone working tree clean (`git status --porcelain` empty).
2. Apply exactly one defect (single-point source edit, listed below).
3. Record the defect diff in the witness log.
4. Run the targeted contract test(s) (`dotnet test --filter …`): **must FAIL**
   (non-zero exit). Log captured.
5. Restore (`git checkout -- <file>`); verify clean.
6. Re-run the same filter: **must PASS** (exit 0).
7. Record `detected = defect-run failed AND clean-run passed` in
   `witness-summary.log`.

## Witness table

| ID | Finding | Defect injected (isolated clone only) | Targeted tests |
| --- | --- | --- | --- |
| W1 | F1 | `ExecutableAdmission.VerifyBeforeLaunch`: path-change comparison disabled | SEC21, SEC24 |
| W2 | F2 | `CodexProcess`: `start.Environment.Clear()` removed (child inherits ambient env) | SEC27, SEC27r |
| W3 | F3 | prompt passed as argv instead of `-` stdin sentinel | SEC31, SEC31r |
| W4 | F4 | `CodexJsonlEvent.Malformed` case disabled (malformed records ignored) | SEC33, SEC34 |
| W5 | F5 | kill-failure code `codex.kill-failed` downgraded (not recorded as failure) | SEC36 |
| W6 | F6 | deadline outcome reported as `codex.cancelled` instead of `codex.deadline-exceeded` | SEC37, SEC37b |
| W7 | F7 | authorizer workspace-binding ordinal check skipped | `Workspace_mismatch_denies_without_authority_contact` |
| W8 | F7 | legacy v1 attachment encoding accepted (version check removed) | `Legacy_unbound_encoding_is_refused_not_upgraded` |

Runner: `run-witnesses.ps1` (kept in scratch, not committed); logs
`witness-W*.log`, `witness-summary.log` mirrored under
`integration/INTEGRATION-01/logs/`.

Results: D-PI126.

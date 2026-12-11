# D-PI126 — Semantic witness results (W1–W8)

Executed in the isolated clone `D:\temp\pilandok-int01\witness-clone` (cloned
from the candidate at the qualified head; candidate never touched — verified by
clean `git status` in the candidate before sealing, D-PI144). Protocol:
D-PI125 (7 steps per witness). Logs: `logs/witness-W*.log`,
`logs/witness-summary.log`.

| ID | Finding | Defect | Defect-run | Clean-run | Detected |
| --- | --- | --- | --- | --- | --- |
| W1 | F1 | pre-launch executable re-verify comparison disabled | FAIL (SEC21/SEC24) | PASS | yes |
| W2 | F2 | `Environment.Clear()` removed | FAIL (SEC27/SEC27r) | PASS | yes |
| W3 | F3 | prompt in argv instead of stdin `-` | FAIL (SEC31/SEC31r) | PASS | yes |
| W4 | F4 | malformed JSONL record ignored | FAIL (SEC33/SEC34) | PASS | yes |
| W5 | F5 | kill failure not recorded as `codex.kill-failed` | FAIL (SEC36) | PASS | yes |
| W6 | F6 | deadline outcome misreported as `codex.cancelled` | FAIL (SEC37/SEC37b) | PASS | yes |
| W7 | F7 | authorizer workspace-binding check skipped | FAIL (workspace-mismatch test) | PASS | yes |
| W8 | F7 | legacy v1 attachment accepted | FAIL (legacy-refusal test) | PASS | yes |

Result: **8/8 witnesses detected** (defect run non-zero exit, clean run exit 0).
Exact exit codes and diffs are in the per-witness logs; summary in
`witness-summary.log` (mirrored under `integration/INTEGRATION-01/logs/`).

This is the executable proof that the SECURITY-01/02 contract tests detect each
documented defect class semantically — mutation scores alone would not show it.

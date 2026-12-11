# NEGATIVE_CONTROL_REPORT — PILANDOK-INTEGRATION-01 (receipt artifact, ANDIRIT-MCP-PROD-01-R1)

Negative controls prove the test suite detects deliberate defects
("test the tests", GP-04). Two layers:

## Layer 1 — manual defect on the candidate (fail/detect, then restore)

- Defect: `HufuExecutionAttachment.cs` `parts.Length != 8` → `!= 7`.
- Result: Hufu suite **3 failed / 19 passed** (exit 1); restored → 22/22 (exit 0).
- Logs: `../logs/mutation/witness-manual-1.log`, `witness-manual-0.log`.
- Mutation smoke on the same file killed 38/47 mutants (MTP), confirming
  generated mutants are detected: `../logs/mutation/stryker-smoke-mtp.log`.

## Layer 2 — historical N1–N9 re-executed against the sealed baseline 366fe2d

Isolated worktree `baseline-366fe2d` + disposable harness (never in the
candidate; removed after admission). All nine baseline defect behaviors
reproduced (log `../logs/mutation/integ-n-controls.log`):

| Control | Observed baseline defect behavior |
| --- | --- |
| N1 | bare-name spawn used a different PATH dir than admission saw (`marker=path-b`) |
| N2 | caller-supplied absolute path outside the root was spawned |
| N3 | real child inherited ambient canary env (`canary-present=True`, 62 vars) |
| N4 | prompt visible in child argv (`argv-contains-prompt=True`) |
| N5 | malformed record + valid completion → Succeeded |
| N5b | wrong field type → threw (unclassified) |
| N6 | kill failure escaped as Win32Exception, failure code not recorded |
| N7 | no run-deadline option; hung child stayed Running after 2 s |
| N8 | announced workspace-b vs resolved workspace-a → Permitted |
| N9 | v1 attachment resolved without any expected delegation |

Each N1–N9 behavior is now covered by a failing-when-defective contract test on
the candidate (SEC21–SEC42, F7 Hufu tests; W1–W8 semantic witnesses, D-PI126).

## Layer 3 — semantic witnesses W1–W8 (isolated clone, 7-step protocol)

Results in D-PI126; runner logs `../logs/witness-*.log`.

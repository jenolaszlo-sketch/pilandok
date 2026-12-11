# D-PI113 — Security regression and negative-control evidence (Phase C.4)

## F1–F7 regression re-execution on the integration candidate

Executed at integration branch head (full solution, `dotnet test Pilandok.slnx
-c Release`, exit 0 — D-PI108), which includes:

- Codex adversarial corpus SEC21–SEC42+ (32 controls, incl. real-child
  environment/stdin proofs and the F1 link/update variants): 127/127 per TFM.
- Hufu F7 controls (workspace ordinal mismatch, attachment v2 binding,
  foreign/stale/v1 refusal, non-MAC residual test): 22/22 per TFM.
- QH-02 continuity: runtime suite 467/467 per TFM.

Result: **all green, 0 failed, 0 skipped** (1,313 executions total).

## N1–N9 negative controls re-execution

Re-executed against an isolated, detached worktree at the sealed baseline
`366fe2d3de54fd617736c5b73855fd4b2d1469f8`
(`D:\temp\pilandok-int01\baseline-366fe2d`) with a disposable harness
(`tests/Sec02BaselineControls`, referencing baseline projects only — the
integration candidate is never contaminated). Harness output: see
`integ-n-controls.log` (SHA-256 in D-PI145 manifest).

| ID | Re-executed observation (OBS line, 2026-12-09) |
| --- | --- |
| N1 | `OBS N1 bare-name-spawn-marker=path-b (admission saw PATH=path-a; spawn used PATH=path-b)` |
| N2 | `OBS N2 caller-path-spawned=True path=...\outside-root\anything.bin` |
| N3 | real child env: `env-count=62`, `canary-present=True` (ambient `SEC02_CANARY` inherited) |
| N4 | `OBS N4 argv-contains-prompt=True` — prompt visible in child argv |
| N5/N5b | `OBS N5 malformed-then-completion state=Succeeded`; `OBS N5b threw=InvalidOperationException` |
| N6 | `OBS N6 cancel-threw=Win32Exception; state-after-cancel=Cancelled; failure=none` (kill failure unrecorded) |
| N7 | `OBS N7 maxrunduration-property-exists=False; after-2s state=Running failure=none; cancel-state=CancellationRequested` |
| N8 | `OBS N8 announced=workspace-b resolved=workspace-a status=Permitted reason=authority.permit` |
| N9 | `OBS N9 v1-resolves-without-expected-delegation=True subject=delegation` |

## Isolation guarantees

- Baseline worktree is detached at the sealed commit; harness is untracked
  inside it; removed after evidence admission (baseline commit remains
  reachable from `main` and the remote).
- No deliberately defective code was introduced into
  `commission/pilandok-integration-01` (GP-05 / D.5 rule); semantic witnesses
  run in isolated clones only (D-PI126).

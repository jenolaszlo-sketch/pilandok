# D-PS14 — Adjacent execution-boundary findings register (Phase F)

Found while tracing the launch path. Only the **one small, directly related
fix** was implemented (F0). The rest are registered as deferred obligations
with owners; none are fixed in this commission because they are separate
runtime features or need their own authorization.

| # | Finding | Location | Risk | Disposition |
| --- | --- | --- | --- | --- |
| F0 | Refusal misclassification: adapter caught `ArgumentException` while validation throws `UnauthorizedAccessException` | `CodexExecAdapter.EnsureWorkspaceForLaunch` | refusals unclassified or invisible (QH-02 X7) | **Fixed** in `b676878` (D-PS10) — directly related to this boundary |
| F1 | `CliPath` / `OutputSchemaPath` are not validated or resolved against an allowlist | `CodexExecOptions` ctor | arbitrary binary execution if a caller passes a hostile path | Deferred — needs a host-side allowlist policy decision (separate commission) |
| F2 | Child inherits the full parent environment | `BuildInvocation` / `ProcessStartInfo` | secret leakage to the child | Deferred — needs an env-filter design (separate commission) |
| F3 | The prompt is passed in argv | `BuildInvocation` | prompt/secret exposure via process listings | Deferred — needs stdin/schema design (separate commission) |
| F4 | JSONL `GetString()` can throw `InvalidOperationException` on malformed events | event parsing | unclassified crash mid-stream | Deferred — error-classification work |
| F5 | `Kill` catches only `InvalidOperationException` | process wrapper | other kill failures propagate | Deferred — small but unrelated to QH-02 |
| F6 | No overall run deadline on the adapter (only per-request deadline) | `CodexExecAdapter` | hung child holds the slot | Deferred — lifecycle policy decision |
| F7 | `HufuExecutionAttachment` is base64, not a MAC; `HufuProviderStartAuthorizer` never compares `context.Workspace` to `binding.WorkspaceId` | Hufu provider | attachment forgery / workspace confusion in Hufu path | Deferred — Hufu commission; **not** fixed here (no Hufu change authorized) |

No unrelated runtime features were added; F1–F7 remain open obligations for
the next commissions, recorded here so they are not lost.

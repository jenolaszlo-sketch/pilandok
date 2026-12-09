# D-PI109 — Security contract and threat-boundary inventory

Contracts translated from the accepted F1–F7 requirements (SECURITY-01 D-PS14,
closed by SECURITY-02 D-PS127 under accepted Disposition B). Source locations
verified in the integration branch at `1ce8d29`.

| # | Contract | Protected asset | Trust boundary | Threat / failure condition | Required behavior | Forbidden behavior | Source locations |
| --- | --- | --- | --- | --- | --- | --- | --- |
| SC-1 (F1) | Executable admission & identity pin | host process | CLI executable on PATH / caller path | substitution, in-place rewrite, symlink swap, shadowing between admission and spawn | canonical resolution, OS object identity + SHA-256 pin, re-verify before spawn, refuse without spawning (`codex.executable-refused`, `codex.schema-refused`) | spawning an unverified or changed executable; shell invocation | `src/Penghou.Qingniao.Codex/ExecutableAdmission.cs` (`Create`, `VerifyBeforeLaunch`, `IsExecutableIdentityBound`) |
| SC-2 (F2) | Child environment allowlist | host environment / secrets | process environment boundary | ambient variables (incl. credentials) leaking into the child | default allowlist via `CodexProcessInvocation.Environment` with `Clear()`; additive `AdditionalEnvironmentVariables`; malformed entry fails at construction; `InheritFullEnvironment` explicit weak profile | silent full inheritance by default | `src/Penghou.Qingniao.Codex/CodexEnvironmentPolicy.cs`, `CodexExecOptions.cs`, `CodexExecAdapter.cs` |
| SC-3 (F3) | Prompt transport | prompt content (may contain secrets) | argv → child-visible process list | prompt exposed in argv | prompt via stdin with `-` sentinel (`PromptViaStandardInput`); never argv; resume carries no prompt | prompt in argv or fallback channel | `CodexExecAdapter.cs` (prompt write), `CodexExecOptions.cs` |
| SC-4 (F4) | Protocol parse fail-closed | operation outcome | child stdout JSONL | malformed/truncated/conflicting records | total never-throwing `TryParse`; `Malformed` → `codex.protocol-malformed` (Remote→Failed); first failure wins | treating malformed as success/ignorable Unknown; throwing to caller | `CodexJsonlEvent.cs`, `CodexExecAdapter.cs` (~L894–L919) |
| SC-5 (F5) | Termination honesty | host trust in child state | process kill boundary | kill failure hidden; descendants assumed dead | kill is a request; `codex.kill-failed`; `CodexTerminationReport` with `DescendantTerminationConfirmed=false` always | claiming confirmed tree termination | `CodexProcess.cs`, `CodexTerminationReport.cs`, `CodexExecAdapter.cs` (~L1407) |
| SC-6 (F6) | Run deadline | host availability | wall-clock vs child behavior | hung child; output/retry extending deadline | `MaxRunDuration` (default 30 min) from launch `Stopwatch`; watchdog records `codex.deadline-exceeded` first, kills, cancels; retries attach without extending; non-positive rejected | unbounded runs; deadline extension by output/retry | `CodexExecOptions.cs` (`MaxRunDuration`, `DefaultMaxRunDuration`), `CodexExecAdapter.cs` (~L825–L845) |
| SC-7 (F7) | Workspace & attachment binding | start request authority | host↔authority↔child context | wrong workspace; unbound/foreign/stale attachment | ordinal workspace comparison to host-resolved binding before authority contact (`qingniao.start-workspace-mismatch`); attachment `hufu-context-v2` bound to delegation+generation; v1/foreign/stale refused | accepting mismatch; upgrading v1; treating attachment as bearer credential/MAC | `src/Penghou.Qingniao.Hufu/HufuProviderStartAuthorizer.cs`, `HufuExecutionAttachment.cs` |

## Operational prerequisites (contractual, from accepted SECURITY-02 residuals)

- **S1**: pinned executable location must not be writable by the principal that
  can write subordinate directories (host OS permissions; not runtime-verifiable).
- Verify→spawn TOCTOU remains a documented residual window.
- Bare unresolved executable names are a documented weak case (`IsExecutableIdentityBound=false`).
- F7 attachment is **not** a MAC: no host-owned key at the boundary; keyed design is a future prerequisite.

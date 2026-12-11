# D-PR107 — External execution and orchestration contracts (consolidated)

Source of truth: D-PI109 contract inventory SC-1…SC-7 + D-PS05 security contract +
D-PA06 execution semantics. Observable semantics are implemented in
`src/Penghou.Qingniao.Codex/` and `src/Penghou.Qingniao.Hufu/` and pinned by SEC21–42
and F7 tests.

| Contract | Observable semantics (current) |
| --- | --- |
| Workspace admission | real existing directory root; root+ancestor identity pinned at admission; Linux mode checks (non-sticky world-writable rejected, sticky admitted); recreated workspace needs fresh options; fails closed on unsupported FS |
| Executable admission | canonical resolution; OS identity + SHA-256 pin; re-verified before launch; substitution/rewrite/shadowing refused without spawn (`codex.executable-refused`); schema likewise (`codex.schema-refused`) |
| Environment inheritance | default allowlist with `Clear()`; host additions via `AdditionalEnvironmentVariables`; malformed entries rejected at construction; `InheritFullEnvironment` = explicit opt-in weak profile |
| Credential authority | child never inherits ambient credentials by default (SC-2); host decides additions |
| Prompt transport | stdin with `-` sentinel; never argv; resume carries no prompt (SC-3) |
| Process lifecycle | spawn after admission; kill = request; `codex.kill-failed` on failure; `CodexTerminationReport` with `DescendantTerminationConfirmed` always false (SC-5) |
| JSONL protocol | total non-throwing parse; malformed → `codex.protocol-malformed`, first failure wins; unknown valid events ignored (SC-4) |
| Deadline | `MaxRunDuration` (default 30 min) monotonic from launch; `codex.deadline-exceeded`; output/retries cannot extend (SC-6) |
| Cancellation | `codex.cancelled`; observed exit reported, tree termination unconfirmed |
| F7 binding | ordinal workspace comparison to host-resolved binding before authority contact; attachment `hufu-context-v2` bound to delegation+generation; v1/foreign/stale refused (SC-7) |
| Journal / dispatch / execution | at-least-once execution, idempotent attach by start key, reconciliation explicit; **exactly-once external execution is explicitly NOT guaranteed** |
| Error taxonomy | classified refusal/failure codes per Abstractions; no unclassified propagation |
| Recovery | fresh options re-admit; existing operation attaches (no new spawn, no deadline extension) |

Consistency: public APIs (PublicAPI.*.txt), implementation, tests (SEC/QH suites), and
these docs describe the same semantics — spot-verified against SEC21–42 test names and
the SC source locations in D-PI109.

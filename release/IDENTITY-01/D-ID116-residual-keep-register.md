# D-ID116 — Residual KEEP register (observable contract strings + external adapters)

Classification per D-ID107/D-ID109: the following strings are **persisted-format /
protocol-contract values or external dependency names** and deliberately KEEP their
old spelling under constraint 14. They are observable compatibility surface, not
identity tokens; the identity checker (D-ID115) does not flag them because none
matches `Penghou.Qingniao* / Penghou.Guihua* / components/guihua`.

## KEEP-class contract strings (locations in migrated scope, 2026-12-11)

| String family | Example values | Locations |
| --- | --- | --- |
| `qingniao.start-*` preflight codes | `qingniao.start-denied`, `.start-workspace-mismatch`, `.start-provider-invalid`, `.start-request-invalid`, `.start-authority-unavailable`, `.start-binding-unavailable`, `.start-binding-unknown`, `.start-context-invalid`, `.start-unavailable` | `src/Pilandok.Execution.Authorization/HufuProviderStartAuthorizer.cs` |
| `qingniao-inmemory-*` / session / budget | `qingniao-inmemory-v1`, `qingniao-inmemory-session:*`, `qingniao-runtime-budget-v1` | `src/Pilandok.Execution/`, `src/Pilandok.Execution.Abstractions/` |
| workflow name `"qingniao"`, `.qingniao-case-*` | — | `src/Pilandok.Execution/` |
| `codex.*` adapter codes | `codex.start-conflict`, `codex.spawn-failed`, `codex.workspace-refused`, `codex.schema-refused`, `codex.executable-refused`, `codex.cancelled`, `codex.no-thread`, `codex.start-timeout`, `codex.deadline-exceeded`, `codex.exit-failed`, `codex.incomplete-evidence`, `codex.pump-failed`, `codex.thread-changed`, `codex.protocol-malformed`, `codex.usage-limit`, `codex.cancel-conflict`, `codex.kill-failed`, `codex.exec.v1` | `src/Pilandok.Execution.Codex/CodexExecAdapter.cs`, `experiments/security-01/.../Program.cs`, `experiments/qh02/.../Program.cs` |
| `hufu-context-v2`, `penghou.hufu.authority-context` | — | `src/Pilandok.Execution.Authorization/HufuExecutionAttachment.cs` |

## KEEP-class external dependency / adapter names (NOT renamed)

`Penghou.Fuwen`, `Penghou.Fuwen.Compiler`, `Penghou.Fuwen.Zhinu`, `Penghou.Baize`,
`Penghou.Baize.Router`, `Penghou.Baize.Tools`, `Penghou.Zhinu`, `Penghou.Hufu`,
`Scriban` — referenced in `src/Pilandok.Planning*/*.csproj`,
`src/Pilandok.Execution.Authorization/*.csproj`. Adapter naming stays honest:
AI = Baize, Durable = Zhinu, Authorization = Hufu, Codex = Codex CLI
(type names such as `CodexExecAdapter`, `HufuExecutionAttachment` follow the
adapter, not the product identity).

## Doc-comment mentions

A small number of XML doc comments still say "Qingniao"/"Guihua" in prose
(e.g. `src/Pilandok.Execution.Abstractions/EvidenceContracts.cs`: "defined by
Qingniao"). These are historical-adapter references in documentation comments;
user-facing doc rewrite is Phase E (D-ID120–125). Not contract strings.

No reflection, dynamic assembly loading, serializer discriminators, Meter or
ActivitySource names were found bound to the old identity (D-ID109 scan), so no
additional runtime-observable KEEP entries exist.

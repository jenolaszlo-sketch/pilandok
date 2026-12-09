# D-PI140 — Operational readiness and security documentation

## Security configuration guidance

- Always supply a **pinned absolute `CliPath`** (and `OutputSchemaPath`) in
  `CodexExecOptions`. Bare names resolve via PATH and are the documented weak
  case (`IsExecutableIdentityBound=false`); pinned paths get OS object identity
  + SHA-256 content pinning with pre-spawn re-verification.
- Keep the default child **environment allowlist**; add variables only via
  `AdditionalEnvironmentVariables`. Never use `InheritFullEnvironment` unless
  the child is fully trusted. Malformed entries are rejected at adapter
  construction.
- The prompt always travels over **stdin** (`-` sentinel), never argv.
- Set an explicit **`MaxRunDuration`** per operation (default 30 min); it is
  measured from launch and cannot be extended by child output or retries.
- Kill is a **request**: check `GetTerminationReportAsync`;
  `DescendantTerminationConfirmed` is always false — never claim tree kills.
- Malformed protocol output fails closed as `codex.protocol-malformed`;
  never treat unknown records as success.
- F7: resolve the workspace from host-owned durable state and compare
  **ordinally**; attachments are `hufu-context-v2` bound to
  delegation+generation; v1/foreign/stale are refused. The attachment is
  **not** a MAC — revalidate the resolved context against the host execution
  record before constructing an authorized execution.

## Operational prerequisites

1. **S1**: the pinned executable location (and schema) must not be writable by
   any principal that can write subordinate directories (host OS ACLs).
2. Host resolves the delegation binding (subject, workspace) from durable
   host-owned state; never from provider labels.
3. `TEMP`/`TMP` must be writable by the build/test account (CI prepares a
   runner-local temp dir).

## Known limitations

See D-PI143 (R1–R5 carried from SECURITY-02; L1–L6 admitted by this
commission). Nothing in the public docs or XML comments claims more than
these (audited in D-PI112).

## Supported platform matrix

| Platform | Ordinary tests | Coverage | Mutation smoke |
| --- | --- | --- | --- |
| Windows (net8.0, net10.0) | executed, green (1,313) | 7/7 scopes | executed (M1–M3, this machine) |
| Ubuntu hosted CI (net8.0, net10.0) | executed, green (run recorded in D-PI136) | CI gates | smoke executed in D-PI136 |
| WSL2 Ubuntu local (net10.0) | supplementary, green | — | — |

## Consumer migration guidance

- Hufu preview consumers: `Encode`/`Decode`/`TryResolve` now take
  `(delegationId, generation, …)` / `(value, expectedDelegationId,
  expectedGeneration)` and `EncodingVersion` is `hufu-context-v2`; v1 values
  are refused, never upgraded. Update call sites and revalidate resolved
  context (non-MAC).
- Codex consumers: no shipped API change; behavior contracts changed as
  documented in CHANGELOG (fail-closed parsing, deadline, kill semantics,
  environment allowlist, stdin prompt).

## Mutation-testing instructions

`mutation/README.md`: `dotnet tool restore`, then
`powershell -File mutation/run-mutation.ps1 -Mode smoke|security-codex|security-hufu|project-qingniao|project-abstractions|project-guihua`
(M4 full and M5 `--since` documented). AGENTS.md policy section is mandatory.

## Release activation checklist (future, not executed)

Owner review of D-PI145 → merge PR #3 (or #1+#2) → assign
`0.1.0-preview.7` → activate publish workflow → tag `v0.1.0-preview.7` →
verify packages on NuGet against D-PI137 hashes → create release → run
package-only consumers against the public feed.

## Rollback and recovery

See D-PI105 (branch recovery) and D-PI142 §7 (release rollback).

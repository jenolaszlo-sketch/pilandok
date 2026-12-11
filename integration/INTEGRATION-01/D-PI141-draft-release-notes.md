# D-PI141 — Draft release notes and migration guidance (DRAFT — not published)

> Draft for `v0.1.0-preview.7` (proposed, D-PI134). Not released; no tag, no
> publication.

## Highlights

- **Security hardening of the Codex execution boundary** (closes SECURITY-01
  F1–F7, SECURITY-02 qualified remediation):
  - Executable admission: canonical resolution, OS object identity + SHA-256
    pin, re-verified before spawn; substitutions refuse with
    `codex.executable-refused` and never spawn.
  - Child environment: default allowlist (no ambient credentials);
    host additions via `AdditionalEnvironmentVariables`; malformed entries
    rejected at construction.
  - Prompt transport: stdin with `-` sentinel, never argv.
  - Protocol parsing is total and fail-closed: malformed records fail as
    `codex.protocol-malformed`; first failure wins.
  - Termination honesty: kill is a request (`codex.kill-failed`);
    `GetTerminationReportAsync` reports observed exit; descendants are never
    claimed confirmed.
  - Run deadline: `MaxRunDuration` (default 30 min) from launch;
    `codex.deadline-exceeded`; output and retries cannot extend it.
  - F7: ordinal workspace comparison against the host-resolved binding before
    authority contact (`qingniao.start-workspace-mismatch`); execution
    attachments are `hufu-context-v2`, bound to delegation+generation; legacy
    v1/foreign/stale values are refused. **The attachment is not a MAC** —
    consumers must revalidate the resolved context.
- **Test quality**: Stryker.NET mutation infrastructure (pinned 5.2.0, MTP
  runner), mandatory AGENTS.md policy, semantic security witnesses; measured
  baselines in `integration/INTEGRATION-01/`.

## Breaking changes (preview surface only)

- `Penghou.Qingniao.Hufu` (unshipped/preview API): `HufuExecutionAttachment`
  `Encode`/`Decode`/`TryResolve` signatures changed to carry the expected
  delegation and generation; `EncodingVersion` is now `hufu-context-v2`.

## Migration guidance

- Hufu: pass the expected delegation/generation from host-owned durable state
  to `TryResolve`; refuse (fail closed) on false; do not rely on the
  attachment as authenticity.
- Codex: review `CliPath` pinning (prefer absolute pinned paths), environment
  additions, and deadline expectations; expect fail-closed protocol handling
  and honest termination reports.

## Known limitations

- S1 host prerequisite (pinned-location permissions), verify→spawn TOCTOU
  window, bare-name weak case, F7 non-MAC semantics — see D-PI143.
- Mutation coverage limitations L1–L6 — see D-PI143.

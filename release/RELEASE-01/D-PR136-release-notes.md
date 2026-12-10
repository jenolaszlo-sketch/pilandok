# D-PR136 — Release notes draft for 0.1.0-preview.7 (NOT published)

Draft text for the future GitHub release / NuGet listing (owner gate H.5 #4; nothing
created on GitHub):

---
**Pilandok 0.1.0-preview.7 — first unified preview of all seven packages**
(`Penghou.Qingniao`, `.Abstractions`, `.Codex`, `.Hufu`, `Penghou.Guihua`,
`.Guihua.Zhinu`, `.Guihua.Baize`), all at `0.1.0-preview.7`, TFMs net8.0 + net10.0.

Security-relevant changes (SECURITY-02, findings F1–F7):
- Codex adapter: executable and output schema are admitted by filesystem identity +
  SHA-256 and re-verified immediately before spawn; substitution is refused without
  spawning (`codex.executable-refused` / `codex.schema-refused`).
- Child environment defaults to an explicit allowlist (ambient credentials are not
  inherited); full inheritance remains available only as an explicit opt-in.
- The prompt is sent over stdin, never argv; malformed protocol records fail closed as
  `codex.protocol-malformed` (first failure wins); kill failures are reported as
  `codex.kill-failed` with an explicitly unconfirmed termination report; every run is
  bounded by `MaxRunDuration` (`codex.deadline-exceeded`).
- Hufu: execution attachments move to `hufu-context-v2`, bound to the delegation and
  generation they were issued for; v1 values are refused, never upgraded. The
  attachment is **not** a MAC — consumers must revalidate the resolved context against
  host-owned state. `HufuProviderStartAuthorizer` denies starts whose workspace differs
  from the host-resolved binding. (Preview-breaking change on the attachment API.)

Licensing: **license change** — previously published Qingniao previews
(`0.1.0-preview.1`–`.6`) are AGPL-3.0-only on NuGet; from `0.1.0-preview.7` all seven
packages are Apache-2.0. Guihua previews were already Apache-2.0. Old versions remain
unchanged on NuGet (forward-only transition, see ADR 0022).

Qualification summary: 1,341 tests green (net8.0+net10.0, Windows local + ubuntu/windows
hosted CI); mutation-qualified scopes with P0 security survivors = 0 (see repo
evidence); known limitations are documented in SECURITY.md and the release evidence
(docs do NOT claim an OS sandbox or exactly-once execution).

Preview software — APIs may still change; treat as pre-release.
---

# D-PR137 — Migration guide (published previews → 0.1.0-preview.7)

1. **License**: Qingniao preview.1–.6 are AGPL-3.0-only; preview.7 is Apache-2.0
   (ADR 0022). No action needed to upgrade; review license terms for your use case.
2. **Hufu attachment API (breaking)**: `HufuExecutionAttachment.Encode(context)` /
   `Decode(value)` / `TryResolve(attachment, out ctx)` (preview ≤ .6, v1) are replaced
   by bound signatures `Encode(delegationId, generation, context)` /
   `TryResolve(attachment, delegationId, generation, out ctx)` at
   `EncodingVersion = "hufu-context-v2"`. v1 values are refused at runtime — do not
   persist v1 attachments across the upgrade; re-derive from host-owned state.
3. **Codex behavioral hardening (signatures additive, behavior stricter)**: default
   child env is an allowlist (add host variables explicitly via
   `AdditionalEnvironmentVariables`; `InheritFullEnvironment=true` is the explicit
   weak opt-in); prompt goes over stdin; malformed JSONL fails closed; kill is a
   request with an unconfirmed termination report; `MaxRunDuration` bounds every run.
   Pin absolute `CliPath` — bare-name resolution is the weak, unbound case.
4. **Versioning**: all seven packages move together at `0.1.0-preview.7`; internal
   dependencies are same-version, so a single version bump upgrades the whole closure.
5. **Mixed versions**: NuGet unifies shared dependencies to the highest requested
   version; mixing published Hufu .6 with candidate core .7 fails closed on v1
   attachments (D-PR131). Not a supported configuration — upgrade all seven together.

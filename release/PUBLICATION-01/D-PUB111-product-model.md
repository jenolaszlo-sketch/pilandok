# D-PUB111 — Product model (Phase C)

Pilandok is a unified .NET platform in two halves, published as seven `Pilandok.*` packages at `0.1.0-preview.7`:

- **Planning half** (`Pilandok.Planning`, `.AI`, `.Durable`): planning records/graphs/bindings, fingerprint-pinned workflow patches, content-addressed artifact catalog with provenance; model-backed authoring/deciders via Baize + Scriban prompt packs; durable revision execution over Zhinu/Fuwen.
- **Execution half** (`Pilandok.Execution.Abstractions`, `.Execution`, `.Codex`, `.Authorization`): delegation contracts (requests, handles, lifecycle, budgets, capabilities, supervision, evidence), deterministic in-memory runtime with provider resolution and lifecycle policy, process-isolated Codex CLI adapter, and fail-closed Hufu authority preflight.

Hosts own transport, auth, and product policy; packages own contracts, validation, and deterministic behavior. Verified-implementation claims are bounded by the sealed qualification evidence (1,341 tests, API equivalence 0/3,572, consumers 24/24 per TFM); see D-PUB102 §6 and Phase E re-qualification (D-PUB127).

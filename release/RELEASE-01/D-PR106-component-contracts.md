# D-PR106 — Component responsibility and dependency contracts

Verified against the actual source tree at `6628216` (csproj references above; source
layout `src/Penghou.Qingniao*` + `components/guihua/src/Penghou.Guihua*`).

| Component | Public responsibility | Owns state | Security authority | Failure semantics | Non-goals |
| --- | --- | --- | --- | --- | --- |
| Abstractions | delegation/workflow/node identifiers, operation contracts (start/observe/result/cancel), failure taxonomy | none | defines refusal codes taxonomy | exceptions classified, never raw child crashes | no execution, no IO |
| Qingniao | delegation lifecycle, provider start authorization gate, journal/reconciliation, budgets, idempotent attach | delegation state, execution journal | decides start permitted/denied/unavailable from host authority | at-least-once, idempotent attach, explicit reconciliation; **no exactly-once external guarantee** | does not spawn providers itself |
| Codex | codex CLI execution: admission, spawn, stdin prompt, JSONL protocol, deadline, termination report | per-operation tracked state (single-use adapter) | enforces SC-1…SC-6 within the child boundary only | fail-closed refusal codes (`codex.*`); kill is a request; descendants never confirmed | no OS sandbox, no credential isolation |
| Hufu | resolves host-owned delegation binding (subject, workspace); issues bound execution attachments (`hufu-context-v2`) | none (stateless gate) | authority decisions come from the host authority; attachment is **not** a MAC | deny on unknown binding/malformed/workspace mismatch; v1/foreign/stale refused | no keyed authentication (unsupported), no replay protection beyond binding |
| Guihua | planning artifacts, graph fragments, patch preservation, planning loops | planning artifact repository (filesystem) | none (planning is not a security boundary) | deterministic validation errors | no execution |
| Zhinu / Baize | Guihua integrations for the Zhinu/Baize ecosystems | per their engines | none | as Guihua + engine errors | no execution |

Coupling check: no cyclic project references; Guihua does not depend on Qingniao and
vice versa; Codex/Hufu depend only on Abstractions (+Qingniao for Hufu). No
contradictory responsibility assignments found.

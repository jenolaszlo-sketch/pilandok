# D-PR105 — Consolidated architecture specification (current, release-relevant)

Consolidates (by reference, without rewriting) the accepted architecture record:
`architecture/D-PA01–D-PA24` (mirrored at `D:\projects\pilandok\architecture/`),
SECURITY-01/02 amendments (D-PS18 boundary, D-PS19 ordering, D-PS20 terminology),
and INTEGRATION-01 conclusions (D-PI109–112, D-PI128).

## Platform statement

Pilandok is a .NET platform for adaptive agent planning and delegated execution,
combining **Guihua** (planning, plan representation, workflow evolution, patch
preservation, model-assisted repair loops) and **Qingniao** (delegation lifecycle,
external provider execution, supervision/intervention, budgets, recovery,
immutable outcomes) over shared **Abstractions**, with **Codex** as the reference
external-execution provider integration and **Hufu** as the authority/delegation
binding provider.

## Package map (verified from csproj PackageIds, not names)

| Package ID | Role | Internal deps |
| --- | --- | --- |
| Penghou.Qingniao.Abstractions | shared contracts/value types | — |
| Penghou.Qingniao | runtime orchestration core | Abstractions |
| Penghou.Qingniao.Codex | codex external execution adapter | Abstractions |
| Penghou.Qingniao.Hufu | Hufu authority binding / start authorization | Abstractions, Qingniao |
| Penghou.Guihua | planning kernel | — (external Fuwen) |
| Penghou.Guihua.Zhinu | Guihua+Zhinu planning integration | Guihua (external Zhinu/Fuwen) |
| Penghou.Guihua.Baize | Guihua+Baize planning integration | Guihua (external Baize/Scriban) |

Dependency direction verified against project references: no cycles; Abstractions is
the root; Guihua family is independent of the Qingniao family (they integrate at the
host level, not by package dependency).

## Historical material

`docs/ideas.md`, `docs/roadmap.md`, `docs/product-direction.md`,
`experiments/`, and early `docs/*.md` research notes remain in the repository and in
`D:\projects\pilandok\architecture/` **identified as historical research**, not as
current contracts. Current contracts live in: this document set, `README.md`,
`SECURITY.md`, `docs/penghou-test-quality-policy.md`, `AGENTS.md`, and the
PublicAPI baseline files. No stale document was found advertising a stronger
security property than the implementation provides (audited in D-PI112 doc-overclaim
audit; re-checked in D-PR110).

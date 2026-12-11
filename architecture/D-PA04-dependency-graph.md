# D-PA04 — Dependency graph

## Verified project references

```text
Penghou.Qingniao.Abstractions      (leaf)
        ^                 ^
        |                 |
Penghou.Qingniao      Penghou.Qingniao.Codex
        ^
        |
Penghou.Qingniao.Hufu  (also -> Abstractions)

Penghou.Guihua                     (leaf in-repo; consumes Penghou.Fuwen as a package)
        ^                 ^
        |                 |
Penghou.Guihua.Baize   Penghou.Guihua.Zhinu
```

There is **no reference in either direction between Guihua and Qingniao**. This
is the single most important structural fact for the convergence decision: the
two halves are already decoupled, so the platform boundary must be a contract,
not a code merge.

## External dependencies

| Dependency | Consumer | Nature |
| --- | --- | --- |
| `Penghou.Fuwen` | Guihua core | artifact/content primitives |
| `Penghou.Hufu` | Qingniao.Hufu | authority library (package) |
| Zhinu | Guihua.Zhinu / future host | durable engine (package or adapter) |
| `Microsoft.CodeAnalysis.PublicApiAnalyzers` | packable projects | API compatibility gate |
| xUnit + FluentAssertions | tests | test-only |

## Coupling rules (enforced, not aspirational)

1. Planning never references execution types. Guihua may not reference Qingniao.
2. Execution never references planning types. Qingniao may not reference Guihua.
3. The only bridge is a host-owned translation layer that consumes a Guihua
   plan revision and produces a Qingniao work-item set.
4. Provider adapters depend on Abstractions only.
5. Durable substrate is consumed behind an interface, never by concrete type in
   planning code.

Rule 1 and 2 already hold at baseline; the feasibility slice proves rule 3 is
implementable without touching either component.

## Cycle and layering check

- No project-reference cycle exists (topological order above is acyclic).
- Layer direction is `Abstractions -> engine -> adapters` and
  `Guihua -> Guihua adapters`; the host is above both.
- The proposed bridge lives at host level, so it cannot introduce a cycle.

## Why this matters

If convergence were attempted by merging Guihua into Qingniao, the graph would
become cyclic or would force the planning kernel to take a dependency on the
delegation engine. Both violate rule 1/2 and would make the architecture
untestable in isolation. The graph therefore *requires* the contract-only
option described in D-PA09.

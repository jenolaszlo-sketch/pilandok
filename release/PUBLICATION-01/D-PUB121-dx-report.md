# D-PUB121 — Developer-experience report (Phase D)

**Time-to-first-run:** after `git clone`, one command per example (`dotnet run --project examples/<name>`) — restore pulls `Pilandok.* 0.1.0-preview.7` + the public external closure from nuget.org only (post-publication). All 7 examples exit 0 with deterministic, assertable output.

**Package weight** (nupkg, sealed feed): 28.6 KB (Authorization) – 213.5 KB (Execution); symbols 20–57 KB. Total ≈ 1.08 MB for all 7 + symbols — light for the surface covered.

**Discoverability:** README badges (CI/license/NuGet), 13 sections incl. Mermaid architecture, per-package NuGet links, `docs/packages.md` catalogue with entry points, repo topics (10) + homepage → NuGet, examples table in README §6.

**Pain points observed (logged to D-PUB140 debt register):**
1. Pre-publication, `Pilandok.*` must come from a local feed until the push lands (expected; Phase G proves public-only restore).
2. `ScribanPromptTemplateEngine` uses a bare `TemplateContext` — builtin functions like `size` are not imported; examples pass precomputed values. Worth a doc note.
3. `ZhinuPlanningExecutionHost` requires host-wired Zhinu engine/store/registry — the surface example is reflection-only; a full wiring example needs host infrastructure (documented as future work).
4. Mixed legacy/new identity fails with NU1102 by design (negative control, Phase G).

**Verdict:** DX adequate for a preview release: install → run in one command, fail-closed behaviors visible in example output, docs/examples/tests cross-linked (D-PUB119).

# D-ID104 — Baseline project, package and dependency inventory

15 solution projects (7 libraries, 6 test projects, 2 samples) + 3 experiments (not in
solution). Source: csproj/slnx enumeration at `1ac6add`.

| # | Current path | Type | PackageId / assembly | Target frameworks | Internal refs |
| --- | --- | --- | --- | --- | --- |
| 1 | `src/Penghou.Qingniao.Abstractions/` | lib | `Penghou.Qingniao.Abstractions` | net8.0;net10.0 | — |
| 2 | `src/Penghou.Qingniao/` | lib | `Penghou.Qingniao` | net8.0;net10.0 | (1) |
| 3 | `src/Penghou.Qingniao.Codex/` | lib | `Penghou.Qingniao.Codex` | net8.0;net10.0 | (1); InternalsVisibleTo `Penghou.Qingniao.Codex.Tests` |
| 4 | `src/Penghou.Qingniao.Hufu/` | lib | `Penghou.Qingniao.Hufu` | net8.0;net10.0 | (1),(2); IVT `Penghou.Qingniao.Hufu.Tests`; pkg `Penghou.Hufu 0.1.0-preview.10` |
| 5 | `components/guihua/src/Penghou.Guihua/` | lib | `Penghou.Guihua` | net8.0;net10.0 | pkg `Penghou.Fuwen 0.1.0-preview.11` |
| 6 | `components/guihua/src/Penghou.Guihua.Baize/` | lib | `Penghou.Guihua.Baize` | net8.0;net10.0 | (5); pkgs Fuwen.Compiler .11, Baize* 0.3.0-preview.6, Scriban 7.2.5; EmbeddedResource prompts/**/*.sbn |
| 7 | `components/guihua/src/Penghou.Guihua.Zhinu/` | lib | `Penghou.Guihua.Zhinu` | net8.0;net10.0 | (5); pkgs Fuwen* .11, Zhinu 0.1.0-preview.14 |
| 8 | `tests/Penghou.Qingniao.Tests/` | test | — | net8.0;net10.0 | (2) |
| 9 | `tests/Penghou.Qingniao.Codex.Tests/` | test | — | net8.0;net10.0 | (3) |
| 10 | `tests/Penghou.Qingniao.Hufu.Tests/` | test | — | net8.0;net10.0 | (4), pkg Penghou.Hufu |
| 11 | `components/guihua/tests/Penghou.Guihua.Tests/` | test | — | net10.0 | (5) |
| 12 | `components/guihua/tests/Penghou.Guihua.Baize.Tests/` | test | — | net10.0 | (6) |
| 13 | `components/guihua/tests/Penghou.Guihua.Zhinu.Tests/` | test | — | net10.0 | (7) |
| 14 | `samples/Penghou.Qingniao.Sample/` | sample | — | net10.0 | (2) |
| 15 | `components/guihua/samples/Penghou.Guihua.Sample/` | sample | — | net10.0 | (5) |

Solutions: `Pilandok.slnx` (all 15), `Penghou.Qingniao.slnx` (8 Qingniao-side — legacy,
removed in Phase C), `components/guihua/Penghou.Guihua.slnx` (component-local, removed
with `components/guihua/`).

Build config: root `Directory.Build.props` (Version 0.1.0-preview.7, Apache-2.0,
SourceLink, snupkg, EnablePackageValidation for packable, README pack) +
`components/guihua/Directory.Build.props` (guihua-specific: PublicApiAnalyzers 5.6.0 for
packable, NoWarn CS1591, Authors) — consolidated into root/per-project in Phase C.

External package dependencies (NOT in migration scope, verified public): Penghou.Fuwen
(.11), Penghou.Fuwen.Compiler (.11), Penghou.Fuwen.Zhinu (.11), Penghou.Hufu (.10),
Penghou.Zhinu (.14), Penghou.Baize{,.Router,.Tools} (0.3.0-preview.6), Scriban 7.2.5,
plus build/test-only: PublicApiAnalyzers, SourceLink, xunit.v3, FluentAssertions,
coverlet, Microsoft.NET.Test.Sdk.

Experiments (`experiments/architecture-01`, `experiments/qh02`,
`experiments/security-01`) use Pilandok.* project names already; not in the solution;
checked for stale project references in Phase C.

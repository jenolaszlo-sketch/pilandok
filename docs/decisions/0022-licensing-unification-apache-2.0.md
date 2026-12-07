# ADR 0022: Licensing Unification under Apache-2.0

**Status**: Accepted
**Date**: 2026-12-08
**Amendment**: PILANDOK-LIFECYCLE-01 Amendment 01

## Context

The Pilandok repository was formed by consolidating two repositories with divergent licenses:

| Component | Original Repository | Original License |
|-----------|---------------------|------------------|
| Guihua | penghou-guihua | Apache-2.0 |
| Qingniao | penghou-qingniao | AGPL-3.0-only |

After consolidation (PILANDOK-CONSOLIDATION-01), the receiving repository's license (AGPL-3.0-only) was adopted for the repository root, while Guihua packages retained Apache-2.0. This created a split-license situation:

- Repository root: AGPL-3.0-only
- Guihua packages (3): Apache-2.0
- Qingniao packages (4): AGPL-3.0-only

The owner has now selected **Apache License, Version 2.0 (SPDX: Apache-2.0)** as the canonical license for all Pilandok-owned source code and packages.

## Decision

Unify all Pilandok-owned source code and NuGet packages under the **Apache-2.0** license.

### Scope

This change applies to:
1. **Repository root**: LICENSE, Directory.Build.props, README.md
2. **All seven NuGet packages**:
   - Penghou.Guihua
   - Penghou.Guihua.Baize
   - Penghou.Guihua.Zhinu
   - Penghou.Qingniao.Abstractions
   - Penghou.Qingniao
   - Penghou.Qingniao.Codex
   - Penghou.Qingniao.Hufu
3. **Samples, tests, documentation, engineering infrastructure**
4. **Repository metadata**: GitHub license badge, description

### Exclusions (Historical Preservation)

Per commission requirements:
- **No historical commits/tags/releases rewritten** - previously distributed AGPL-3.0 packages retain their original terms
- **Secondary repository (penghou-guihua) unchanged** - remains Apache-2.0 at GitHub
- **No republication of existing NuGet versions** - only future versions from this source will carry Apache-2.0

## Implementation

### Files Modified

| File | Change |
|------|--------|
| `LICENSE` | Replaced AGPL-3.0 text with official Apache-2.0 text |
| `Directory.Build.props` | `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>` |
| `README.md` | Updated license badge, removed split-license table, added NOTICE reference |
| `NOTICE` (new) | Third-party attributions, dependency license inventory, historical licensing note |

### Package License Declaration

All seven packable projects inherit `<PackageLicenseExpression>` from `Directory.Build.props`, so no individual `.csproj` changes required.

### Third-party License Verification

All direct dependencies verified compatible with Apache-2.0 distribution:
- Apache-2.0: Penghou.Fuwen*, Penghou.Zhinu, Penghou.Baize*, Penghou.Hufu, FluentAssertions, xUnit
- MIT: Microsoft.CodeAnalysis.PublicApiAnalyzers, Microsoft.SourceLink.GitHub, Coverlet, .NET Runtime
- BSD-2-Clause: Scriban

No copyleft (GPL/AGPL) dependencies in the direct chain.

## Consequences

### Positive

- **License consistency**: Single license for entire repository and all packages
- **Permissive terms**: Apache-2.0 enables broad adoption (commercial, proprietary, open source)
- **Patent grant**: Explicit patent license from contributors (Section 3)
- **No network copyleft**: Unlike AGPL-3.0, no source disclosure requirement for SaaS deployment
- **Compatibility**: Apache-2.0 is compatible with MIT, BSD, and other permissive licenses

### Negative / Considerations

- **Historical divergence**: Previously published NuGet versions (0.1.0-preview.1 through 0.1.0-preview.6 for Qingniao) remain AGPL-3.0-only on NuGet.org
- **Contributor agreement**: Future contributors implicitly license under Apache-2.0 via standard GitHub contribution flow (no CLA required)
- **NOTICE maintenance**: Must track third-party attributions for bundled/distributed dependencies

## Verification

The licensing gate passes when:
- [x] Relicensing authority established (single copyright holder: Jenő Konrád László)
- [x] All Pilandok-owned current source consistently Apache-2.0
- [x] All seven candidate packages declare Apache-2.0
- [x] Third-party obligations preserved in NOTICE
- [x] Historical licensing records recoverable (git history, original NuGet packages)
- [x] No incompatible licensing dependency blocks distribution

## Rollback

Not applicable - this is a forward-only licensing transition. Historical AGPL-3.0 artifacts remain accessible at:
- GitHub: original tags/commits in `penghou-qingniao` history (now `pilandok`)
- NuGet: existing package versions unchanged
- Secondary repo: `penghou-guihua` unchanged at GitHub

## References

- [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0)
- [SPDX Apache-2.0](https://spdx.org/licenses/Apache-2.0.html)
- PILANDOK-CONSOLIDATION-01 (original consolidation)
- PILANDOK-LIFECYCLE-01 Amendment 01 (this authorization)
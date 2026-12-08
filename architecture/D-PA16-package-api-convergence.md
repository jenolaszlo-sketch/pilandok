# D-PA16 â€” Package, namespace and API convergence

## Packages (unchanged by this commission)

| Package | TFM(s) | Namespace | Change |
| --- | --- | --- | --- |
| `Penghou.Qingniao.Abstractions` | net8.0;net10.0 | `Penghou.Qingniao` | none |
| `Penghou.Qingniao` | net8.0;net10.0 | `Penghou.Qingniao` | none |
| `Penghou.Qingniao.Codex` | net8.0;net10.0 | `Penghou.Qingniao.Codex` | none |
| `Penghou.Qingniao.Hufu` | net8.0;net10.0 | `Penghou.Qingniao.Hufu` | none |
| `Penghou.Guihua` | net8.0;net10.0 | `Penghou.Guihua` | none |
| `Penghou.Guihua.Baize` | net8.0;net10.0 | `Penghou.Guihua.Baize` | none |
| `Penghou.Guihua.Zhinu` | net8.0;net10.0 | `Penghou.Guihua.Zhinu` | none |

No package is added, split, renamed or removed. The future host
(`Pilandok.Host`, working name) is a new package that depends on the above; it
is not created here.

## Namespace finding

`Penghou.Qingniao.Abstractions` is an **assembly** boundary, not a namespace
boundary: every type in it declares `namespace Penghou.Qingniao`. This is
intentional (the faÃ§ade and contracts share a namespace) but surprising; a
consumer must reference the package, not guess a `.Abstractions` namespace.
Documented here; not changed, because renaming would be a breaking change.

## API compatibility

- Packable projects include `Microsoft.CodeAnalysis.PublicApiAnalyzers` with
  `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`.
- `EnablePackageValidation` is on for packable projects (baseline compatibility
  with the last shipped package).
- This commission adds **no** public type to any existing package; the
  experiment projects are `IsPackable=false` and are excluded from `Pilandok.slnx`.
- Therefore the API surface of published packages is byte-for-byte unchanged.

## Target framework convergence

All seven packages multi-target net8.0/net10.0, but the Guihua **test**
projects target net10.0 only, so Guihua's net8.0 assets are built and packed
without a net8.0 test run. That is a coverage asymmetry, not a compatibility
claim; closing it means multi-targeting the three Guihua test projects.

## Version divergence

Guihua packages resolve to `0.1.0-preview.2` and Qingniao packages to
`0.1.0-preview.6`. Both are unpublished previews, but the platform cannot claim a
single release train until the versions are reconciled deliberately. This
commission does not change either version.

## Versioning

- All packages inherit `0.1.0-preview.6` from `Directory.Build.props`.
- The plan contract is versioned independently in the revision prefix
  (`plan/v1`), so package and contract versions cannot be confused.
- A future breaking contract change requires `plan/v2` and a new package major,
  never a silent reinterpretation of `v1`.

## Publication

- `publish.yml.disabled` remains disabled.
- No feed, registry or release was touched.
- Package build is verified locally (D-PA20) but nothing is pushed.

## Convergence verdict

Convergence is achieved by **contract and composition**, not by package surgery.
The namespaces stay disjoint, the packages stay independent, and the platform is
a host that wires them. This is the only option that satisfies the
"no removal of published APIs / no breaking changes" constraint.


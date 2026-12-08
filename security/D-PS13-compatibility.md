# D-PS13 — Compatibility, package, and consumer checks (Phase E/J)

## Public API

- Change is **additive only**: one new member,
  `Penghou.Qingniao.Codex.CodexExecOptions.IsWorkspaceIdentityBound.get -> bool`,
  recorded in `PublicAPI.Unshipped.txt`. No removals, no signature changes, no
  new constructor parameters. `UnauthorizedAccessException` remains the
  documented launch-refusal type; `ArgumentException` remains the
  construction-time type.
- `Microsoft.CodeAnalysis.PublicApiAnalyzers` passes (build clean, 0
  warnings, both TFMs).
- `EnablePackageValidation` passes during `dotnet pack` (exit 0), i.e. the
  package is API-compatible with the previously shipped preview surface.

## Package (local only — no publication)

`dotnet pack Pilandok.slnx -c Release --no-build --output <disposable>
--property:PackageVersion=0.0.0-sec01.local` → exit 0, 7 nupkgs, version
suffixed `0.0.0-sec01.local` so it cannot collide with any released version:

| Package | SHA-256 |
| --- | --- |
| Penghou.Qingniao.Codex.0.0.0-sec01.local.nupkg | `EA8A5CC5EE423C229EAA419114534D06D5409F167BD5AB97D0EB6753B506677D` |
| Penghou.Qingniao.Abstractions.0.0.0-sec01.local.nupkg | `CEEE9094B1FDB84BA8106F086003B4F7A451DAC984E9E72B4309BDFEB4F68D98` |
| Penghou.Qingniao.0.0.0-sec01.local.nupkg | `3707DB62F96EA611919BCCCC63B659172BA26641FE26B4AA986670B166F729F9` |
| Penghou.Qingniao.Hufu.0.0.0-sec01.local.nupkg | `48B69FA60EE183C98BB08A59BDDE47311278A7FBE8DF9DD2A102EAB36DE7D990` |
| Penghou.Guihua.0.0.0-sec01.local.nupkg | `EA7D4BC6D889627085E8D830169F44488400D2F25B59D01A43B05909015F62F6` |
| Penghou.Guihua.Baize.0.0.0-sec01.local.nupkg | `0E633A1D9ECAD0A453E252181480AA84BCD4B2A38C2B74AEA2BD2E9B4F720674` |
| Penghou.Guihua.Zhinu.0.0.0-sec01.local.nupkg | `716BC09F44661BA09B343DD2E0AB32639706BC6E75D07A936A18A9C3D78FAB1F` |

No package was pushed to any feed; `publish.yml.disabled` untouched; no
release tag created. Artifacts live only in the disposable workspace
`D:\temp\pilandok-sec01\artifacts`.

## net8.0 consumer check (bounded)

A throwaway net8.0 console app (in the approved temp area) referenced the
locally packed `Penghou.Qingniao.Codex` nupkg from a local-only package source
and exercised the pre-existing surface plus the one additive member:
`admitted=<work>`, `identityBound=True`, `escapeRejected=True` →
`CONSUMER-OK`, exit 0 (log `consumer-net8.log`). Both TFMs (net8.0, net10.0)
build and test green.

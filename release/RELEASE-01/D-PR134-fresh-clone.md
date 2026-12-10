# D-PR134 — Fresh-clone recovery of the pushed head

Procedure: fresh `git clone` of the canonical repo to an empty directory, checkout
`commission/pilandok-release-01`, verify identity and rebuild/retest
(`logs/rel01-fresh-build.log`, `rel01-fresh-test.log`, `rel01-fresh-summary.log`):

- fresh HEAD == remote ref: `771227e442052921ec1d3fb7503a31efa978a906` (both sides).
- `Directory.Build.props` and `components/guihua/Directory.Build.props` both
  `<Version>0.1.0-preview.7</Version>`.
- `.github/workflows/publish.yml.disabled` and `mutation.yml.disabled` present and
  inactive in the fresh tree (no `publish.yml`/`mutation.yml`).
- `release/RELEASE-01/` evidence present in the fresh clone.
- `dotnet build Pilandok.slnx -c Release` → exit 0; `dotnet test --no-build` →
  exit 0, all suites green (467/467, 134/134, 29/29 per TFM; 55/20/6 Guihua) —
  **1,341 passed, 0 failed**.

Recovery path proven: anyone can reconstruct the exact qualified head, version, and
evidence from the public remote alone. (Re-verified at the final sealed head in
D-PR145.)

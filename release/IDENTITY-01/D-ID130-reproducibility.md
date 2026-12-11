# D-ID130 — Pack reproducibility comparison (Phase F)

Method (same as RELEASE-01 D-PR evidence): pack the full set twice into
`feed` and `feed2` from the same tree, then compare.

- **Byte-level**: all 7 nupkg hashes differ between runs — this is zip container
  metadata (entry timestamps) only; RELEASE-01 recorded the identical outcome
  for its packages, so this is the accepted baseline behavior for this repo's
  local (non-CI) builds.
- **Content-level** (`logs/repro-contentcompare-20261211.txt`): every inner
  file of every nupkg pair (nuspec, README.md, `[Content_Types].xml`,
  `lib/net8.0/*.dll|xml`, `lib/net10.0/*.dll|xml`, `nuget.psmdcp`, `_rels/.rels`)
  hashes **identical** across the two packs — `CONTENT-COMPARE-DONE differ=0`.

Conclusion: packages are **content-reproducible**; assemblies are deterministic
(`Deterministic=true`). Byte-level identity is expected on CI
(`ContinuousIntegrationBuild=true`) as in RELEASE-01.

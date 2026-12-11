# D-PR126 — Independent rebuild reproducibility comparison

Procedure: after the first pack, all `bin/`/`obj/` directories under `src/`,
`components/guihua/src/`, `tests/`, `components/guihua/tests/` were deleted; the solution
was rebuilt and re-packed from the same source tree into `feed2`
(`logs/rel01-pack-e2-rebuild.log`, exit 0).

- **Container bytes differ** on all 7 nupkgs (`logs/rel01-pack-e2-compare.txt`:
  every entry `DIFFER`) — expected: zip entry timestamps are wall-clock.
- **Content is fully reproducible**: per-inner-file SHA-256 comparison of feed vs feed2
  (`logs/rel01-pack-e2-content-compare.txt`) shows **every file identical** — all
  DLLs (net8.0 + net10.0), nuspecs, README.md, `[Content_Types].xml`, `_rels/.rels`,
  `nuget.psmdcp` — zero `DIFFER`, zero `only-in-*` entries across all 7 packages.

Classification: `Deterministic=true` holds for assembly content; the nupkg container is
not byte-reproducible due to zip timestamps (standard for `dotnet pack` without
SourceLink-independent zip normalization). Consumers verify by content, and the sealed
SHA-256 list in D-PR124 pins the exact qualified artifacts. No path-dependence found
(no local paths in any packed file — D-PR125).

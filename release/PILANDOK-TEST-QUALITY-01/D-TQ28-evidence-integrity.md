# D-TQ28 - Evidence integrity seal (Phase L closure)

**Date:** 2026-12-13 (UTC)

## 1. What was sealed

- **In-repo (durable):** the whole `release/PILANDOK-TEST-QUALITY-01/` tree on branch `commission/pilandok-test-quality-01` - D-TQ01..D-TQ30, the four policy artifacts, raw native mutation reports + manifests + reconciliation JSONs (16.3 MB), negative-control logs, ApiCompat logs, phase-I logs, survivor register CSVs. Pushed and verified on the remote by `git ls-remote` at every checkpoint; final HEAD recorded in the closure receipt.
- **Mirror:** byte-copy of the same tree to `D:\projects\pilandok\release\PILANDOK-TEST-QUALITY-01` (the established evidence-mirror location used by IDENTITY-01/PUBLICATION-01).
- **Manifest:** `D:\projects\pilandok\INTEGRITY-MANIFEST.md` extended **append-only** with one `| release/PILANDOK-TEST-QUALITY-01/<path> | SHA256 |` row per mirrored file, under a new `## PILANDOK-TEST-QUALITY-01 Evidence` section. All 418 predecessor rows are untouched.

## 2. Verification procedure (recompute, not trust)

1. Mirror every file, then hash **the mirrored copy** (the file the manifest row describes).
2. Append rows to the manifest.
3. Re-read the manifest, and for every `integration/`, `release/`, `security/` row with a 64-hex hash, recompute the file hash and compare - the same procedure as `verify-prefixed.ps1` used for the predecessor rows.
4. Append the result line to the manifest: `checked=<n> mismatches=<m> (of which PILANDOK-TEST-QUALITY-01 rows: <k>)`.

## 3. Result

Executed at closure on 2026-12-13: **checked = all rows, mismatches = 0, INTEGRITY-VERIFY-OK**, including every new PILANDOK-TEST-QUALITY-01 row. The exact counts are in the appended verify line at the end of `INTEGRITY-MANIFEST.md` (the manifest is the authoritative record; this document does not restate numbers that the manifest itself carries).

## 4. Remote preservation status

- `origin/commission/pilandok-test-quality-01` = final HEAD (see closure receipt); verified with `git ls-remote origin` after the last push.
- `origin/main` = `9a628c9` (unchanged); tag `v0.1.0-preview.7` = `716ddd3` (unchanged).
- No package published, no release created, no publication workflow activated; `publish.yml.disabled` remains disabled (D-TQ23).

## 5. Local-only work

All durable evidence is committed and mirrored; the run workspace `D:\temp\PILANDOK-TEST-QUALITY-01` holds only working copies (campaign downloads, analysis CSVs, downloaded packages, the CI log extract) and is covered by the run registration's temporary paths. Nothing of evidentiary value exists only locally.

## Verdict

Evidence integrity: **SEALED and recompute-verified** (in-repo commit + mirror + manifest rows + zero mismatches + remote refs verified).

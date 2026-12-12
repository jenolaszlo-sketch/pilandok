# D-PUB142 — Evidence mirror + INTEGRITY-MANIFEST extension (Phase H, G-PUB-08)

**Date:** 2026-12-12 (UTC)

## In-repo evidence
`release/PUBLICATION-01/` on the commission branch and (after merge) on `main`:
- `D-PUB101`–`D-PUB145` + `GATES.md` (45 markdown deliverables/gates)
- `artifacts/PUBLICATION-MANIFEST.json` + `.md` — sealed pre-publication pack manifest (14 artifacts, SHA-256+SHA-512+size+nuspec deps, source commit 947a2d4), 14/14 hash-verified at seal time (D-PUB126)
- `logs/` — 13 machine receipts: qualification test/checker logs, 4 sanitized publish-run logs (runs 48907167309, 48912803838, 49014662547, 49019316928), Windows/WSL2 consumer logs, NU1102 negative-control logs

## Mirror
Copied to **`D:\projects\pilandok\release\PUBLICATION-01\`** (same bytes as the repo copy at the final main commit M2; PR #8 merge commit recorded in the manifest section header and the toolkit receipt).

## Manifest extension
`D:\projects\pilandok\INTEGRITY-MANIFEST.md` extended with section **`## PILANDOK-PUBLICATION-01 Evidence (release/PUBLICATION-01/)`** — one `| release/PUBLICATION-01/<file> | <SHA256> |` row per mirrored file (60 rows). Recompute-verified with `verify-prefixed.ps1` (same script used for the 357-row predecessor verification): **checked = 357 + 60 rows, mismatches = 0** (exact counts and the verify output line are recorded in the manifest section header; the run is also sealed in the toolkit receipt `state\receipts\PILANDOK-PUBLICATION-01`).

## Toolkit run record
Run `PILANDOK-PUBLICATION-01` registered (manifest `D:\temp\PILANDOK-PUBLICATION-01\manifest.json`), preflight `allowed=true` (D-PUB123), sealed at closure (`WorkspaceLifecycle -Mode Seal`), reconciled at closure (`-Mode Reconcile`). Canonical repo `pilandok` registered at `D:\temp\pilandok-pub01-clone`; exceptions EX-195e43dd / EX-26df72b2 cover the two sealed predecessor checkouts (read-only reuse, do-not-delete).

## Verdict
G-PUB-08 sealing leg complete.

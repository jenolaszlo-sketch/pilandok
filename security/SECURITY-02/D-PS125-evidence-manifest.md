# D-PS125 — Evidence manifest and integrity

## What is bound

The durable evidence is the document set D-PS101–D-PS135 plus this manifest
entry. Each document is SHA-256 hashed and recorded in
`D:\projects\pilandok\INTEGRITY-MANIFEST.md` together with the source commit
and tree.

## Source identity

| Item | Value |
| --- | --- |
| Branch | `commission/pilandok-security-02` |
| Final code commit | `d6f6f16` (test-timing hardening; no source change from `067b466`) |
| Predecessor | `366fe2d3de54fd617736c5b73855fd4b2d1469f8` |
| Final code tree | recorded in the manifest from `git rev-parse "HEAD^{tree}"` at seal time |
| Qualification vehicle | draft PR #2 |

## Key observation logs and hashes

Hashes are SHA-256. Logs live under `D:\temp\pilandok-sec02\logs\` and are
copied into the durable mirror (D-PS133).

| Log | Purpose | SHA-256 |
| --- | --- | --- |
| `baseline-controls.log` | Phase B N1–N9 | `EA581FE21DF9EF156632E68498E7BB349B3FD0E44AC5B1A483E65601B8A2928A` |
| `full-solution-tests.log` | Windows full solution at final tree | `4C89087041A2DA2D4C67745FD37DEC072F29D8B1789199CB9F937B8F32630ED2` |
| `coverage-summary.log` | coverage gate result | `2661992CF2A122AA30516EEAD9FC53CEDB3C827C886A841B2728977E5C90C2E3` |
| `consumer-net8.log`, `consumer-net10.log` | package consumers | `33CB62A9FF61258F66FF1ED32B19EE9F0AF121F035C75A95FF5E07618848DA9B` |
| `fresh-clone-final.log` | recovery clone at final head | `C3D81614900A6442188E6766EB9064CD60F3E24D4B4A825E149902A6EEE91BE2` |
| `codex-wsl-ubuntu.log` | Linux net10 Codex | `34E49A9FEAC2C8D167D4F1FC8A36F85CF615E3AC4C637B6838C61A7580D56569` |
| `pack.log` | final package pack | `7101828AC47D7CF202342C091E9109E837C01159C18CDA73C41671F17C459979` |

## Verification method

1. Hash every document in `security/SECURITY-02/` and every mirrored log.
2. Write the sorted `path → SHA-256` table into the manifest under a
   SECURITY-02 section.
3. Recompute after mirroring and compare; any mismatch is a sealing failure,
   not a warning.

The manifest is the durable record of what was reviewed; the temp logs are the
observation trail. Neither is disposed of by this commission (D-PS134).

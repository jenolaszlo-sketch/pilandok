# D-PUB129 — Pre-publication authorization checklist + credential-availability status (Phase E gate input)

**Date:** 2026-12-11 (UTC) · Gate: G-PUB-05

## Checklist
| # | Item | Status |
|---|---|---|
| 1 | Availability re-probe: all 7 IDs free @ `0.1.0-preview.7` | ✅ PASS (D-PUB124) |
| 2 | Dependency closure public on nuget.org; vulnerability audit clean | ✅ PASS (D-PUB125) |
| 3 | Frozen source identity `947a2d4`, clean tree, no rewrite, hosted CI success (48868403262) | ✅ PASS (D-PUB122) |
| 4 | Clean pack → immutable manifest, 14/14 SHA-256 verified | ✅ PASS (D-PUB126) |
| 5 | Full qualification vs baseline: build 0/0, tests 1341/0/0, API diff 0/3572, checker 285/0/0, consumers 24/24 × 2 TFM | ✅ PASS (D-PUB127/128) |
| 6 | Workstation governance: run registered + preflight allowed, canonical repo registered, exceptions recorded | ✅ PASS (D-PUB123) |
| 7 | Withholds intact: publish/mutation workflows `.disabled`, no releases, sealed branches untouched, contract strings preserved | ✅ VERIFIED (D-PUB122/127) |
| 8 | **Publication credential / mechanism available and within authorization** | ⚠️ **OPEN — owner decision required before Phase F** |

## Item 8 detail (credential availability)
- No `NUGET_API_KEY` exists anywhere on this workstation (process/machine/user env, NuGet.Config, cmdkey, all repo secrets of the owner's repos — recon in Phase A, D-PUB10x). Owner has declined to supply a local key: *"publication should be done like in baize through CI, trusted publisher needs config on my end."*
- The baize pattern is confirmed: `penghou-baize/.github/workflows/publish.yml` (active there) uses `NuGet/login@v1` OIDC (`id-token: write`) with repo secret **`NUGET_USER`** only, then `dotnet nuget push --api-key ${{ steps.login.outputs.NUGET_API_KEY }}`. pilandok's own `publish.yml.disabled` contains the same OIDC mechanism.
- pilandok's repo has the `NUGET_USER` secret already. **What is missing owner-side is the nuget.org trusted-publisher registration** (owner account → NuGet.org → trusted publishers) linking GitHub repo `jenolaszlo-sketch/pilandok` + workflow `publish.yml` + environment, so `NuGet/login` can mint a short-lived key.
- Conflict to resolve explicitly: the commission withholds automatic activation of `publish.yml` (stays `.disabled`); the baize-style path requires (a) completing the nuget.org trusted-publisher config and (b) a bounded one-time enabling/trigger of `publish.yml` for this publication (or an owner-recorded exception). A plain manual `dotnet nuget push` from this workspace would need a local API key, which is not available.

## Options escalated to owner (Phase F entry decision)
- **A:** Owner completes nuget.org trusted-publisher config for `jenolaszlo-sketch/pilandok` + records a bounded one-time exception to run the existing `publish.yml` (OIDC, `NUGET_USER` only, tag `v0.1.0-preview.7` trigger or one `workflow_dispatch` at the frozen commit `947a2d4`) → agent verifies the registry results; workflow returns to `.disabled` after.
- **B:** Owner supplies a scoped, short-lived NuGet API key via environment (never persisted, never printed) → agent performs the authorized one-time manual `dotnet nuget push` of exactly the 14 sealed artifacts in dependency order.
- **C:** Neither A nor B is completed → mandatory stop (unavailable credentials / exceeding authorization): preserve all evidence, write continuation record, disposition C path.

## Verdict
Items 1–7 PASS. Item 8 OPEN — **Phase F entry blocked pending the owner's explicit choice above.** No push has been attempted; all 14 artifacts remain sealed locally with verified hashes (D-PUB126).

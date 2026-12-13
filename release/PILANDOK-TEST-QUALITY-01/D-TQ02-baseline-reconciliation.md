# D-TQ02 — Canonical and published baseline reconciliation (Phase A, G-TQ01)

**Reconciled (UTC):** 2026-12-13T00:00 · Each row: predecessor claim vs independently re-verified value.

| Claim | Predecessor value | Independent verification (2026-12-13T00:00Z) | Verdict |
|---|---|---|---|
| Canonical main | `9a628c9` | `git ls-remote origin refs/heads/main` → `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec`; tree `4619eada26bcd78cf881c4cf7a48a1c2125edf09`; local clone ff-only at same | **Verified** |
| Published tag | `v0.1.0-preview.7` | `refs/tags/v0.1.0-preview.7^{}` peels to `716ddd39e71df4becacf9ae7ccb0198a917fdac0` | **Verified** |
| Published source commit | `716ddd3` | same peel; equals PUBLICATION-01 E1b | **Verified** |
| Seven public NuGet packages | 7 × `Pilandok.*` @ `0.1.0-preview.7` | flatcontainer `index.json` for all 7 = `["0.1.0-preview.7"]`; registration listed=true ×7 (D-PUB137) | **Verified** |
| GitHub release | pre-release at tag | releases list: only `v0.1.0-preview.7` prerelease, published 2026-12-12T20:38Z, target 716ddd3 | **Verified** |
| 1,341 passing tests | 1,341/0/0 | CI re-run on candidate (mutation-ci smoke job precondition `dotnet test Pilandok.slnx`) — run 49043007407 in progress at reconciliation time; final count to be recorded in D-TQ07/D-TQ09 | **Pending CI (bounded)** |
| API 0/3,572 | vs published packages | carried from D-PUB127/134 (published∩baseline verified); candidate re-comparison scheduled Phase I (D-TQ21) | **Carried; re-verified in Phase I** |
| Identity 285/0 | checker PASS | re-run now: scanned 285 files, 0 residuals, 0 old-identity dirs, RESULT PASS (exit 0) | **Verified** |
| Integrity 418/0 | manifest | re-run now: `checked=418 mismatches=0` (INTEGRITY-VERIFY-OK) | **Verified** |
| Publication workflow disabled | `.disabled` | `.github/workflows?ref=main` → ci.yml, mutation.yml.disabled, publish.yml.disabled (mutation-ci.yml exists only on the commission branch) | **Verified** |
| Commission sealed A | D-PUB144/145 | receipts + repo evidence present; PUBLICATION-01 workspace untouched this commission | **Verified** |

## Exact configuration baseline (source fingerprint)
- `Pilandok.slnx` build scope 15 projects: 7 packable `src/Pilandok.*` + 6 `tests/Pilandok.*Tests` + 2 samples (3 `experiments/` projects outside slnx — carried, confirmed by component inventory in D-TQ05).
- `Directory.Build.props`: Version `0.1.0-preview.7` (frozen product version for this commission — no version bump), Apache-2.0, SourceLink, EnablePackageValidation for packable, Deterministic, warnings-as-errors.
- `.config/dotnet-tools.json`: `dotnet-stryker 5.2.0` (`rollForward:false`); provenance recorded: nuget.org `dotnet-stryker/5.2.0` nupkg SHA-256 `A5085504E781020F9F9096321C4D79AED586714BEF4DF7879526DF90F07846B2` (D-TQ07).
- Mutation configs in force: smoke, security-codex, security-authorization, project-execution, project-execution-abstractions, project-planning (existed) + **planning-ai, planning-durable, full** (added this commission).
- CI: `.github/workflows/ci.yml` (ubuntu+windows, build, format, per-component test+coverage thresholds, pack `0.0.0-ci.<run_id>`) — unchanged; `mutation-ci.yml` added on the commission branch (mutation-only; no publication steps).

## Outstanding items at admission
- Baseline ordinary-test count final confirmation (bounded hosted re-run, above).
- No other uncommitted changes, no extra branches created, sealed predecessor checkouts untouched.
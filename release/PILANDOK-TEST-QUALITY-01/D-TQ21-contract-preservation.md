# D-TQ21 - Contract preservation vs the published release (Phase I, G-TQ08)

**Date:** 2026-12-13 (UTC) · **Published reference:** NuGet.org `0.1.0-preview.7`, tag `v0.1.0-preview.7` (source `716ddd3`), canonical main `9a628c9`

## 1. No production change

`git diff --stat 9a628c9..HEAD -- src` is empty (D-TQ15 §1). The only non-evidence, non-test changes on the branch are CI workflow files and the disabled publish workflow (D-TQ23).

## 2. Public API surface vs the published packages - 14/14 identical

All seven `Pilandok.* 0.1.0-preview.7` nupkgs were downloaded from nuget.org (SHA-256 recorded in `logs/phase-i/package-inventory.json` and the download table in D-TQ20 evidence), extracted, and each `lib/net8.0` and `lib/net10.0` assembly was compared with the candidate build of the same assembly using **Microsoft.DotNet.ApiCompat 11.0.101** (`apicompat -l <published> -r <candidate> --lref/--rref <ref pack>`):

| Package | net8.0 | net10.0 |
|---|---|---|
| Pilandok.Execution.Abstractions | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Execution | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Execution.Codex | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Execution.Authorization | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Planning | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Planning.AI | exit 0, 0 findings | exit 0, 0 findings |
| Pilandok.Planning.Durable | exit 0, 0 findings | exit 0, 0 findings |

Raw logs: `logs/api-compat/apicompat-*.log`, summary `logs/api-compat/api-compat-summary.json`. Note: a few assemblies differ in byte size from the published ones (expected: build metadata/SourceLink), which is exactly why the comparison is API-level, not hash-level.

## 3. Identity and hygiene checks

- **Identity checker** (`release/IDENTITY-01/tools/check-identity.ps1`, run at the candidate commit): `RESULT: PASS`, 292 files scanned, 0 residual old-identity tokens, all 15 project dirs + PackageIds as expected. Log: `logs/phase-i/identity-checker.log`.
- **Vulnerability audit**: `dotnet list package --vulnerable --include-transitive` on all 7 src projects against nuget.org: "has no vulnerable packages given the current sources", 0 findings. Logs: `logs/phase-i/vulnerable-*.log`, summary `vulnerability-summary.json`.
- **Package inventory** (both CI cells, run 49050895120): 7 nupkg per cell, 9 entries each, `lib/net8.0/*.dll` + `lib/net10.0/*.dll`, license expression **Apache-2.0**, embedded README, SHA-256 per package per cell recorded in `logs/phase-i/package-inventory.json`. Version string in CI packages is `0.0.0-ci.<run>` (CI-only stamping); the release version path is unchanged and still `0.1.0-preview.7` in `Directory.Build.props`.

## 4. Consumer smoke (genuine consumption of the candidate packages)

A throwaway console consumer in `D:\temp\PILANDOK-TEST-QUALITY-01\consumer` referenced **all 7 candidate packages from the ubuntu-cell local feed** (NuGet.config with `clear` + local feed + nuget.org for transitive deps) and ran on **Windows** for both TFMs:

- `net8.0`: exit 0; `net10.0`: exit 0
- loaded all 7 assemblies, e.g. `Pilandok.Execution.Abstractions 0.1.0.0 publicTypes=116`, `Pilandok.Execution 66`, `Pilandok.Execution.Codex 18`, `Pilandok.Execution.Authorization 3`, `Pilandok.Planning 66`, `Pilandok.Planning.AI 29`, `Pilandok.Planning.Durable 1`
- called a public API: `HufuExecutionAttachment.EncodingVersion` = `hufu-context-v2`

Logs: `logs/phase-i/consumer-net8.0.log`, `consumer-net10.0.log`. This also proves cross-OS consumption (Linux-built packages consumed on Windows).

## 5. The published feed is untouched

The seven `0.1.0-preview.7` packages are still served (downloaded today with hashes). No new version was pushed, no release was created, `publish.yml` remains `.disabled` (D-TQ23), and the mutation workflow never publishes. Canonical main is still `9a628c9` (verified by `git ls-remote` at each push).

## Verdict

G-TQ08 contract preservation: **PASS.** Public API identical to the published preview.7 on all 14 package/framework pairs; identity checker PASS; no vulnerable dependencies; packages well-formed on both cells; a real consumer compiles and runs against the candidate packages on both TFMs; the published release and main are untouched.

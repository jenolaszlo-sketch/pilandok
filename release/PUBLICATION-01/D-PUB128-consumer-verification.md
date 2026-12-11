# D-PUB128 — Consumer verification against the frozen PUBLICATION-01 pack (Phase E step E6)

**Date:** 2026-12-11 (UTC) · Harness: sealed IDENTITY-01 24-check consumer (`D:\temp\pilandok-id01\consumers`, copied to `D:\temp\PILANDOK-PUBLICATION-01\consumers-win`) · Feed: `D:\temp\PILANDOK-PUBLICATION-01\publish-artifacts` (frozen pack) + nuget.org only · Isolated cache `nuget-consumer-cache`.

## Results
| TFM | Checks PASS | FAIL | consumer-failures | exit |
|---|---|---|---|---|
| net8.0 (`net80`) | **24/24** | 0 | 0 | **0** |
| net10.0 (`net100`) | **24/24** | 0 | 0 | **0** |

Check list (identical both TFMs): 7 × `version-Pilandok.*` (assembly-loaded version == `0.1.0-preview.7`), `planning-type-usable`, `durable-assembly-loads`, `ai-assembly-loads`, `executable-identity-bound`, `workspace-identity-bound`, `turn-succeeds`, `prompt-not-in-argv`, `stdin-sentinel-present`, `prompt-over-stdin`, `environment-is-allowlist`, `canary-excluded`, `platform-path-present`, `malformed-json-is-malformed`, `wrong-type-is-malformed`, `attachment-encoding-version-v2`, `attachment-resolves-with-binding`, `attachment-refused-for-other-delegation`.

Matches IDENTITY-01 baseline 24/24 per TFM. Logs: `phaseE-consumer-net80.log`, `phaseE-consumer-net100.log`, `phaseE-vuln.log`.

## Verdict
E6 PASS — the exact bytes to be published satisfy the full consumer contract matrix on both target frameworks.

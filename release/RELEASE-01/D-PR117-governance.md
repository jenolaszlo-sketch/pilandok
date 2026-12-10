# D-PR117 — Permanent test-quality governance verification

Verified present and effective on the RELEASE-01 branch at `6628216`:

| Artifact | Path | State |
| --- | --- | --- |
| Root agent instructions | `AGENTS.md` | present; 17-point test-quality/negative-control/mutation section |
| Repo policy doc | `docs/penghou-test-quality-policy.md` | present |
| Mutation configs (6 scopes) | `mutation/stryker.*.json` | present; MTP runner, thresholds, concurrency 4 |
| Mutation runner | `mutation/run-mutation.ps1` + `mutation/README.md` | present |
| Pinned tool manifest | `.config/dotnet-tools.json` | Stryker.NET 5.2.0 |
| Semantic witnesses | MW-* tests in Codex/Hufu test projects; W1–W8 protocol D-PI125 | present in-tree (MW) / evidence (W) |
| Survivor register + test inventory | INTEGRATION-01 mirror receipt/ + D-PI122 | present, hash-verified |
| Disabled mutation workflow | `.github/workflows/mutation.yml.disabled` | present, **inactive** (only ci.yml active) |
| Publication suppression | `.github/workflows/publish.yml.disabled` | present, **inactive** |

Future-contributor instructions intact. Bounded proposal for eventual mutation CI
(prepared, NOT activated): schedule `mutation.yml` on a weekly workflow_dispatch +
label trigger, run M2 scopes at concurrency 2 with perTest coverage, concurrency-1
re-run for the 44 timeout files, Linux leg on ubuntu-latest, break thresholds as
configured; cost cap via changed-file scoping (M5 `--since`). Owner decision H.5 #16.

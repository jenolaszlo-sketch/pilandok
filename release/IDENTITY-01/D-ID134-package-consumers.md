# D-ID134 — Package-only consumers against the new feed + negative controls (Phase G)

Consumer harness in workspace `D:\temp\pilandok-id01\consumers/`:
`NuGet.config` maps **only** the seven `Pilandok.*` IDs to the isolated local
feed `D:\temp\pilandok-id01\feed` (packageSourceMapping), nuget.org serves
everything else (external `Penghou.*`, `Scriban`, …). `net80/` and `net100/`
reference all 7 packages at `0.1.0-preview.7` with **no project references**;
`shared/Program.cs` drives version identity (7), Planning-family type usability
(3), Codex adapter behavior incl. prompt-over-stdin, env allowlist canary
(9), JSONL malformed handling (2), and Hufu attachment round-trip incl. the
KEEP contract string `hufu-context-v2` (3).

Result 2026-12-11:

| TFM | PASS | FAIL | exit |
| --- | --- | --- | --- |
| net8.0 | **24** | 0 | 0 |
| net10.0 | **24** | 0 | 0 |

Logs: `logs/consumer-net80-20261211.log`, `logs/consumer-net100-20261211.log`.
Every `Pilandok.*` assembly reports informational version `0.1.0-preview.7`.

## Negative controls

| Control | Expectation | Result |
| --- | --- | --- |
| NC-G1: restore `Penghou.Qingniao 0.1.0-preview.7` under the feed mapping | must fail | **PASS** — `NU1102: Unable to find package Penghou.Qingniao (>= 0.1.0-preview.7)`; nearest on nuget.org is preview.6; local feed not considered for legacy IDs (`logs/nc-g1-legacy-id-20261211.log`) |
| NC-G2: mixed identity — `Pilandok.Execution` + `Penghou.Qingniao.Abstractions 0.1.0-preview.7` in one project | must fail explicitly | **PASS** — `NU1102` on the legacy ID, restore exit 1 (`logs/nc-g2-mixed-identity-20261211.log`) |

So the new feed resolves exactly the new identity, and mixing old+new at the
new version fails loudly at restore time instead of silently producing a
split-brain dependency graph.

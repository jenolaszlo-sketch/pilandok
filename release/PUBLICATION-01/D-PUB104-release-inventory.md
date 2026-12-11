# D-PUB104 — Release inventory (source tree @ `50c0300`, registry probes 2026-12-11)

## 1. Project inventory (git tree @ `50c0300`)

18 `*.csproj` total:
- **7 packable** under `src/` (the publication set)
- 6 test projects under `tests/`
- 2 sample projects under `samples/`
- 3 experiment projects under `experiments/` (not in the build/publication scope)

Build/qualification scope = 15 projects (src + tests + samples), matching the sealed baseline "checker 285 files / 0 residuals / 15 projects".

## 2. Publication set (7 packages, all `@ 0.1.0-preview.7`, Apache-2.0, TFMs `net8.0;net10.0`, SourceLink + embedded README)

| # (publish order) | PackageId | nuspec dependencies (per TFM) |
|---|---|---|
| 1 | `Pilandok.Execution.Abstractions` | — |
| 2 | `Pilandok.Execution` | Pilandok.Execution.Abstractions 0.1.0-preview.7 |
| 3 | `Pilandok.Execution.Codex` | Pilandok.Execution.Abstractions 0.1.0-preview.7 |
| 4 | `Pilandok.Execution.Authorization` | Abstractions 0.1.0-preview.7, Execution 0.1.0-preview.7, Penghou.Hufu 0.1.0-preview.10 |
| 5 | `Pilandok.Planning` | Penghou.Fuwen 0.1.0-preview.11 |
| 6 | `Pilandok.Planning.AI` | Planning 0.1.0-preview.7, Penghou.Baize 0.3.0-preview.6, Penghou.Baize.Router 0.3.0-preview.6, Penghou.Baize.Tools 0.3.0-preview.6, Penghou.Fuwen.Compiler 0.1.0-preview.11, Scriban 7.2.5 |
| 7 | `Pilandok.Planning.Durable` | Planning 0.1.0-preview.7, Penghou.Fuwen 0.1.0-preview.11, Penghou.Fuwen.Compiler 0.1.0-preview.11, Penghou.Fuwen.Zhinu 0.1.0-preview.11, Penghou.Zhinu 0.1.0-preview.14 |

Each package ships as `.nupkg` + `.snupkg` (symbols) → **14 artifacts** per publication.

## 3. Sealed predecessor pack (IDENTITY-01-era, pre-integration tree)

`D:\temp\pilandok-id01\feed` holds the 14 artifacts packed from `50c0300` during IDENTITY-01 (retained as predecessor evidence; Phase E will produce the fresh frozen pack + immutable manifest from the integrated tree — hashes will be recomputed then):

| Artifact | Size | SHA-256 |
|---|---|---|
| Pilandok.Execution.0.1.0-preview.7.nupkg | 213548 | 4bf1fd9e2651c9ed09571bc603611b3a4564d5670ca314a4b5a33bb3ba88570f |
| Pilandok.Execution.0.1.0-preview.7.snupkg | 57390 | 3a4791825edf31d1d9b4120e1fdaf48eaea21317a1b36e703b8cf84482aa8ba7 |
| Pilandok.Execution.Abstractions.0.1.0-preview.7.nupkg | 196829 | e0b719e206685341a99b9c6c9a39a71b324b441285bfe8af810cbf85c12748ff |
| Pilandok.Execution.Abstractions.0.1.0-preview.7.snupkg | 47011 | 43bdeddaeae42153b7272560ea97d2dfa321856f04fc6c9fa59a918e54e023a7 |
| Pilandok.Execution.Authorization.0.1.0-preview.7.nupkg | 28587 | 4ba3f6a6e9c1aa34926c4ff787db3eed22fc73d0f7063386a7100756bbfaa21d |
| Pilandok.Execution.Authorization.0.1.0-preview.7.snupkg | 20074 | e38c3cea3775e726511b79e3a5db74837076b2d52904edf8b51ccf721acd2b9e |
| Pilandok.Execution.Codex.0.1.0-preview.7.nupkg | 116745 | 91f57cee19c67744a764a6fce0896a96411e4215474a5a7b68675cdfa750c355 |
| Pilandok.Execution.Codex.0.1.0-preview.7.snupkg | 37511 | a333ba583bb8a101b248cbf764a28e23752e9a67375a5902be7f84bcde30e44 |
| Pilandok.Planning.0.1.0-preview.7.nupkg | 181637 | c76145b885f20db968124a56893deb8bb19cff25fc63e14385b1190ca63fba57 |
| Pilandok.Planning.0.1.0-preview.7.snupkg | 49778 | a885a6c058a0a554e8aed73812aae13458dcfe29216f97b78d31380cb292b294 |
| Pilandok.Planning.AI.0.1.0-preview.7.nupkg | 95381 | ac86fe90d22cb3e8fa80023ad3a33023701e5172fc018e5e0bbf1d433fc0d1f2 |
| Pilandok.Planning.AI.0.1.0-preview.7.snupkg | 31291 | acc016a9efb5b3c09f1d93e21ea666df4f665891d3e0a6458da6df8808b730e98 |
| Pilandok.Planning.Durable.0.1.0-preview.7.nupkg | 38263 | 1bc27fd35082339b8900b5fc8a0bef85c5aa6fb0f65ceb552c0dcb88d3425505 |
| Pilandok.Planning.Durable.0.1.0-preview.7.snupkg | 21337 | 644b38e6adfce80bfc92fea650217aaf8db6d91812f2f0d9eec53ff6d7253ce84 |

(SHA-512 values captured alongside in the Phase E run; full dual-hash manifest is produced by the Phase E frozen pack.)

## 4. NuGet.org availability probes (flatcontainer, 2026-12-11)

**Target IDs — all available (HTTP 404 = not yet published):**
`pilandok.execution.abstractions`, `pilandok.execution`, `pilandok.execution.codex`, `pilandok.execution.authorization`, `pilandok.planning`, `pilandok.planning.ai`, `pilandok.planning.durable` → all 404; `pilandok.execution/0.1.0-preview.7` nupkg probe → 404. Version `0.1.0-preview.7` is free for all 7 IDs.

**External dependency closure — all present on nuget.org (HTTP 200 on the exact nupkg):**
Penghou.Hufu 0.1.0-preview.10 · Penghou.Fuwen 0.1.0-preview.11 · Penghou.Fuwen.Compiler 0.1.0-preview.11 · Penghou.Fuwen.Zhinu 0.1.0-preview.11 · Penghou.Baize 0.3.0-preview.6 · Penghou.Baize.Router 0.3.0-preview.6 · Penghou.Baize.Tools 0.3.0-preview.6 · Penghou.Zhinu 0.1.0-preview.14 · Scriban 7.2.5.

**Legacy do-not-touch inventory (present publicly; left untouched):**
`penghou.qingniao` ≤ 0.1.0-preview.6 · `penghou.qingniao.hufu` 0.1.0-preview.4–6 · `penghou.guihua` 0.1.0-preview.1–2.

## 5. Publication mechanics

One-time manual push, never via an activated workflow:
`dotnet nuget push <artifact> --source https://api.nuget.org/v3/index.json --api-key *** --skip-duplicate`
in dependency order 1→7 above, each `.nupkg` then its `.snupkg`. API key supplied only via process environment; redacted as `***` in every receipt. Partial failure → stop, record, no version change, no unlist.

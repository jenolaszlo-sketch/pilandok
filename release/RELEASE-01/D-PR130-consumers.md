# D-PR130 — Package-only consumers at the public version 0.1.0-preview.7

Fresh consumer projects (net8.0 + net10.0), **package references only** (no project
references), all 7 packages pinned at `0.1.0-preview.7`:

- NuGet.config with **package source mapping**: the 7 Penghou candidate IDs are served
  ONLY by the isolated local feed `D:\temp\pilandok-rel01\feed`; everything else from
  nuget.org. Isolated global cache (`NUGET_PACKAGES=D:\temp\pilandok-rel01\nuget-cache`)
  so nothing came from a pre-existing cache.
- Source proof (`logs/rel01-consumer-sources.txt`): `.nupkg.metadata` for all 7 shows
  `source: D:\temp\pilandok-rel01\feed`; externals (Penghou.Hufu .10, Fuwen .11,
  Baize .6, Scriban 7.2.5) show nuget.org.
- Results (`logs/rel01-consumer-net80.log`, `rel01-consumer-net100.log`,
  `rel01-consumer-summary.log`): both TFMs **exit 0, 23/23 checks PASS** each:
  - 7× version identity (`AssemblyInformationalVersion` starts with `0.1.0-preview.7`)
  - Guihua family loadable/usable (`PlanningArtifactKey`, Zhinu + Baize assemblies)
  - the 13 behavioral security checks from INTEGRATION-01 D-PI138 (identity binding,
    stdin prompt, env allowlist with canary excluded, malformed-JSON closed,
    v2 attachment bound resolve/refuse) + `EncodingVersion == "hufu-context-v2"`.

Consumers are package-only at the intended public version — the same qualification
INTEGRATION-01 ran at `.local`, now repeated at `0.1.0-preview.7`.

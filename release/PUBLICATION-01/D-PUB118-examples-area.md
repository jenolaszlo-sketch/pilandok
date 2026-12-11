# D-PUB118 — Executable examples area (Phase D)

New `examples/` directory at repo root:

```
examples/
  NuGet.config          # <clear/> + nuget.org only — consumers use the public registry
  README.md             # scenario table + run commands
  execution-delegate/                 (csproj + Program.cs)
  execution-fail-closed-authz/
  codex-admission/
  planning-design-patch/
  planning-ai-prompts/
  planning-durable-surface/
  composition-plan-then-delegate/
```

- 7 projects, each `net10.0` exe, `PackageReference Include="Pilandok.*" Version="0.1.0-preview.7"` only.
- No new production functionality: all logic lives in the examples; `src/` untouched by Phase D.
- Pre-publication verification used the sealed IDENTITY-01 local feed as an *additional* restore source (`dotnet restore -s https://api.nuget.org/v3/index.json -s D:\temp\pilandok-id01\feed`) with an isolated package cache (`NUGET_PACKAGES=D:\temp\pilandok-pub01\nuget-examples-cache`); post-publication, Phase G re-runs them from nuget.org only.
- `examples/` is deliberately NOT in `Pilandok.slnx`, so the CI build scope (15 projects) and the qualified baseline are unchanged.

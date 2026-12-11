# D-PUB113 — Package catalogue (Phase C)

New doc: `docs/packages.md` — per-package catalogue for all 7 `Pilandok.*` packages at `0.1.0-preview.7`:

- NuGet link (`https://www.nuget.org/packages/<id>/0.1.0-preview.7/`), dependencies, role, public entry points for each package
- Common metadata: Apache-2.0, net8.0 + net10.0, deterministic builds, SourceLink, embedded README, `.snupkg` symbols
- Publish (dependency) order: Abstractions → Execution → Codex → Authorization → Planning → Planning.AI → Planning.Durable
- External dependency closure list (all verified public on nuget.org, D-PUB104 §4)
- Legacy do-not-touch identities (`Penghou.Qingniao*` ≤ preview.6, `Penghou.Guihua*` ≤ preview.2) + migration doc link

New doc: `docs/README.md` — documentation map covering docs/, examples/, samples/, release/ evidence.

# D-ID107 — Comprehensive identity reference inventory and classification

Occurrence counts at `1ac6add` (code/config trees only: `src/`, `components/guihua/src`,
`tests/`, `components/guihua/tests`, `samples/`, `components/guihua/samples`, `mutation/`,
`.github/`, `.config/`, root props/slnx): dominant hits are PublicAPI baseline files
(Abstractions Shipped 1,122; Guihua Unshipped 1,312; Baize 409; Qingniao Unshipped 493;
Codex 333; …), ci.yml (13+9), publish.yml.disabled (10+4 lowercase), mutation configs,
csproj files, and source `using`/`namespace` declarations.

Classification:

| Class | Treatment |
| --- | --- |
| Mandatory public identity: package IDs, assembly names, root namespaces, project/dir/file names, ProjectReference paths, PublicAPI.*.txt, InternalsVisibleTo, slnx entries | **migrated** (Phases C–D) |
| Internal implementation identity: internal class/file names mentioning Qingniao/Guihua where not public surface | migrated where they embed the public prefix; otherwise kept |
| **Compatibility-sensitive (KEEP)**: string literals `qingniao.start-*`, `qingniao-inmemory-v1`, `qingniao-inmemory-session:…`, `qingniao-runtime-budget-v1`, workflow name `"qingniao"`, probe dir `.qingniao-case-*`, all `codex.*` failure codes | **not renamed** — externally observable contract values (reason codes, protocol version, persisted key formats); renaming would violate constraint 14. Listed in D-ID118 allowlist |
| External dependency identity: `Penghou.Hufu`, `Penghou.Fuwen*`, `Penghou.Zhinu`, `Penghou.Baize*`, Scriban; adapter file names (Hufu*, Zhinu*, *Baize*) | **not renamed** (out of scope) |
| Historical evidence: `release/`, `integration/`, `architecture/`, `security/`, `docs/`, `experiments/` prose/logs, sealed mirrors | **unchanged** (may retain old paths/names) |
| Reflection/dynamic loading, serializer type discriminators, DI registration, Meter/ActivitySource telemetry names | **none found** (scanned: no Assembly.Load/Type.GetType/Activator, no TypeNameHandling/JsonDerivedType/KnownType, no Meter/ActivitySource) — nothing to migrate |
| Package source mapping, mutation configs, CI filters, artifact paths | **migrated** (Phase F/G.6) |

Case variants: lowercase `penghou.qingniao.*` appears in publish.yml.disabled (NuGet ID
queries) — migrated with lowercase new IDs. No other lowercase code identifiers found in
src beyond the allowlisted contract strings.

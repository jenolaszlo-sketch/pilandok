# D-ID105 — External consumer and compatibility inventory

**Published historical packages** (NuGet, immutable): Penghou.Qingniao(.Abstractions/
.Codex/.Hufu) 0.1.0-preview.1–6 (AGPL-3.0-only license on the published nupkgs — verified
from the downloaded preview.6 packages), Penghou.Guihua(.Zhinu/.Baize)
0.1.0-preview.1–2 (Apache-2.0). These remain untouched; deprecation is a recommendation
only (§5 of the commission, executed never).

**Known downstream consumers** (from in-repo docs, e.g. docs/roadmap.md,
docs/dependency-release-plan.md): Marang consumes Penghou.Qingniao 0.1.0-preview.2+;
Guyabano is a planning/execution consumer. All are separate Penghou repositories —
outside this commission's scope; no remote action taken or planned (migration
recommendations in D-ID123/D-ID145 item 16).

**In-repo consumers of old identities**: samples (2), tests (6), CI coverage filters,
mutation configs, publish workflow, docs. All migrated per D-ID107 classification;
historical evidence dirs (`release/`, `integration/`, `architecture/`, `security/`,
`docs/` research notes, `experiments/`) intentionally retain old references — they are
sealed evidence, not active configuration.

**Reverse-dependency check on NuGet**: the seven new IDs are free (404 on flatcontainer,
D-ID106), so no squatting/conflict exists. Old IDs remain owned by the same account;
no name-substitution risk for the new IDs.

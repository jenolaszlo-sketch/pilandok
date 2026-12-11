# D-ID108 — Public API migration and compatibility contract

**Correspondence rule**: every public type moves verbatim with the namespace mapping
(D-ID106); no member, signature, constant, enum value, nullability or attribute changes.
The transformation is: `Penghou.Qingniao.Abstractions` → `Pilandok.Execution.Abstractions`,
`Penghou.Qingniao.Codex` → `Pilandok.Execution.Codex`, `Penghou.Qingniao.Hufu` →
`Pilandok.Execution.Authorization`, `Penghou.Qingniao` → `Pilandok.Execution`,
`Penghou.Guihua.Baize` → `Pilandok.Planning.AI`, `Penghou.Guihua.Zhinu` →
`Pilandok.Planning.Durable`, `Penghou.Guihua` → `Pilandok.Planning`.

**Intentional breaking changes (only these)**: namespace + assembly identity of all
public types (the point of the migration). Verified in Phase G.2 by reflection dump of
old vs new assemblies with the mapping applied — must be 0 differences (D-ID133).

**Explicitly NOT changed**: all public member signatures; failure/reason codes
(`codex.*`, `qingniao.start-*`); protocol version strings (`qingniao-inmemory-v1`);
Hufu attachment encoding (`hufu-context-v2`, `penghou.hufu.authority-context` kind —
external Hufu-owned contract); persisted key formats; PublicAPI Shipped/Unshipped
*content semantics* (only namespace prefixes rewritten; the analyzer files move with the
projects).

**Package-validation note**: EnablePackageValidation compares against the previous
package version of the *same package ID* — new IDs have no predecessor on NuGet, so
validation runs in "no baseline" mode at pack time; API equivalence is instead proven by
the D-ID133 dump comparison, not by the analyzer.

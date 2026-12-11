# D-PR121 — Package dependency closure and publication ordering

Internal graph (verified from csproj ProjectReferences; project refs pack as
same-version package deps at `0.1.0-preview.7`):

```
Penghou.Qingniao.Abstractions ──► (none internal)
Penghou.Qingniao ──► Abstractions
Penghou.Qingniao.Codex ──► Abstractions
Penghou.Qingniao.Hufu ──► Abstractions, Qingniao
Penghou.Guihua ──► (none internal; external Penghou.Fuwen 0.1.0-preview.11)
Penghou.Guihua.Zhinu ──► Guihua (+ external Fuwen/Zhinu)
Penghou.Guihua.Baize ──► Guihua (+ external Baize*/Scriban)
```

No cycles; no project references leak into packages as project refs (pack converts
them to versioned package deps — verified again in Phase E nuspec inspection).
External closure resolves publicly (D-PR118).

**Dependency-ordered publication sequence** (prerequisites first):

1. `Penghou.Qingniao.Abstractions` 0.1.0-preview.7
2. `Penghou.Qingniao` 0.1.0-preview.7 and `Penghou.Qingniao.Codex` 0.1.0-preview.7
3. `Penghou.Qingniao.Hufu` 0.1.0-preview.7
4. `Penghou.Guihua` 0.1.0-preview.7
5. `Penghou.Guihua.Zhinu` 0.1.0-preview.7 and `Penghou.Guihua.Baize` 0.1.0-preview.7

Each step: verify hash → verify version not already published → publish → verify on
feed → confirm dependency availability before dependents (full procedure D-PR140).

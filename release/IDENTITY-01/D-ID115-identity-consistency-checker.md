# D-ID115 — Automated identity-consistency checker (Phase D)

Committed tool: `release/IDENTITY-01/tools/check-identity.ps1`
(run: `powershell -File release/IDENTITY-01/tools/check-identity.ps1` from anywhere;
exit 0 = PASS, 1 = any failure).

Checks:

1. **Positive identity** — all 15 normative projects exist at
   `{src,tests,samples}/Pilandok.*/Pilandok.*.csproj`; packable projects
   (`src/*`, 7) must declare `PackageId` equal to the project identity;
   non-packable (tests/samples) rely on AssemblyName = project file name.
2. **Negative identity** — recursive scan of `src, tests, samples, experiments,
   mutation, .github, .config, AGENTS.md, Pilandok.slnx, Directory.Build.props`
   (excluding `obj/`, `bin/`) for
   `Penghou.(Qingniao|Guihua) | penghou.(qingniao|guihua) | components[\\/]guihua`.
3. **Path check** — no directory named `Penghou.Qingniao*`, `Penghou.Guihua*`,
   or `guihua` anywhere in the live tree (excluding `.git`, build output, and the
   historical evidence trees `release/ docs/ integration/ architecture/ security/`).

## Latest run (2026-12-11)

Log: `release/IDENTITY-01/logs/check-identity-20261211.log`

```
15/15 projects ok (7 packable with exact PackageId, 8 non-packable)
scanned files: 285
residual old-identity files: 0
old-identity directories: 0
RESULT: PASS
```

The checker is part of the sealed evidence and is re-run at Phase G/H (D-ID139/D-ID141)
against the pushed branch.

# D-PR123 — Release version application on the qualification branch

Applied on `commission/pilandok-release-01` (branched at sealed head `6628216`):

| File | Change |
| --- | --- |
| `Directory.Build.props` | `<Version>0.1.0-preview.6</Version>` → `0.1.0-preview.7` |
| `components/guihua/Directory.Build.props` | `<Version>0.1.0-preview.2</Version>` → `0.1.0-preview.7` |
| `components/guihua/Directory.Build.props` | `RepositoryUrl`/`PackageProjectUrl` `…/penghou-guihua` → `…/pilandok` (code now lives in the consolidated repo; stale pointer would publish wrong project URL) |
| `CHANGELOG.md` | `## Unreleased` content moved under new `## 0.1.0-preview.7 (release candidate; NOT yet published)`; fresh empty `## Unreleased` |
| `README.md` | line 151 local workstation path (`D:\projects\pilandok\backups\`) replaced with `Backups archived offline in the workstation evidence store` — the README is packed into every package (`PackageReadmeFile`), so a local absolute path must not ship |

Build at the new version: `dotnet build Pilandok.slnx -c Release` → exit 0, 0 errors, 0 warnings
(log `logs/build-rel01-v7.log`). Package validation (EnablePackageValidation) runs at pack
time and passed for all 7 projects (pack exit 0, `logs/rel01-pack-e.log`).

No other version-bearing file exists (single `Version` in root props + guihua props;
verified by grep). The public version identity `0.1.0-preview.7` is used throughout —
no `.local` suffix anywhere in this commission (unlike INTEGRATION-01's candidate packs).

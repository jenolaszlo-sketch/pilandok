# D-TQ23 - Dormant `publish.yml.disabled` Linux casing defect (Phase K, maintenance)

**Date:** 2026-12-13 (UTC) · **File:** `.github/workflows/publish.yml.disabled` · **Status of the workflow: still disabled** (`.disabled` suffix; no `on:` trigger is active) - this is **maintenance, not publication qualification**, and no publication action was taken.

## 1. The defect

The "Verify artifact integrity" step listed the expected nupkg file names in **lowercase**:

```
expected=(
  "pilandok.execution.abstractions.$version.nupkg"
  ...
)
for f in "${expected[@]}"; do
  if [ ! -f "./artifacts/$f" ]; then echo "MISSING artifact $f"; exit 1; fi
done
```

`dotnet pack` names the output after the `PackageId`, which is `Pilandok.Execution.Abstractions` etc. (confirmed by the CI pack artifacts of run 49050895120: `Pilandok.Execution.Abstractions.0.0.0-ci.49050895120.nupkg`, and by `<PackageId>` in each csproj). On the workflow's `ubuntu-latest` runner the filesystem is case-sensitive, so `[ -f ./artifacts/pilandok.execution...nupkg ]` would always fail and the job would abort with `MISSING artifact` before any push. The workflow never ran (disabled), so the defect was dormant.

## 2. The fix (and what must NOT be "fixed")

The expected file names now use the real `PackageId` casing (`Pilandok.Execution.Abstractions.$version.nupkg`, ...).

The **feed-check URLs above it must stay lowercase**: verified against the live registry today -

- `https://api.nuget.org/v3-flatcontainer/pilandok.execution/0.1.0-preview.7/pilandok.execution.nuspec` -> **HTTP 200**
- `.../Pilandok.Execution/0.1.0-preview.7/Pilandok.Execution.nuspec` -> **HTTP 404**
- `.../PILANDOK.EXECUTION/...` -> **HTTP 404**

i.e. the NuGet v3 flat container is case-sensitive and requires the lowercased ID in the path. (An earlier draft of this fix changed those URL IDs to mixed case as well; that would have broken the check into always reporting "missing" and attempting a re-publish. It was reverted after the registry probe; the committed diff touches only the artifact-name list.)

## 3. Verification performed

- Expected names matched against the actual pack output of CI run 49050895120 (both cells): 7 x `Pilandok.*.<version>.nupkg`, exact match on all seven.
- `find ./artifacts -name '*.nupkg' | wc -l` still counts 7 (`.snupkg` files do not match the `*.nupkg` glob).
- Registry case behaviour probed live (table above), so the two casing rules (URL lowercase, filename PackageId-case) are now both explicit in a comment at the fix site.
- The file remains `publish.yml.disabled`: GitHub ignores it, no trigger is active, no token is requested. Nothing was pushed to any feed in this commission.

## Verdict

Phase K: **fixed and verified against live evidence; workflow remains disabled; recorded as maintenance, not as publication qualification.**

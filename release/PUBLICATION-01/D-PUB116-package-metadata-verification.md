# D-PUB116 — Package metadata verification (Phase C)

Verified from `src/*/*.csproj` + `Directory.Build.props` @ branch head and from the sealed nuspecs in `D:\temp\pilandok-id01\feed` (IDENTITY-01 pack):

| Field | Value (all 7 packages) | Source |
|---|---|---|
| PackageId | `Pilandok.Execution.Abstractions`, `Pilandok.Execution`, `Pilandok.Execution.Codex`, `Pilandok.Execution.Authorization`, `Pilandok.Planning`, `Pilandok.Planning.AI`, `Pilandok.Planning.Durable` | assembly names (nuspec `id`) |
| Version | `0.1.0-preview.7` | `Directory.Build.props` `<Version>` |
| License | `<PackageLicenseExpression>Apache-2.0</PackageLicenseExpression>`; nuspec `<license type="expression">Apache-2.0</license>` | props + nuspec |
| Target frameworks | `net8.0`, `net10.0` (nuspec groups per TFM) | nuspec |
| Authors | `Pilandok contributors` | props |
| Repository | `https://github.com/jenolaszlo-sketch/pilandok`, `PublishRepositoryUrl=true`, SourceLink (`Microsoft.SourceLink.GitHub` 10.0.401) | props |
| Symbols | `.snupkg` per package | sealed feed (14 artifacts) |
| README | embedded per package | pack |
| Dependencies | exact closure per D-PUB104 §2 | nuspec |

No version substitution, no stable designation: all IDs carry `-preview.7` prerelease suffix. Re-verified against the frozen Phase E pack in D-PUB127.

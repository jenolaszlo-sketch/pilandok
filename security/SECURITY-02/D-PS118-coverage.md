# D-PS118 — Integrated qualification: coverage

## Method

`coverlet` via `dotnet test` with `CollectCoverage=true`,
`CoverletOutputFormat=cobertura`, `ThresholdType=line,branch`, and a
per-project `Include` filter. Each run must both pass its tests and meet the
threshold; the script exits non-zero if any run does. All runs are sequential.

## Result at the final code tree (`d6f6f16`)

| Scope | Line | Branch | Method | Threshold (line, branch) | Result |
| --- | --- | --- | --- | --- | --- |
| Guihua core | 84.02% | 72.84% | 94.33% | 70, 70 | pass |
| Guihua.Baize | 76.64% | 55.33% | 85.23% | 50, 50 | pass |
| Guihua.Zhinu | 87.00% | 47.67% | 86.95% | 45, 45 | pass |
| Qingniao.Abstractions | 91.13% | 75.82% | 91.44% | 70, 70 | pass |
| Qingniao runtime | 83.76% | 70.12% | 88.57% | 65, 65 | pass |
| Qingniao.Codex | 89.53% | 81.06% | 97.64% | 70, 70 | pass |
| Qingniao.Hufu | 86.24% | 72.22% | 100% | 70, 70 | pass |

All seven scopes pass on the final tree; the coverage script reported
`coverage-runs-failed=0`.

## Note

The Codex scope gained coverage with SEC37b (continuous output) and the F1
link/update controls: line 89.53%, branch 81.06%. No threshold was lowered.

An earlier scripted run mis-encoded the runtime exclusion filter
(`[Penghou.Qingniao]*,-[Penghou.Qingniao.Abstractions]*`) as two MSBuild
properties and failed with `MSB1006`. The filter was corrected to the escaped
`%2c` form and the run passed; the corrected run is the one cited.

A later attempt overlapped with a `dotnet pack` and hit transient
`NETSDK1064` package-resolution errors. After restoring sequentially, the full
coverage script passed with the numbers above. No coverage threshold was
weakened to obtain a pass.

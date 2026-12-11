# D-PR111 — Mutation evidence admission and toolchain validity

Admitted (hash-verified under the INTEGRATION-01 mirror): configs `mutation/stryker.*.json`
(6 scopes), reports `mutation-report-{smoke,security-hufu,security-codex,project-qingniao,
project-abstractions,project-guihua,post-*}.json`, per-mutant CSV registers, framework
control log (D-PI117), witness logs W1–W8.

Toolchain verified on the branch at `6628216`:

- Stryker.NET **5.2.0** pinned in `.config/dotnet-tools.json`; `dotnet tool restore`
  yields 5.2.0 (re-proven in fresh clone, D-PI139).
- Runner **MTP** in every config (VsTest+xUnit v3 zero-kill defect excluded from all
  admitted results — D-PI114/D-PI117 control 1).
- xUnit v3 + MTP mutant activation verified by control 2/3 (manual defect fails 3
  tests; smoke kills 32/47).
- Score semantics established from the data: **framework score counts Timeout as
  killed and excludes RuntimeError from the denominator** (reproduces every reported
  number exactly, e.g. codex post (505+32)/902 = 59.53%); strict ratio reported
  separately in D-PR112.
- Break-threshold fail-closed: exit 2 below break observed (hufu/codex/guihua runs).
- NaN / zero-mutant runs rejected as evidence (D-PI117 #7).
- Concurrency 4, TEMP scratch, sequential execution; no metric manipulation (GP-06):
  no filters tuned after seeing results; exclusions only via Stryker's own
  CompileError/Ignored statuses, all counted in the registers.

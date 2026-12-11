# D-PI139 — Fresh-clone qualification of the pushed integration branch

Procedure (`run-fresh-clone.ps1`): clone
`https://github.com/jenolaszlo-sketch/pilandok` into a clean directory, checkout
`commission/pilandok-integration-01`, record head, `dotnet restore`, full
`dotnet test -c Release`, `dotnet tool restore`, mutation smoke
(`stryker.smoke.json`). No candidate build outputs, no project references, no
machine-specific state.

Result (2026-12-09): clone of `https://github.com/jenolaszlo-sketch/pilandok`,
checkout `commission/pilandok-integration-01` at head
`b169d5f6bdd03277dfdcadb93584adbae7585d2a`; `dotnet restore` exit 0; full
`dotnet test -c Release` exit 0 (all assemblies, net8.0 + net10.0: Qingniao
467+467, Codex 134+134, Hufu 29+29, Guihua 55, Zhinu 6, Baize 20 — 0 failed,
0 skipped); `dotnet tool restore` → stryker 5.2.0; mutation smoke exit 0,
**38 killed / 9 survived = 80.85%** — identical to the candidate's
post-remediation smoke, proving reproducibility from the public remote alone.
Log: `logs/integ-fresh-clone.log` (+ `integ-fresh-restore.log`,
`integ-fresh-test.log`, `integ-fresh-smoke.log`).

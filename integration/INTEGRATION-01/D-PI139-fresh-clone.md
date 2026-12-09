# D-PI139 — Fresh-clone qualification of the pushed integration branch

Procedure (`run-fresh-clone.ps1`): clone
`https://github.com/jenolaszlo-sketch/pilandok` into a clean directory, checkout
`commission/pilandok-integration-01`, record head, `dotnet restore`, full
`dotnet test -c Release`, `dotnet tool restore`, mutation smoke
(`stryker.smoke.json`). No candidate build outputs, no project references, no
machine-specific state.

Result: PENDING at draft time — `logs/integ-fresh-clone.log` filled at sealing.
Requirement: clone head == pushed branch head; restore/test exit 0; smoke score
≥ break.

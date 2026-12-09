# D-PI136 — Cross-platform qualification summary

| Platform | Ordinary tests | Mutation smoke | Coverage gates |
| --- | --- | --- | --- |
| Windows 11 (this workstation, .NET 10 SDK, runtimes 8.0.31/10.0.12) | executed exit 0 — `logs/integ-full-solution-f.log` (net8.0 + net10.0) | executed M1 post-remediation 80.85% — `logs/mutation/stryker-post-smoke.log` | 7/7 scopes pass (D-PI108, pre-Phase-F) |
| Ubuntu hosted CI (ubuntu-latest, .NET 8/10) | hosted run — D-PI135 | not executed on Linux (L2) | CI gates in ci.yml |
| WSL2 Ubuntu local | supplementary (SECURITY-02 precedent); not repeated here | not executed | — |

Platform-conditional mutants (EQ-PLAT) are therefore classified, not executed,
on Windows; the Ubuntu CI leg executes the same tests on Linux, and the draft
`mutation.yml.disabled` provides the scheduled Linux mutation run when
authorized (L2, D-PI143).

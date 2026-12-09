# D-PI138 — Isolated package-only consumer qualification (Phase H)

Consumers: `D:\temp\pilandok-int01\consumers-h\{net80,net100}` — console apps
referencing ONLY NuGet packages (no project references), restore source =
the local pack dir only (no nuget.org), version `0.1.0-preview.7.local`.
The shared program drives the public security surface end-to-end:
executable/workspace identity binding, turn success, prompt-not-in-argv +
stdin sentinel, environment allowlist, malformed-record fail-closed, Hufu
bound attachment round-trip/refusals (13 checks).

Result (2026-12-09): **13/13 checks PASS on both net8.0 and net100, exit 0,
`consumer-failures=0`** — `logs/integ-consumer-net80.log`,
`logs/integ-consumer-net100.log`, `logs/integ-consumer-summary.log`.
Checks: executable-identity-bound, workspace-identity-bound, turn-succeeds,
prompt-not-in-argv, stdin-sentinel-present, prompt-over-stdin,
environment-is-allowlist, canary-excluded, platform-path-present,
malformed-json-is-malformed, wrong-type-is-malformed,
attachment-resolves-with-binding, attachment-refused-for-other-delegation.
Restore used only the local pack dir (no nuget.org, no project references),
proving the artifacts are self-contained package-only consumables.

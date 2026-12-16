# D-CBQ03 — Baseline Mutation Reconciliation

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

Independent re-derivation from the admitted raw Linux reports. No predecessor
artifact was regenerated.

## 1. Campaign identity

- Run: `49533562432` (hosted Linux full campaign)
- Config: `mutation/stryker.security-codex.json`
- `coverage-analysis: off`, `concurrency: 4`, `mutation-level: Standard`,
  `test-runner: mtp`, `disable-bail: true`
- Reported commit `11c17c01…`; `manifestCommit == expectedCommit`;
  `reconciliation.json` reports `complete=true`, `missingComponents=0`,
  `unknownStatuses=0`

## 2. Codex component re-derived from the raw report

| Outcome | Count |
|---------|-------|
| Total mutants | 1 353 |
| Killed | 638 |
| Survived | 233 |
| Timeout | 30 |
| CompileError | 243 |
| Ignored | 209 |
| NoCoverage | 0 |
| **Executed (K+S)** | **871** |
| **DKR** | **73.25 %** |

Reproduces the predecessor figure exactly.

## 3. Per-file re-derivation

| File | Total | Killed | Survived | Timeout | CompileError | Ignored |
|------|-------|--------|-----------|---------|--------------|---------|
| CodexExecAdapter.cs | 602 | 284 | 101 | 24 | 101 | 92 |
| CodexEnvironmentPolicy.cs | 50 | 18 | 26 | 0 | 0 | 6 |
| CodexExecOptions.cs | 68 | 51 | 3 | 0 | 0 | 14 |
| CodexJsonlEvent.cs | 77 | 48 | 5 | 0 | 23 | 1 |
| CodexProcess.cs | 145 | 83 | 23 | 4 | 7 | 28 |
| ExecutableAdmission.cs | 127 | 49 | 15 | 0 | 42 | 21 |
| WorkspaceAdmission.cs | 109 | 36 | 17 | 0 | 41 | 15 |
| WorkspaceIdentity.cs | 44 | 12 | 14 | 0 | 13 | 5 |
| WorkspacePathResolution.cs | 131 | 57 | 29 | 2 | 16 | 27 |

`CodexSandboxMode.cs` and `CodexTerminationReport.cs` carry no mutants (enums /
records with no mutated statements).

## 4. Survivor identity inventory

All 233 survivors were extracted with stable identity
(`source file | line | mutatorName | replacement`) into
`survivors/codex-survivor-identities.txt`. Ids from the raw report are retained
inside each identity record so lineage is preserved.

## 5. Boolean-survivor breakdown

| Category | Count |
|----------|-------|
| Boolean survivors total | 42 |
| `ConfigureAwait(false)` → `true` (library-convention E1) | **23** |
| Other boolean survivors | 19 |

Of the 19, 12 sit on `retryable: false` failure-classification sites and 7 sit on
guard return values.

## 6. Platform-conditional discovery

`CodexEnvironmentPolicy` selects `WindowsRequired` or `LinuxRequired` at runtime
by `OperatingSystem.IsWindows()`. On the Linux qualification runner only
`LinuxRequired` is read.

| Population | Count | Reachable on Linux? |
|-----------|-------|---------------------|
| String mutants on `WindowsRequired` literals | **14** | **No** — the array is never read on Linux |
| String mutants on `LinuxRequired` literals | **7** | Yes (see D-CBQ10) |

This distinction is recorded now because it materially affects both
classification and any cross-platform claim.

## 7. Statement on regeneration

No predecessor artifact was regenerated to obtain this verification. The raw
reports are the admitted predecessor evidence; the re-derivation is a
recomputation from them.
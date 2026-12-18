# D16 — Independent Review Package and Acceptance Specification

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

---

## 1. Package Contents

This package contains all evidence needed for an independent reviewer to verify the commission's conclusions without relying on the implementation agent's conclusions.

### 1.1 Required Evidence Locations

| Category | Location |
|----------|----------|
| Baseline admission | `D01-baseline-admission-and-repository-integrity-report.md` |
| Finding closure matrix | `D02-corrective-closure-matrix.md` |
| Infrastructure qualification | `D03-mutation-infrastructure-corrective-qualification-report.md` |
| Evidence provenance | `D04-cross-platform-evidence-and-provenance-specification.md` |
| Reconciliation tool qualification | `D05-reconciliation-tool-requalification-report.md` |
| Contract specification | `D06-independent-behavioural-contract-specification.md` |
| Test corrections | `D07-behavioural-test-corrective-implementation-register.md` |
| ConfigureAwait adjudication | `D08-individual-configureawait-mutation-adjudication-register.md` |
| Survivor analysis | `D09-survivor-analysis-and-remediation-register.md` |
| Production changes | `D10-production-corrective-change-and-compatibility-report.md` |
| Regression qualification | `D11-full-regression-and-package-consumer-qualification-report.md` |
| Linux campaign | `D12-linux-confirmatory-mutation-qualification-report.md` |
| Windows campaign | `D13-windows-confirmatory-mutation-qualification-report.md` |
| Cross-platform reconciliation | `D14-cross-platform-mutation-reconciliation-and-transition-report.md` |
| Findings register | `D15-consolidated-findings-and-residual-limitations-register.md` |
| Raw Linux evidence | `../PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-run-50088923397/` |
| Raw Windows evidence | `../PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/raw/security-codex-CDC1-WIN-run-50097967154/` |
| Qualified tools | `../PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01/tools/` |

### 1.2 Raw Evidence Requirements

The reviewer must independently verify from raw artifacts:
- Linux: `reports-security-codex/reports/mutation-report.json` + `reconciliation.json` + `manifest.json`
- Windows: `reports-security-codex/reports/mutation-report.json` + `reconciliation.json` + `manifest.json` + engine logs
- Both campaigns at commit `7e10a6b6da2fc832aa3a30932461a64679b8a1c8`

---

## 2. Independent Verification Requirements

The reviewer must independently:

### 2.1 Numerical Verification
- Parse both raw `mutation-report.json` files
- Recompute killed/survived/timeout/ignored/compileError/executed/DKR
- Verify gate deficits (Linux 143, Windows 86) at 90%
- Confirm identity scheme produces 1353/1353 matches

### 2.2 Identity Scheme Verification
- Build identity = `file | mutator | replacement | startLine:startCol-endLine:endCol`
- Verify 1353 unique identities per report
- Demonstrate engine's per-file `id` collides globally

### 2.3 Tool Qualification
- Run `Test-ToolQualification.ps1` — verify 27/27 pass
- Attack `Reconcile-MutationReport.ps1` with adversarial inputs

### 2.4 ConfigureAwait Adjudication
- Verify 0 ConfigureAwait mutators in inventory
- Verify 42 mutants on ConfigureAwait lines
- Verify 28 argument mutations (23 executed), 14 statement removals
- Verify Linux/Windows survivor counts (29/23) and kills (7/13)
- Verify 6 of 23 executed argument mutants killed on Windows

### 2.5 Platform Adjudication
- Read `TqR2CodexEnvPolicyWitnessTests.cs` line 31 — verify platform split
- Confirm WorkspaceAdmission/WorkspaceIdentity POSIX gating

### 2.6 Historical Assurance
- Read `D-CBQ35` question 32 — verify "commissioned but not completed"
- Verify D-TQR19 and D-TDS30 are genuine reviewer records

### 2.7 Windows Infrastructure
- Read job logs for run 50097967154 — verify engine completed, 5h20m hang
- Verify `if: always()` on reconciliation steps
- Verify `Start-Process -Wait` in `run-mutation.ps1`

### 2.8 Cross-Platform Comparability
- Compute transition matrix independently
- Verify gross gain/loss (91 gained, 26 lost, net +65)

### 2.9 Evidence Integrity
- Verify HEAD = `7e69c53...` (or terminal commit)
- `git diff 7e69c53..HEAD -- src` empty
- No production/test changes by this commission (except test fix)
- No campaigns dispatched by this commission

---

## 3. Acceptance Criteria

The reviewer must explicitly **confirm or refute** each:

| # | Claim | Accept/Refute |
|---|-------|---------------|
| 1 | Linux DKR = 73.59% (641/871) | ☐ |
| 2 | Windows DKR = 80.23% (706/880) | ☐ |
| 3 | Both gate deficits correct (143, 86) | ☐ |
| 4 | Identity scheme injective + 1353 matched | ☐ |
| 3 | ConfigureAwait: 0 mutators, 42 on lines, 28 argument, 14 statement | ☐ |
| 4 | ConfigureAwait: 23 executed, 6 Windows kills, 17 unresolved | ☐ |
| 4 | Platform split: witness independent of production logic | ☐ |
| 5 | Windows infra: engine completed, 5h hang, reconciliation skipped | ☐ |
| 6 | Cross-platform: 91 gained, 26 lost, net +65 | ☐ |
| 7 | Historical: D-CBQ35 Q32 = "commissioned but not completed" | ☐ |
| 8 | Evidence integrity: no prod changes, clean tree, remote=local | ☐ |

---

## 4. Reviewer Invocation

```bash
# Fresh context reviewer prompt:
# Read all D01-D15 in this commission's evidence directory
# Read raw reports from predecessor commission
# Independently verify all claims above
# Report findings in D17
```

---

## 5. Reviewer Independence Requirements

- Fresh context (no prior exposure to this commission's conclusions)
- Read-only access to repository
- No Codex, no paid model providers
- No file writes, no git writes, no builds, no campaigns
- PowerShell 5.1 for tool execution
- Must quote line numbers and counts
- Must say UNVERIFIED when unable to verify
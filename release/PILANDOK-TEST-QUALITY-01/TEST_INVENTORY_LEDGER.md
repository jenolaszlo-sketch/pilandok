# TEST_INVENTORY_LEDGER.md - PILANDOK-TEST-QUALITY-01

**Required by:** workstation test-quality policy (ANDIRIT-MCP-PROD-01-R1) · **Date:** 2026-12-13 (UTC) · **Commission record:** D-TQ16 (full ledger), D-TQ12 (survivors), D-TQ14 (witnesses/controls)

| Project | Files | Facts | Theories | InlineData | Frameworks | Components covered | Class |
|---|---:|---:|---:|---:|---|---|---|
| `Pilandok.Execution.Tests` | 34 | 280 | 14 | 44 | net8.0, net10.0 | Execution + Execution.Abstractions | Unit (some integration) |
| `Pilandok.Execution.Codex.Tests` | 6 | 132 | 1 | 2 | net8.0, net10.0 | Execution.Codex | Unit + process integration |
| `Pilandok.Execution.Authorization.Tests` | 5 | 55 | 0 | 0 | net8.0, net10.0 | Execution.Authorization | Unit + contract witnesses |
| `Pilandok.Planning.Tests` | 7 | 55 | 0 | 0 | net10.0 | Planning | Unit + filesystem integration |
| `Pilandok.Planning.AI.Tests` | 6 | 20 | 0 | 0 | net10.0 | Planning.AI | Unit |
| `Pilandok.Planning.Durable.Tests` | 1 | 6 | 0 | 0 | net10.0 | Planning.Durable | Host integration |
| **Total** | **59** | **548** | **15** | **46** | | 7 components | |

Executed per OS cell (CI run 49050895120, both cells green): **1 393 test executions** (Execution executed twice per framework by design; Planning projects are net10.0-only). Two cells -> 2 786 executions.

## New in this commission

| Artifact | Tests | Purpose |
|---|---:|---|
| `TqContractWitnessTests.cs` | 14 | Fail-closed behaviour, reason propagation, bounded inputs, defaults |
| `TqRemediationWitnessTests.cs` | 12 | Case-sensitive action mapping, reason tokens, diagnostics, canonicalization |
| `mutation/Invoke-NegativeControls.ps1` | 14 controls | Prove each witness can fail; Tier-1 CI job |
| `mutation/Verify-MutationResults.ps1` | - | Independent reconciliation of native reports; Tier-1 W1-W4 witnesses |
| `mutation/stryker.*.json` (7 + smoke) | - | Per-component mutation populations |

## Known structural asymmetries (recorded, not hidden)

1. `Pilandok.Execution.Abstractions` has no dedicated test project; it is covered by `Pilandok.Execution.Tests`.
2. `Pilandok.Planning*` tests target `net10.0` only, so those components are exercised on two OSes but one framework.
3. Coverage vs mutation gap: high line coverage in Planning coexists with 29-44 % DKR - the gate that would have caught this did not exist before this commission (D-TQ22/D-TQ27).

# D-CDC11 â€” Cross-Platform Mutation Reconciliation

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Platform inventory mapping (established)

The mutation inventory is **identical** across platforms: `mutate: **/*.cs` with
no platform filter, so both platforms generate the same mutant set for the same
source revision. What differs is **reachability**, not inventory:

| Class | Linux | Windows |
|-------|-------|---------|
| `WindowsRequired` literal mutants (14) | **unreachable** â€” `Build` selects `LinuxRequired` | reachable |
| `LinuxRequired` literal mutants (7) | reachable in principle | unreachable (symmetric) |
| Platform-conditional file predicates | evaluated per `OperatingSystem` | evaluated per `OperatingSystem` |

## 2. What must be distinguished

| Category | Status |
|----------|--------|
| Mutants present on both platforms | all of them (identical inventory) |
| Mutants reachable on only one platform | 14 + 7 by construction |
| Platform-specific compilation differences | **none observed** â€” 243 compileError identical across Linux campaigns |
| Actual behavioural differences | **not established** â€” no paired Windows/Linux run yet |
| Measurement instability | 6-mutant timeout swing observed *within* Linux (D-CDC05 Â§4) |

## 3. Aggregation rule

The existing policy defines **no cross-platform aggregation rule**. This
commission therefore:

- does **not** invent one;
- reports platform results **independently**;
- records the ambiguity for owner resolution (D-CDC09 A-2).

## 4. Status

**Incomplete.** The Linux reconciliation is complete and strict-verified
(`unknown=0`, `missing=0`). The Windows reconciliation is pending run
`50097967154`.

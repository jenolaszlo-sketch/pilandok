# D-CDC13 â€” Corrective Batch Implementation and Attribution Register

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Batch 2 â€” protocol accounting (contracts C-05, C-14)

| Item | Value |
|------|-------|
| Commit | `63111d0ff3cc3a56e1f4a571307dcaf5f21699f0` |
| File | `tests/Pilandok.Execution.Codex.Tests/TqRCdcCounterWitnessTests.cs` |
| Tests added | 4 |
| Test population | 280 â†’ 284 |
| Production change | **none** |

### Witnesses

| Test | Contract pinned | Expected value derived from |
|------|-----------------|----------------------------|
| `TQR_CDC01` | malformed line â†’ `Failed` state, offending line visible in the transcript tail | the classification contract (a protocol failure cannot yield success) |
| `TQR_CDC02` | `codex.protocol-malformed`, Kind `Remote`, `Retryable == false` | the failure-type contract |
| `TQR_CDC03` | unknown event type â†’ `Succeeded`, `UnknownEvents == 1`, `EventsObserved == 3` | the counting contract |
| `TQR_CDC04` | first failure wins over a later `turn.completed` | the terminal-outcome contract |

### Kill verification (defect injection, hash-verified restore)

The malformed-line branch in `CodexExecAdapter.Pump` was replaced with a no-op
(`case CodexJsonlEvent.Malformed: break;`).

| | Result |
|---|---|
| With the defect | **3 of 4 witnesses FAILED** |
| Restored | SHA-256 verified identical |

Three of the four witnesses detect the silenced contract. The fourth
(`TQR_CDC03`) is a tolerance witness for the *opposite* case and correctly
stays green.

### Why batch 2 exists

Phase D rehearsal established that removing `tracked.MalformedLines++` from the
drain loop left the entire suite green: a real observable contract with no
witness. Batch 2 closes it.

## 2. Attribution discipline

Every batch records, separately:

| Category | Treatment |
|----------|-----------|
| Behavioural kills | counted as test effectiveness |
| Timeout reclassification | **excluded from** effectiveness claims (D-CDC05 Â§4) |
| Population changes | attributed to the mutation inventory, not to tests |
| Infrastructure failures | recorded as losses, never as results |

## 3. Batches not yet executed

| Batch | Target | State |
|-------|--------|-------|
| 3 | Guard/predicate and comparison boundaries (K-7 34, K-10 10) | planned |
| 4 | Retryability residue and failure classification | planned |
| 5 | Platform-specific behaviour (Windows reachability) | **blocked on Phase E** |
| 6 | Statement side effects (K-6 load-bearing remainder, 35) | planned â€” **triage first per D-CDC12 Â§5** |

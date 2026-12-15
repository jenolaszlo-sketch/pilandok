# D-TQR25 — Evidence Commit Log

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Branch: `commission/pilandok-test-quality-remediation-01`
Range: `commission/pilandok-test-quality-01..HEAD` (every commit pushed and
`git ls-remote`-verified at the time it was made).

## Test batches (production-adjacent evidence)

| Commit | Content |
|--------|---------|
| 2a2e6c7 | Codex batch 3: 18 containment/canonicalization witnesses |
| 0182141 | batch-3 fix + Planning.Durable 13 witnesses |
| 9867b1e | Codex batch 4: 21 adapter run-loop witnesses |
| 7fe67ba | Durable batch 2 (15 witnesses) + R1-durable evidence |
| ed55165 | Codex batch 5: 19 process/env witnesses |
| d87c86c | Planning.AI batch 1: 24 witnesses |
| 3542110 | batch-5 fix: REAL02 accepts an empty line set on Linux |
| ae83068 | round R1 mirror + D-TQR10 rounds log + D-TQR11 population reconciliation |
| 666bde3 | Planning batch 1: 22 witnesses |
| 972f676 | Planning.AI batch 2: 20 witnesses |
| b0e29d2 | Codex batch 6: 6 env-policy witnesses |
| 8e35ee0 | Planning batch 4: 27 loop/policy witnesses (+ R5 codex, planning R1 evidence) |
| f58ba70 | Planning batch 5: 14 witnesses |
| 6865ae1 | Planning batch 3: 25 witnesses |
| 7f0be32 | Planning batch 2: 38 witnesses |
| 641213a | AI batch 3: 13 witnesses |
| 9da24f3 | Durable batch 3: 8 witnesses |
| e45567e | Planning batch 6: 6 loop witnesses |
| ee48173 | AI batch 4: 7 stage-plan-proposer witnesses |
| c0800f6 | Codex batch 7: 5 I/O-accounting witnesses |
| 362720a | Planning batch 7: 21 witnesses |
| c9626b8 | AI batch 5: 32 witnesses |
| a275f2b | Planning batch 8: 13 loop witnesses |
| 7bed06d | Durable batch 4: 6 witnesses |
| 2a2651c | Planning batch 9: 6 loop witnesses |
| f8c2aff | AI batch 6: 36 witnesses |
| 9f2f094 | Codex batch 8: 7 witnesses |

## Evidence and governance commits

| Commit | Content |
|--------|---------|
| 8e6163d | D-TQR01..D-TQR04 (predecessor admission, windows reconciliation, baseline, remediation plan) |
| d5360ee / b51dd5f / 3c57d24 / 6b4fcbf / ba6a6e2 / 3a8f920 / 1623908 | round evidence: D-TQR10 rounds-log updates and survivor registers for every reconciled round |
| 934115c | negative-control harness (NC-R01..NC-R07) + report |
| 5b01fb0 | D-TQR16 ApiCompat 14/14 |
| 985361f | D-TQR17 consumer smoke + D-TQR18 governance |
| a034ba7 | D-TQR05..D-TQR09 (production-fix register, test inventory, negative-control report, flake register, equivalence classes) |

## Campaign dispatch record

See D-TQR10 for the run-id table. Every campaign was owner-dispatched
(`workflow_dispatch`) on the commission branch; the `smoke`, `witnesses`, and
`negative-controls` jobs additionally run on every qualifying push.
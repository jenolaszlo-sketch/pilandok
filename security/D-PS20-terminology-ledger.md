# D-PS20 — QH-07/QH-08 terminology and stale-doc change ledger (Phase H)

## Terminology (binding for future documents)

| Term | Meaning |
| --- | --- |
| QH-02 | Filesystem execution boundary of the Codex adapter (workspace/root containment + identity). Remediated by `b676878`; see D-PS05–D-PS12 |
| QH-07 | Durability of the plan-execution journal and crash-window semantics (D-PA14, amended by D-PS19) |
| QH-08 | Host handoff: what a host must provide for a production runtime (approved-root policy, profile S1, env/argv hygiene — the F-register items) |

## Stale-doc change ledger (amendments to the ARCHITECTURE-01 tree)

| Doc | Staleness after SECURITY-01 | Amendment |
| --- | --- | --- |
| D-PA06 execution semantics | describes launch validation as re-resolving stored paths | superseded by D-PS05/D-PS12: original-input re-resolution + identity + classification |
| D-PA12 QH-02 skip recovery | lists skips as open architectural gaps | superseded by D-PS17: all six sites adjudicated, none unconditional |
| D-PA13 QH-02 experiments | X4/X6 record the vulnerability as current | read with D-PS03: on `b676878` both are refused (hypotheses falsified) |
| D-PA14 QH-07/08 assessment | durability audit still valid | amended by D-PS19 (explicit no-exactly-once, ordering contract B2) |
| D-PA16 package/API convergence | API surface changed additively | amended by D-PS13: one additive member, package validation green |
| D-PA21 limitations | did not list execution-boundary residuals | extended by D-PS07 (residual TOCTOU, unsupported hosts fail closed, FAT/exFAT identity caveat) |

The D-PA documents themselves are **not edited** (history preservation); the
amendments above are the authoritative delta, to be folded in by the owner at
promotion time.

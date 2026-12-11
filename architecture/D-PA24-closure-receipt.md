# D-PA24 — Closure receipt

## Branch state

| Item | Value |
| --- | --- |
| Repository | `D:\temp\pilandok-g5\pilandok` (clone of canonical) |
| Branch | `commission/pilandok-architecture-01` |
| Base | `0303e55` on `main` |
| Canonical main | unmodified, remote unchanged |
| Tags | 8, unchanged; no new tag |
| Publication | suppressed; `publish.yml.disabled` untouched |

## Delivered

- `architecture/D-PA01` … `D-PA24` (this tree).
- `experiments/architecture-01/Pilandok.Architecture.Feasibility` — 21/21.
- `experiments/architecture-01/evidence/latest` — generated results + stores.
- `experiments/qh02/Pilandok.Architecture.Qh02` — 7/7 experiments.
- No change under `src/`, `components/`, `tests/` or the solution file.

## Verification summary

| Gate | Result |
| --- | --- |
| Windows release build | pass, 0 warnings |
| Windows test suite | 1,185 pass / 6 skip / 0 fail (1,191 executions) |
| Package build | 7 packages + 7 symbol packages |
| API compatibility | unchanged; analyzers + package validation on |
| Feasibility slice | 21/21 |
| QH-02 experiments | 7/7 |
| Ubuntu | **not executed** (unverified) |
| Publication | none |

## Findings that require owner attention

1. **QH-02 is open, not LOW.** Refusal mapping is broken (`UnauthorizedAccessException`
   vs `ArgumentException`); alias-swap detection is unimplemented; root
   substitution passes path-string containment. Stage 1 work.
2. **Approval is checkpoint-scoped, not a global gate.** Any document claiming
   otherwise must be corrected.
3. **Qingniao is not durable.** A durable sink is mandatory for any restart claim.
4. **Guihua planning-loop defects** (Finish ordering, capability not enforced,
   staleness not applied) are real and independent of this architecture.
5. **Count reconciliation**: the earlier "1,119 / 4 skipped" is a different
   counting rule and a Linux skip set, not a contradiction.

## Conditions of acceptance

Acceptance of this architecture is conditional on:

- Stage 1 (QH-02) landing before the contracts freeze;
- the durable sink contract expressing handle-before-observe;
- correction of the stale documents listed in D-PA05;
- an executed Ubuntu run recorded before a production claim;
- an independent security review before the playground stage.

## Owner decision requested

Choose one:

- **A. Accept as architecture baseline** and authorise Stage 1 (QH-02).
- **B. Accept with amendments** (state them; the tree is additive).
- **C. Reject the contract-only integration** and require a different
  alternative from D-PA09; that reopens D-PA01.

Nothing is merged to `main` and nothing is published; rejecting this branch
leaves canonical state untouched.

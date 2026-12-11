# PILANDOK-SECURITY-01 — evidence tree

Status: security commission evidence, not a release. Branch
`commission/pilandok-security-01`. Canonical `main` is unmodified
(`0303e55` locally and remotely). Nothing is published; `publish.yml.disabled`
stays disabled; no tags are created or moved.

This tree answers one question: **does the QH-02 filesystem execution boundary
of the Codex adapter actually refuse substituted workspaces before spawning,
and can that be proven adversarially, on both target platforms, without
touching canonical main or publishing anything?** The recorded answer is in
D-PS24.

## Documents

| Id | Document | Purpose |
| --- | --- | --- |
| D-PS01 | [charter](D-PS01-charter.md) | Scope, owner disposition, constraints, phase map |
| D-PS02 | [evidence admission and preservation](D-PS02-evidence-admission.md) | Verified baseline, remote state, confidentiality scan, environment limits |
| D-PS03 | [QH-02 reproduction](D-PS03-qh02-reproduction.md) | X1–X7 against baseline and candidate |
| D-PS04 | [substitution classes](D-PS04-substitution-classes.md) | Five classes, negative control on both platforms |
| D-PS05 | [execution security contract](D-PS05-security-contract.md) | Normative contract for the filesystem execution boundary |
| D-PS06 | [threat model](D-PS06-threat-model.md) | Assets, adversaries, attack classes |
| D-PS07 | [supported profiles](D-PS07-supported-profiles.md) | Profile S1, residual TOCTOU, Linux mode rule |
| D-PS08 | [alternatives](D-PS08-alternatives.md) | Alternatives A–E, evaluation, selection per platform |
| D-PS09 | [remediation design](D-PS09-remediation-design.md) | What changed in production source and why |
| D-PS10 | [refusal mapping](D-PS10-refusal-mapping.md) | Exception-to-failure-code classification |
| D-PS11 | [identity and platform guarantees](D-PS11-identity-guarantees.md) | What Windows and Linux actually provide |
| D-PS12 | [launch boundary wiring](D-PS12-launch-boundary.md) | Adapter spawn path after remediation |
| D-PS13 | [compatibility](D-PS13-compatibility.md) | Public API, package, net8.0 consumer |
| D-PS14 | [adjacent findings](D-PS14-adjacent-findings.md) | Phase F register, implemented vs deferred |
| D-PS15 | [adversarial programme design](D-PS15-adversarial-design.md) | SEC-01…SEC-20 mapping |
| D-PS16 | [adversarial results](D-PS16-adversarial-results.md) | Executed results and negative controls |
| D-PS17 | [skip adjudication](D-PS17-skip-adjudication.md) | Historical skips restored/corrected, none unconditional |
| D-PS18 | [architecture amendment: security boundary](D-PS18-amendment-boundary.md) | Amends D-PA06/D-PA10 |
| D-PS19 | [architecture amendment: durable ordering](D-PS19-amendment-ordering.md) | Amends D-PA11/D-PA14, no exactly-once |
| D-PS20 | [terminology and stale-doc ledger](D-PS20-terminology-ledger.md) | QH-07/QH-08 terms, D-PA amendments |
| D-PS21 | [cross-platform feasibility](D-PS21-cross-platform.md) | Windows, WSL2 Ubuntu, hosted CI matrix |
| D-PS22 | [regression, package, consumer](D-PS22-regression-package.md) | Full numbers, coverage, pack hashes |
| D-PS23 | [independent security challenge](D-PS23-security-challenge.md) | Self-review findings and dispositions |
| D-PS24 | [preservation and terminal disposition](D-PS24-terminal-disposition.md) | Recovery, gates G0–G11, one disposition |

## Executable evidence

- `experiments/security-01/Pilandok.Security.NegativeControl` — identical
  harness compiled against the rejected baseline (`git archive eb04cd9`) and
  the candidate; emits JSONL per scenario.
- `experiments/security-01/run-negative-control.ps1` — builds both and diffs.
- `experiments/qh02/Pilandok.Architecture.Qh02` — X1–X7 (from ARCHITECTURE-01).
- `tests/Penghou.Qingniao.Codex.Tests/CodexWorkspaceSecurityTests.cs` —
  SEC-01…SEC-20 against the production adapter path.

None of the experiment projects are part of `Pilandok.slnx`; the canonical
build and test surface is unchanged apart from the remediated source and the
restored/adversarial tests. Machine-readable logs and hashes are mirrored
outside the repository under the commission workspace (`D:\temp\pilandok-sec01\logs`)
and indexed in D-PS02/D-PS22.

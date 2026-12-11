# D-PS01 — Charter and scope

## Objective

Execute PILANDOK-SECURITY-01: a bounded, production-source remediation of the
QH-02 filesystem execution boundary of `Penghou.Qingniao.Codex`, with
executable adversarial qualification, architecture amendments, cross-platform
feasibility, and remote preservation of the candidate — ending at owner
review with one terminal disposition (A/B/C). Canonical `main` is never
modified; nothing is published, tagged, merged, or enabled.

## Owner disposition (normalized)

The owner's predecessor verdict `ACCEPT WITH CONDITIONS` is normalized to
**Disposition B**: the architecture direction is accepted with amendments and
**Stage 1 security remediation is authorized**. Contract freeze, production
runtime, canonical promotion, publication, and deployment remain withheld.
The predecessor's incomplete Ubuntu qualification is not treated as an
accepted gate; Ubuntu qualification is re-executed here (D-PS21).

## Accepted inputs (all verified against the repository, not prose)

- Canonical repository: `https://github.com/jenolaszlo-sketch/pilandok` (public).
- Canonical baseline: `main` = `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b`
  (local and remote agree).
- Admitted architecture candidate: `commission/pilandok-architecture-01` =
  `eb04cd90f288122130812de84cb14388574ddf0b`, tree
  `17281e64a6f0080b64f141c5bc4a0b349e7f2f09`, parent `0303e55`, clean tree,
  zero changes under `src/`, `components/`, `tests/`; 8 tags unchanged; only
  `ci.yml` active, `publish.yml.disabled` disabled.
- Security branch: `commission/pilandok-security-01`, created at `eb04cd9`.
- Mamag/Zhinu source clone: read-only, never modified, no dependency added.

## Non-negotiable constraints

1. Apache-2.0 license, history, tags, commits, and evidence are preserved; no
   force-push, no history rewrite, no release tags, no merge to `main`.
2. No package publication, no feed push, no workflow enablement, no visibility
   change; `publish.yml.disabled` stays disabled.
3. No mandatory Mamag dependency; no unrelated runtime features.
4. No weakening of authorization/approval; no real agent workloads; no
   credentials or private workstation data exposed; no adversarial
   experiments against real workstation files; no untrusted binaries outside
   the controlled disposable environment.
5. No claim of filesystem isolation from path validation alone; no claim of
   race-freedom without OS guarantees; historical security tests are never
   removed for convenience.
6. Disposable directories, synthetic fixtures, and deterministic subprocesses
   only. Elevated privileges or infrastructure changes need separate
   authorization and were not requested.

## Phases and where they are answered

| Phase | Question | Answer |
| --- | --- | --- |
| A | What is admitted and preserved remotely? | D-PS02 |
| B | Does QH-02 reproduce, and which substitution classes exist? | D-PS03, D-PS04 |
| C | What is the contract, threat model, and supported profile? | D-PS05–D-PS07 |
| D | Which alternative is selected, per platform? | D-PS08 |
| E | What is remediated in production source? | D-PS09–D-PS13 |
| F | What adjacent findings exist, and what is deferred? | D-PS14 |
| G | What does the adversarial programme show? | D-PS15, D-PS16 |
| H | What architecture amendments follow? | D-PS18–D-PS20 |
| I | Is it feasible on Windows and Ubuntu? | D-PS21 |
| J | Do regression, package, and consumer checks pass? | D-PS22 |
| K | What did the independent challenge find? | D-PS23 |
| L | Is the candidate preserved and recoverable, and what is the disposition? | D-PS24 |

## Non-goals

- No production runtime, host binary, or deployment is produced.
- No sandbox, VM, or OS-level isolation is claimed or implemented.
- No fix for the Phase F adjacent findings beyond the one small
  directly-related fix (refusal classification, D-PS10).
- No claim that the residual check→spawn window is closed (D-PS07).

# D-CDC01 â€” Commission Admission and Authority Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Admission

| Property | Verified value |
|----------|----------------|
| Canonical checkout | `D:\temp\pilandk-pub11-c0100` |
| Remote | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Predecessor branch | `commission/pilandok-codex-behavioural-quality-01` |
| Predecessor revision | `4637f4bce6e8e0a7cca24f5244d054536279e282` â€” local **and** remote match |
| Earlier baseline | `8c3859ec127f473212bf1c0766bd0d68d470dd58` â€” matches |
| `main` | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` â€” matches |
| Tag `v0.1.0-preview.7` | `74274c92` (deref `716ddd39`) â€” matches |
| Successor branch | `commission/pilandok-codex-determinism-and-behavioural-closure-01`, created from `4637f4b` |
| Worktrees | 1 (the canonical checkout) |
| Working tree | clean at branch creation |

Every registered baseline figure was verified against repository and hosted
evidence before being relied upon.

## 2. Governing metric

`DKR = killed / (killed + survived)`. Timeout, compile-error, ignored and
unknown outcomes are **excluded from the denominator and remain visible**.

Distinguished explicitly:

| Concept | Meaning |
|---------|---------|
| Raw mutation score | the engine's reported score including timeouts as kills |
| **Governing DKR** | `K/(K+S)` â€” used for every gate verdict |
| Timeout outcomes | timing classification; **not** a behavioural improvement |
| Platform reachability | mutants a platform cannot execute are not killed by it |
| Unknown / missing | reconciliation failures; block any claim |

## 3. Numerical reconciliation of inherited figures

The predecessor's reported `646/876 = 73.74 %` was re-derived independently
from its mirrored raw report before use: **K=646, S=230, TO=25, CE=243, IG=209,
executed=876, DKR=73.74 %** â€” reproduces exactly.

Its `233` baseline-survivor figure, taken from the earlier `87`1-mutant
population, was reconciled against the successor `876`-mutant inventory as a
population difference, not a contradiction.

## 4. Authority accepted

Owner authorizations: continuation of Codex behavioural remediation;
determinism defect correction; Windows mutation qualification and
cross-platform reconciliation; baseline provenance refresh preserving history;
bounded production corrections on demonstrated defects; full-component
regression; independent review and bounded corrective closure; branch push.

Prohibitions confirmed in force: no gate/tier/redefinition change; no contract
removal or weakening; no Durable remediation; no main integration; no
publication or tagging; no unilateral resolution of material contract
ambiguities.

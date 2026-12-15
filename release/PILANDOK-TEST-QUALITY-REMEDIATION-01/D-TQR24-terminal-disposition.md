# D-TQR24 — Terminal Disposition

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
**Exactly one terminal disposition is assigned: C**

## 1. Scale used (restated from the house convention)

- **A** — all commissioned objectives met, evidence complete, nothing open.
- **B** — objectives met for the critical scope with residual debt explicitly
  registered and accepted.
- **C** — objectives **partially** met: the measurement, governance and
  preservation axes are complete and sound, the quality thresholds are not,
  and a concrete, specified remediation path exists. No regression against
  the published baseline.
- **D** — evidence invalid, or a regression against the published baseline,
  or objectives failed without a path.

## 2. Sub-dispositions (one per axis)

| Axis | Sub-disposition | Basis |
|-------|-----------------|-------|
| Predecessor admission | **A** | sealed predecessor admitted and independently verified (D-TQR01); outstanding Windows campaign reconciled (D-TQR02) |
| Native execution | **A** | 9 reconciled rounds across 7 components, all `-Strict` exit 0, 0 unknown, 0 missing, manifests commit-bound (D-TQR10) |
| Behavioural effectiveness | **C** | Planning 44.18 → 85.41 % (gate met), Planning.AI 38.77 → 83.61 % (gate met), Planning.Durable 29.85 → 57.46 % (gate NOT met, provable test-only ceiling), Codex 58.59 → 79.68 % (Critical gate NOT met); 5 of 7 components pass |
| Implementation correctness | **B** | one production fix with a failing-first witness (TQR_ADM12) and one CI fix; zero contract regressions; one tautological assertion found and replaced (D-TQR19 F-8) |
| Cross-platform | **B** | ubuntu full cell captured (7 components, dual-TFM gate green); Windows full-mutation cell blocked by the predecessor `TQR_PHYS04` witness on the hosted runner (environment-specific symlink resolution; passes on the developer host); ApiCompat 14/14; consumer smoke green (D-TQR15/D-TQR16/D-TQR17) |
| Contract preservation | **A** | 14/14 API files identical to `v0.1.0-preview.7`; main, tag and publish workflow untouched; nothing published or merged |
| Continuous governance | **A** | W1-W5 verifier witnesses, NC-01..NC-14 predecessor controls plus NC-R01..NC-R07 commission controls on every push, campaign baseline-regression gate (D-TQR18) |
| Operational closure | **A** | registration respected, no worktrees/clones, no destructive git ops, evidence mirrored + manifest-extended + recompute-verified, ls-remote checkpoints, closure receipt |

## 3. Terminal disposition: **C**

Rationale: the commission's own quality objective (7/7 components at tier
gates) is met for **5 of 7**; Execution.Codex remains below its Critical gate
and Planning.Durable below its Medium gate with a provably unreachable
test-only ceiling. Everything else — measurement integrity, reconciliation,
negative-control and verifier governance, cross-platform gates, contract
preservation, packaging, operational closure — is complete and verified.
There is no regression against the published release (identical API, all
suites green, nothing published or merged), and the remediation path is
specified to the test level (D-TQR13 killable remnant; D-TQR26 open items
O-1/O-2). Assigning B would misrepresent the unmet thresholds as accepted
debt; assigning A would be false; D does not apply because the evidence is
valid and there is no regression.

**What C authorises:** the candidate branch remains the evidence and
governance carrier; `main` remains canonical; published `0.1.0-preview.7`
remains the public contract; a successor commission may start from the
D-TQR13 killable remnant and the D-TQR26 open items without re-deriving
anything.

**What C does not authorise:** publication, release creation, workflow
activation, merge to main, or any claim that the mutation thresholds are met.

**Stop at owner review.**
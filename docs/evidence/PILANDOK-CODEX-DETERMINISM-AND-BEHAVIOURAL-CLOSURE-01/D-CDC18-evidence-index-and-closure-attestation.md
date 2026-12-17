# D-CDC18 — Evidence Index and Closure Attestation

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Evidence index

| Deliverable | Title | State |
|-------------|-------|-------|
| D-CDC01 | Commission admission and authority | complete (see erratum E-1) |
| D-CDC02 | Repository, provenance and toolchain reconstruction | complete |
| D-CDC03 | Determinism defect root cause | complete |
| D-CDC04 | Determinism remediation and witness | complete |
| D-CDC05 | Refreshed mutation baseline (CDC1) | complete, RECONCILE-OK |
| D-CDC06 | Behavioural contract matrix | complete |
| D-CDC07 | K-6 / K-11 observability investigation | complete (K-11 partially resolved) |
| D-CDC08 | Exhaustive survivor classification register | complete (re-triqued, register of record is the predecessor's) |
| D-CDC09 | Owner-controlled ambiguity register | complete, **both open** |
| D-CDC10 | Windows mutation qualification | **outcome pending run 50097967154** |
| D-CDC11 | Cross-platform mutation reconciliation | **incomplete** |
| D-CDC12 | Gate feasibility and remediation plan | complete |
| D-CDC13 | Corrective batch implementation register | complete for batch 2 (see erratum E-2) |
| D-CDC14 | Full-component regression qualification | ordinary-test complete; **mutation regression not performed** |
| D-CDC15 | Public API and compatibility | complete |
| D-CDC16 | Independent reviewer handoff package | complete |
| D-CDC17 | Independent review findings | **NOT PERFORMED — assurance withheld** |
| D-CDC18 | Evidence index and closure attestation | this document |
| D-CDC19 | Residual risk and limitation register | complete |
| D-CDC20 | Terminal commission report | complete |
| — | `terminal-qualification.json` | machine-readable terminal record |

Raw evidence: `raw/security-codex-CDC1-run-50088923397/` (strict-verified:
`unknown=0`, `missing=0`).

## 2. Reconstructed-title disclosure

The commissioning prompt's authoritative deliverable list was **not recoverable
in this session's working context**. The titles for D-CDC01–D-CDC05, D-CDC07,
D-CDC08, D-CDC09, D-CDC10, D-CDC11, D-CDC12 and D-CDC20 follow the companion
documents already written earlier in this commission. The titles for
**D-CDC06, D-CDC15, D-CDC17 and D-CDC18 are reconstructed** from the
commission's subject matter and from cross-references inside the commission's
own documents. **A reviewer must confirm the numbers and mandated titles against
the commissioning prompt** before relying on this index.

## 3. Closure attestation — what is asserted

- The determinism defect was root-caused and remediated; the remediation is one
  collection attribute; 2/12 full-suite runs failed before and 0/12 after;
  **12 runs, not the mandated 30**.
- The mutation baseline was refreshed with a strict reconciliation:
  **641 / 871 = 73.59 %**, strictly below the 90 % gate by 16.41 pp.
- One corrective batch (batch 2) was implemented, is production-free, and was
  kill-verified: 3 of 4 witnesses detect the silenced contract.
- No production code was changed: `git diff 4637f4b..HEAD -- src` is empty.
- The public surface is unchanged from tag `v0.1.0-preview.7`.
- Preservation checks pass: no merge into `main`, no tag change, no publication,
  one worktree, predecessor `4637f4b` intact, remote equals local for HEAD.

## 4. Closure attestation — what is NOT asserted

- **The Codex 90 % gate is not met** and no path to it is demonstrated.
- **No independent review was performed**; nothing here is independently
  verified.
- **Determinism closure is not statistically established** at 12 runs
  (one-sided 95 % upper bound ≈ 22 %).
- **Windows mutation outcome is pending**; no Windows figure is quoted anywhere
  in this evidence.
- **Cross-platform mutation equivalence is not established**, and no
  cross-platform aggregation rule was invented.
- **The full seven-component mutation regression was not performed**; all
  non-Codex gates are inherited, not freshly established.
- **No gate, tier, definition, threshold or coverage target was changed**, and
  no operator was disabled, no mutant excluded, no assertion weakened and no
  test removed.

## 5. Sign-off state

| Item | State |
|------|-------|
| Owner authorisation | accepted per D-CDC01 §4 |
| Independent review | **outstanding** |
| Owner decisions A-1 / A-2 | **open** |
| Successor commission required | **yes** — D-CDC20 §15 |
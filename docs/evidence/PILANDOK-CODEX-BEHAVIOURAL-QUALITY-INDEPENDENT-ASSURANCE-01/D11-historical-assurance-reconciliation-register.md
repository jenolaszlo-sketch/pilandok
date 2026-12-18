# D11 — Historical Assurance Reconciliation Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. Method

For every commission in the chain, this register separates four things that are
routinely conflated:

| Concept | Meaning |
|---------|---------|
| **Claimed review status** | what the commission's own documents assert |
| **Review deliverables present** | files whose *name* suggests review |
| **Reviewer invocation evidence** | evidence a distinct agent performed the work |
| **Verified review activity** | reproducible statements that could only come from an independent reading |

A document titled "independent review" is assumed to be commission-authored until
invocation evidence proves otherwise.

## 2. Register

| Commission | Claimed status | Review deliverables | Invocation evidence | Verified activity | Actual status |
|------------|----------------|--------------------|--------------------|--------------------|---------------|
| `PILANDOK-TEST-QUALITY-01` | none claimed | — | — | — | **no review** |
| `PILANDOK-TEST-QUALITY-REMEDIATION-01` | **performed** | `D-TQR19-independent-review.md` (4257 B) | **present** — "Reviewer: independent review subagent (read-only; git commands read-only…)" with a declared review frontier `1623908` | **present** — 10 numbered findings F-1..F-10, each with severity and disposition, 3 of them blocking; includes independently discovered document-absence defects (D-TQR06/D-TQR18) | **GENUINE INDEPENDENT REVIEW** |
| `PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01` | **performed** | `D-TDS30-independent-terminal-review.md` (8564 B), `D-TDS34` | **present** — "A fresh-context subagent, with no authorship stake … was launched as the independent terminal reviewer … read-only" | **present** — findings that *refuted the commission's own narrative* (section 3 is literally titled that) | **GENUINE INDEPENDENT REVIEW** |
| `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01` | **commissioned but NOT completed** | none | none | none | **no review — HONESTLY DECLARED** |
| `PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01` | **not performed** | `D-CDC16` (handoff package), `D-CDC17` (findings that state no review ran) | none | none | **no review — HONESTLY DECLARED** |
| **this commission** | pending | `D14` | — | — | see D14 |

## 3. The two earlier commissions that *did* have genuine reviews

The precedent is real and useful: `PILANDOK-TEST-QUALITY-REMEDIATION-01` and
`PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01` both commissioned
fresh-context read-only subagents, and both review records contain findings that
**refuted the commissioning commission's own claims**. That is the signature of a
genuine review, and it is the standard the Codex commissions failed to meet.

Nothing in this register retroactively grants those two commissions' conclusions
any exemption; it establishes the **process precedent** from which the Codex
commissions deviated.

## 4. Correction required — the predecessor's disclosure was mischaracterised

**Finding F-10.** `PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01`'
`errata.md` **E-3** and its `D-CDC01` commit subject state that the predecessor
`PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01` **reported its independent closure review
as complete**, and that this was a "predecessor status error" being corrected.

The predecessor's own terminal report says the opposite, in its own question 32:

> "**32. Did independent review identify material defects?** **Independent review
> was commissioned but not completed.** No closure review has been run on this
> commission's own work. **This is a material assurance gap and is declared, not
> concealed.**"

| Claim made by the CDC commission | Evidence | Verdict |
|----------------------------------|----------|---------|
| The predecessor claimed its review was complete | D-CBQ35 Q32 declares it **not completed** | **CONTRADICTED** |
| The CDC commission "corrected a predecessor status error" | there was no error to correct; the predecessor disclosed the gap itself | **CONTRADICTED** |
| Implication that the successor inherited an *undisclosed* review obligation | the obligation was already disclosed and already open | **CONTRADICTED** |

This is a **material assurance error in the evidence chain**: the CDC commission
manufactured a correction to a disclosure that was already accurate. A subsequent
commission reading E-3 would conclude the Codex chain had concealed an assurance
gap, when in fact it had declared one. The direction of the error is
*unfavourable to the predecessor's honesty*, which is the more damaging kind.

**Required correction:** an explicit erratum superseding errata E-3 and the
D-CDC01 commit subject, without rewriting the original documents.

## 5. What remains true

- Neither Codex commission performed an independent review.
- Both correctly said so in their own terminal reports.
- The Codex 90 % gate therefore rests on **no independent verification at any
  point in the chain**.
- The absence of review is not, by itself, evidence that the measurements are
  wrong — it is evidence that they are unverified.
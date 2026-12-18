# Errata — corrections recorded by this commission

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

Each erratum below is a **correction of a defect in this commission's own
evidence**, appended so the original wording remains visible in git history.
No historical predecessor evidence was edited.

---

## E-1 — D-CDC01 §1: canonical checkout path was wrong

**Original text:** `| Canonical checkout | D:\temp\pilandk-pub11-c0100 |`

**Corrected value:** `D:\temp\pilandok-pub01-clone`

**Correction.** The canonical checkout is the pilandok repository registered in
`D:\workstation-ops\workstation-toolkit\state\governance\repositories.json`
(`id: pilandok`, `approvedRemote: https://github.com/jenolaszlo-sketch/pilandok.git`).
The `-clone` suffix in the directory name is historical: it is the **registered
canonical checkout**, not an unregistered convenience clone. The directory
`D:\temp\pilandk-pub11-c0100` never existed; the name arose from repeated
transcription errors in this commission's helper scripts, which resolved the
repository by enumeration instead.

**Materiality.** The mistake produced no wrong measurement — every campaign,
commit and push used the enumeration-resolved path — but it would have
misdirected an independent reviewer, so it is corrected rather than left.

---

## E-2 — D-CDC13 §1: contract attribution label for batch 2

**Original text:** "protocol-accounting witnesses (contracts C-05, C-14)" and
"**C-14 protocol decoding**".

**Corrected label:** C-14 is **"Thread identity"** per the predecessor's
`behavioural-contract-matrix.json`; C-05 is "Output bounds". The malformed-line
classification witnesses target the adapter's JSONL decode loop, which the
predecessor associated with **C-05, C-09, C-13 and C-14** for statement side
effects, and with C-05 for output accounting.

**Correction.** The substance of the attribution is unchanged: batch 2 pins the
adapter decode loop's malformed-line classification. Only the label was
imprecise. See D-CDC06 §3.

---

## E-3 — D-CDC01 §4: predecessor's independent review was not complete

**Status.** The predecessor `PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01` reported
disposition C at `4637f4b` with its independent closure review described as
complete. No reviewer artifact exists in its evidence directory
(`release/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01/`): there is no findings
register, reviewer note or attestation — only the commission's own terminal
report.

**Correction.** The predecessor's independent closure review is treated as
**outstanding**, and the successor's review obligation is treated as inherited
unmet. Recorded in D-CDC17; the predecessor's files were not edited.

---

## E-4 — terminal-qualification.json: test-count attribution

**Original text:** `"totalTestsAdded": 8`.

**Corrected value:** **4**.

**Correction.** This commission added four witnesses (batch 2). The other four
tests in the 280 → 284 arithmetic belong to the predecessor's batch 1 (three
witnesses) and to the pre-existing 277-test base; `280` was the population at
*this* commission's admission, so this commission's delta is **+4**.
---

## E-5 - the predecessor's E1-libconv-ConfigureAwait class could not be reproduced

**The register's claim:** 23 survivors classified "ConfigureAwait library
convention - not legitimately killable", excluded from the addressable budget.

**What the raw engine reports actually contain:**

| Check | Linux | Windows |
|-------|-------|---------|
| Mutator named ConfigureAwait in the whole inventory | **0** | **0** |
| Distinct mutator types in the inventory | 27 | 27 |
| Mutants located on a line containing a ConfigureAwait call | 42 | 42 |
| ...of those, status Survived | **29** | **23** |
| ...of those, status Killed | **7** | **13** |
| ...of those, status Timeout | 1 | 1 |
| ...of those, status CompileError | 5 | 5 |

**Consequences recorded, not resolved:**

1. The engine never mutates ConfigureAwait. The class is a *source-location*
   classification, not a mutator class.
2. The register's figure of 23 matches the **Windows** survivor count, not the
   Linux one (29). The Linux baseline register therefore does not reproduce from
   the Linux raw report it was derived from.
3. **7 of the 42 are killed on Linux and 13 on Windows.** The claim that these
   mutants are "not legitimately killable" is **empirically refuted**: the
   existing suite already kills some of them on both platforms.
4. This commission did **not** complete per-mutant source analysis to decide
   which of the remaining survivors, if any, are genuinely equivalent. That
   determination is deferred and is now the highest-value open evidence.

**Materiality.** This class was excluded from the predecessor's addressable
budget (196) and from this commission's revision (193). Because the equivalence
claim is unproven and partly refuted, **those budgets are upper bounds in the
wrong direction**: the true addressable set is *larger* than assumed, which is
favourable to the gate - and is therefore exactly the kind of correction that
must not be used to inflate an expected DKR. No expected-kill figure in this
commission relies on it.

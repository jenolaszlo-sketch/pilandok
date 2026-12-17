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
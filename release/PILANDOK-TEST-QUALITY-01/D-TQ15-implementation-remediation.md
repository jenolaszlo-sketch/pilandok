# D-TQ15 — Implementation remediation record (Phase G, G-TQ06)

**Date:** 2026-12-13 (UTC) · **Scope:** production code under `src/` · **Result:** **no production change was required**

## 1. The claim, and how it is verified

The commission was prepared to fix implementation defects the witnesses exposed. None were exposed. That is a claim, so it is checkable:

```
git diff --stat 9a628c9..HEAD -- src
(no output)
```

Across the whole candidate branch (`9a628c9` → the commit carrying this document) there is **no change to any file under `src/`**. The entire delta is tests, mutation infrastructure, evidence, and one CI workflow (`.github/workflows/ci.yml`, which gains `workflow_dispatch` and a toolchain-record step for Phase I). Every witness therefore passes against **unchanged production code** — the assurance gap was real, the implementation was already correct.

This is consistent with the component's design: the authorizer and preflight fail closed at every seam, and the remaining survivors are mechanism-level equivalents (D-TQ12 §4). A commission that reported "fixed 30 implementation defects" here would have been reporting invented work.

## 2. What the first witness run actually found: three test defects

The first execution of `TqRemediationWitnessTests.cs` had three failures. All three were **wrong assumptions in my tests**, and each was corrected against the contract — not by loosening an assertion.

| Test | First-run result | Diagnosis | Correction |
|---|---|---|---|
| `TQ_R3` | `Expected "…start-request-invalid" but found "…start-provider-invalid"` | Two distinct refusals exist: a **fold** refusal (`start-provider-invalid`, when `NormalizePath` returns a different string) and a **throw** refusal (`start-request-invalid`, when the provider cannot be normalized at all, e.g. a trailing `/`). I had assumed both collapsed into one token. | Test now drives the throw path with `"codex/"`; the fold path is already asserted by `HufuProviderStartAuthorizerTests.cs:105`, so the two together cover both refusals without duplication. |
| `TQ_R5` | `Expected Deny but found Permit` for `parentGrantId = "grant with spaces"` | Hufu's `ValidToken` rejects only whitespace-only values, control characters, and over-length input — an interior space is a **valid** token. The derivation command was well formed; the product was right. | Test now uses a control character (`"grant\u0001parent"`), which genuinely fails `ValidToken`, and asserts the malformed-command Deny. |
| `TQ_R10` | message assertion failed on the malformed-attachment fixture | The fixture placed the malformed field where an earlier guard could claim the refusal, so the test did not pin *which* refusal fires. | Fixture rebuilt so exactly one guard can fire (non-base64 in the binding position of an otherwise well-formed value), and the assertion pins the decoded-value diagnostic. |

An improvement was also made to `TQ_A14` during this work: it originally asserted only the exception type; it now asserts the message token too, which is what lets NC-09 show that removing the guard is detected and NC-10 show that changing the wording is detected.

## 3. Witness-shows-failure-then-pass

The requirement is evidence that each witness *can* fail. For a test added to already-correct code the natural sequence ("fails, then passes after fix") cannot occur, so it is demonstrated the other way round, per witness, by the negative-control set (D-TQ14 §3):

- the test **passes** against the production code;
- with one deliberate defect injected, the test **fails** with the intended assertion (not a build error);
- the file is restored and its SHA-256 re-checked.

All 14 controls detected. That is stronger than a single before/after observation, because it repeats the failure demonstration for each behaviour independently.

## 4. Defects found but not fixed

Two S1 weaknesses are recorded and **not remediated** in this commission: Codex `ExecutableAdmission` substitution branches and the Codex child-environment allowlist (D-TQ13 TQ13-01, TQ13-02, with witness specifications W-13-01/W-13-02). They require fake-CLI and environment harnesses that are outside this commission's remediation scope; pretending otherwise — or quietly re-classifying their mutants as equivalent — was rejected. Their mutants remain counted as survivors in D-TQ10 and their thresholds remain unmet in D-TQ19.

## 5. Verdict

G-TQ06 implementation remediation: **no remediation needed for Authorization; the three failures were test-side and are documented with their diagnosis.** Zero production changes across the candidate branch. The result is a genuinely useful one: for the Critical component, the *product* was already fail-closed and the *evidence* was missing.

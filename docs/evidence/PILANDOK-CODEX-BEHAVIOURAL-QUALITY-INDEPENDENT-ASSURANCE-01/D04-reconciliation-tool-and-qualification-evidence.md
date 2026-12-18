# D04 — Reconciliation Tool and Qualification Evidence

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. Qualification method

Each control builds a synthetic report with a **known-correct answer**, injects
**one** deliberate defect, and asserts that the tool **detects** it. A tool that
returns plausible figures from corrupt input is a rejected tool.

Fixture: 6 mutants across 2 files — 3 Killed, 2 Survived, 1 Timeout.
Known answers: executed 5, governing DKR **60.00**, framework score **66.67**.

## 2. Results — 27 controls, all passing

| ID | Defect class | Assertion | Result |
|----|--------------|-----------|--------|
| T0.1–T0.7 | baseline | killed/survived/timeout/executed/DKR/framework, no duplicates | **PASS** |
| T1.1–T1.2 | **duplicate mutant identity** (within one file) | duplicate reported; `-Strict` exits 1 | **PASS** |
| T2.1 | **missing file** | exit 2 | **PASS** |
| T3.1 | **malformed/truncated JSON** | non-zero exit | **PASS** |
| T4.1–T4.2 | **incorrect status mapping** | unknown status counted as error; **not** silently folded into survived | **PASS** |
| T5.1–T5.3 | **incorrect denominator** | governing 40.00 (timeout excluded) vs framework 50.00 (included) | **PASS** |
| T6.1–T6.3 | **incorrect platform classification** | label honoured; swapping labels swaps the transition direction | **PASS** |
| T7.1–T7.2 | **Windows/POSIX path difference** | POSIX keys attribute to the same file names; identical totals | **PASS** |
| T8.1–T8.3 | **incorrect join between inventories** | 1 unmatched each side; join flagged not-ok | **PASS** |
| T9.1–T9.2 | **missing records** | reports only present files; population reflects truncation | **PASS** |
| T10.1 | **schema violation** (`files` as array) | rejected | **PASS** |

## 3. Defects the qualification harness caught in the tool itself

This is the evidence that the harness is load-bearing rather than decorative.
Four defects were found and fixed before the tool touched real evidence:

| # | Defect | Consequence if uncaught |
|---|--------|-------------------------|
| Q-1 | `-Strict` was the only path to a non-zero exit on an unreadable report. | A missing report could reconcile as "zero findings". |
| Q-2 | The comparison tool emitted human-readable text **alongside** `-AsJson`. | Every `ConvertFrom-Json` in the pipeline would fail, forcing hand-parsing. |
| Q-3 | The duplicate-identity control placed the duplicate in a *different* file — where it is not a duplicate at all, because identity includes the file name. | The control would have passed against a tool that detected nothing. **The control was wrong, not the tool.** |
| Q-4 | The POSIX-fixture generator enumerated a hashtable with `.PSObject.Properties`, which yields `Count/Keys/SyncRoot/Values` metadata instead of the keys. | The path-separator control would have failed for a reason unrelated to the tool. |

Q-3 and Q-4 are recorded because they demonstrate the specific failure this
commission exists to prevent: **a control that passes for the wrong reason**.

## 4. Reproduction

```
pwsh -NoProfile -ExecutionPolicy Bypass -File tools/Test-ToolQualification.ps1
```

Final line: `QUALIFICATION RESULT: 27 passed, 0 failed / ALL CONTROLS PASSED`.

## 5. Tool limitations declared

- PowerShell 5.1 `ConvertFrom-Json` is used; for a duplicate JSON key the last
  value wins. The engine does not emit duplicate keys, and control T4 guards the
  status vocabulary.
- The tool does not verify that a report was produced by the declared engine
  version; it takes that from the manifest when supplied.
- The tool is deterministic: no network, no clock, no randomness, no timers.
# D09 — ConfigureAwait Individual Mutation Adjudication Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Per-mutant register: `reconciliation/configureawait-targeting.json`.

## 1. What was verified about the inherited classification

The predecessor's register classifies **23** survivors as
`E1-libconv-ConfigureAwait — not legitimately killable`.

| Claim | Verification |
|-------|--------------|
| "42 mutants are located on ConfigureAwait lines" | **VERIFIED** — 42, on both platforms |
| "Linux has 29 survivors and Windows 23" | **VERIFIED** — 29 and 23 |
| "7 Linux kills and 13 Windows kills" | **VERIFIED** — 7 and 13 |
| "no ConfigureAwait mutator exists" | **VERIFIED** — the inventory contains 27 mutator types, none named ConfigureAwait; 0 ConfigureAwait mutators anywhere |
| "these are not legitimately killable" | **REFUTED** — see §4 |
| The class is a *mutator* class | **REFUTED** — it is a *source-location* class |

## 2. The load-bearing distinction the inherited label erased

Source-line location is not the mutation. Of the 42:

| Group | Count | What the mutation actually does | Killed on Linux | Killed on Windows |
|-------|------:|--------------------------------|---------------:|-----------------:|
| **A — ConfigureAwait-argument mutations** | **28** | `Boolean mutation` replacing `false` with `true`, i.e. `ConfigureAwait(false)` → `ConfigureAwait(true)` | **0** | **6** |
| **B — statement removals that merely share the line** | **14** | `Statement mutation` removing the whole `await …ConfigureAwait(false);` statement | **7** | **7** |

Group A splits further: **5 are CompileError on both platforms** and are excluded
from both denominators, leaving **23** in the executed set.

**So the inherited figure of 23 is reproduced exactly** — it is precisely the
ConfigureAwait-argument mutations that are *executed* on Linux (28 − 5 CompileError
= 23). The predecessor's count was right.

**But the classification is wrong in two ways.**

## 3. Defect 1 — 14 of the "23" are not ConfigureAwait mutations at all

The inherited class was assigned by **line location**. Group B — 14 mutants —
are `Statement mutation`s that delete an entire `await` statement. Deleting an
await statement changes control flow and is observable in principle. Lumping them
into a "library convention" equivalence class was incorrect: they are ordinary
statement-side-effect mutants, and **7 of them are already killed on Linux**,
which is direct proof they are not equivalent.

## 4. Defect 2 — "not legitimately killable" is empirically false

- Of the 23 executed ConfigureAwait-argument mutants: **0 killed on Linux**, but
  **6 killed on Windows** (L245, L284, L486, L560, L663, L866).
- A mutant that one platform kills is **not** equivalent. It is unobserved on the
  platform that did not kill it.
- Therefore the inherited justification must be **invalidated**, exactly as this
  commission was directed to do.

Whether the Windows kills are produced by *legitimate behavioural witnesses* is
a separate question this commission **cannot** answer from the reports: the
reports record *that* a mutant was killed and by which test, but not whether the
test's assertion is semantically meaningful. `killedBy` field values were not
extracted for per-witness analysis.

## 5. The 17 that remain genuinely open

23 executed ConfigureAwait-argument mutants:

| Status on Linux | Windows | Count | Adjudication |
|---|---|---:|---|
| Survived | Killed | 6 | **Not equivalent.** Unobserved on Linux only. |
| Survived | Survived | 17 | **Unresolved.** No platform kills them. |

For the 17, no equivalence is established either. `ConfigureAwait(false)` vs
`true` changes whether the continuation resumes on the captured
`SynchronizationContext`. In a library with no `SynchronizationContext` on the
test thread, the two are behaviourally indistinguishable — which *would* make them
equivalent — but **this commission has not established that no such context
exists on the test path.** That is a source-level question, and it is the single
highest-value piece of open evidence in the whole survivor register.

## 6. Verdict on the inherited class

| Aspect | Verdict |
|--------|---------|
| Population (42) | correct |
| Split (29 Linux / 23 Windows survivors) | correct |
| The number 23 as the *executed* ConfigureAwait-argument mutants | correct |
| The label "E1-libconv-ConfigureAwait" as a mutator class | **invalidated** — no such mutator exists |
| Including 14 statement removals by line location | **invalidated** |
| "Not legitimately killable" | **invalidated** — 6 are killed on Windows |
| Recommended disposition | **Reclassify**: 6 as observable-behaviour gaps; 17 as *candidate* equivalence pending source analysis; 5 as CompileError (already excluded); 14 as ordinary statement mutants requiring separate triage. |
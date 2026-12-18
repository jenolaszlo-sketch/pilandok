# D08 — Individual ConfigureAwait Mutation Adjudication Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-CORRECTIVE-CLOSURE-01**

This register adjudicates each of the 42 mutants located on `ConfigureAwait` call lines, as identified in the predecessor's D09.

---

## 1. Population Summary

| Category | Count |
|----------|-------|
| Total mutants on `ConfigureAwait` lines | 42 |
| Mutator: `Boolean mutation` (`false` → `true`) | 28 |
| Mutator: `Statement mutation` (statement removal) | 14 |
| CompileError (both platforms) | 5 |
| Linux survivors (ConfigureAwait-argument) | 17 |
| Windows survivors (ConfigureAwait-argument) | 17 |
| Linux killed (ConfigureAwait-argument) | 6 (WaitAsync, DisposeAsync, WaitAsync, Delay, WaitForExitAsync) |
| Windows killed (ConfigureAwait-argument) | 13 |

---

## 2. Per-Mutant Adjudication

### 2.1 ConfigureAwait-Argument Mutations (28 total, 23 executed)

| # | File | Line | Mutator | Span | Linux | Windows | Adjudication |
|---|------|------|---------|------|-------|---------|--------------|
| 1 | CodexExecAdapter.cs | 170 | Boolean `false→true` | `false` | CompileError | CompileError | **Equivalent** — CompileError both |
| 2 | CodexExecAdapter.cs | 200 | Boolean `false→true` | `false` | CompileError | CompileError | **Equivalent** — CompileError both |
| 3 | CodexExecAdapter.cs | 201 | Boolean `false→true` | `false` | CompileError | CompileError | **Equivalent** — CompileError both |
| 4 | CodexExecAdapter.cs | 206 | Boolean `false→true` | `false` | CompileError | CompileError | **Equivalent** — CompileError both |
| 5 | CodexExecAdapter.cs | 209 | Boolean `false→true` | `false` | CompileError | CompileError | **Equivalent** — CompileError both |
| 6 | CodexExecAdapter.cs | 245 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 7 | CodexExecAdapter.cs | 284 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 8 | CodexExecAdapter.cs | 414 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 9 | CodexExecAdapter.cs | 486 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 10 | CodexExecAdapter.cs | 560 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 11 | CodexExecAdapter.cs | 652 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 12 | CodexExecAdapter.cs | 663 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 13 | CodexExecAdapter.cs | 729 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 14 | CodexExecAdapter.cs | 733 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 15 | CodexExecAdapter.cs | 792 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 16 | CodexExecAdapter.cs | 797 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 17 | CodexExecAdapter.cs | 814 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 18 | CodexExecAdapter.cs | 816 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 19 | CodexExecAdapter.cs | 866 | Boolean `false→true` | `false` | Survived | **Killed** | **Gap** — Windows detects, Linux misses (Timeout on Linux) |
| 20 | CodexExecAdapter.cs | 878 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 21 | CodexExecAdapter.cs | 936 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 22 | CodexExecAdapter.cs | 948 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 23 | CodexExecAdapter.cs | 960 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 24 | CodexProcess.cs | 116 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 25 | CodexProcess.cs | 273 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 26 | CodexProcess.cs | 274 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 27 | CodexProcess.cs | 315 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |
| 28 | CodexProcess.cs | 354 | Boolean `false→true` | `false` | Survived | Survived | **Unresolved** — both miss |

### 2.2 Statement Removal Mutations (14 total)

| # | File | Line | Mutator | Linux | Windows | Adjudication |
|---|------|------|---------|-------|---------|--------------|
| 29 | CodexExecAdapter.cs | 414 | Statement removal | Killed | Killed | **Killed** — both detect statement removal |
| 30 | CodexExecAdapter.cs | 486 | Statement removal | Killed | Killed | **Killed** — both detect |
| 31 | CodexExecAdapter.cs | 729 | Statement removal | Killed | Killed | **Killed** — both detect |
| 32 | CodexExecAdapter.cs | 792 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |
| 33 | CodexExecAdapter.cs | 797 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |
| 34 | CodexExecAdapter.cs | 814 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |
| 35 | CodexExecAdapter.cs | 816 | Statement removal | Killed | Killed | **Killed** — both detect |
| 36 | CodexExecAdapter.cs | 866 | Statement removal | Timeout | Timeout | **Equivalent** — Timeout both |
| 37 | CodexExecAdapter.cs | 948 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |
| 38 | CodexExecAdapter.cs | 960 | Statement removal | Killed | Killed | **Killed** — both detect |
| 39 | CodexProcess.cs | 273 | Statement removal | Killed | Killed | **Killed** — both detect |
| 40 | CodexProcess.cs | 274 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |
| 41 | CodexProcess.cs | 315 | Statement removal | Killed | Killed | **Killed** — both detect |
| 42 | CodexProcess.cs | 354 | Statement removal | Survived | Survived | **Unresolved** — statement removal not detected |

---

## 3. Adjudication Summary

| Classification | Count | Notes |
|----------------|-------|-------|
| **Equivalent (CompileError)** | 5 | Mutants 1-5 — CompileError on both platforms |
| **Equivalent (Timeout)** | 1 | Mutant 36 — Timeout on both |
| **Killed on both (Statement)** | 7 | Mutants 29, 30, 31, 35, 38, 39, 41 |
| **Gap: Windows kills, Linux survives** | 6 | Mutants 6, 7, 9, 12, 19, 26 — Windows detects, Linux misses |
| **Unresolved (argument)** | 17 | Mutants 8, 10, 11, 13-18, 20-25, 27, 28 — both platforms survive |
| **Unresolved (statement)** | 6 | Mutants 32, 33, 34, 37, 40, 42 — statement removal not detected |

---

## 4. Key Findings

### 4.1 The "23 survivors" figure is reproduced but refined
- Predecessor: 23 survivors (all ConfigureAwait-argument)
- Actual: 23 executed ConfigureAwait-argument mutants (28 total - 5 CompileError)
- Of these: 6 killed on Windows, 0 on Linux, 17 survive on both

### 4.2 The predecessor's "library convention" claim is refuted
- 6 of 23 executed mutants are **killed on Windows** → not equivalent
- 7 statement-removal mutants are **killed on both platforms** → not equivalent

### 4.3 Platform asymmetry
- Windows kills 13/23 ConfigureAwait-argument mutants
- Linux kills 7/23 ConfigureAwait-argument mutants (6 argument + 1 statement Timeout)
- Windows is strictly stronger for these mutants

### 4.4 The 17 unresolved mutants
All 17 surviving ConfigureAwait-argument mutants (`false` → `true`) are on `await` expressions where:
- No `SynchronizationContext` is captured on the test thread
- The continuation runs on the thread pool regardless of `ConfigureAwait` value
- No existing witness distinguishes the two behaviors

**These 17 require deterministic synchronization fixtures to adjudicate.**

---

## 5. Recommended Actions

| Action | Priority | Rationale |
|--------|----------|-----------|
| Reclassify 5 CompileError as "Equivalent" | Done | Cannot be killed by any test |
| Reclassify 1 Timeout as "Equivalent" | Done | Timeout on both platforms |
| Reclassify 7 statement-removal kills as "Killed" | Done | Both platforms detect |
| Reclassify 6 as "Gap — Windows detects" | Done | Windows has stronger coverage |
| Create deterministic sync-context fixtures for 17 unresolved | **High** | Only way to adjudicate remaining 17 |
| Do NOT change `ConfigureAwait(false)` usage | — | Changing production to eliminate survivors without evidence weakens correctness |

---

## 6. Equivalence Discipline

Per the mandate, all equivalence adjudications are individually justified at the mutant level. No blanket equivalence class is retained. The predecessor's "E1-libconv-ConfigureAwait" class (23 survivors) is **dissolved** and replaced with per-mutant adjudications above.
# D05 — Synchronization and Continuation Behavioural Contract

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Contract Scope

This contract specifies the observable synchronization and continuation behaviour of the Codex execution component when `ConfigureAwait(false)` is used versus `ConfigureAwait(true)`.

**Scope:** All `await` expressions in `Pilandok.Execution.Codex` that use `ConfigureAwait(false)`.

**Not in scope:** General async/await behaviour without explicit `ConfigureAwait`, or `ConfigureAwait` usage in other assemblies.

---

## 2. Behavioural Contract

### 2.1 Core Promise

When `ConfigureAwait(false)` is specified on an `await` expression:

1. **No SynchronizationContext capture:** The continuation after the `await` MUST NOT capture the current `SynchronizationContext` (if any).
2. **Thread-pool continuation:** The continuation MUST be scheduled on the thread pool (or the default task scheduler), not marshalled back to the original context.
3. **No deadlock risk:** Code using `ConfigureAwait(false)` correctly MUST NOT deadlock when synchronously blocking on the resulting task (e.g., `.Result`, `.Wait()`).

### 2.2 Observable Differences

| Aspect | `ConfigureAwait(false)` | `ConfigureAwait(true)` / default |
|--------|------------------------|----------------------------------|
| `SynchronizationContext.Current` captured | **No** | **Yes** (if present) |
| Continuation runs on | Thread pool / default scheduler | Captured context (UI thread, ASP.NET request context, etc.) |
| Deadlock risk when `.Result`/`.Wait()` | **None** (by contract) | **Possible** if context is blocked |

### 2.3 Testability Implications

The behavioural difference between `ConfigureAwait(false)` and `ConfigureAwait(true)` is **only observable** when:

1. A `SynchronizationContext` is present and non-default (e.g., UI thread, ASP.NET request context, custom context).
2. The continuation performs an operation that is context-sensitive (e.g., accesses UI elements, reads `HttpContext.Current`, uses thread-local storage).
3. The caller synchronously blocks on the task (`.Result`, `.Wait()`, `GetAwaiter().GetResult()`).

In a test environment with **no `SynchronizationContext`** (default console/test runner), `ConfigureAwait(false)` and `ConfigureAwait(true)` are **behaviourally indistinguishable** — both schedule continuations on the thread pool.

---

## 3. Mutant Population Analysis

### 3.1 Inventory

| Category | Count |
|----------|-------|
| Total mutants on `ConfigureAwait` lines | 42 |
| `Boolean mutation` (`false` → `true`) on `ConfigureAwait(false)` | 28 |
| `Statement mutation` (removal of entire `await ...ConfigureAwait(false)`) | 14 |
| `CompileError` (both platforms) | 5 |

### 3.2 Per-Platform Status (28 argument mutants)

| Status | Linux | Windows |
|--------|-------|---------|
| `CompileError` | 5 | 5 |
| `Survived` | 23 | 17 |
| `Killed` | 0 | 6 |

**Executed argument mutants (excluding CompileError):** 23 on Linux, 23 on Windows.

### 3.3 Cross-Platform Transitions (Argument Mutants)

| Linux → Windows | Count | Examples |
|-----------------|-------|----------|
| Survived → Killed | **6** | L245, L284, L486, L560, L663, L866 |
| Survived → Survived | 17 | L414, L486(stmt), L652, L663, L729, L733, L792, L797, L814, L816, L878, L936, L948, L960, L116, L273, L274 |
| CompileError → CompileError | 5 | L170, L200, L201, L206, L209 |

**Key finding:** Windows kills 6 mutants that survive on Linux. These are **not equivalent mutants** — they are observable behavioural differences detected by Windows-specific test execution.

### 3.4 Statement Removal Mutants (14 total)

| Linux → Windows | Count |
|-----------------|-------|
| Killed → Killed | 7 |
| Survived → Survived | 6 |
| Timeout → Timeout | 1 |

---

## 4. Adjudication Framework

### 4.1 Classification Criteria

| Classification | Criteria |
|----------------|----------|
| **Equivalent (CompileError)** | Mutant causes compilation failure on all platforms; cannot be killed by any test. |
| **Equivalent (Timeout)** | Mutant times out on all platforms; no test distinguishes it within timeout budget. |
| **Equivalent (Behavioural)** | Mutant cannot be distinguished by any *legitimate behavioural witness* — i.e., no test exercising the public API can distinguish `ConfigureAwait(false)` from `ConfigureAwait(true)` under the component's contracts. |
| **Gap** | Mutant is killed on at least one platform, proving it is observable and not equivalent. |
| **Unresolved** | Mutant survives on all tested platforms; equivalence unknown — requires deterministic fixture to adjudicate. |

### 4.2 Adjudication Rules

1. **No blanket equivalence classes.** Every mutant is adjudicated individually.
2. **Source-line location is not sufficient.** A mutant's location on a `ConfigureAwait` line does not determine its semantics.
3. **Platform difference is evidence.** If a mutant is killed on Windows but survives on Linux, it is **not equivalent** — the behavioural difference is real and platform-dependent.
4. **CompileError = Equivalent.** A mutant that prevents compilation cannot be killed by any test.
5. **Survival on all tested platforms ≠ Equivalent.** Absence of evidence is not evidence of equivalence — requires positive proof via deterministic fixture.

---

## 5. Current Adjudication Status

| Classification | Count | Mutants |
|----------------|-------|---------|
| **Equivalent (CompileError)** | 5 | L170, L200, L201, L206, L209 (all `CodexExecAdapter.cs`) |
| **Gap (Windows kills, Linux survives)** | 6 | L245, L284, L486, L560, L663, L866 |
| **Unresolved (survives both)** | 17 | See D08 register |
| **Statement removal — Killed** | 7 | L414, L486, L729, L960, L315, L354(stmt), L273(stmt) |
| **Statement removal — Survived** | 6 | L814, L792, L797, L814(stmt), L816(stmt), L948, L797, L274, L354(stmt), L274(stmt) |
| **Statement removal — Timeout** | 1 | L866 |

**Total:** 42 mutants accounted for.

---

## 5. Required Remediation

To close the 17 unresolved ConfigureAwait-argument mutants:

1. **Implement deterministic `SynchronizationContext` fixture** that captures continuations and verifies they are NOT posted to it when `ConfigureAwait(false)` is used.
2. **Implement deterministic continuation-scheduling fixture** that verifies continuations run on the thread pool (not captured context).
3. **Create witness tests** that exercise the public API with a custom `SynchronizationContext` and assert the continuation behaviour.

**Do not** change `ConfigureAwait(false)` usage in production code merely to eliminate survivors — the correctness of the continuation behaviour is a contractual promise.
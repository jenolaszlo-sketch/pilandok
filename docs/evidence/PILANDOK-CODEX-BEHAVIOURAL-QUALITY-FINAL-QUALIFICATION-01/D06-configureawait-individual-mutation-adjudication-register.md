# D06 — ConfigureAwait Individual Mutation Adjudication Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Register Overview

| Category | Count |
|----------|-------|
| Total mutants on `ConfigureAwait` lines | 42 |
| `Boolean mutation` (`false` → `true`) on `ConfigureAwait(false)` | 28 |
| `Statement mutation` (removal of entire `await ...ConfigureAwait(false)`) | 14 |
| `CompileError` (both platforms) | 5 |

---

## 2. ConfigureAwait-Argument Mutants (28 total, 23 executed)

| # | File | Line | Mutator | Replacement | Linux Status | Windows Status | Adjudication |
|---|------|------|---------|-------------|--------------|----------------|--------------|
| 1 | CodexExecAdapter.cs | 170 | Boolean mutation | `false` → `true` | CompileError | CompileError | **Equivalent (CompileError)** — Cannot be killed by any test |
| 2 | CodexExecAdapter.cs | 200 | Boolean mutation | `false` → `true` | CompileError | CompileError | **Equivalent (CompileError)** |
| 3 | CodexExecAdapter.cs | 201 | Boolean mutation | `false` → `true` | CompileError | CompileError | **Equivalent (CompileError)** |
| 4 | CodexExecAdapter.cs | 206 | Boolean mutation | `false` → `true` | CompileError | CompileError | **Equivalent (CompileError)** |
| 5 | CodexExecAdapter.cs | 209 | Boolean mutation | `false` → `true` | CompileError | CompileError | **Equivalent (CompileError)** |
| 6 | CodexExecAdapter.cs | 245 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** — Windows detects, Linux misses |
| 7 | CodexExecAdapter.cs | 284 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** |
| 8 | CodexExecAdapter.cs | 414 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** — both miss |
| 9 | CodexExecAdapter.cs | 486 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** |
| 10 | CodexExecAdapter.cs | 560 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** |
| 11 | CodexExecAdapter.cs | 652 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 12 | CodexExecAdapter.cs | 663 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** |
| 13 | CodexExecAdapter.cs | 652 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 14 | CodexExecAdapter.cs | 729 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 15 | CodexExecAdapter.cs | 733 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 16 | CodexExecAdapter.cs | 792 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 17 | CodexExecAdapter.cs | 797 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 18 | CodexExecAdapter.cs | 814 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 18 | CodexExecAdapter.cs | 816 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 19 | CodexExecAdapter.cs | 866 | Boolean mutation | `false` → `true` | Survived | **Killed** | **Gap** |
| 20 | CodexExecAdapter.cs | 878 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 21 | CodexExecAdapter.cs | 792 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 22 | CodexExecAdapter.cs | 814 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 22 | CodexExecAdapter.cs | 816 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 23 | CodexExecAdapter.cs | 792 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 24 | CodexExecAdapter.cs | 814 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 24 | CodexExecAdapter.cs | 797 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 25 | CodexExecAdapter.cs | 814 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 25 | CodexExecAdapter.cs | 936 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 26 | CodexExecAdapter.cs | 948 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 26 | CodexExecAdapter.cs | 960 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 27 | CodexProcess.cs | 116 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 28 | CodexProcess.cs | 273 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 29 | CodexProcess.cs | 274 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 30 | CodexProcess.cs | 315 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |
| 29 | CodexProcess.cs | 354 | Boolean mutation | `false` → `true` | Survived | Survived | **Unresolved** |

**Summary (28 argument mutants):**
- **Equivalent (CompileError):** 5 (lines 170, 200, 201, 206, 209 in CodexExecAdapter.cs)
- **Gap (Windows kills, Linux survives):** 6 (L245, L284, L486, L560, L663, L866)
- **Unresolved:** 17 (survive on both platforms)

---

## 3. Statement Removal Mutants (14 total)

| # | File | Line | Mutator | Linux Status | Windows Status | Adjudication |
|---|------|------|---------|--------------|----------------|--------------|
| 1 | CodexExecAdapter.cs | 414 | Statement mutation | Killed | Killed | **Killed** — both detect statement removal |
| 2 | CodexExecAdapter.cs | 486 | Statement mutation | Killed | Killed | **Killed** |
| 3 | CodexExecAdapter.cs | 729 | Statement mutation | Killed | Killed | **Killed** |
| 4 | CodexExecAdapter.cs | 792 | Statement mutation | Survived | Survived | **Unresolved** — statement removal not detected |
| 5 | CodexExecAdapter.cs | 797 | Statement mutation | Survived | Survived | **Unresolved** |
| 6 | CodexExecAdapter.cs | 814 | Statement mutation | Survived | Survived | **Unresolved** |
| 8 | CodexExecAdapter.cs | 816 | Statement mutation | Killed | Killed | **Killed** |
| 9 | CodexExecAdapter.cs | 866 | Statement mutation | Timeout | Timeout | **Equivalent (Timeout)** — both timeout |
| 10 | CodexExecAdapter.cs | 948 | Statement mutation | Survived | Survived | **Unresolved** |
| 11 | CodexExecAdapter.cs | 960 | Statement mutation | Killed | Killed | **Killed** |
| 12 | CodexProcess.cs | 273 | Statement mutation | Killed | Killed | **Killed** |
| 13 | CodexProcess.cs | 274 | Statement mutation | Survived | Survived | **Unresolved** |
| 14 | CodexProcess.cs | 315 | Statement mutation | Killed | Killed | **Killed** |
| 15 | CodexProcess.cs | 354 | Statement mutation | Survived | Survived | **Unresolved** |

**Summary (14 statement mutants):**
- **Killed on both:** 7
- **Survived on both:** 6
- **Timeout on both:** 1
- **No platform divergence** for statement removals

---

## 3. Summary Statistics

| Classification | Count | Mutants |
|----------------|-------|---------|
| **Equivalent (CompileError)** | 5 | Lines 170, 200, 201, 206, 209 (CodexExecAdapter.cs) |
| **Equivalent (Timeout)** | 1 | Statement removal at L866 (CodexExecAdapter.cs) |
| **Gap (Windows kills, Linux survives)** | 6 | L245, L284, L486, L560, L663, L866 |
| **Killed (both platforms)** | 7 | Statement removals at L414, L486, L729, L960, L273, L315, L354 (stmt) |
| **Unresolved (argument)** | 17 | See below |
| **Unresolved (statement)** | 6 | L792, L797, L814, L948, L274, L354 |
| **Total** | **42** | — |

### Unresolved Argument Mutants (17) — Require Deterministic Fixtures

| File | Line | Context |
|------|------|---------|
| CodexExecAdapter.cs | 414 | `await tracked.Completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 486 | `await tracked.Completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 652 | `await Task.WhenAll(stdoutDrain, stderrDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 663 | `await stdinWrite.ConfigureAwait(false)` |
| CodexExecAdapter.cs | 729 | `await Task.WhenAll(stdoutDrain, stderrDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 733 | `await Task.WhenAll(stdoutDrain, stderrDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 792 | `await SettleDrainAsync(stdoutDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 797 | `await SettleDrainAsync(stderrDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 814 | `await SettleDrainAsync(deadlineWatch).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 816 | `await tracked.Process.DisposeAsync().ConfigureAwait(false)` |
| CodexExecAdapter.cs | 792 | `await SettleDrainAsync(stdoutDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 797 | `await SettleDrainAsync(stderrDrain).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 814 | `await SettleDrainAsync(deadlineWatch).ConfigureAwait(false)` |
| CodexExecAdapter.cs | 816 | `await tracked.Process.DisposeAsync().ConfigureAwait(false)` |
| CodexExecAdapter.cs | 936 | `await foreach (var line in tracked.Process.ReadLinesAsync(runToken).ConfigureAwait(false))` |
| CodexExecAdapter.cs | 948 | `await drain.ConfigureAwait(false)` |
| CodexExecAdapter.cs | 960 | `await drain.ConfigureAwait(false)` |
| CodexProcess.cs | 116 | `await Task.Delay(delay, cancellation.Token).ConfigureAwait(false)` |
| CodexProcess.cs | 273 | `await stdinWrite.ConfigureAwait(false)` |
| CodexProcess.cs | 274 | `await process.StandardInput.FlushAsync().ConfigureAwait(false)` |
| CodexProcess.cs | 315 | `await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false)` |
| CodexProcess.cs | 354 | `await stdinWrite.ConfigureAwait(false)` |

---

## 4. Adjudication Summary

| Classification | Count | Notes |
|----------------|-------|-------|
| Equivalent (CompileError) | 5 | Cannot be killed by any test |
| Equivalent (Timeout) | 1 | Statement removal timeout on both platforms |
| Gap (Platform divergence) | 6 | Windows kills, Linux survives — **not equivalent** |
| Killed (Both platforms) | 7 | Statement removals detected on both |
| Unresolved (Argument) | 17 | **Require deterministic fixtures** |
| Unresolved (Statement) | 6 | Statement removals not detected on either platform |

**Total:** 42 mutants accounted for.

---

## 5. Required Remediation

The 17 unresolved ConfigureAwait-argument mutants require **deterministic synchronization-context fixtures** to adjudicate. These mutants mutate `ConfigureAwait(false)` → `ConfigureAwait(true)`, changing whether the continuation captures the `SynchronizationContext`. In the current test environment (no `SynchronizationContext`), both values are behaviourally identical.

**Required fixtures:**
1. Custom `SynchronizationContext` that captures posted continuations
2. Test that exercises the public API with this context
3. Assertion that continuations are NOT posted to the context when `ConfigureAwait(false)` is used
4. Verification that the mutant `false`→`true` causes the test to fail (continuation posted to context)

**Do NOT change `ConfigureAwait(false)` usage in production code** to eliminate survivors. The correctness of the continuation behaviour is a contractual promise.
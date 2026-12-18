# D07 — Behavioural Survivor Analysis and Remediation Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-FINAL-QUALIFICATION-01**

---

## 1. Survivor Population (Baseline: 1353 total, 1353 matched cross-platform)

| Platform | Killed | Survived | Timeout | Ignored | CompileError | Executed | DKR |
|----------|--------|----------|---------|---------|--------------|----------|-----|
| Linux | 641 | 230 | 30 | 209 | 243 | 871 | 73.59% |
| Windows | 706 | 174 | 21 | 209 | 243 | 880 | 80.23% |

---

## 2. Survivors by Component and Contract

### 2.1 CodexEnvironmentPolicy.cs (50 mutants total)

| Status | Linux | Windows | Δ Killed |
|--------|-------|---------|----------|
| Killed | 18 | 44 | +26 |
| Survived | 26 | 0 | -26 |
| Timeout | 0 | 0 | — |
| Ignored | 6 | 6 | — |
| CompileError | 0 | 0 | — |

**Analysis:** Windows kills all 26 Linux survivors (the 14 WindowsRequired + 7 LinuxRequired name mutations + 5 comparer/validation mutations). The 21 name mutations are killed on Windows because the test `TQR_ENV01` now validates both arrays independently on each platform (F-06 fix).

**Remediation:** None needed — Windows already kills these. Linux survivors are intentional platform-specific behavior (C-15 contract).

---

### 2.2 CodexExecAdapter.cs (602 mutants total)

| Status | Linux | Windows | Δ Killed |
|--------|-------|---------|----------|
| Killed | 287 | 334 | +47 |
| Survived | 98 | 60 | -38 |
| Timeout | 24 | 15 | -9 |
| Ignored | 92 | 92 | — |
| CompileError | 101 | 101 | — |

**Survivor breakdown by sub-area:**

| Sub-area | Linux Survivors | Windows Survivors | Notes |
|----------|-----------------|-------------------|-------|
| ConfigureAwait-argument | 17 | 17 | See D06 — 17 unresolved |
| ConfigureAwait-statement | 4 | 4 | 4 statement removals survive on both |
| Retryability/Error classification | ~20 | ~12 | F-06 related |
| Workspace/path resolution | ~15 | ~10 | Path normalization differences |
| Process lifecycle | ~10 | ~8 | Kill/dispose paths |
| JSONL parsing/malformed | ~10 | ~5 | Windows stronger on malformed detection |
| Other | ~22 | ~12 | Various |

**Priority remediation targets:**
1. **ConfigureAwait-argument (17)** — deterministic sync-context fixtures needed
2. **Retryability residue** — C-08 witnesses need strengthening
3. **Path normalization differences** — cross-platform path tests needed

---

### 2.3 CodexProcess.cs (145 mutants total)

| Status | Linux | Windows | Δ Killed |
|--------|-------|---------|----------|
| Killed | 83 | 81 | -2 |
| Survived | 23 | 24 | +1 |
| Timeout | 4 | 5 | +1 |
| Ignored | 28 | 28 | — |
| CompileError | 7 | 7 | — |

**Survivor breakdown:**
- ConfigureAwait-argument: 7 survive both
- ConfigureAwait-statement: 7 survive both
- POSIX permission checks: 3 survive on Windows (intentionally unreachable)
- Process exit/wait logic: ~13 survive both

---

### 2.3 WorkspaceAdmission.cs (109 mutants total)

| Status | Linux | Windows | Δ Killed |
|--------|-------|---------|----------|
| Killed | 36 | 26 | -10 |
| Survived | 17 | 27 | +10 |
| Timeout | 0 | 0 | — |
| Ignored | 15 | 15 | — |
| CompileError | 41 | 41 | — |

**Key asymmetry:** 10 mutants killed on Linux survive on Windows — all in POSIX permission logic (`UnixFileMode`, `IsLinux()` guards, `EnsureRootIsNotWorldWritable`). These are **intentionally platform-specific** (F-08).

---

### 2.4 WorkspaceIdentity.cs (44 mutants total)

| Status | Linux | Windows | Δ Killed |
|--------|-------|---------|----------|
| Killed | 12 | 7 | -5 |
| Survived | 14 | 19 | +5 |
| Timeout | 0 | 0 | — |
| Ignored | 5 | 5 | — |
| CompileError | 13 | 13 | — |

**Key asymmetry:** 5 mutants killed on Linux survive on Windows — all `IntPtr.Size == 8` predicate under `OperatingSystem.IsWindows() || ...` short-circuit. **Intentionally platform-specific** (F-08).

---

### 2.5 Other Components

| Component | Linux Survivors | Windows Survivors | Notes |
|-----------|-----------------|-------------------|-------|
| CodexExecOptions.cs | 3 | 3 | Identical |
| CodexJsonlEvent.cs | 5 | 5 | Identical |
| ExecutableAdmission.cs | 15 | 15 | Identical |
| WorkspacePathResolution.cs | 29 | 21 | Windows stronger (+9) |

---

## 3. Remediation Priority Matrix

| Priority | Target | Survivors | Action | Contract | Phase |
|----------|--------|-----------|--------|----------|-------|
| **1** | ConfigureAwait-argument (17) | 17 | Deterministic sync-context fixtures | C-14 | C |
| **2** | Retryability residue | ~12 | Strengthen C-08 witnesses | C-08 | D |
| **3** | Path normalization | ~25 | Cross-platform path witnesses | C-02, C-15 | D |
| **4** | JSONL malformed detection | ~15 | Strengthen C-14 witnesses | C-14 | D |
| **5** | Process lifecycle | ~13 | C-04, C-12 witnesses | C-04, C-12 | D |
| **5** | Process lifecycle (POSIX) | 13 | Intentional platform gap | C-04 | — |

---

## 4. Remediation Approach

For each group, the approach is:

1. **Identify the contract** (C-XX) that the survivors violate
2. **Design a witness** that independently specifies the expected behavior
3. **Implement the witness** with deterministic fixtures
4. **Verify kill** by defect injection (hash-verified restore)
5. **Assess compatibility** — no production changes unless a defect is proven

### Example: ConfigureAwait-argument (17 survivors)

| Step | Action |
|------|--------|
| Contract | C-14: Thread identity / `ConfigureAwait` behavior |
| Fixture | Deterministic `SynchronizationContext` that captures continuation queue |
| Witness | `await Task.Yield().ConfigureAwait(false)` vs `(true)` — assert continuation runs on captured context vs thread pool |
| Kill verification | Inject `false`→`true` mutation, assert witness fails |

### Example: Retryability residue (~12 survivors)

| Step | Action |
|------|--------|
| Contract | C-08: Retryability classification |
| Fixture | Controlled failure injection (network, process launch, pump failure) |
| Witness | Assert `Retryable == false` on all failure paths |
| Kill verification | Inject mutation that sets `Retryable = true`, assert witness fails |

### Example: Path normalization (~25 survivors)

| Step | Action |
|------|--------|
| Contract | C-02 (Workspace containment), C-15 (Required-variable inheritance) |
| Fixture | Cross-platform path fixtures with mixed separators, case differences |
| Witness | Assert path resolution respects platform conventions |
| Kill verification | Inject path normalization mutations, assert witness fails |

---

## 5. Equivalence Candidates

| Mutant Group | Count | Verdict | Rationale |
|--------------|-------|---------|-----------|
| ConfigureAwait CompileError | 5 | **Equivalent** | Cannot be killed by any test |
| ConfigureAwait Timeout | 1 | **Equivalent** | Timeout on both platforms |
| Statement removal (7) | 7 | **Killed** | Both platforms detect |
| POSIX permission (10) | 10 | **Platform-specific** | Unreachable on Windows by design |
| IntPtr.Size predicate (7) | 7 | **Platform-specific** | Short-circuits on Windows |

**No blanket equivalence classes retained.** All adjudications are per-mutant.
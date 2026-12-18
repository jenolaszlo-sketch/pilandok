# D08 — Platform Contract Adjudication Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

Per-mutant evidence: `reconciliation/platform-discrepancies.json`.

## 1. `CodexEnvironmentPolicy.cs` — 26 Linux survivors, all killed on Windows

Every one of the 26 was extracted with its mutated span and source line.

### 1.1 The 21 environment-variable name mutations

| Array | Names | Mutations | Linux | Windows |
|-------|-------|-----------|-------|---------|
| `WindowsRequired` (src L24–L26) | SystemRoot, windir, SystemDrive, ComSpec, PATHEXT, PATH, TEMP, TMP, USERPROFILE, HOMEDRIVE, HOMEPATH, NUMBER_OF_PROCESSORS, PROCESSOR_ARCHITECTURE, OS = **14** | String mutation → `""` | **Survived** | **Killed** |
| `LinuxRequired` (src L31) | PATH, HOME, TMPDIR, LANG, LC_ALL, USER, LOGNAME = **7** | String mutation → `""` | **Survived** | **Killed** |

This **exactly reproduces** the predecessor's K-3 (14) / K-4 (7) split — so the
predecessor's *counts* were right. What the predecessor did not establish is the
*mechanism*, and the mechanism is now visible in the test source.

### 1.2 The decisive evidence — the witness selects only the running platform

`tests/Pilandok.Execution.Codex.Tests/TqR2CodexEnvPolicyWitnessTests.cs` L31:

```csharp
var required = OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired;
```

The witness **hard-codes the same platform split as the production code**. It
therefore:

- on Linux, witnesses only `LinuxRequired` — the 14 `WindowsRequired` literals are
  never read by any witness, so mutants survive;
- on Windows, witnesses only `WindowsRequired` — the 7 `LinuxRequired` literals are
  never read, so mutants survive on Windows too.

**The witness cannot detect a cross-platform omission by construction.** It is not
that the mutants are unreachable; it is that the only witness that could catch
them deliberately mirrors the code under test.

### 1.3 Why the Linux-array mutants still survive on *Linux*

`Build` forwards ambient variables other than the blocked ones, so removing a
name from the required list does not stop that variable being inherited. The
witness asserts "required variable X is inherited", which remains true by
pass-through. So the mutation is masked, not unreachable.

### 1.4 The remaining 5 non-name mutations

| Line | Mutation | Linux | Windows |
|---|---|---|---|
| L40 | `Conditional (false)` on the comparer selection `OperatingSystem.IsWindows() ? OrdinalIgnoreCase : Ordinal` | Survived | Killed |
| L44 | `Conditional (false)` on `OperatingSystem.IsWindows() ? WindowsRequired : LinuxRequired` | Survived | Killed |
| L58 ×2 | `Equality` on `IndexOf('=') >= 0`, `IndexOf('\0') >= 0` (key validation) | Survived | Killed |
| L65 | `Equality` on `IndexOf('\0') >= 0` (value validation) | Survived | Killed |

### 1.5 Adjudication

| Aspect | Classification |
|--------|----------------|
| Platform-independence of the contract | **(1) Platform-independent.** The environment-policy contract — "the child inherits exactly these variables and validates names and values" — is a single security-relevant contract that behaves differently per platform. |
| Intentional platform specificity | The *list contents* are intentionally platform-specific. The *contract itself* is not. |
| **Classification** | **(5) Inadequately witnessed — a test-portability defect.** The sole witness reproduces the production platform split and therefore cannot detect a defect on either platform's list. |
| Equivalence claimed? | **No.** These are not equivalent mutants. They are unobserved. |

**Corroboration:** the predecessor's D-CDC10 §4 records a rehearsal in which
`"SystemRoot"` → `""` in `WindowsRequired` was caught by 3 tests. That rehearsal
was run by a test that read the array *directly*, not through the platform split.
So the same defect *is* detectable — by a witness that asserts the other
platform's array explicitly. **The gap is the witness design, not the code.**

## 2. `WorkspaceAdmission.cs` — 11 mutants killed on Linux, surviving on Windows

| Line | Mutation | Classification |
|------|----------|----------------|
| L95 | `IsIdentityBound => ancestorIdentities.Length > 0` → `< 0` | **unresolved** — not obviously platform-gated |
| L123 | removal of `EnsureRootIsNotWorldWritable(root);` | **(2) Intentionally platform-specific** — POSIX-only guard |
| L244 | `!OperatingSystem.IsLinux() \|\| !Directory.Exists(root)` | **(2) Intentionally platform-specific** — Linux-guarded |
| L250 ×2 | `mode & UnixFileMode.OtherWrite` (bitwise + equality) | **(2) Intentionally platform-specific** — POSIX bits |
| L251 ×2 | `mode & UnixFileMode.StickyBit` (bitwise + equality) | **(2) Intentionally platform-specific** — POSIX bits |
| L252 ×3 | `worldWritable && !sticky` (not / negate / logical) | **(2) Intentionally platform-specific** |
| L254 | removal of `throw new ArgumentException(...)` in the world-writable path | **(2) Intentionally platform-specific** |

`UnixFileMode` is a POSIX permission-bit type; on Windows these bits are not
meaningfully exercisable, so the mutants are **structurally unreachable on
Windows**, not equivalent.

| Aspect | Classification |
|--------|----------------|
| **Classification** | **(2) Intentionally platform-specific.** 10 of the 11. |
| Equivalence claimed? | **No** — unreachable is not equivalent. These are Linux-only contracts that Linux *does* witness. |
| Windows coverage consequence | The Windows run cannot kill them. This is expected and must not be counted against Windows. |

## 3. `WorkspaceIdentity.cs` — 7 mutants killed on Linux, surviving on Windows

All 7 sit on:
```csharp
OperatingSystem.IsWindows() || (OperatingSystem.IsLinux() && IntPtr.Size == 8);
```
with `Equality mutation` `IntPtr.Size == 8` → `!= 8`.

**Classification: (2) Intentionally platform-specific** — an architecture/OS
predicate. On Windows the first disjunct short-circuits, so the second is dead
code. The mutants are unreachable on Windows.

## 4. Consolidated classification

| File / surface | Classification | Basis |
|----------------|----------------|-------|
| `CodexEnvironmentPolicy` required-variable lists (21) | **inadequately witnessed** (test-portability defect) | the witness mirrors the production platform split |
| `CodexEnvironmentPolicy` comparer + validation (5) | **insufficiently specified** | the comparer is a cross-platform contract with no cross-platform witness |
| `WorkspaceAdmission` POSIX permission path (10) | **intentionally platform-specific** | `UnixFileMode`, `IsLinux()` guard |
| `WorkspaceAdmission` L95 `IsIdentityBound` (1) | **unresolved** | no platform gate identified; needs source analysis |
| `WorkspaceIdentity` architecture predicate (7) | **intentionally platform-specific** | short-circuits on Windows |

## 5. What this commission does **not** conclude

- It does **not** classify platform-specific survivors as equivalent mutations.
- It does **not** propose production changes to make the two platforms symmetric.
  The Windows-unreachable mutants are a *Windows* gap, and symmetrising them would
  destroy the Linux coverage that exists.
- It does **not** attribute any survivor to a mutation-engine limitation without
  evidence.
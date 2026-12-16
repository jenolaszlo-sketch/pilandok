# D-CBQ10 — Exhaustive Survivor Register

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

All **233** surviving mutants from the admitted terminal Linux campaign
(`49533562432`) reconciled. Machine-readable companion:
`survivors/codex-survivor-classified.txt` (one row per mutant with its
classification and evidence note) and `survivors/codex-survivor-identities.txt`
(raw stable identities).

## 1. Classification taxonomy

Adopts the predecessor's taxonomy where applicable, with two additions that are
**classifications only** — no exclusion, denominator change or policy change:

| Class | Meaning |
|-------|---------|
| `E1-libconv-ConfigureAwait` | Library-convention equivalence; no synchronization contract is observable |
| `PLATFORM-UNREACHABLE-linux` | Code never read on the Linux qualification runner |
| `PLATFORM-CONDITIONAL-investigate` | Platform-conditional; equivalent mutation demonstrably detected on the other platform — cause unresolved |
| `GAP-assertion-retryable` | Real assertion gap on a public observable |
| `GAP-boundary-string-empty` | Empty-string boundary unpinned |
| `GAP-observable-side-effect` | Statement removal not observable |
| `GAP-comparison-boundary` | Comparison-operator flip not distinguished |
| `GAP-lifecycle-guard` | Guard-block removal not observable |
| `GAP-branch-observability` | Branch outcome not distinguished |
| `GAP-predicate-combination` | Predicate combination not distinguished |
| `GAP-other-investigate` | Requires per-mutant investigation |

## 2. Reconciled population

| Class | Count |
|-------|-------|
| `E1-libconv-ConfigureAwait` | **23** |
| `PLATFORM-UNREACHABLE-linux` | **14** |
| `PLATFORM-CONDITIONAL-investigate` | **7** |
| `GAP-assertion-retryable` | **12** |
| `GAP-boundary-string-empty` | **23** |
| `GAP-branch-observability` | **18** |
| `GAP-comparison-boundary` | **34** |
| `GAP-lifecycle-guard` | **11** |
| `GAP-observable-side-effect` | **48** |
| `GAP-predicate-combination` | **10** |
| `GAP-other-investigate` | **33** |
| **Total** | **233** |

Total reconciles: 23+14+7+12+23+18+34+11+48+10+33 = **233**. ✔

## 3. Root-cause clusters (survivors grouped by deficiency, not per-mutant)

| Cluster | Mutants | Contracts |
|---------|---------|-----------|
| **K-1 Retryability classification unasserted** | 12 | C-08 |
| **K-2 ConfigureAwait library convention** | 23 | non-contractual |
| **K-3 Environment-variable name identity (Windows array)** | 14 | C-15 / A-2 |
| **K-4 Environment-variable name identity (Linux array)** | 7 | C-15 / A-2 |
| **K-5 Empty-string boundary pins** | 23 | C-05, C-09, C-15 |
| **K-6 Statement side effects unobserved** | 48 | C-05, C-09, C-13, C-14 |
| **K-7 Comparison boundaries** | 34 | C-02, C-09, C-14 |
| **K-8 Guard-block removals** | 11 | C-02, C-04, C-12 |
| **K-9 Branch observability** | 18 | C-01, C-03, C-07, C-13 |
| **K-10 Predicate combinations** | 10 | C-02, C-15 |
| **K-11 Unclassified remainder** | 33 | mixed |

## 4. Evidence for the two platform findings (empirical, not argued)

Two defect-injection rehearsals were run against the unmutated production code
on the developer host, each restoring the file and re-verifying its SHA-256:

| Rehearsal | Injected defect | Result |
|-----------|-----------------|--------|
| A | `"SystemRoot"` → `""` in `WindowsRequired` | **3 tests FAILED** — `TqR2CodexWitnessTests.TQR_ENV01_…(name: "SystemRoot")`, `TqR2CodexProcessEnvWitnessTests.TQR_ENV01_Required_platform_variables_pass_through_with_exact_values`, `TqR2CodexEnvPolicyWitnessTests.TQR_ENV01_Every_required_variable_is_inherited_verbatim` |
| B | `"HOME"` → `""` in `LinuxRequired` | **all 31 env tests PASSED** — the Linux array is not read on Windows |
| C | `"LANG"` → `""` in `LinuxRequired` | **all 31 env tests PASSED** |

A direct probe of `CodexEnvironmentPolicy.Build(null)` confirmed
`Environment.GetEnvironmentVariable("")` returns **null**, so a mutated name is
silently skipped and the variable is simply absent from the child environment.

**Consequences.**

1. The 14 `WindowsRequired` mutants are **unreachable on Linux** because
   `Build` selects `LinuxRequired` when `OperatingSystem.IsWindows()` is false.
   Rehearsal A proves the same mutation is *detected* when the array containing
   it is the one the platform reads. So these are **not** equivalent mutants —
   they are platform-unreachable, and the Linux-only qualification understates
   true quality.
2. The 7 `LinuxRequired` mutants are **reachable in principle** on Linux, and
   the equivalent Windows-side mutation is detected. They nonetheless survive
   consistently across four independent campaigns (F1, Q2, Q3, Q4 — 18/26 killed
   in each). **Cause not established.** Until it is, they stay in
   `PLATFORM-CONDITIONAL-investigate`; no exclusion is claimed.

## 5. What is NOT claimed

- No mutant is excluded from the DKR denominator.
- No class above reduces the measured population.
- No "equivalent" or "unreachable" label is applied without the evidence shown.
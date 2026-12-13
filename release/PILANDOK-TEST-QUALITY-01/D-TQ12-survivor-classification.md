# D-TQ12 — Survivor classification register (Phase F, G-TQ06)

**Date:** 2026-12-13 (UTC) · **Populations:** baseline campaigns at `f3feb8e` (D-TQ10), Authorization re-measured at `a564685` (D-TQ17) · **Machine register:** `survivors/register-<component>.csv` (one row per mutant: id, file, line, mutator, class, source line)

## 1. Why this document exists

A survivor is not automatically a defect, and it is not automatically equivalent. This commission classifies every survivor with an explicit mechanism, and keeps the mutant id so any claim can be re-checked against the native JSON report. The rule for "equivalent" is deliberately strict: an equivalence is accepted only when the mechanism makes the mutated behaviour unobservable through the public contract (or the engine's own semantics make the replacement identical). "Hard to kill" is never an equivalence argument.

## 2. Class scheme

| Class | Meaning | How it is justified |
|---|---|---|
| **G** | Behavioural gap — the mutated behaviour is reachable and a consumer could rely on it; no test asserts it | The mutant id is referenced by witness backlog W-13-xx (D-TQ13) |
| **I** | Integration-only — reachable only through a full process lifecycle / external CLI / OS interaction the unit suite cannot host | Needs a fake-process harness (backlog) |
| **P** | Platform-conditional or platform allowlist — only observable on one OS, or a documented platform variable list | Requires the matching OS leg; partly killable on the Windows campaign |
| **E1** | Equivalent: `ConfigureAwait(false)` → `true` under a test host with no `SynchronizationContext` | Mechanism; no continuation target exists |
| **E2** | Unreachable defensive guard — the parameter state is rejected by a constructor the caller must go through | Mechanism; the object cannot exist in that state |
| **E3** | Equivalent: `Guid.ToString("")` ≡ `Guid.ToString("D")` | **Verified experimentally** (§4), not assumed |
| **T** | Diagnostic text / reason token that no test asserts | Operators consume these; asserted for Authorization by this commission, open elsewhere |
| **N** | Non-contractual representation — bytes differ but no contract exists to assert (opaque id formatting) | Recorded as a difference, not called equivalent |

## 3. Distribution (screening + adjudication level)

| Component | Survivors | G | I | P | E1 | E2 | E3 | T | N | Adjudication level |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| `Pilandok.Execution.Authorization` | **11** (final) | 0 | 0 | 0 | 3 | 3 | 3 | 0 | 2 | **Exact**, every mutant individually justified (§4) |
| `Pilandok.Execution.Codex` | 359 | 200 | 33 | 43 | 30 | 10 | 0 | 43 | 0 | Cluster-level (§5); screening CSV retained |
| `Pilandok.Planning` | 614 | 332 | 0 | 6 | 64 | 59 | 0 | 153 | 0 | Screening-level (§6), clustered by file |
| `Pilandok.Planning.AI` | 259 | 142 | 0 | 5 | 12 | 39 | 0 | 61 | 0 | Screening-level (§6) |
| `Pilandok.Planning.Durable` | 94 | 42 | 0 | 0 | 25 | 10 | 0 | 17 | 0 | Screening-level (§6) |
| **Total** | **1 337** | 716 | 33 | 54 | 134 | 121 | 3 | 274 | 2 | — |

(1 337 = 1 366 baseline survivors − 29 killed by Authorization remediation; the 40→11 Authorization history is in D-TQ17.)

## 4. Authorization: exact adjudication of the 11 remaining survivors

| Mutant | Mechanism | Class | Why the score cannot improve here without testing non-contract |
|---|---|---|---|
| `HufuDelegationAuthorityPreflight.cs` 10, 11 | `Guid.ToString("D")` → `Guid.ToString("")` | E3 | Verified: `Guid.ToString("")` returns the same hyphenated form as `"D"`. A test cannot distinguish them because .NET does not. |
| `HufuProviderStartAuthorizer.cs` 143 | same | E3 | same |
| `HufuDelegationAuthorityPreflight.cs` 25, `HufuProviderStartAuthorizer.cs` 131/149 | `ConfigureAwait(false)` → `true` | E1 | No `SynchronizationContext` exists under the test host; there is no observable ordering difference. |
| `HufuDelegationAuthorityPreflight.cs` 34/46 | `ThrowIfNull(requested/scope)` | E2 | `DelegationAuthorityPreflightContext` rejects a null requested authority; `RequestedAuthority` rejects null scope and null exclusion entries. Unreachable through the only public constructor path. |
| `HufuDelegationAuthorityPreflight.cs` 47 | `_ => throw new ArgumentException("Unknown authority scope kind…")` | E2 | `RequestedAuthorityScope` rejects undefined enum values at construction, so the default arm cannot be entered. |
| `HufuDelegationAuthorityPreflight.cs` 21, `HufuProviderStartAuthorizer.cs` 145 | `Guid.NewGuid().ToString("N")` → `""` (hyphenated form) | N | The value is an opaque request identity; Hufu accepts any bounded token. Asserting "32 lowercase hex" would pin an implementation detail with no contract or consumer. |
| **All other baseline survivors (29)** | — | killed | Killed by 26 behavioural tests (D-TQ14) |

**Result:** every one of the 11 remaining Authorization survivors is either equivalent by mechanism (6), equivalent by verified language semantics (3), or a non-contractual representation (2). There is **no unasserted behaviour left in this component's survivor set** — which is why its DKR stops at 90.27 % rather than 100 %.

## 5. Codex: cluster adjudication (359)

| Cluster (file, mechanism) | Survivors | Class | Genuine weakness? |
|---|---:|---|---|
| `ExecutableAdmission` refusal branches (`executable-identity-changed`, `-missing`, `-appeared`, `-unreadable`, `schema-missing`, `schema-identity-changed`, `schema-unreadable`) | 25 | G | **Yes — S1** (TQ13-01) |
| `CodexEnvironmentPolicy` allowlist entries | 30 | P | **Yes — S1**: the allowlist itself is unasserted (TQ13-02) |
| `CodexExecAdapter` CLI argument construction (`exec`, `-C`, sandbox, `--ephemeral`, `-m`, `--output-schema`) | ~30 | G | **Yes — S2** (TQ13-03) |
| `CodexExecAdapter` process lifecycle (spawn, kill, drains, timers, receipt freezing) | ~85 | I | Deferred integration harness (TQ13-04 family) |
| `WorkspacePathResolution` containment / link convergence | 46 | G/I | **Yes — S2** (TQ13-04) |
| `WorkspaceAdmission` identity/sticky-bit/ancestor checks | 17 | G/E2 | Partly E2 (already-validated inputs), remainder S2 |
| `WorkspaceIdentity` OS identity syscalls and `IntPtr.Size` branches | 15 | P/E2 | OS legs only (Windows campaign measures this) |
| `CodexExecOptions` bounds/validation messages | 16 | T/G | S3 diagnostics; validation branches asserted elsewhere |
| `CodexJsonlEvent` defaults and truncation | 5 | G | S3 |
| `ConfigureAwait` arguments across the component | 30 | E1 | No |
| Defensive `ThrowIfNull` on pre-validated parameters | 10 | E2 | No |
| **Total** | **359** | — | 2 S1 clusters open |

## 6. Planning components: screening summary

The 967 Planning survivors (614 + 259 + 94) are reported at screening level, with per-mutant rows retained in the CSV register and clustered here by the same classes. The largest behavioural clusters:

| Component | Cluster | Survivors | Class | Note |
|---|---|---:|---|---|
| Planning | `PlanningLoop` stage-loop invariants | 158 | G | S2 (TQ13-07) |
| Planning | `FileSystemArtifactRepository` / `PlanningArtifactCatalog` I/O + catalog rules | 121 | G/I | I/O-heavy; needs temp-root harness |
| Planning | `CanonicalJsonContentHash` canonicalization + hashing | 46 | G | **S2, highest value** (TQ13-06) |
| Planning | `WorkflowPatchApplier` / `PatchPreservationValidator` | 87 | G | S2 |
| Planning.AI | prompt builders + `WorkflowAuthor` | ~170 | G | S2 (TQ13-08) |
| Planning.AI | LLM decision parsing | ~50 | G/I | S2 |
| Planning.Durable | `ZhinuPlanningExecutionHost` | 94 | G/I | S3 (TQ13-09) |

Screening classification carries a known error bar (the CSV classes are rule-derived, the clusters above were reviewed by hand). It is sufficient to prioritise remediation and is **not** used to claim equivalence: every G row is treated as a real gap until a witness proves otherwise.

## 7. Cross-check: equivalence by mechanism cannot hide a defect

Two independent checks back the equivalence claims:

1. `Guid.ToString("")` semantics were **executed** (`pwsh` on .NET 10) before mutant 10/11/143 were labelled E3 — the alternative would have been an assumption.
2. All 26 new Authorization tests pass on **both** target frameworks and on the Windows CI cell, so the killed mutants are killed by behaviour, not by an accidentally Linux-specific code path.

## Verdict

G-TQ06 classification: **COMPLETE for the Critical component, cluster-complete for Codex, screening-complete for the Planning components.** No survivor was labelled equivalent to improve a score; the 11 Authorization survivors are individually justified and the open S1 clusters are named, counted and tracked.

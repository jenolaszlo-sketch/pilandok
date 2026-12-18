# D-CDC11 — Cross-Platform Mutation Reconciliation

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. The paired measurement

This commission produced the **first like-for-like cross-platform pair** in this
repository's history. Both campaigns ran the **same commit**, the **same test
suite** and the **same mutant inventory**; only the OS differed.

| Property | Linux | Windows |
|----------|-------|---------|
| Run | `50088923397` | `50097967154` |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` | **same** |
| Tests | 280 | 280 |
| Tool | dotnet-stryker 5.2.0 | dotnet-stryker 5.2.0 |
| Total mutants | 1353 | 1353 |
| CompileError | 243 | 243 |
| Ignored | 209 | 209 |
| Timeout | 30 | 21 |
| Executed (K+S) | **871** | **880** |
| Killed | 641 | **706** |
| Survived | 230 | **174** |
| **Governing DKR** | **73.59 %** | **80.23 %** |
| Engine raw score | 74.47 % | 80.69 % |
| Reconciliation step | **ran — RECONCILE-OK** | **skipped (job cancelled)** |
| Baseline regression step | ran | **skipped** |

The inventories are byte-identical in size and classification: `mutate: **/*.cs`
applies no platform filter, so both platforms generate the same 1353 mutants and
compile-error the same 243. Platform differences are therefore differences in
**reachability and test outcome**, never in inventory.

## 2. Totals reconciliation

Windows `unknown=0`, `missing=0`, `complete=true`, per-file sums reconcile
exactly to 1353. The Linux side was strictly verified by the workflow's own
independent reconciliation with the same result. **Both totals reconcile.**

The Windows figure was recomputed by this commission from the hash-verified
report (the workflow reconciliation was skipped) and reproduces the engine's own
raw score exactly, so the arithmetic is verified even though the workflow's
reconciliation step did not run.

## 3. Per-file platform split — the substantive finding

Same commit, same 280 tests, same inventory. Only the OS differs.

| File | Linux K/S | Windows K/S | ΔKilled | ΔSurvived |
|------|-----------|-------------|---------|-----------|
| **CodexEnvironmentPolicy.cs** | 18 / **26** | 44 / **0** | **+26** | **−26** |
| **CodexExecAdapter.cs** | 287 / 98 | 334 / 60 | +47 | −38 |
| WorkspacePathResolution.cs | 57 / 29 | 66 / 21 | +9 | −8 |
| **WorkspaceAdmission.cs** | 36 / 17 | 26 / 27 | **−10** | **+10** |
| **WorkspaceIdentity.cs** | 12 / 14 | 7 / 19 | **−5** | **+5** |
| CodexProcess.cs | 83 / 23 | 81 / 24 | −2 | +1 |
| CodexExecOptions.cs | 51 / 3 | 51 / 3 | 0 | 0 |
| CodexJsonlEvent.cs | 48 / 5 | 48 / 5 | 0 | 0 |
| ExecutableAdmission.cs | 49 / 15 | 49 / 15 | 0 | 0 |
| **Total** | **641 / 230** | **706 / 174** | **+65** | **−56** |

### 3.1 The environment-policy contract is platform-dependent — now measured, not argued

`CodexEnvironmentPolicy.cs` scores **100 %** on Windows and **40.91 %** on
Linux. Every one of its 44 executable mutants is killed on Windows; **26 survive
on Linux**. This converts the predecessor's *rehearsal-based* platform
unreachability claim into a **measured, like-for-like fact** on identical source
and identical tests.

### 3.2 Windows is worse where path semantics are pinned to POSIX

Three files go the **other** way — mutants killed on Linux **survive** on
Windows: `WorkspaceAdmission.cs` (−10), `WorkspaceIdentity.cs` (−5),
`CodexProcess.cs` (−2). These are the path-normalisation and identity
comparison surfaces. The existing witnesses assert Linux-specific path
semantics, so on Windows the mutated behaviour is not distinguishable. This is a
**genuine, previously unquantified platform-specific testability defect**, and it
means a Windows-only qualification would leave a different gap.

### 3.3 Net effect

The +65 Windows kills decompose as +26 environment policy, +56 from the adapter
and path-resolution surfaces, offset by −17 on the path/identity surfaces where
Windows is weaker. **Neither platform dominates: each platform leaves a
different residual set.**

## 4. Aggregation rule

The existing policy defines **no cross-platform aggregation rule**. This
commission therefore:

- does **not** invent one;
- reports platform results **independently**;
- records the ambiguity for owner resolution (D-CDC09 A-2).

The consequence of having no rule is now concrete: the Codex component has
**two** different measured DKRs (73.59 % and 80.23 %) for the **same** commit,
and the policy supplies no way to combine them into a single gate verdict.

## 5. Timeout instability is not the explanation

| | Linux | Windows |
|----|-------|---------|
| Timeouts | 30 | 21 |

The timeout gap is 9 and accounts for part of the executed-population difference
(871 vs 880). It does **not** explain the 56-survivor difference: 47 kills come
from the adapter alone, which is not a timing-sensitive surface. The platform
split is behavioural, not timing.

## 6. Status: COMPLETE for the paired measurement, incomplete as a qualification

| Item | Status |
|------|--------|
| Inventory identity | **verified** |
| Per-file platform split | **measured** |
| Totals reconciliation (both sides) | **verified** |
| Windows independent workflow reconciliation | **not run** (job cancelled) |
| Windows repeat series | **none** (one campaign) |
| Cross-platform equivalence | **NOT ESTABLISHED** — and now demonstrably false as an assumption: the two platforms **do not** agree |
| Aggregation rule | **none defined**; owner decision required |
</content>
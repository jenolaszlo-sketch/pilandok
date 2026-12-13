# D-TQ09 — Penghou integration compatibility assessment (Phase §9)

**Date:** 2026-12-13 (UTC) · Repository inspected read-only: `github.com/jenolaszlo-sketch/penghou` (main). No Penghou repository modifications under this commission.

## Finding: no qualified mutation-harness distribution exists
- The Penghou repository currently ships **domain contracts and providers** (IO / Workflow / Model / HTTP abstractions; Baize; Hufu; Zhinu adjacent repos). There is **no mutation-testing harness package** in its tree.
- `src/Penghou.IO.Abstractions/MutationContracts.cs` exists but is a **resource-mutation journal contract** (bounded file/resource mutation at provider boundaries: `MutationStartRequest/Decision/Completion`, `IResourceMutationJournal`) — a different domain from mutation *testing*; not a Stryker orchestrator or reporter.
- nuget.org probes: `penghou.mutation`, `penghou.mutation.harness`, `penghou.testing`, `penghou.qualification` → **404 (absent)**. A qualified, compatible distribution is therefore **not available**.

## Integration prerequisites for future adoption (recorded for the Penghou commission)
1. A published, versioned harness distribution with a stable CLI/config contract.
2. Machine-readable population output (per-mutant status, component identity, source fingerprint).
3. Documented cross-platform runner behavior (.NET 8/10, Linux/Windows).
4. Explicit parity semantics for Stryker statuses (Killed/Survived/Timeout/NoCoverage/CompileError/Ignored/RuntimeError).
5. Artifact + hash retention policy compatible with finite CI retention.

## Smallest justified boundary implemented in Pilandok (no duplication)
Pilandok keeps **native engine configuration it already owned** (no second general-purpose harness) and standardizes the **seams a future harness would implement**, all of which already exist:
- **Machine-readable execution manifest** (`manifest.json`): commission, mode, git commit, tools (name+version), SDK, OS, config, per-report SHA-256 + component — engine-agnostic, so a harness can emit the same envelope.
- **Raw artifact preservation**: report JSON (Stryker schema v2) + HTML/MD + logs, committed and artifact-uploaded.
- **Component identity + source fingerprints** in every manifest row (component name + commit).
- **Independent population reconciliation**: `Verify-MutationResults.ps1` validates any producer emitting the manifest contract (it never imports Stryker types; it parses schema-v2 JSON).
- **Replaceable orchestration**: `run-mutation.ps1` (per-mode) + `mutation-ci.yml` (tiered CI) — swapping the engine means replacing the pack step and the report format, not the reconciliation/evidence structure.

## Conclusion
Future Penghou-harness adoption is supported **without duplication**; the five prerequisites above are the only outstanding items, and none blocks this commission (native execution proceeds per commission §9).
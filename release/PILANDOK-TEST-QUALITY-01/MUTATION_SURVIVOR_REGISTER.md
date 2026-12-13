# MUTATION_SURVIVOR_REGISTER.md - PILANDOK-TEST-QUALITY-01

**Required by:** workstation test-quality policy (ANDIRIT-MCP-PROD-01-R1) · **Date:** 2026-12-13 (UTC) · **Machine register:** `survivors/register-<component>.csv` (1 row per mutant) · **Commission record:** D-TQ12, D-TQ13

## Register at a glance (baseline populations, commit `f3feb8e`)

| Component | Survivors | G (behavioural gap) | I (integration-only) | P (platform) | E1 (ConfigureAwait) | E2 (unreachable guard) | E3 (verified equivalent) | T (diagnostic/token) | N (non-contractual) |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| `Pilandok.Execution.Authorization` | 11 (after remediation; 40 at baseline) | 0 | 0 | 0 | 3 | 3 | 3 | 0 | 2 |
| `Pilandok.Execution.Codex` | 359 | 200 | 33 | 43 | 30 | 10 | 0 | 43 | 0 |
| `Pilandok.Planning` | 614 | 332 | 0 | 6 | 64 | 59 | 0 | 153 | 0 |
| `Pilandok.Planning.AI` | 259 | 142 | 0 | 5 | 12 | 39 | 0 | 61 | 0 |
| `Pilandok.Planning.Durable` | 94 | 42 | 0 | 0 | 25 | 10 | 0 | 17 | 0 |
| **Total** | **1 337** | 716 | 33 | 54 | 134 | 121 | 3 | 274 | 2 |

Adjudication level: **exact** for Authorization (every mutant individually justified, D-TQ12 §4); **cluster** for Codex (D-TQ12 §5); **screening** for the Planning components (D-TQ12 §6) - the CSV carries per-mutant classes, the clusters were reviewed by hand. Screening classes are not used to claim equivalence.

## Disposition classes

- **Equivalent (E1/E2/E3)** - accepted only with a mechanism: no `SynchronizationContext` in the test host; state unreachable through public constructors; `Guid.ToString("") == Guid.ToString("D")` verified by execution on .NET 10.
- **Non-contractual (N)** - bytes differ, no contract exists (opaque request-identity formatting). Recorded, not called equivalent.
- **Genuine gap (G)** - reachable and consumer-visible; tracked in D-TQ13 with a witness backlog ID (W-13-xx).
- **Integration-only (I)** - needs a process/file harness; tracked, not excused.
- **Platform (P)** - OS-conditional or platform allowlist; partly addressed by the Windows Codex campaign (D-TQ20 §3).

## Tracked dispositions (open items)

| Register entry | Mutants | Disposition | Owner-facing plan |
|---|---:|---|---|
| Codex `ExecutableAdmission` substitution branches | 25 | **Open S1** | W-13-01 |
| Codex `CodexEnvironmentPolicy` allowlist | 30 | **Open S1** | W-13-02 |
| Codex `CodexExecAdapter` CLI arguments | ~30 | Open S2 | W-13-03 |
| Codex `WorkspacePathResolution` containment | 46 | Open S2 | W-13-04 |
| Planning `CanonicalJsonContentHash` | 46 | Open S2 | W-13-06 |
| Planning `PlanningLoop` | 158 | Open S2 | W-13-07 |
| Planning.AI prompts/decisions | ~220 | Open S2 | W-13-08 |
| Planning.Durable host | 94 | Open S3 | W-13-09 |
| Authorization diagnostic cluster | 29 (baseline) | **Remediated** | 26 tests + 14 controls (D-TQ14) |

Full detail, including per-mutant ids, file, line, mutator, replacement, and source line: `survivors/register-security-authorization.csv`, `register-security-codex.csv`, `register-project-planning.csv`, `register-project-planning-ai.csv`, `register-project-planning-durable.csv`.

## Sampling statement

For Codex and Planning the register was produced by a rule-based classifier (screening) over the native JSON report, then reviewed by hand at cluster level. The known error bar is stated: individual rows may be reclassified on adjudication, but no row is *removed* from the population and no G row is relabelled equivalent without a mechanism argument. Authorization was adjudicated exactly, mutant by mutant.

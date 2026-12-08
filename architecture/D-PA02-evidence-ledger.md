# D-PA02 — Evidence admission ledger

Every row is a claim used elsewhere in this tree. `Verdict` is one of
`confirmed`, `confirmed with caveat`, `refuted`, or `unverified`.

| # | Claim | Source | Verification | Verdict |
| --- | --- | --- | --- | --- |
| E01 | Canonical main is `0303e55` | `git log`, remote refs | `git ls-remote` compared; no drift | confirmed |
| E02 | History contains 8 tags | `git tag --list` | counted | confirmed |
| E03 | Branches are `main`, `guihua/main`, `codex/aaaw-m1-qingniao` | `git branch -a` | listed | confirmed |
| E04 | Package publication is suppressed | `.github/workflows/publish.yml.disabled` | only `ci.yml` is active | confirmed |
| E05 | Baseline builds clean | `logs/baseline-build.log` | `dotnet build Pilandok.slnx -c Release` | confirmed |
| E06 | Test suite has 636 distinct test methods | test sources / run | 467+72+16+81 | confirmed with caveat |
| E07 | Multi-targeting yields 1,191 test executions on this host | `logs/baseline-test.log` | 934+144+32+81 | confirmed |
| E08 | 1,185 pass, 6 skip on this Windows host | `logs/baseline-test.log` | 3 skips per Codex TFM | confirmed |
| E09 | The lifecycle report's "1,119 tests / 4 skipped" is a different count | `LIFECYCLE-01-TERMINAL-REPORT.md` | 1,119 = Codex counted once; 4 = Linux skip set | confirmed with caveat |
| E10 | Guihua core has no project references | csproj scan | `Penghou.Guihua.csproj` has no `ProjectReference` | confirmed |
| E11 | Guihua never references Qingniao | csproj scan | no cross reference in either direction | confirmed |
| E12 | `PlanningStageValidator` owns plan admission | `PlanningStageValidator.cs` | read | confirmed |
| E13 | Qingniao core is process-local and non-durable | `DelegationRuntime.cs:11-19` | read | confirmed |
| E14 | Provider start authorization is mandatory and fail-closed | `InMemoryDelegationCoordinator.cs:1126-1186` | read | confirmed |
| E15 | Admission verification is optional and defaults to admit-all | `DelegationRuntime.cs:27-31` | read | confirmed |
| E16 | Only `SupervisorAction.Approve` is implemented | `SupervisionContracts.cs`, coordinator `:870-874` | read | confirmed |
| E17 | Direct resume is refused by design | coordinator `:628-632` | read | confirmed |
| E18 | The Codex swap tests are skipped for architectural reasons | `CodexWorkspaceTests.cs:241`, `CodexExecAdapterTests.cs:996` | read + git `1bfef09` | confirmed |
| E19 | Launch-time refusal escapes as `UnauthorizedAccessException` | `CodexExecOptions.cs:109-114`, adapter `:322` | X5/X7 experiments | confirmed |
| E20 | Root substitution passes containment | `WorkspacePathResolution` model | X6 experiment | confirmed |
| E21 | Zhinu provides leases, fencing, parked waits, handles, generations | Mamag `docs/semantics.md`, `docs/workflow-authorization.md` | read-only clone | confirmed |
| E22 | Zhinu's latest line is `0.2.0-preview.10`, schema 10, unpublished | Mamag `Directory.Build.props` / changelog | read-only clone | confirmed |
| E23 | `docs/hufu-integration.md` says "pending integration" | file | read; contradicts csproj + source | refuted (stale doc) |
| E24 | `docs/implementation-handoff-plan.md:460` says 45 Codex pass / 2 skips | file | current suite is 72 with 3-4 skips | refuted (stale doc) |
| E25 | The feasibility slice passes 21/21 scenarios | `experiments/.../evidence/latest/results.json` | executed | confirmed |
| E26 | QH-02 experiments X1-X7 match their hypotheses | `qh02-experiment-results.json` | executed | confirmed |
| E27 | Ubuntu regression was not executed locally | this session | only Windows executed | unverified |
| E28 | No external agent workload was run | this session | deterministic fakes only | confirmed |

## Admission rules applied

- A prose claim in `docs/` is admitted only when source agrees.
- A test name is admitted as coverage only when its body actually asserts the
  behaviour (skipped bodies are treated as missing coverage).
- A count is admitted only with its counting rule (distinct methods vs
  per-target executions).
- Anything not executed is marked `unverified`, never inferred as passing.

## Conflict log

| Conflict | Resolution |
| --- | --- |
| "1,119 tests" vs 1,191 executions | Both true under different counting rules; reconciled in D-PA20 |
| "4 skipped" vs 3 observed here | Platform-dependent; Linux skips the two junction tests as well |
| "45 Codex pass / 2 skips" | Stale historical record; not used |
| "Hufu integration pending" | Stale doc; source and csproj show the adapter exists |
| "Approval gate" narrative | True only for checkpoint-scoped resume, not initial start |

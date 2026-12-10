# D-PR114 — Perfect-score scope verification (Qingniao, Abstractions)

- Configs: `stryker.project-qingniao.json` / `stryker.project-abstractions.json`
  mutate the respective project's `**/*.cs` only; solution mode without `test-projects`
  key; MTP runner; the test projects reference the mutated projects (verified in the
  slnx/csproj graph), so the full suite executes per mutant.
- Inventories: qingniao 3,548 created / 2,892 tested / **2,892 killed / 0 survived**;
  abstractions 2,213 / 1,744 / **1,744 killed / 0 survived**. Registers exported to
  `logs/mutation-registers/mutants-project-{qingniao,abstractions}.csv` (all rows
  status=Killed).
- Framework controls exclude a tooling artifact: VsTest runner produced 0 kills under
  xUnit v3; all admitted 100% results are MTP runs with positive manual-defect and
  mutant-detection controls (D-PI117 #2/#3).
- Scope statement: 100% applies **only** to the mutated files of those two projects
  on Windows/net10.0 execution; it is not a repository-wide claim and not proof of
  defect-free code (GP-04). Not re-run (scope discipline §6) — no validity concern
  found: denominators, statuses and configs are internally consistent (D-PR112).

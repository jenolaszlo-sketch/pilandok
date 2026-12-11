# D-PA13 — QH-02 bounded experiments

## Method

Project: `experiments/qh02/Pilandok.Architecture.Qh02` (console, net10.0).
It enumerates and mutates **only** the disposable directory passed on the
command line (`D:\temp\pilandok-arch01\qh02-experiment`) and removes it at the
end. It never touches the repository, the approved root, or a shared path.

Command:

```powershell
dotnet run -c Release -- D:\temp\pilandok-arch01\qh02-experiment
```

Evidence: `experiments/qh02/Pilandok.Architecture.Qh02/bin/Release/net10.0/qh02-experiment-results.json`
and `logs/qh02-experiment.log`.

## Results

| Id | Experiment | Hypothesis | Observed | Match |
| --- | --- | --- | --- | --- |
| X1 | Symlink privilege | creation denied on this host | denied with `IOException` | yes |
| X2 | Junction privilege | creation allowed unprivileged | created via `mklink /J` | yes |
| X3 | Interior junction resolution | resolves to physical target | returned `...\root\real\sub` | yes |
| X4 | Alias swap after admission | not detected | validation succeeded, returned the stored physical path | yes |
| X5 | Stored-component swap | detected, wrong exception | refused with `UnauthorizedAccessException` | yes |
| X6 | Root substitution | not detected | accepted `...\root-substitution-outside\real\sub` | yes |
| X7 | Exception hierarchy | `UnauthorizedAccessException` is not `ArgumentException` | false | yes |

All seven matched; exit code 0.

## Interpretation

### X4 — alias swap is invisible, and harmless

`CodexExecOptions` stores the physically resolved path. Swapping the original
alias afterwards changes nothing the options object will use, so the launch is
not redirected. The skipped test's expectation (refusal) is therefore a
defense-in-depth detection property, not a redirect prevention property.

### X5 — the real defect

When the *still-referenced* path component (or the workspace itself) is
repointed, validation correctly refuses — but throws
`UnauthorizedAccessException`. The adapter catches `ArgumentException`
(`CodexExecAdapter.cs:322`), so the refusal is not mapped to
`codex.workspace-refused`; it escapes as an unmapped exception. The launch is
still refused before spawn (fail-closed), but a host that catches only the
documented provider exception can crash or mishandle it.

### X6 — the residual that matters

Replacing the approved **root** makes both the root and the workspace re-resolve
under the replacement. `IsStrictlyUnder` still holds because the paths agree
with each other, not with the original directory object. Containment by path
string cannot detect this. Closing it requires object identity (volume serial +
file id, or a held handle) and a handle-relative spawn.

## Severity assessment

| Finding | Severity | Reasoning |
| --- | --- | --- |
| Alias swap undetected (X4) | **LOW** | no redirect; defense-in-depth only |
| Broken refusal mapping (X5/X7) | **LOW** (fail-closed) but contract-breaking | refusal still occurs before spawn |
| Root/ancestor substitution (X6) | **MEDIUM** when the root or its parent is writable by the subordinate or by other local users; LOW when ACL-restricted | unprivileged junction creation makes substitution realistic |
| QH-02 as "complete, LOW" | **rejected** | the skip set hides a real mapping defect and an unclosed residual |

## Required remediation (ordered)

1. Map launch refusal to `codex.workspace-refused`
   (catch `UnauthorizedAccessException`, or make validation throw
   `ArgumentException` consistently).
2. Decide R1 vs R2 (D-PA12). If R1, store originals, re-resolve at launch, and
   actually spawn the re-resolved path.
3. Pin root identity at admission and compare at launch.
4. State the ACL precondition explicitly, or reject roots under world-writable
   temp directories.
5. Add a test for root substitution; the current suite has none.

## What is not claimed

- No race-free claim: the check-to-spawn window remains, with or without these
  fixes, until spawn is handle-relative.
- No claim that X1 reflects a code defect; it is a host privilege fact.

# D-PA12 — QH-02: recovering the skipped tests

## What "four skips" actually means

The repository has **5 test methods containing `Assert.Skip`** (7 call sites).
Which ones skip is platform-dependent:

| Host | Skip count per Codex TFM | Methods |
| --- | --- | --- |
| This Windows host (no symlink privilege, junctions allowed) | 3 | `Validate_before_launch_refuses_swapped_link`, `Real_escaping_symlink_rejected_or_skipped`, `StartAsync_refuses_workspace_that_escaped_after_admission` |
| Linux CI | 4 | the two swap stubs above plus `Rejects_escaping_intermediate_junction` and `Accepts_contained_intermediate_junction` |
| Windows runner with symlink privilege | 2 | the two swap stubs |

The earlier "4 skipped" figure is therefore the **Linux** set, not a universal
constant. This reconciles the count without changing any test.

## The methods, exactly

| # | Test | File:line (method / skip) | Skip condition | Nature |
| --- | --- | --- | --- | --- |
| 1 | `Validate_before_launch_refuses_swapped_link` | `tests/Penghou.Qingniao.Codex.Tests/CodexWorkspaceTests.cs:233` / `:241` | unconditional | architectural stub |
| 2 | `StartAsync_refuses_workspace_that_escaped_after_admission` | `tests/Penghou.Qingniao.Codex.Tests/CodexExecAdapterTests.cs:988` / `:996` | unconditional | architectural stub |
| 3 | `Real_escaping_symlink_rejected_or_skipped` | `CodexWorkspaceTests.cs:205` / `:218` | symlink creation denied | environmental |
| 4 | `Rejects_escaping_intermediate_junction` | `CodexWorkspaceTests.cs:271` / `:275`, `:288` | non-Windows or junction denied | environmental |
| 5 | `Accepts_contained_intermediate_junction` | `CodexWorkspaceTests.cs:315` / `:319`, `:331` | non-Windows or junction denied | environmental |

Verbatim skip messages:

1. and 2. `"Symlink swap detection requires storing original paths and re-resolving on validation (architectural change required). Fake-FS units cover the containment logic."`
3. `$"Symlink creation is not permitted here; escape coverage relies on fake-FS units. ({exception.GetType().Name})"`
4. `"Interior-link escape is exercised with a Windows junction; fake-FS units cover the logic."` / `"Junction creation is not permitted here; the escape is verified externally."`
5. `"Interior-link containment is exercised with a Windows junction; fake-FS units cover the logic."` / `"Junction creation is not permitted here; containment is verified externally."`

## What the stubs used to assert

Recovered from the parent of `1bfef09` (the commit that replaced the bodies):

- **Swap test (workspace level):** construct options against `root\link\sub`
  where `link -> root\real`; assert the resolved workspace is `root\real\sub`;
  delete `link`, recreate it pointing at `outside`; assert
  `ValidateWorkspaceBeforeLaunch()` throws.
- **Swap test (adapter level):** same setup; after the swap, `StartAsync` must
  throw `ExternalOperationProviderException` with
  `failure.Code == "codex.workspace-refused"` and `Kind == Transport`, and spawn
  zero processes.

Both stubs described a property the implementation **does not have**: the alias
swap is invisible because the resolved path is stored (D-PA13, X4).

## Environmental vs architectural

| Method | Can it be recovered by changing environment only? |
| --- | --- |
| 3 | yes — run on a host with symlink privilege (Linux CI) |
| 4, 5 | yes — run on Windows with junction support (this host passes both) |
| 1, 2 | **no** — they encode a missing capability |

On this host, methods 3/4/5 behave as follows: 4 and 5 run and pass; 3 still
skips because `Directory.CreateSymbolicLink` fails with `IOException` (X1).
Junction creation via `unprivileged mklink /J` succeeds (X2).

## Recovery requirement

The architectural stubs cannot simply be un-skipped:

- The unresolved body expects refusal on alias swap, but the design stores the
  resolved path and therefore does not follow the alias. Un-skipping as written
  would fail.
- The adapter-level expectation `codex.workspace-refused` is wrong against the
  current code: a real refusal throws `UnauthorizedAccessException`, which the
  adapter does not catch (X5, X7).

Correct recovery is a design decision, not a test edit:

- **Option R1:** store the original inputs and re-resolve them at launch. Then a
  swapped alias is detected. Cost: the launch path must use the re-resolved
  workspace, and the validation result must not be discarded.
- **Option R2:** declare alias-swap non-redirecting (because the resolved path is
  used) and replace the stubs with a test of the *real* residual: substitution
  of the stored component or the root itself (X5, X6).

Either option also requires fixing the exception mapping so a refusal becomes
`codex.workspace-refused`.

## Disposition

`OPEN — no longer LOW.` The skipped tests hide (a) an unimplemented swap
detection property, (b) a broken refusal mapping, and (c) a root-substitution
residual that path-string validation cannot close. See D-PA13 for severity.

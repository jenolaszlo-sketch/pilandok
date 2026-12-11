# D-PA05 — Historical reconciliation

## Commit line at baseline

| Commit | Subject | Architectural relevance |
| --- | --- | --- |
| `5113eb9` | Ensure Guihua publication workflow remains disabled | publication suppression |
| `2d086ef` | Licensing unification (Apache-2.0) | legal baseline |
| `d0b6533` | Unified CI Windows/Ubuntu, temp directory for Codex | explains skip portability |
| `e264fa6` | CI uses `runner.temp` | makes junction tests runnable in CI |
| `cca254e` | Per-component coverage thresholds | quality gate |
| `e4f5546` | Catch `ArgumentException` for workspace refusal | introduced the mapping defect |
| `1bfef09` | Skip unsupported symlink-swap tests | converted two real tests into stubs |
| `0303e55` | `SkipAsync` -> `Skip` | xUnit compatibility |

## Claims inherited from earlier commissions

| Prior claim | Current reality | Disposition |
| --- | --- | --- |
| "1,119 tests, 4 skipped" | 636 distinct methods; 1,191 executions across TFMs; 3 skips per Codex TFM on Windows, 4 on Linux | reconciled, see D-PA20 |
| "45 Codex tests, 2 skips" (handoff plan line 460) | 72 Codex tests; 3-4 skip | stale, superseded |
| "Hufu integration pending" | adapter exists and is tested | stale doc, contradicting source |
| "QH-02 complete: symlink swap detection covered" | two swap tests are stubs; alias swap is undetected by design | **refuted**, see D-PA12 |
| "QH-08 entry gate blocked on Zhinu" | Zhinu now ships handles, parked waits, generations | gate satisfiable, see D-PA14 |
| "Approval gate exists" | only for checkpoint-scoped resume; initial start has no approval gate | narrowed, see D-PA11 |
| "Plan validator owns admission" | true, and the feasibility slice reuses it | confirmed |

## The e4f5546 regression

`CodexExecOptions.ValidateWorkspaceBeforeLaunch` converts `ArgumentException`
into `UnauthorizedAccessException`; `CodexExecAdapter.EnsureWorkspaceForLaunch`
catches `ArgumentException`. The two types are siblings under
`SystemException`, so a genuine launch refusal escapes unmapped. The change was
made to fix a different test and was never covered because the covering test was
already skipped. This is the clearest evidence that the skip set hides a defect
rather than an unimplemented nicety.

## The 1bfef09 conversion

Two tests that previously exercised a real swap were replaced with
`Assert.Skip`. Their bodies were removed, so the repository no longer contains
an executable statement of the property they guarded. Recovery is therefore an
investigation (D-PA12), not a re-enable.

## What survived

- Guihua's admission model (kind flow, acyclicity, revision pinning) is intact
  and reusable as-is.
- Qingniao's lifecycle, revision fencing, and fail-closed start gate are intact.
- Zhinu's durable semantics are intact and are the correct substrate.

## What must be rewritten in prose

- `docs/hufu-integration.md` status line.
- `docs/implementation-handoff-plan.md` test counts.
- Any statement implying a global approval gate on first dispatch.
- Any statement implying Qingniao is durable by itself.

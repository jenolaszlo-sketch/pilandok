# D10 — Windows Infrastructure Investigation Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01**

## 1. The questions, answered

| Question | Answer |
|----------|--------|
| Engine termination state | **Completed normally.** Stryker reported 1353 mutants, 901 to test, and a final score of 80.69 % at `16:53:00Z`. |
| Last observed successful workflow operation before the hang | `dotnet tool restore` → `Restore was successful.`; the last line the runner log captured is `16:15:49`. |
| Was the mutation report completely written? | **Yes.** All three reports exist, the JSON parses to 1353 mutants with 0 unparsed, and the HTML/MD are complete. |
| Artifact publication and integrity | **Published and verified.** `mutation-campaign-scratch-50097967154`, 530 365 bytes, SHA-256 `f9641e16…bae2`, recomputed locally and equal to the digest printed in the job log. |
| Which subsequent operation was expected? | `Retention-Step` inside `run-mutation.ps1`: copy `StrykerOutput/<latest>` into `logs/mutation/reports-security-codex`, then **print `exit=$engineExit` and `runner-exit=$engineExit` to the log**, then build the engine manifest, then `exit $engineExit`. |
| Did reconciliation execute? | **No.** Step `Independent reconciliation` is `skipped`. |
| Cancellation chronology | job start `16:13:28Z` → engine `16:15:50Z` → engine finish `16:53:00Z` → **silence for 5 h 20 m** → `22:13:33Z` `##[error]The operation was canceled.` → cleanup. |
| Does existing evidence support a specific root cause? | **A specific, evidence-backed proximate cause is identifiable; a root cause in the *test-host process tree* is not.** See §3. |

## 2. The decisive evidence

The runner log's **last captured line before the hang is `16:15:49Z`**, i.e. the
`dotnet tool restore` output. The runner log never captured the engine's own
output at all, even though the engine was redirected to a *file*
(`stryker-security-codex-20261217-161545.log.engine.out`, 6812 bytes, complete).

Therefore the script hung **inside `Invoke-Engine`**, at:

```powershell
$proc = Start-Process -FilePath 'dotnet' -ArgumentList $EngineArgs -NoNewWindow `
    -RedirectStandardOutput $out -RedirectStandardError ($out + '.err') -Wait -PassThru
Get-Content $out | Tee-Object -FilePath $log -Append     # <-- never reached
```

Everything after that line — the `Tee-Object`, `Retention-Step`, the manifest
block, `runner-exit=` — never executed. That is why the log stops at `16:15:49`,
why `runner-exit=` is absent from the log, and why **no engine-issued manifest
exists for the Windows run**. The three facts are consistent with exactly one
conclusion: `Start-Process … -Wait` did not return.

## 3. Proximate cause: `Process.WaitForExit()` blocks on an inherited handle

`Start-Process -Wait` uses `Process.WaitForExit()`, which waits for the process
to exit **and for its redirected output stream to close**. The redirection was
implemented by the script's own comment as the fix for exactly this class of bug:

> "A `dotnet … | Tee-Object` pipeline can hang forever on Windows when a
> grandchild process inherits the stdout handle after the engine exits … File
> redirection detaches the engine from any pipe, so `$proc.ExitCode` is available
> immediately after `-Wait`"

That reasoning is **partly correct and partly wrong**. File redirection does
detach the process from a *pipe*, but it does **not** stop grandchildren from
inheriting the *file handle*. `dotnet-stryker` spawns `dotnet test`/MTP test hosts;
those are grandchildren of the redirected `dotnet` process. When a test host
outlives the engine, the stdout handle it inherited stays open and
`WaitForExit()` never returns — while the engine, the reports, and everything the
engine itself needed are all complete.

This is the **same failure signature as the historical Windows run
`49152301586`** recorded in the script's own comment (engine finished 19:57:23Z,
step still `in_progress` at cancellation), where the predecessor's fix was
implemented. The fix did not work: run `50097967154` reproduces the same class of
hang, 47 minutes after the engine rather than 52.

## 4. What this does **not** establish

| Not established | Why |
|-----------------|-----|
| That a specific grandchild held the handle | no process tree was captured; no `handle.exe`/`Get-Process` snapshot exists |
| That the hang is in `WaitForExit` rather than `Get-Content \| Tee-Object` | both are after `Start-Process`; the log cannot distinguish them without instrumentation |
| Whether the hang is deterministic or intermittent | one Windows occurrence plus one historical occurrence; both hung, but n is 2 |
| That the engine's own exit code was non-zero | the exit code was never captured (`exit=` never printed) |

**Therefore: a specific root cause is NOT established.** The proximate cause —
`Start-Process -Wait` not returning — is evidence-backed. The underlying cause —
which descendant held the handle — is not.

No root cause is inferred from elapsed time alone.

## 5. Structural defect in the workflow, independent of the hang

Step `Independent reconciliation` has **no `if: always()`**:

```yaml
- name: Independent reconciliation
  run: |
    pwsh -File mutation/Verify-MutationResults.ps1 -LogDir $dir -ExpectedCommit ${{ github.sha }}
```

Steps `Upload raw mutation reports` and `Upload engine scratch fallback` both
carry `if: always()` — the reconciliation step does not. So if the mutation step
fails, reconciliation is skipped and the campaign publishes a report that no
independent verifier ever checked. That is exactly what happened here.

This is a **finding about the qualification pipeline itself**, not about Windows.

## 6. Minimum diagnostic instrumentation required for a subsequent commission

1. **Do not use `Start-Process -Wait` with redirection.** Use `-PassThru` and
   poll `$proc.HasExited` with a bounded `Wait-Process -Timeout`, reading
   `$proc.ExitCode` afterwards; or invoke the engine directly with `&` and
   `2>&1 | Tee-Object` in a child scope. Either way the runner must proceed.
2. **Log the descendant process tree at hang time**: on cancellation, dump
   `Get-Process -Name dotnet*` and `Get-CimInstance Win32_Process` with parent PIDs,
   plus any open handle holders, to the job log.
3. **Add `if: always()` to the reconciliation and baseline-regression steps**, so
   a failing campaign is reconciled rather than silently published unreconciled.
4. **Bound the whole campaign step** with a job-level `timeout-minutes` and an
   explicit failure message, so a 5 h 20 m hang is reported as an infrastructure
   failure rather than as a silent cancellation.
5. **Capture `dotnet --version` into the log** so the toolchain default is
   recorded on both platforms.

## 7. Consequence for the Windows measurement

The Windows campaign's *measurement* is intact and arithmetically verified. The
Windows campaign's *qualification* is not: no reconciliation, no regression
check, no engine manifest, no repeat. Any Windows DKR quoted today must be
labelled "measured, unreconciled, single-run".

Bounded local reproduction was **not** performed: reproducing the hang requires
spawning a Windows test-host process tree, which this commission treats as not
resource-safe and not necessary once the `-Wait` mechanism is identified.
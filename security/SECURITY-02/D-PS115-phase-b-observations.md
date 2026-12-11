# D-PS115 — Phase B negative controls: observations

Run: `2026-12-09T07:04:18Z`, runtime 8.0.31, Windows 10.0.26300, baseline
`366fe2d3de54fd617736c5b73855fd4b2d1469f8`. Log SHA-256
`EA581FE21DF9EF156632E68498E7BB349B3FD0E44AC5B1A483E65601B8A2928A`.

## Observations

| ID | Baseline observation (verbatim, abbreviated) | Candidate invariant |
| --- | --- | --- |
| N1 | Bare name accepted; admission resolved `path-a\sec02-shim.exe` (content A), spawn selected `path-b\sec02-shim.exe` (content B); 1 spawn; “the launched program is chosen by PATH at spawn, not by admission; no re-verification exists” | Admission pins the resolved object + SHA-256; a changed resolution/object/content refuses with 0 spawns (SEC24/SEC21/SEC21b) |
| N2 | Any caller path accepted; `path-validated-or-allowlisted=false`; spawned the supplied `...\outside-root\anything.bin` | Executable path is host configuration, admitted and re-verified; caller input cannot choose it |
| N3 | Real child: canary present `True`, `PATH` present, **62 variables**; “receives the full ambient environment, including secrets” | Default allowlist environment; canary absent in the real child (SEC27r); `PATH` retained |
| N4 | `argv-contains-prompt=True`, argv ends with `sec02-secret-prompt-line-one`; “visible in process listings” | Prompt absent from argv; `-` sentinel + stdin (SEC31/SEC31r) |
| N5 | `{not json` → `Unknown(type='')`, then completion → state `Succeeded`, no failure code | Malformed → `codex.protocol-malformed`, `Failed`, first failure wins (SEC33/SEC34) |
| N5b | `{"type":42}` → parser threw `InvalidOperationException` | Total parser → `Malformed`, no throw (parser tests) |
| N6 | Cancel threw `Win32Exception`; state after cancel `Running`; no failure code | Kill failure recorded `codex.kill-failed`, state `Unknown`, report `KillRequestedUnconfirmed` (SEC36) |
| N7 | No run-deadline option; after 2 s `Running`, no failure; only external cancel produced `Cancelled` | `MaxRunDuration` from launch; `codex.deadline-exceeded`, kill, bounded terminal state (SEC37/SEC37b) |
| N8 | Announced `workspace-b`, authority resolved `workspace-a`, status `Permitted`, authority contacted once | Ordinal workspace comparison against host-resolved binding; `qingniao.start-workspace-mismatch` before authority contact (Hufu authorizer tests) |
| N9 | `hufu-context-v1` resolves **without** expected delegation; subject `delegation` | v2 with expected delegation + generation; v1 refused, foreign/stale refused (attachment tests) |

## Negative-control result

Every finding F1–F7 has at least one baseline observation that demonstrates the
defect, and at least one candidate control that fails the baseline behaviour
and passes the candidate. The controls are therefore not tests written to fit
the implementation; they are reproductions of admitted defects.

## Disposal

The worktree is disposable and is removed after the evidence is admitted
(D-PS134). The baseline commit remains reachable from `main` and from the
remote, so removing the worktree cannot lose it.

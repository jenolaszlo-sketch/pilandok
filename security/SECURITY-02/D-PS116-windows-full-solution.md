# D-PS116 — Integrated qualification: Windows full solution

## Command

```
dotnet test Pilandok.slnx -c Release
```

with `TEMP=TMP=D:\temp\pilandok-sec02\tmp` (the host's `C:\Windows\TEMP` is
restricted for the build account; see D-PS131).

## Result at the final code tree (`d6f6f16`)

| Assembly | net8.0 | net10.0 |
| --- | --- | --- |
| Penghou.Qingniao.Codex.Tests | 127 | 127 |
| Penghou.Qingniao.Tests | 467 | 467 |
| Penghou.Qingniao.Hufu.Tests | 22 | 22 |
| Penghou.Guihua.Tests | — | 55 |
| Penghou.Guihua.Baize.Tests | — | 20 |
| Penghou.Guihua.Zhinu.Tests | — | 6 |

**1,313 executions, 0 failed, 0 skipped**, exit 0. Log:
`full-solution-tests.log`.

## What this covers

- All pre-existing suites, so the F1–F7 changes did not regress unrelated
  components.
- The QH-02 workspace-boundary suite inside `Penghou.Qingniao.Tests`, including
  the unauthorised-workspace refusal mapped to `codex.workspace-refused` with
  zero provider side effects.
- The 127-test Codex security suite and the 22-test Hufu suite on both TFMs.

## Note on concurrency

A parallel `dotnet pack` and coverage run once produced transient
`NETSDK1064` package-resolution errors. Restoring and running the tools
sequentially cleared them; all final numbers above come from sequential runs.
This is recorded as an environment/tooling incident, not a product defect.

# D-PS103 — Regression baseline verification

The owner required the baseline to be verified rather than assumed. Three
measurements were taken, all executable.

## At the unqualified checkpoint (`e8a405a`)

```
dotnet test tests/Penghou.Qingniao.Codex.Tests -c Release -f net8.0
dotnet test tests/Penghou.Qingniao.Codex.Tests -c Release -f net10.0
```

Result: **95 passed, 0 failed, 0 skipped** on each TFM. The 95 were the
pre-existing 93 plus the two parser tests updated by F4. This confirmed that
the checkpoint did not regress the predecessor's Codex suite before further
hardening was layered on.

## At the final code tree (`d6f6f16`)

```
dotnet test Pilandok.slnx -c Release
```

| Assembly | net8.0 | net10.0 |
| --- | --- | --- |
| Penghou.Qingniao.Codex.Tests | 127 | 127 |
| Penghou.Qingniao.Tests | 467 | 467 |
| Penghou.Qingniao.Hufu.Tests | 22 | 22 |
| Penghou.Guihua.Tests | — | 55 |
| Penghou.Guihua.Baize.Tests | — | 20 |
| Penghou.Guihua.Zhinu.Tests | — | 6 |

**1,313 executions, 0 failed, 0 skipped.** The same numbers were reproduced
on the Linux `.NET 10` leg (WSL Ubuntu) for Codex (127), Hufu (22), and the
runtime suite (467).

## Why the counts differ from the checkpoint

The Codex suite grew from 95 to 127: 32 new controls (SEC21–SEC42, including
blocked-stdin, continuous-output, link-substitution and re-admission variants)
plus 7 F7 unit controls in the Hufu project. The increase is additive; no
pre-existing test was deleted or weakened. F4's parser changes updated two
existing expectations rather than removing coverage.

## QH-02 continuity

The QH-02 workspace-boundary behaviour is exercised inside the 467
`Penghou.Qingniao` executions (the coordinator/store suite includes the
refusal → `codex.workspace-refused` path with zero provider side effects).
Those executions are green on both TFMs in the same run, so QH-02 was not
regressed by F1–F7. The SECURITY-01 negative controls are re-exercised in
D-PS120 against the admitted historical baseline rather than against the
candidate alone.

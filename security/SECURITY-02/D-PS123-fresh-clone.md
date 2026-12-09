# D-PS123 — Fresh-clone recovery

## Purpose

Prove the pushed branch is self-contained: a machine with only the remote can
clone it and reproduce a green full-solution run, with no reliance on local
untracked files, uncommitted changes, or a warmed build tree.

## Procedure

```
git clone --branch commission/pilandok-security-02 --single-branch \
  https://github.com/jenolaszlo-sketch/pilandok.git \
  D:\temp\pilandok-sec02\fresh-clone-final
cd D:\temp\pilandok-sec02\fresh-clone-final
git rev-parse HEAD
dotnet test Pilandok.slnx -c Release
```

with `TEMP=TMP=D:\temp\pilandok-sec02\tmp`.

## Result

- `clone-exit=0`
- HEAD `d6f6f16353237b78185889869872af6f500efb1d` — the final code commit
- `test-exit=0`
- All suites green: Codex 127/127 on net8.0 and net10.0, Qingniao 467/467 on
  both, Hufu 22/22 on both, Guihua 55/20/6 on net10.0 — **1,313 executions,
  0 failed, 0 skipped**.

Log: `fresh-clone-final.log`, SHA-256
`C3D81614900A6442188E6766EB9064CD60F3E24D4B4A825E149902A6EEE91BE2`.

## Why it matters

The evidence documents are committed and pushed with the code, so the clone
contains the same tree that the hosted CI runs. Nothing in the qualification
depends on the working clone's uncommitted state or on the baseline worktree.

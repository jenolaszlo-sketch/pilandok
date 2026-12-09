# D-PS117 — Integrated qualification: Linux

## Environment

- WSL2 Ubuntu, kernel 6.6.114.1-microsoft-standard-WSL2, .NET SDK 10.0.114.
- Repository mounted at `/mnt/d/temp/pilandok-g5/pilandok`.
- `TEMP=TMP=/tmp/sec02` (WSL has no `/mnt/c/Windows/TEMP` restriction).
- Only the .NET 10 SDK is installed, so local WSL evidence is `net10.0` only.

## Result at the final code tree (`d6f6f16`)

| Suite | Result |
| --- | --- |
| Penghou.Qingniao.Codex.Tests (`-f net10.0`) | 127 passed, 0 failed, 0 skipped |
| Penghou.Qingniao.Hufu.Tests (`-f net10.0`) | 22 passed, 0 failed, 0 skipped (at `21f49b4`; sources unchanged since) |
| Penghou.Qingniao.Tests (`-f net10.0`) | 467 passed, 0 failed, 0 skipped (at `21f49b4`; sources unchanged since) |

Logs: `codex-wsl-ubuntu.log`, `hufu-wsl-ubuntu.log`,
`qingniao-wsl-ubuntu.log`.

The Linux leg matters for F1 link substitution (SEC21c creates a symlink and
expects refusal) and for path/identity behaviour that differs from Windows.

## Authoritative Linux gate

A local WSL2 run is supplementary. The authoritative Linux qualification is
hosted `ubuntu-latest` CI on the same head (D-PS122); it installs both .NET 8
and .NET 10 and runs the full solution with the repository's own temp
preparation.

## Limitation

No native Ubuntu host is available on this workstation, and WSL carries only
.NET 10. This limitation is recorded rather than hidden; the hosted runner
closes it.

# D-PI137 — Phase H release artifact inventory and hashes

Pack command: `dotnet pack Pilandok.slnx -c Release
-p:PackageVersion=0.1.0-preview.7.local -o D:\temp\pilandok-int01\pack-h`
(local-only suffix keeps artifacts distinguishable from anything publishable;
proposed public version is `0.1.0-preview.7`, D-PI134).

Seven packages packed, exit 0 (`logs/integ-pack-h.log`); SHA-256 from
`logs/integ-pack-h-hashes.txt`:

| Package | File | SHA-256 | Size |
| --- | --- | --- | --- |
| Penghou.Qingniao.Abstractions | Penghou.Qingniao.Abstractions.0.1.0-preview.7.local.nupkg | 3245EF085BDCDD4CCE2AA1F6096915189AFA43786ED56ABC5D743E8070DF8CCD | 192.1KB |
| Penghou.Qingniao | Penghou.Qingniao.0.1.0-preview.7.local.nupkg | 9307FA825D4112F9C68649FEFA98ED02815FC1FAC7D716743E890429D04BFD9E | 208.4KB |
| Penghou.Qingniao.Codex | Penghou.Qingniao.Codex.0.1.0-preview.7.local.nupkg | BE53EC1A673A60A27FA414BED5388B6D63CDE7DA10EFBB0496B45DBFA18C4CB | 113.9KB |
| Penghou.Qingniao.Hufu | Penghou.Qingniao.Hufu.0.1.0-preview.7.local.nupkg | 15F92AD2FA6A4BADAEF41FEF3ADCBB2C85ABEB8C5DEA4DC15C2459E3F25765E2 | 27.7KB |
| Penghou.Guihua | Penghou.Guihua.0.1.0-preview.7.local.nupkg | 1D5376FC66AE29D262F19AEF63E94F34FE8A97F6AF5BFE2FDE0A8059B05DA23F | 174.7KB |
| Penghou.Guihua.Zhinu | Penghou.Guihua.Zhinu.0.1.0-preview.7.local.nupkg | 7E92F4426C35705073F3068DBE64AA3F4099BDB3D88D2D69C199A4CA403A9839 | 34.7KB |
| Penghou.Guihua.Baize | Penghou.Guihua.Baize.0.1.0-preview.7.local.nupkg | 63250FA42EBB52BD42056149E8B217DD15A0661B0D8BE19BA442918D9E8EAE48 | 90.5KB |

All TFMs net8.0;net10.0, Apache-2.0, SourceLink + snupkg. No credentials,
test infrastructure, mutants, or machine-specific files in any package
(verified by pack inventory in `integ-pack-h.log`).

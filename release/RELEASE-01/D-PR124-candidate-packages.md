# D-PR124 — Candidate package set at the public version (0.1.0-preview.7)

`dotnet pack Pilandok.slnx -c Release -o D:\temp\pilandok-rel01\feed` → exit 0
(log `logs/rel01-pack-e.log`). Exactly 7 nupkg + 7 snupkg produced, all at
`0.1.0-preview.7` (no `.local`):

| Package | SHA-256 (nupkg) | Size |
| --- | --- | --- |
| Penghou.Qingniao.Abstractions.0.1.0-preview.7.nupkg | `AEBE7201B979AC187575CA22BBD0BD93230234C07F0BCD144710A15DC9851112` | 192.1 KB |
| Penghou.Qingniao.0.1.0-preview.7.nupkg | `57D073AA95B1CEE9D8D62089F50826E0510DEAC4064CD11AB7099CE772FF7945` | 208.4 KB |
| Penghou.Qingniao.Codex.0.1.0-preview.7.nupkg | `A4340DB651A1EA75555AC8DF44BE86D2A75A424A411AC9764AC87FECA5B5169E` | 113.9 KB |
| Penghou.Qingniao.Hufu.0.1.0-preview.7.nupkg | `E25402237F8C44462477E1E16896AC793AC7DB7C2C29568314593EE11249BD1B` | 27.7 KB |
| Penghou.Guihua.0.1.0-preview.7.nupkg | `6EB91462D0E8FC4CBF77D93F084CDEDF1B2F99BF54CE922A9B301811CC705721` | 174.6 KB |
| Penghou.Guihua.Zhinu.0.1.0-preview.7.nupkg | `F431D584D18D7C9E7C71042C690C7B7FC2421DA2472B64B07F414E890DD9D1D3` | 34.7 KB |
| Penghou.Guihua.Baize.0.1.0-preview.7.nupkg | `4084516D6B9F2EE2081B07D22509FB323482442528C0559A159C3A5FEFD08E15` | 90.4 KB |

Full lists incl. snupkg hashes: `logs/feed-hashes/nupkg-sha256.txt`,
`logs/feed-hashes/snupkg-sha256.txt`, `logs/rel01-pack-e-hashes.txt`.

The feed is a **local isolated folder feed** (`D:\temp\pilandok-rel01\feed`), used only
via an isolated NuGet.config in Phase F consumers. Nothing was pushed to any remote feed.

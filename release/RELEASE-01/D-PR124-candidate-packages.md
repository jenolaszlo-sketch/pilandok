# D-PR124 — Candidate package set at the public version (0.1.0-preview.7)

`dotnet pack Pilandok.slnx -c Release -o D:\temp\pilandok-rel01\feed` → exit 0
(log `logs/rel01-pack-e.log`). Exactly 7 nupkg + 7 snupkg produced, all at
`0.1.0-preview.7` (no `.local`):

| Package | SHA-256 (nupkg) | Size |
| --- | --- | --- |
| Penghou.Qingniao.Abstractions.0.1.0-preview.7.nupkg | `318CC38DF43B790418948213B07158003FFB0BDC51B7D516548FF4EE3552FC79` | 192.3 KB |
| Penghou.Qingniao.0.1.0-preview.7.nupkg | `4289A3E91D4970D3DA72AD999F1BE1A6F8DDA1048FFEA69D9C01CBD381111B58` | 208.6 KB |
| Penghou.Qingniao.Codex.0.1.0-preview.7.nupkg | `DA19896A8D54E45C15F1FB8657A1F89CF1B40FDA004C1C335D318E5D84305D6E` | 114.1 KB |
| Penghou.Qingniao.Hufu.0.1.0-preview.7.nupkg | `B739731A25F2EDCDEA05950653FFB6DD111EBD45FCBBB9B231D1EE9103B92F46` | 27.9 KB |
| Penghou.Guihua.0.1.0-preview.7.nupkg | `DD1E3E2B4B8BD70903943B195189922257329315AFF066701E02B478A001F6D9` | 174.6 KB |
| Penghou.Guihua.Zhinu.0.1.0-preview.7.nupkg | `9CDADAED8716AAE451A72DD339892F167C8580985C94D80A04DAE956B645E516` | 34.7 KB |
| Penghou.Guihua.Baize.0.1.0-preview.7.nupkg | `7F0E63ED6EAFD6009405A97FD86DBBA94F326FCB1D7845583C83D87B9EF051C0` | 90.5 KB |

(Final pack after the README release-prep edits of D-PR123, so the packed README matches
the committed tree; hashes above are the sealed candidate set.)

Full lists incl. snupkg hashes: `logs/feed-hashes/nupkg-sha256.txt`,
`logs/feed-hashes/snupkg-sha256.txt`, `logs/rel01-pack-e-hashes.txt`.

The feed is a **local isolated folder feed** (`D:\temp\pilandok-rel01\feed`), used only
via an isolated NuGet.config in Phase F consumers. Nothing was pushed to any remote feed.

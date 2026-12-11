# D-PS120 — Integrated qualification: package pack

## Command

```
dotnet pack Pilandok.slnx -c Release \
  --output D:\temp\pilandok-sec02\artifacts \
  -p:PackageVersion=0.0.0-sec02.local
```

## Result at the final code tree (`d6f6f16`)

Seven `.nupkg` artifacts, both TFMs where the project multi-targets:

| Package | SHA-256 |
| --- | --- |
| Penghou.Guihua.0.0.0-sec02.local.nupkg | `AAD94EC1AB9356AD682655FDC37BD611110511C4B158993A235AAB830E2A211A` |
| Penghou.Guihua.Baize.0.0.0-sec02.local.nupkg | `DEC98DF57075CC76D8C779303E1C971F7606EE346898B89C8B86B5391053F16A` |
| Penghou.Guihua.Zhinu.0.0.0-sec02.local.nupkg | `2BAE5AA8429B3C46D33939D31C0E517F73AE804219A4C331C4B1FC86D1EE9729` |
| Penghou.Qingniao.0.0.0-sec02.local.nupkg | `1CF7BEED563FC3FDDE0D1ADA64D2803920421BD6B4C912DA3A1D8D10D605512A` |
| Penghou.Qingniao.Abstractions.0.0.0-sec02.local.nupkg | `1D24B848437E5489E4EDB4276D6670816068EC200BA408D02DF14E287CAFEC13` |
| Penghou.Qingniao.Codex.0.0.0-sec02.local.nupkg | `1037F630995EE3F243BB3DE247B391D2A95BFA7C76BFB211638C4AAF556A5A3C` |
| Penghou.Qingniao.Hufu.0.0.0-sec02.local.nupkg | `34D4CAB4CC56A1AE6541BD807CFC0733C609F683C4CD484C95EA9AF767E470E9` |

Symbol packages (`.snupkg`) are produced alongside. Logs: `pack.log`.

## Scope

- The version is a local qualification version (`0.0.0-sec02.local`); nothing is
  published, pushed to a feed, or tagged.
- The pack includes the F1–F7 source and the updated package XML docs, which is
  why the independent consumer can reference `PromptViaStandardInput`,
  `Environment`, `MaxRunDuration`, `TryParse`, and the bound attachment
  through packages alone.

## Incident

A first pack launched in parallel with a coverage run failed with transient
`NETSDK1064` (package “not found” after a concurrent restore) and produced only
five of seven packages. The tools were run sequentially after
`dotnet restore Pilandok.slnx`; the second run produced all seven with exit 0.
The five-package partial output was overwritten, not cited.

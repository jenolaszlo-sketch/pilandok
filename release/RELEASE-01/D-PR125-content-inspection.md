# D-PR125 — Package content inspection and canary scan

Every nupkg expanded and inspected (`logs/inspection.txt`):

- **Identity**: nuspec `id` = expected package ID; `version` = `0.1.0-preview.7` on all 7
  (`version-in-nuspec-check: OK`); no `.local` anywhere.
- **License**: `<license type="expression">Apache-2.0</license>` on all 7.
- **Repository URL**: `https://github.com/jenolaszlo-sketch/pilandok` on all 7 (guihua
  stale pointer corrected in D-PR123).
- **Dependencies** (nuspec, per TFM net8.0 + net10.0): internal refs packed as
  same-version `0.1.0-preview.7` package deps (Guihua→Guihua in Zhinu/Baize;
  Abstractions in Qingniao/Codex/Hufu; Qingniao in Hufu); external pins unchanged and
  publicly resolvable (Fuwen .11, Fuwen.Compiler .11, Fuwen.Zhinu .11, Hufu .10,
  Zhinu .14, Baize* .6, Scriban 7.2.5). Matches D-PR121 closure exactly. No project
  references leak into packages.
- **Payload**: exactly `lib\net8.0\<asm>.dll` + `lib\net10.0\<asm>.dll` + README.md +
  nuspec + standard OPC parts; nothing else (no tools/, no build/ transitivity, no
  src/). Symbol packages separate (snupkg).
- **Canary scan** (all non-binary entries, byte-level reads): patterns for absolute
  workstation paths (`D:\`, `C:\`, `/home/`, `/root/`), `.local` versions, password /
  API-key assignments, private-key blocks → **CLEAN on all 7** after the D-PR123 README
  fix. The one real hit found pre-fix (root README line 151 local backup path, packed
  into the 4 Qingniao packages) was remediated and re-verified clean.
- Initial scan flagged `[Content_Types].xml` via a PowerShell wildcard path artifact;
  direct byte-level read confirmed that file is the standard 590-byte OPC manifest,
  clean.

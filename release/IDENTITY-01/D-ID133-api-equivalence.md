# D-ID133 — Public API equivalence, old vs new identity (Phase G)

Method (MetadataLoadContext dumper, same tool as RELEASE-01):

1. **Old**: pristine `git worktree` of the sealed RELEASE-01 head
   `1ac6addc71313426cecff26a0882c48d459cb1cf` (`D:\temp\pilandok-id01\pilandok-old`),
   built Release net10.0, the 7 production assemblies collected to `old-libs/`.
2. **New**: the 7 `Pilandok.*.dll` from the identity branch build (`new-libs/`).
3. Both dumped to sorted signature lists (`logs/api-old-mapped-20261211.txt`,
   `logs/api-new-20261211.txt`); the normative mapping was applied to the old
   dump with the same ordered rules as Phase D.

Result (`logs/api-equivalence-diff-20261211.log`):

```
mapped-old lines: 3572   new lines: 3572
only in mapped-old: 0
only in new:        0
```

All 7 assembly headers map 1:1 (`Penghou.Qingniao.Hufu` →
`Pilandok.Execution.Authorization`, etc.). **The public API surface is exactly
equivalent under the identity mapping — zero signature drift.** (An earlier
diff against stale RELEASE-01 preview.6 libs showed feature-level differences;
that comparison was discarded and redone against the sealed head, which is the
correct baseline.)

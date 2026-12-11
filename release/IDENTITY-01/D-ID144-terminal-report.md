# D-ID144 — Terminal report (PILANDOK-IDENTITY-01), Phase H

Date: 2026-12-11. Branch `commission/pilandok-identity-01`, head at seal (see
D-ID145). Base: sealed RELEASE-01 head `1ac6addc71313426cecff26a0882c48d459cb1cf`.

## 20 mandated items

1. **Commission scope honored**: identity-only migration (package IDs, assemblies,
   namespaces, project/dir/file names, refs, PublicAPI files, docs/install,
   workflows) — no functional change anywhere (diffs are `git mv` + mechanical
   identifier replacement + metadata/docs).
2. **Normative mapping applied 1:1** to all 7 packages: Abstractions→
   `Pilandok.Execution.Abstractions`, Qingniao→`Pilandok.Execution`,
   Codex→`Pilandok.Execution.Codex`, Hufu→`Pilandok.Execution.Authorization`,
   Guihua→`Pilandok.Planning`, Baize→`Pilandok.Planning.AI`,
   Zhinu→`Pilandok.Planning.Durable` (D-ID111, D-ID117).
3. **External dependencies NOT renamed**: `Penghou.Fuwen*`, `Penghou.Baize*`,
   `Penghou.Zhinu*`, `Penghou.Hufu`, `Scriban` — verified in packed nuspecs
   (D-ID128).
4. **Adapter honesty kept**: Codex=Codex CLI, Authorization=Hufu, AI=Baize,
   Durable=Zhinu (D-ID116, D-ID121).
5. **Persisted contract strings KEEP old values** (constraint 14): `qingniao.*`,
   `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context`, workflow name
   `"qingniao"`, `.qingniao-case-*` — inventoried with locations in D-ID116;
   proven live by consumer round-trip (D-ID134).
6. **Sealed RELEASE-01 branch unmodified**: `commission/pilandok-release-01`
   still `1ac6add…` (ls-remote at seal, D-ID139/D-ID145).
7. **No merge to main; no publish/tags/releases**: main still `0303e55e…`;
   no new tags; no releases; feed stayed local (D-ID145 withhold check).
8. **No workflow activation**: `publish.yml.disabled` + `mutation.yml.disabled`
   remain `.disabled`; only the pre-existing active `ci.yml` ran.
9. **PRs #1–#4 untouched** (all open drafts); only new draft **PR #5** created
   as qualification vehicle (D-ID137, D-ID142).
10. **No external repo changes** (Penghou Fuwen/Baize/Zhinu/Hufu untouched);
    no history rewrite (all moves are renames on a new branch; no force-push).
11. **Build green**: Release 0 warnings / 0 errors on net8.0 + net10.0, three
    times (working clone ×2, fresh clone) (D-ID114, D-ID132, D-ID138).
12. **Tests equal baseline**: 1,341 passed / 0 failed / 0 skipped, identical
    per-assembly distribution, on working clone and fresh clone (D-ID132,
    D-ID138).
13. **Public API equivalence**: sealed-head old vs new, mapping applied —
    0 differing lines out of 3,572; 7/7 assembly headers map 1:1 (D-ID133).
14. **Package-only consumption works**: 24/24 checks per TFM (net8.0, net10.0)
    against the isolated feed containing only the 7 new packages; all assemblies
    report `0.1.0-preview.7` (D-ID134).
15. **Negative controls pass**: legacy IDs unresolvable at preview.7 (NU1102),
    mixed old+new identity fails restore explicitly (NU1102), publish integrity
    guard fires on missing artifact (NC-F1..F3, NC-G1/NC-G2) (D-ID129, D-ID134).
16. **Security semantics preserved**: Authorization 29×2 + Codex 134×2 tests
    unchanged; security experiment builds; no control weakened; M2 paths renamed
    only (D-ID135).
17. **Mutation continuity**: M1 smoke reproduced at 80.85% (identical to
    RELEASE-01); configs renamed; guihua 44.69% debt transferred to
    Pilandok.Planning scope; P0=0 (D-ID136).
18. **Hosted CI green on both OS** at the pushed head: run 48738365191 success,
    check-runs 149824242023 (ubuntu) / 149824242595 (windows) success; final
    head receipt recorded in D-ID145 (D-ID137, D-ID145).
19. **Fresh-clone recovery**: clone of pushed branch builds 0/0 and tests
    1,341/0; in-tree identity checker PASS (D-ID138, D-ID139).
20. **Evidence sealed + integrity extended**: `release/IDENTITY-01/` in the
    branch (D-ID101–D-ID145 + logs + tools), mirrored to
    `D:\projects\pilandok\release\IDENTITY-01\`, `INTEGRITY-MANIFEST.md`
    extended with the `## PILANDOK-IDENTITY-01 Evidence` section and all rows
    recompute-verified (D-ID145).

## Terminal disposition

**Disposition B — migration complete and fully qualified; publication,
workflow activation, repo-metadata change, and PR dispositions remain withheld
at the owner gate (decisions listed in D-ID143).**

(Exactly one disposition is issued. A = unqualified completion incl. publication
— not available under the withholds. C = blocked/failed — not applicable: all
gates G-ID01–G-ID07 passed and G-ID08 executed cleanly.)

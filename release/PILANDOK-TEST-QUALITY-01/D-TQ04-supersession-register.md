# D-TQ04 — Historical findings supersession register (Phase B, G-TQ02)

**Date:** 2026-12-13 (UTC)

Rule: no historical claim enters this commission's qualification without either (a) native-artifact support, or (b) an explicit correction. "Superseded" means the historical statement is replaced by the corrected statement; "carried open" means the issue remains a live candidate for Phase F/G.

| Historical claim (source) | Finding | Status | Replacement / disposition in this commission |
|---|---|---|---|
| "mutation score = killed/(killed+survived+timeout+runtimeError); timeouts count as not-killed (conservative)" (D-PI119 note, D-PI122, D-PI128, receipt) | Stryker's own score counts Timeout as detected; RuntimeError excluded; framework = (Killed+Timeout)/(Killed+Timeout+Survived) | **Superseded** | All results reported with both Framework score and Strict DKR `Killed/(Killed+Survived)`; timeouts counted separately; the "conservative" characterization is withdrawn |
| M3-qingniao/abstractions manifest rows show `CompileError —` / `Ignored 656` / `649 reversed` (D-PI119) | CE folded into Ignored; native = 152 CE + 504 Ignored (qingniao), 62 + 407 (abstractions) | **Superseded** | Populations reported verbatim in D-TQ03; CE investigated in Phase F (compile-error class analysis) |
| "smoke: created 47, CE 0, Ignored 0, tested 47" (D-PI119 row) | Native: 162 created, 26 CE, 89 Ignored, 47 tested | **Superseded** | D-TQ03 records native values |
| "guihua: created 1,386, tested 1,098" (D-PI119/120/receipt/D-PR112) | Native: 1,421 created, 1,113 tested | **Superseded** | D-TQ03 |
| "M1 mutates one file" (D-PI115/116, README) | 3 files generated; 2 wholly Ignored by the mutate filter | **Superseded** | Described precisely as "single-file **tested** scope, three-file generated scope" |
| "M4 full: `stryker.full.json`, not executed" (D-PI119) | The config never existed until `faac8f8` | **Carried open → closed** | Config authored and M4 executed in this commission (D-TQ10); the historical absence is recorded, not hidden |
| "MW_F2 kills CodexEnvironmentPolicy:58 equality+logical survivors" (D-PI124) | ids 32/34/38/40 remain Survived in the post-run register; the actual kills are in `CodexExecOptions.cs` (different class at the same logic) | **Carried open** | EnvironmentPolicy guard duplication is a Phase F finding (missing assertion/duplicate-guard); to be killed by new tests or classified with witness evidence in Phase G |
| "MW_F7 kills :119/:121 null-coalescing survivors" (D-PI123/124) | ids 158/160 remain Survived post-run; only adjacent String mutants died | **Carried open** | Phase F: unexecuted branch hypothesis; must be killed or justified by a witness in Phase G |
| "equivalence classes ≈60/10/25/180/40/8/32 (≈355)" (D-PI122) | sums against 421 security survivors; no per-mutant assignment preserved | **Carried open** | Phase F re-derives per-mutant equivalence with witnesses; historical EQ claims accepted only with evidence |
| "SHA-256 of all reports recorded in D-PI145 manifest" (D-PI130/116) | D-PI145 rows "pending"; no manifest exists | **Superseded (by worse state)** | This commission seals every campaign with manifest.json + per-report SHA-256 (D-TQ10/D-TQ17) |
| "runs executed on the integration candidate branch" (D-PI119) | no commit SHA in artifacts; tested tree was a scratch clone; binding is prose-only | **Superseded** | All this-commission campaigns are source-bound (manifest.commit == CI checkout SHA, witness W2) |
| receipt artifacts stale ("codex final pending") | post-run reports were sealed | **Superseded** | Receipts regenerated per campaign |
| "Qingniao M3 mutates runtime **and** abstractions" (D-PI115) | Abstractions is a separate campaign | **Superseded** | Scope stated per report in D-TQ03 |
| MTP-preview caveat absent from risk register (D-PI143) | all results produced by a preview runner | **Superseded** | Retained as toolchain caveat in D-TQ07; engine's own MTP warning logged in campaign logs |
| D-PI114 "complete population preserved" | per-mutant CSVs for qingniao/abstractions were **not** in INTEGRATION-01; they exist only as RELEASE-01 re-exports (verified identical populations) | **Carried open (documented)** | This commission preserves per-mutant registers (raw report JSON + CSV export) for every campaign |

Summary: 11 claims superseded with replacements, 3 carried open into Phase F/G, 1 closed by this commission's own execution. Nothing from the historical prose is reused without native support.
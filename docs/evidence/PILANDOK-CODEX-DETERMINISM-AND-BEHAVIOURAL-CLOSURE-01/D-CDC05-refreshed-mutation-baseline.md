# D-CDC05 â€” Refreshed Mutation Baseline and Campaign Reconciliation

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Campaign

| Property | Value |
|----------|-------|
| Run | **50088923397** (`mutation-ci.yml`, mode `security-codex`, os `ubuntu-latest`) |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Conclusion | **success** â€” all gates green |
| Strict verification | **RECONCILE-OK**, `components=1 killed=641 survived=230 DKR=73.59% unknown=0 missing=0`, exit 0 |
| Hosted ordinary-test gate | **success** |

## 2. Campaign integrity

| Item | Recorded |
|------|----------|
| Source revision | `7e10a6b6` |
| Test revision | `7e10a6b6` (one file changed: the partition attribute) |
| Platform / runtime | ubuntu-latest, .NET 11.0.100 |
| Engine / harness | `dotnet-stryker 5.2.0` |
| Config | `mutation/stryker.security-codex.json` (unchanged) |
| Full inventory | 871 executed (641 K, 230 S), 30 TO, 243 CE, 209 IG |

## 3. Three-campaign series

| Campaign | Commit | K | S | Exec | TO | DKR |
|----------|--------|---|---|------|----|-----|
| F1 terminal (predecessor baseline) | `11c17c0` | 638 | 233 | 871 | 30 | 73.25 % |
| CBQ1 (predecessor batch 1) | `2b90f60e` | 646 | 230 | **876** | **25** | 73.74 % |
| **CDC1 (this commission, corrected suite)** | `7e10a6b6` | 641 | 230 | **871** | **30** | **73.59 %** |

## 4. The critical attribution â€” read this before quoting any delta

The only source change between CBQ1 and CDC1 is one **test-side** collection
attribute. No test was added, removed or modified in behaviour.

Transition analysis on stable mutant identities:

| Transition | Count |
|------------|-------|
| Survived â†’ Killed | **0** |
| Killed â†’ Survived | **0** |
| Killed â†’ Timeout | **6** |
| Timeout â†’ Killed | **1** |

**Zero mutant changed its killed/survived state.** The entire âˆ’0.15 pp movement
(73.74 % â†’ 73.59 %) is timeout reclassification: six mutants that had been
classified as kills in CBQ1 were classified as timeouts in CDC1, and one moved
the other way. The executed population fell 876 â†’ 871 accordingly.

This is the commission's central measurement finding and is reported plainly:
**a campaign-level DKR delta of this size carries no behavioural signal.** It is
exactly the noise class the mandate's Â§4.2 forbids treating as improvement.

## 5. Provenance refresh (Phase C3)

Authorized but **deferred**. The `quality/component-quality-baseline.json`
provenance issue recorded in D-CBQ28 is confirmed unchanged by this commission
(`git diff 8c3859e HEAD -- quality` is empty). The refresh is deferred to the
same change as the next full seven-component campaign so the re-freeze cost is
paid once, and is recorded as an outstanding item in D-CDC19.

Verified unchanged: all seven tiers, all gates, the consequence-tier map, the
metric definition, all seven `stryker.*.json`, and
`mutation/Test-QualityBaseline.ps1`.

## 6. Evidence

Raw artifacts mirrored under
`raw/security-codex-CDC1-run-50088923397/` (manifest, reconciliation, engine
log, full JSON and Markdown reports).

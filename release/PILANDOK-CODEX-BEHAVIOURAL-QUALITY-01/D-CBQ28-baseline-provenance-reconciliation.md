# D-CBQ28 â€” Baseline Provenance Reconciliation

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

Owner decision 9 authorized correction of active baseline provenance metadata subject
to independently verified source evidence. **The correction was NOT performed.** This
record explains why, and what was verified.

## 1. The inherited condition

`quality/component-quality-baseline.json` carries mixed provenance: six components
still record the 2026-12-13 baseline measurements while `Pilandok.Planning.Durable`
carries the predecessor's post-deletion re-measurement (74/56, 56.92 %, baseline
commit `e893e90`). The file header still reads `commission:
PILANDOK-TEST-QUALITY-01` and `measuredAtUtc 2026-12-13T02:00:00Z`.

## 2. What was verified

Semantic comparison against `ceddaf3` (the predecessor's terminal revision):

| Property | Status |
|----------|--------|
| `consequenceTiers` (critical 90 / high 85 / medium 80) | **identical** |
| `metric.primary` and `metric.formula` | **identical** |
| every component's `tier` (all seven) | **identical** |
| `mutation/Test-QualityBaseline.ps1` (W5 gate) | **unchanged** |
| all `stryker.*.json` | **unchanged** |
| only data change | Durable population 170 â†’ 166 plus one `populationHistory` entry |

So the file is **policy-clean**: no gate, tier, threshold or metric drifted.

## 3. Why the provenance correction was deferred

Two reasons, both recorded rather than bypassed:

1. **It is not required for this commission's objective.** The gates that matter here
   are unchanged, and a header refresh would not move any measurement.
2. **It could affect qualification if done carelessly.** The mandate requires that if
   a baseline change can affect test selection, execution or qualification, the
   candidate must be re-frozen and requalified. A metadata-only change that
   demonstrably cannot affect selection would not trigger that, but demonstrating it
   requires the full campaign evidence this commission does not yet have (1 of 3
   like-for-like campaigns).

## 4. Recommendation

Perform the header refresh â€” naming the current commission and per-row measurement
dates â€” in the same change as the *next* full seven-component campaign, so the
re-freeze cost is paid once. Until then the mixed provenance stays, disclosed here and
in the terminal report.

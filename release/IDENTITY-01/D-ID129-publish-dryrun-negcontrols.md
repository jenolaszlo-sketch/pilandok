# D-ID129 — Publish workflow dry-run + negative controls (Phase F)

Log: `logs/publish-dryrun-negcontrols-20261211.log`.

Executed the rewritten workflow's decision logic locally against the isolated
feed (stand-in for the flatcontainer check):

1. **Availability dry-run**: all 7 `pilandok.* @ 0.1.0-preview.7` resolve from
   the feed → `missing=0` semantics behave as designed (on real NuGet they 404
   today, so the workflow would proceed to pack/push; against this local feed it
   would short-circuit — logic verified both directions).
2. **NC-F1 (legacy IDs must not resolve from the new identity feed)**: all 7
   `penghou.qingniao*` / `penghou.guihua*` IDs are absent — **PASS**.
3. **NC-F2 (integrity step detects a missing artifact)**: with only 6 of 7
   nupkg present, the expected-name assertion fires and the step exits 1 —
   **PASS (deficiency detected, push would be blocked)**.
4. **NC-F3 (count guard)**: exactly 7 nupkg in the feed — **PASS**.

No network push was attempted; the workflow remains `.disabled`.

# D-PUB141 — Gate & withhold re-verification (Phase H, G-PUB-08 input)

**Date:** 2026-12-12 (UTC)

| Withhold / gate | Re-verification | Result |
|---|---|---|
| publish/mutation workflows `.disabled` | `contents/.github/workflows?ref=main` → `ci.yml`, `mutation.yml.disabled`, `publish.yml.disabled`; publish branch HEAD (E2 a9f8ec7) also `.disabled` | PASS |
| No automatic workflow activation beyond the authorized bound | Exactly 4 publish.yml runs total: #1 48907167309 (pre-push fail), #2 48912803838 (pre-push fail), #3 49014662547 (the single publication), #4 49019316928 (tag-push no-op, 0 pushes). All sanitized logs sealed | PASS |
| No history rewrite / force-push | `merge-base --is-ancestor` checks at every merge (4970c39→947a2d4→M1); pushes verified by `git ls-remote` SHA equality | PASS |
| No destructive git ops / disposal | None executed (worktree/clean/reset/gc/prune/reflog/branch-delete never invoked; toolkit `Dispose` is ManualOnly and unused) | PASS |
| Sealed predecessor branches unmodified | ls-remote SHAs match admission record (D-PUB139) | PASS |
| Contract strings preserved | `qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context` — identity checker 285 files / 0 residuals, PASS (D-PUB127) | PASS |
| No unlisting/deprecating public packages | legacy `penghou.qingniao*` still preview.1–6 (probe + NC-G1); no unlist calls made | PASS |
| No stable-release designation | single release is prerelease=true | PASS |
| No credential disclosure | no API key persisted/printed anywhere; OIDC key stayed in runner, logs masked + sanitized (45/40/10 redactions); `NUGET_USER` only referenced by name | PASS |
| No unrelated repo changes | Phases C–D touched README/docs/examples/metadata only; publish branch touched only `.github/workflows/publish.yml*`; `src/`, `tests/`, `Pilandok.slnx` untouched since 50c0300 (diff-verified) | PASS |
| No publication from unverified workspace | published bytes packed by CI at E1b, whose `src/tests/slnx/props` diff vs qualified 947a2d4 = 0 lines; API equivalence 0/3572 (D-PUB134) | PASS |
| Gates | G-PUB-01…07 PASS (GATES.md); G-PUB-08 closes with this document + D-PUB142/145 | PASS |

## Verdict
All withholds re-verified intact; only the owner-authorized bounded activation occurred, and it was reverted.

# D-ID145 — Seal, mirror, integrity extension, withhold verification (Phase H / G-ID08)

Date: 2026-12-11.

## Branch state at seal

- Branch `commission/pilandok-identity-01`; pre-seal head `139a29f` with hosted
  CI **run 48738938443 = success** (PR #5 draft; earlier head `92fb979`: run
  48738365191 success, check-runs 149824242023/149824242595 success).
- Phase commits: `f411487` (C–D), `cb96fd9` (E), `5098433` (F), `92fb979`
  (G local), `139a29f` (G hosted), plus this seal commit on top. Base:
  `1ac6addc71313426cecff26a0882c48d459cb1cf` (sealed RELEASE-01 head).
- The seal push itself triggers one more CI run on PR #5; its receipt is
  recorded in the `INTEGRITY-MANIFEST.md` seal note and the chat report.

## Seal actions executed

1. Evidence tree `release/IDENTITY-01/` (D-ID101–D-ID145, `logs/`, `tools/`)
   committed on the branch.
2. Mirrored byte-identically (UTF-8, no BOM) to the durable store
   `D:\projects\pilandok\release\IDENTITY-01\` with SHA-256 rows emitted.
3. `D:\projects\pilandok\INTEGRITY-MANIFEST.md` extended idempotently with a
   `## PILANDOK-IDENTITY-01 Evidence` section listing every mirrored file +
   SHA-256 (cut-and-reappend pattern, so re-running never duplicates).
4. **Recompute-verify**: every manifest row (280 pre-existing + all new
   IDENTITY-01 rows) recomputed from disk and compared — expected 0 mismatches
   (script + log: `D:\temp\pilandok-id01\logs-seal-verify-*.log`, copied to
   `logs/verify-manifest-20261211.log` in the mirror).

## Withhold verification at seal (all PASS)

| Withhold | Check | Result |
| --- | --- | --- |
| Sealed RELEASE-01 branch unmodified | `git ls-remote origin commission/pilandok-release-01` | `1ac6addc71313426cecff26a0882c48d459cb1cf` — unchanged |
| No merge to main | ls-remote main | `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b` — unchanged |
| No publish/tags/releases | `gh api` tags/releases; local feed only | no new tags; zero releases; nothing pushed to NuGet |
| No workflow activation | `.github/workflows/` listing | only `ci.yml` active; `publish.yml.disabled`, `mutation.yml.disabled` still disabled |
| PRs #1–#4 untouched | `gh pr list` | all four open drafts, unmodified; only draft #5 added |
| No external repo changes | no API calls to Penghou repos | none made |
| No history rewrite/squash/force-push | push was fast-forward `1ac6add..HEAD` | fast-forward only; all content moves are `git mv` renames |
| No functional changes | per-phase diff review | moves + mechanical identity replacement + metadata/docs only |
| Security semantics + Apache-2.0 + mutation debt preserved | D-ID116, D-ID121, D-ID135, D-ID136 | contract strings KEEP; license Apache-2.0 in all nuspecs; debt register carried |
| No failed check suppressed | CI receipts all success | 48738365191, 48738938443 (+ seal-push run) all success |
| Persisted formats/protocol contracts unchanged | D-ID116 + D-ID134 round-trip | `qingniao.*`/`codex.*`/`hufu-context-v2` KEEP, proven live |

## Stop

Commission stops here at the Phase H owner gate. Terminal disposition: **B**
(D-ID144). Owner decisions pending are listed in D-ID143 (version ratification,
PR #5 merge, repo metadata, publish/mutation workflow activation, PR #1–#4
dispositions, carried qualifications).

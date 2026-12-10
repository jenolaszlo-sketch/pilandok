# D-PR143 — Sealing procedure and evidence index

Seal steps executed for RELEASE-01:

1. Commit all Phase A–H work on `commission/pilandok-release-01`; push; verify
   `git ls-remote` == local HEAD.
2. Mirror `release/RELEASE-01/` from the candidate clone to
   `D:\projects\pilandok\release\RELEASE-01\` (UTF-8 no BOM normalization, byte copy).
3. Append `## PILANDOK-RELEASE-01 Evidence (release/RELEASE-01/)` rows (path + SHA-256)
   to `D:\projects\pilandok\INTEGRITY-MANIFEST.md`.
4. Recompute-verify: re-hash every mirrored file and compare against the manifest rows
   (both the 138 INTEGRATION-01 rows and the new RELEASE-01 rows) — 0 mismatches required.
5. Withhold verification (D-PR145 §withholds): main, PRs #1–#3, tags, releases,
   workflows, visibility unchanged.
6. Stop at the Phase H owner gate: this receipt + dispositions (D-PR144) + terminal
   report (D-PR145) delivered for owner review. No further action without owner decision.

Evidence index (this directory):

| Range | Content |
| --- | --- |
| D-PR101–104 | charter, admission ledger, baseline, traceability plan |
| D-PR105–110 | consolidated architecture, component/execution contracts, security profiles, Hufu trust contract, freeze eligibility |
| D-PR111–117 | mutation admission, score/timeout reconciliation, P0 adjudication, perfect-score verification, guihua risk, acceptance proposal, governance |
| D-PR118–122 | package inventory, version proposal, API compatibility, dependency closure, metadata/licensing |
| D-PR123–126 | version application, candidate packages + hashes, content inspection, reproducibility |
| D-PR127–134 | branch state, full regression, hosted CI, consumers, mixed versions, docs/samples, push/PR, fresh-clone recovery |
| D-PR135–142 | release docs, release notes draft, migration guide, promotion plan, publish readiness, publication procedure, post-publish verification, roadmap |
| D-PR143–145 | seal procedure, dispositions + owner decisions, terminal report |
| `logs/` | build/test/pack/inspection/consumer/mixed/docsample/fresh-clone/CI logs, feed hashes, mutation registers, API diff dumps |

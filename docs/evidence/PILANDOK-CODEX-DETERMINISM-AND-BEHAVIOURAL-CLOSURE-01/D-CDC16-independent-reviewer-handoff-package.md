# D-CDC16 â€” Independent Reviewer Handoff Package

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Status of independent assurance

**No independent closure review of this commission has been performed.** The
predecessor commission's review is also outstanding (correcting its D-CBQ35
claim of completion â€” see D-CDC01). This package prepares the handoff and
explicitly withholds the assurance, as the mandate requires.

## 2. Candidate under review

| Property | Value |
|----------|-------|
| Branch | `commission/pilandok-codex-determinism-and-behavioural-closure-01` |
| Terminal revision | `d5eb3e18bd6cacc4edf7b7bfdb9a790b3486daf5` |
| Predecessor | `4637f4bce6e8e0a7cca24f5244d054536279e282` |
| Verified remote | equal to local (`git ls-remote`) |

## 3. What the reviewer must independently determine

1. **Baseline reconstruction accuracy** â€” D-CDC01/02/03/05.
   Re-derive `646/876 = 73.74 %` and `641/871 = 73.59 %` from the mirrored raw
   reports.
2. **Determinism root cause** â€” D-CDC03/04.
   The claim is: `CodexWorkspaceTests` mutated process-wide
   `Environment.CurrentDirectory` while being the only mutating Codex class
   outside `CodexHostState`; 2/12 failures before, 0/12 after; one collection
   attribute added; no production change; no parallel execution disabled.
3. **Behavioural validity of new tests** â€” D-CDC13.
   Four witnesses derived from the malformed-line classification contract,
   not from running production and copying output. Three detect the silenced
   contract.
4. **Survivor classification accuracy** â€” D-CDC08/07.
   K-6 split 35/13; the 13 compile-equivalent rows; the 14 platform-unreachable
   rows; the empirical rehearsals.
5. **Windows/Linux reachability** â€” D-CDC10/11.
6. **Mutation determinism** â€” D-CDC05.
   The central finding: CBQ1 â†’ CDC1 has **zero** killed/survived transitions;
   the âˆ’0.15 pp is entirely timeout reclassification.
7. **DKR computation** â€” recompute from raw reports.
8. **Metric/policy preservation** â€” all seven tiers, gates, stryker configs and
   the W5 gate unchanged.
9. **Regression qualification** â€” D-CDC14.
10. **Evidence completeness** â€” this index.
11. **Recommended terminal disposition.**

## 4. Evidence corpus

Everything under
`docs/evidence/PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01/`:

| Path | Content |
|------|---------|
| `D-CDC01..D-CDC20` | narrative deliverables |
| `raw/security-codex-CDC1-run-50088923397/` | strict-verified raw campaign artifacts |
| `raw/security-codex-CDQ-WIN-â€¦/` | Windows artifacts (pending) |

Plus the predecessor's evidence at
`release/PILANDOK-CODEX-BEHAVIOUR-QUALITY-01/`.

## 5. Reviewer constraints

Read-only; no file writes, no git writes, no workflow dispatches, no builds.
Must reconstruct arithmetic from raw evidence rather than trusting narrative.

## 6. Withheld assurance

**Independent assurance is withheld.** No qualification claim in this commission
is presented as independently verified. D-CDC17 (findings) cannot exist until a
review runs.

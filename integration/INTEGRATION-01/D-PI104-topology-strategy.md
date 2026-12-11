# D-PI104 — Repository topology and integration strategy

## Topology (measured, not assumed)

```
origin/main  = 0303e55  ← LIFECYCLE-01 amendment (2d086ef, Apache-2.0),
                          publication suppression (469b17e, df39626, 5113eb9),
                          Guihua import (b2b8058), CI fixes (d0b6533…0303e55)
      │
      └── commission/pilandok-security-01 = 366fe2d (SECURITY-01 sealed, Disp. A)
                └── commission/pilandok-security-02 = be6f1a8 (SECURITY-02, Disp. B)
```

Measured relationships:

- `merge-base(origin/main, commission/pilandok-security-02)` = `0303e55` = **the
  head of `main` itself**. `main` is an ancestor of the security branch
  (`git merge-base --is-ancestor origin/main …` exit 0).
- `merge-base(security-01, security-02)` = `366fe2d` = the security-01 head;
  security-01 is an ancestor of security-02 (exit 0).
- Therefore ancestry is **linear**: `main → SECURITY-01 → SECURITY-02`.
  Sequential commission names do correspond to correct Git ancestry here, and
  this was verified rather than assumed.
- PR #1 (security-01 → main) and PR #2 (security-02 → main) are both open
  drafts; neither is merged, so `main` does not yet contain the security work.

## Consequence for integration

The SECURITY-02 candidate **already incorporates all relevant lifecycle
changes** (licensing unification, publication suppression, Guihua import, CI
hardening are all ancestors of `be6f1a8`). No separate lifecycle merge is
required.

## Strategy selected

Create `commission/pilandok-integration-01` **directly at `be6f1a8`**
(fast-forward base). Alternatives considered and rejected:

- Merging `main` into the security branch — a no-op (main is already an
  ancestor); would only add an empty merge commit.
- Rebasing security commits onto `main` — rejected: rewrites accepted history
  (violates GP-02).
- Merging PR #1 then PR #2 into a fresh branch — equivalent content, but
  touches predecessor PRs, which the withhold forbids.

## Conflict expectation

None: the integration base is the tip of the only line of work. Any future
conflict (e.g. if `main` moves) will be resolved per contract, never with
indiscriminate ours/theirs (Phase B.1 ledger D-PI106).

## Repository configuration observed

- Solution `Pilandok.slnx`: 7 packable src projects (Qingniao, Abstractions,
  Codex, Hufu, Guihua, Guihua.Baize, Guihua.Zhinu), 6 test projects, 2 samples.
- All 7 packages multi-target `net8.0;net10.0`, version `0.1.0-preview.6`
  (`Directory.Build.props`), license `Apache-2.0`, symbol packages enabled,
  package validation enabled.
- Workflows: `ci.yml` active (push to main + pull requests; matrix
  ubuntu/windows, .NET 8+10); `publish.yml.disabled` (tags `v*`,
  workflow_dispatch) — **remains disabled**.
- Published versions on NuGet (read-only check): Qingniao.Codex and Hufu up to
  `0.1.0-preview.6`, Guihua up to `0.1.0-preview.2`. Local version `preview.6`
  therefore collides with already-published packages for Codex/Hufu — a
  candidate version bump is required at Phase H and is proposed, not reserved,
  externally (D-PI134).
- No `AGENTS.md` exists anywhere in the tree (checked recursively); Phase G
  creates the root one (D-PI131).

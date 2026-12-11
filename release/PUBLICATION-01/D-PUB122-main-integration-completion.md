# D-PUB122 — Main integration completion (PR #6) and frozen release source

**Date:** 2026-12-11 (UTC) · **Phase:** B/C completion → E entry

## PR #6 merge
- PR #6 (`commission/pilandok-publication-01` @ `e7a702d`) marked ready, merged as merge commit **`947a2d440d5e909372f2fa8a1a86ab3c43a03da4`** on `main` (owner-authorized docs/discoverability/examples change, G-PUB-03/04).
- PR state after merge: `closed`, `merged=true`, merge commit `947a2d4`.
- No history rewrite: `git merge-base --is-ancestor 4970c39 origin/main` → YES (previous main `4970c39` is ancestor of `947a2d4`).
- Hosted CI on new main: run **48868403262 — success** (both `windows-latest` and `ubuntu-latest` legs), head `947a2d4`.
- CI on the PR head itself: run 48790507278 success @ `e7a702d` (both legs).

## Frozen release source (Phase E entry point)
- Branch `main` @ **`947a2d440d5e909372f2fa8a1a86ab3c43a03da4`**, tree `fef4af6d0bd4f1d70e981b987e80bf714faef9ed`, working tree clean (`dirty=False`).
- `main` content = qualified IDENTITY-01 tree (`62f12c97` @ `50c0300`) + Phases C–D docs/examples/metadata only; `src/`, `tests/`, `Pilandok.slnx` untouched by Phases C–D (verified in D-PUB109 and re-verified at pack time).
- Workflows on `main` @ `947a2d4`: `ci.yml`, `mutation.yml.disabled`, `publish.yml.disabled` — publish/mutation withhold intact.

## Verdict
Frozen, CI-verified, no-rewrite release source established: **`947a2d4`**.

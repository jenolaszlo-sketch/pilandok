# D-PUB101 — Charter and authorization register

**Commission:** PILANDOK-PUBLICATION-01 (owner commission, issued 2026-12-11)
**Date:** 2026-12-11 · **Workspace:** `D:\temp\pilandok-pub01` · **Repo:** github.com/jenolaszlo-sketch/pilandok (public, Apache-2.0, default branch `main`)

## 1. Objective and evidence chain

Integrate the qualified IDENTITY-01 candidate (branch `commission/pilandok-identity-01` @ `50c0300`, draft PR #5) into `main`; publish the 7 `Pilandok.*` packages at `0.1.0-preview.7` to NuGet.org by a manual one-time push (NOT workflow activation); create tag `v0.1.0-preview.7` + GitHub pre-release; improve discoverability/docs/examples; verify independent public consumption on Windows + WSL2 Linux; seal evidence under `release/PUBLICATION-01/` + mirror + extend `INTEGRITY-MANIFEST.md`; assign exactly one terminal disposition (A/B/C); stop at owner review.

Evidence chain required: qualified source → integrated canonical source → reproducible packages → public registry artifacts → independent consumer verification. Publication alone ≠ success.

Phases A–H with deliverables D-PUB101–D-PUB145 and gates G-PUB-01–G-PUB-08 (see `GATES.md`).

## 2. Authorized actions (owner decisions, 2026-12-11)

1. Merge draft PR #5 into `main` (merge commit; no squash/rebase/force; no history rewrite).
2. Close PRs #1–#4 as superseded with supersession notes; do NOT delete their branches.
3. Publish 7 `Pilandok.*` packages @ `0.1.0-preview.7` (+ `.snupkg` symbols) to NuGet.org via one-time `dotnet nuget push <exact sealed artifacts> --source https://api.nuget.org/v3/index.json --api-key *** --skip-duplicate`, in dependency order, never via an activated workflow.
4. Create tag `v0.1.0-preview.7` at the exact release commit + GitHub **pre-release**.
5. Repo metadata changes (description/topics) via GitHub API.
6. Docs/README/examples improvements on `commission/pilandok-publication-01`, merged to `main`.
7. Owner formally accepts RELEASE-01 disposition B and IDENTITY-01 disposition B, the `Pilandok.*` identities, and version `0.1.0-preview.7` (subject to registry availability — verified available, D-PUB104).

## 3. Withheld actions (remain withheld)

- Activation of `publish.yml` / mutation workflow (both stay `.disabled`); no scheduled or full mutation campaign (inherited debt incl. Planning 44.69% accepted as documented preview qualification).
- No unlisting/deprecating of existing public packages (legacy `Penghou.Qingniao*` / `Penghou.Guihua*` stay untouched).
- No stable-release designation; no silent version substitution; no weakening of tests/security gates; no unqualified functional changes; no publication from an unverified workspace.

## 4. Safeguards (binding)

No force-push / history rewrite · no destructive cleanup · no visibility changes beyond authorized metadata · **no credential disclosure in any command, log, report, or manifest** (keys passed via environment only and redacted as `***` in receipts) · no unrelated repo changes · contract strings preserved: `qingniao.*`, `codex.*`, `hufu-context-v2`, `penghou.hufu.authority-context` (compatibility, not branding).

## 5. Stop conditions

Materially inconsistent evidence · operation exceeding authorization · unsafe integration · identity/version conflict · unavailable credentials/permissions · unqualified artifact · security/integrity concern · environmental blocker → preserve evidence + continuation record, stop.

## 6. Resource rules applied

Disk verified at admission (C: 22.0 GB free, D: 91.7 GB free). No concurrent campaigns: only idle MSBuild worker nodes present; no concurrent dotnet builds will be run. Workspace on D: (`D:\temp\pilandok-pub01`); no redundant clones — sealed IDENTITY-01 assets (`D:\temp\pilandok-id01`: feed, consumers, apidump, verify scripts) are reused read-only; canonical evidence store `D:\projects\pilandok`.

## 7. Credential register (no values recorded anywhere)

| Credential | Mechanism | Status 2026-12-11 |
|---|---|---|
| GitHub (gh CLI / git push) | keyring token, account `jenolaszlo-sketch`, scopes `gist, read:org, repo, workflow` | available, verified |
| GitHub repo secret `NUGET_USER` | OIDC trusted-publishing *username* (not an API key); used by hosted `NuGet/login` only | present in pilandok + sibling repos; not usable for a manual local push |
| NuGet.org API key | expected via owner-provided `NUGET_API_KEY` process env at push time (same mechanism as ANDIRIT-REFRESH-PUB-01/02, 2026-12-08, where the key was session-supplied and never persisted) | **not found persisted anywhere** — bounded redacted hunt (process/machine/user env names, NuGet.Config packageSourceCredentials, cmdkey targets, repo secret names across all user repos, toolkit state, D:\ root workspaces, user profile) found no stored key. If no key is present in the environment at gate G-PUB-05, "unavailable credentials" is a mandatory stop condition → disposition-C path with continuation record. |

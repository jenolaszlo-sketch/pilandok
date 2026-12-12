# D-PUB130 — Owner authorization record: bounded one-time CI trusted publish (option A)

**Date:** 2026-12-12 (UTC) · **Decision owner:** repository owner · **Scope:** exactly the publication of the 7 `Pilandok.*` packages @ `0.1.0-preview.7`

## Owner decision (recorded 2026-12-12, answering D-PUB129 item 8)
> **Option A — one-time CI trusted publish (baize pattern).** The nuget.org trusted-publisher registration for `jenolaszlo-sketch/pilandok` + workflow `publish.yml` is completed owner-side on nuget.org; a bounded one-time run of the existing `publish.yml` is authorized; after publication the workflow returns to `.disabled`. No local API key is used anywhere. `NUGET_USER` repo secret (present since 2026-09-21) is the only credential input, exchanged by `NuGet/login@v1` OIDC for a short-lived key inside the runner; the key never leaves the runner and is masked in logs.

## Authority note
Per WORKSTATION-REPOSITORY-LIFECYCLE-STANDARD §0, owner explicit authorization (rank 1) overrides the commission protection policy (rank 2) for this recorded scope only. The withhold "publish/mutation workflows stay `.disabled`" is therefore lifted **only** for: one run of `publish.yml` at the publication commit below. `mutation.yml.disabled` is not touched. `main` keeps `publish.yml.disabled` throughout. No WRLS exception is needed (no worktree/clone involved).

## Bounded run design
1. Branch `commission/pilandok-publication-01-publish` created **from frozen `947a2d4`**; single commit `E1` whose only change is the rename `.github/workflows/publish.yml.disabled` → `publish.yml`. Diff `947a2d4..E1` = that one file rename; `src/`, `tests/`, `Pilandok.slnx`, `Directory.Build.props` identical to the fully qualified frozen source (D-PUB122/127).
2. Exactly one `workflow_dispatch` run of `publish.yml` at ref `commission/pilandok-publication-01-publish` (= commit `E1`). The workflow itself enforces the bound: it probes all 7 IDs on nuget.org first and short-circuits if the version is already fully published; pushes use `--skip-duplicate`.
3. Immediately after the run completes, commit `E2` on the same branch renames `publish.yml` → `publish.yml.disabled` and pushes; branch HEAD is `.disabled` again.
4. Tag `v0.1.0-preview.7` is pushed at `E1` (the exact pack commit, per the workflow's own symbol-pair guidance). That tag push triggers one additional run which is a **designed no-op** (feed check finds all 7 published → "nothing to do", no pack, no login, no push); it is recorded as run #2 in the ledger. No other activation occurs.
5. Publication content: the workflow packs in CI from `E1` (`src` byte-identical to qualified `947a2d4`). Because GitHub sets `CI=true`, `ContinuousIntegrationBuild` embeds commit `E1` in SourceLink PDBs, and the runner SDK (`10.0.x`) may differ from the local SDK (10.0.401); nuget.org additionally repository-signs packages. Therefore served bytes are expected to differ from the local sealed manifest hashes (D-PUB126) — provenance is proven by **equivalence** (nuspec id/version/deps, lib DLL public-API dump diff, sizes), recorded in D-PUB132, not by hash equality. The local sealed manifest remains the pre-publication integrity anchor.
6. Partial failure rule (commission): if the run fails mid-push, stop, record, **no unlisting**; a resume decision belongs to the owner.

## Preconditions verified before triggering
- `NUGET_USER` secret present in repo (name listing only; value never read).
- Workflow content reviewed line-by-line (see run ledger D-PUB131): tag trigger `v*` + dispatch; version resolved from tag name or csproj (`0.1.0-preview.7` either way); packs the 7 csproj in dependency order with `--property:PackageVersion`; integrity step requires exactly 7 nupkg + SHA-256 list; `NuGet/login@v1` OIDC (`id-token: write`); pushes nupkg then snupkg to nuget.org with `--skip-duplicate`.
- `Directory.Build.props`: `IncludeSymbols=true`, `SymbolPackageFormat=snupkg` → per-csproj pack yields the `.snupkg` files the symbol step expects.
- All 7 IDs still 404 on nuget.org (D-PUB124 re-probe at E; will re-probe immediately before dispatch).
- No environments configured on the repo; trusted-publisher match is on repo + workflow (+ tag ref for tag runs) owner-side.

## Verdict
Bounded one-time trusted-publish run authorized and designed; execution begins with the dispatch at `E1`. Stop conditions unchanged.

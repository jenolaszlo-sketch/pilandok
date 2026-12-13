# D-TQ01 — Commission admission and authority register (Phase A, G-TQ01)

**Opened (UTC):** 2026-12-13T00:00 · **Disposition register:** this document

## Authority
Owner commission **PILANDOK-TEST-QUALITY-01** ("Component-Level Mutation Qualification, Behavioural Assurance, Implementation Remediation and Continuous Quality Governance"), issued after owner acceptance of PILANDOK-PUBLICATION-01 Disposition A. Granted powers: investigate, implement, remediate, test, execute bounded hosted CI campaigns, remotely preserve candidate + evidence. **Not** granted: package publication, publication-workflow activation, releases, promotion of the candidate to canonical main without subsequent owner authorization.

## Governance registration (WORKSTATION-REPOSITORY-LIFECYCLE-STANDARD v1.0.0)
- Repository governance: `repo-admit` → **Admitted-Registered**; canonical identity `pilandok` = `D:\temp\pilandok-pub01-clone` ↔ `https://github.com/jenolaszlo-sketch/pilandok.git` (git facts: common dir + approved remote). Registered from the predecessor PUBLICATION-01 run; no new canonical registration needed.
- Run registered: `WorkspaceLifecycle -Mode Register -Id PILANDOK-TEST-QUALITY-01 -Manifest D:\temp\PILANDOK-TEST-QUALITY-01\manifest.json` → **Registered**; evidence root `state\receipts\PILANDOK-TEST-QUALITY-01`.
- Admission/preflight: `-Mode Preflight` → **allowed=false**, reason **"D: projected reserve"** (D: free 74.67 GiB vs the standard's absolute 80 GiB local reserve; my declared peak 10 GiB is not the cause — the floor itself is unmet).
- **Adaptation (documented, not a bypass):** all mutation/campaign/build/test execution runs on GitHub-hosted CI (commission-designated default for expensive campaigns); local execution restricted to git/API/evidence authoring (kilobyte footprint). No local heavy workload is started while admission is negative. Local reclamation assessed under Phase L: own closed PUBLICATION-01 disposable caches ≈0.5 GiB — insufficient to clear the floor; no unrelated predecessor workspaces touched (bolt/ANDIRIT-*/LOCAL-AI-* = other commissions; `D:\temp\pilandok-id01`, `pilandok-rel01` = EX-195e43dd/EX-26df72b2 protected predecessors).
- Governance precedent: exceptions EX-195e43dd (id01) / EX-26df72b2 (rel01) remain, predecessor-commission-scoped, preservation-only.

## Commission-text reconciliations (no silent substitution)
1. **Canonical checkout** — commission text names `D:\projects\pilandok`; reconciled: that path is the **sealed evidence mirror** (architecture/, integration/, release/, security/, INTEGRITY-MANIFEST.md; `git rev-parse` → not a work tree). The git canonical checkout is the registered `D:\temp\pilandok-pub01-clone`. No new clone created (constraint: no redundant clones).
2. **Deliverables path** — commission text names `research/PILANDOK-TEST-QUALITY-01/`; the repository's established, authoritative evidence convention is `release/<COMMISSION>/` (RELEASE-01, IDENTITY-01, PUBLICATION-01 all tracked on `main`). **Selected location: `release/PILANDOK-TEST-QUALITY-01/`** (documented per commission §18).
3. Two additional hosts of historical mutation evidence (repo + mirror) were located, not created.

## Environment capabilities (measured 2026-12-13T00:00Z)
- Local: Windows x64, .NET SDK 10.0.401; runtimes NETCore.App 8.0.31 / 9.0.20 / 10.0.12; PS 5.1; WSL2 Ubuntu distro has dotnet SDK 10.0.114 + NETCore.App 10.0.14 only (**no .NET 8 runtime** — the Linux .NET 8 cell must run on hosted CI or install .NET 8).
- Hosted CI: ubuntu-latest + windows-latest; `actions/setup-dotnet@v5` pins 8.0.x/10.0.x (used by ci.yml) → Phase I cells all executable genuinely.
- disk: C: 30.7 GiB free / D: 74.7 GiB free (below the standard's local reserve — see above).

## Outstanding limitations (carried)
1. Local heavy execution inadmissible until D: free ≥ 80 GiB or explicit owner exception (commission designed for hosted CI). 
2. Local WSL lacks .NET 8 (affects only local Linux .NET 8 leg; hosted CI covers it).
3. Mutation campaign wall-clock on hosted runners (bounded by workflow design: smoke = fast tier; full = dispatch-only, per-component partition).

## Branch
`commission/pilandok-test-quality-01` created from `main` `9a628c9…`, pushed, ls-remote-verified (`9a628c9 == origin/main` at creation); first commission commit `faac8f8` (Phase D infrastructure) pushed and verified. Working tree otherwise clean; no unrelated changes; no worktrees; no resets/discards.
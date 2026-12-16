# D-CBQ01 — Repository and Predecessor Admission Record

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**

## 1. Repository identity (established, not assumed)

| Property | Value |
|----------|-------|
| Canonical checkout | `D:\temp\pilandok-pub01-clone` |
| Remote | `https://github.com/jenolaszlo-sketch/pilandok.git` (fetch + push) |
| Working directory | the canonical checkout; no worktree created |
| Visibility | public GitHub repository (push authenticated) |

`git worktree list` returns exactly one entry — the canonical checkout. No clone,
no worktree, no disposable checkout was created.

## 2. Registered predecessor verification (local and remote)

| Reference | Registered | Local | Remote (`git ls-remote`) | Verdict |
|-----------|-----------|-------|--------------------------|---------|
| Successor branch | — | `commission/pilandok-codex-behavioural-quality-01` @ `8c3859e` | created from the predecessor, not yet pushed | — |
| Predecessor branch | `commission/pilandok-test-determinism-and-structural-quality-01` @ `8c3859ec127f473212bf1c0766bd0d68d470dd58` | matches | `8c3859ec127f473212bf1c0766bd0d68d470dd58` | **CONFIRMED** |
| Previous remediation branch | `ceddaf3d` | matches | `ceddaf3d289e03453b3f28d10f5184f3b244c204` | **CONFIRMED** |
| Published tag | `v0.1.0-preview.7` | `74274c92` | `74274c929346d94607d7e4be423ea7abbbd9a429` (deref `716ddd39`) | **CONFIRMED** |
| `main` | `9a628c9a6a0559f8c05b5ea9a62bde533d0089ec` | matches | matches | **CONFIRMED** |

The successor branch was created with
`git checkout -b commission/pilandok-codex-behavioural-quality-01 8c3859ec…`,
branching directly from the admitted predecessor revision — **not** from an
assumed `main` state.

## 3. Working-tree condition at admission

Clean at branch creation. No predecessor history was reset, rebased or rewritten;
no force-push; no tag modified.

## 4. Repository-local instructions

`AGENTS.md` at the repository root was read. Its requirements honoured:

- workstation engineering standard (`D:\workstation-ops\workstation-toolkit\USAGE.md`)
  for material execution and resource preflight;
- test-quality policy ANDIRIT-MCP-PROD-01-R1 (mutation testing, negative
  controls, required evidence artifacts);
- repository lifecycle standard v1.0.0 (no worktrees/clones, no destructive
  operations, evidence preservation).

No conflict between a repository instruction and this commission was found. Had
one arisen, the affected activity would have stopped rather than bypassed.

## 5. Toolchain

| Component | Version / identity |
|-----------|--------------------|
| .NET SDK | see `dotnet --version` at execution time (10.0.4xx line) |
| Mutation engine | `dotnet-stryker 5.2.0` (from the predecessor round manifests) |
| Test platform | Microsoft Testing Platform (`test-runner: mtp`) |
| Target framework (codex) | `net10.0` per `mutation/stryker.security-codex.json` |
| Qualification platform | Linux (owner decision 6: provisional authority) |

## 6. Preservation statement

The predecessor commission and its evidence are preserved without retrospective
alteration. This commission's evidence is written under
`release/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01/` on the successor branch.
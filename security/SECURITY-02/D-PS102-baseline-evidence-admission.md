# D-PS102 — Baseline, remote identities, and evidence admission

## Repository facts (verified, not assumed)

| Item | Value | Verified by |
| --- | --- | --- |
| Predecessor terminal commit | `366fe2d3de54fd617736c5b73855fd4b2d1469f8` | `git log`, PR #1 head |
| SECURITY-02 branch | `commission/pilandok-security-02` | `git status`, `git ls-remote` |
| Canonical `main` | unchanged by this commission | `git log main`, PR base |
| PR #1 | open, draft, unmerged, untouched | `gh pr list` |
| SECURITY-02 PR | #2, draft, base `main`, qualification vehicle only | `gh pr view 2` |
| Authenticated as | `jenolaszlo-sketch` | `gh auth status` |

## Commit sequence

| Commit | Role |
| --- | --- |
| `e8a405a` | checkpoint 1: F1–F6 adapter implementation, **explicitly unqualified** |
| `48a8f8c` | F1 content-integrity half (SHA-256) and F5 kill-failure recording |
| `1e83be7` | adversarial challenge corpus SEC21–SEC42 |
| `c473a4f` | F7 workspace/attachment binding |
| `0f2f9df` | documentation and CHANGELOG for the behaviour above |
| `d74be27` | F3 blocked-transmission control |

Trees: `e8a405a` = `adaf49f86fa6f8e05c633db2bf435f50e56d37ac`,
`0f2f9df` = `1d693df950022cf741457e5514f0c1bfa05769f3`.
`d74be27`'s tree is the final code tree; its hash is recorded in D-PS133.

## Historical baseline preservation

Phase B requires the admitted baseline itself, not a reconstruction. A
detached worktree was created at `366fe2d` outside the repository:

```
git worktree add --detach D:\temp\pilandok-sec02\baseline-366fe2d 366fe2d
```

Control source and observations live in D-PS120; the worktree is disposable
and is removed after evidence admission. Removing it cannot alter history:
the commit is reachable from `main` and from the remote.

## Confidentiality scan

The changed source and tests were scanned for credential material before
push. No credentials, tokens, or private keys are present. The only ambient
secret-like strings are synthetic canaries (`SEC02_CANARY_TOKEN`,
`SEC02_CONSUMER_CANARY`) created by the tests themselves. Logs contain
disposable machine paths (`D:\temp\...`), which are not secret; the
repository and its CI logs are public by design.

## Environmental limits (recorded, not hidden)

- PowerShell 7.6 is absent, so the workstation toolkit lifecycle scripts are
  unusable; a manual disposable-directory procedure was used instead of the
  toolkit's health/preflight/register/seal automation.
- No native Ubuntu host is available locally. WSL2 Ubuntu (.NET 10 SDK only)
  supplies supplementary `net10.0` evidence; hosted `ubuntu-latest` CI is the
  authoritative Linux gate.
- The real `codex` CLI is not installed on this workstation. F3's real-CLI
  live probe is therefore limited; the stdin protocol is documented upstream
  and is qualified with real synthetic children, and the earlier 0.157.0 live
  proof is explicitly identified as predating the stdin change.
- Windows symlink creation requires privilege; file-symlink substitution is
  analysed in D-PS104 and exercised as identity/content substitution instead.

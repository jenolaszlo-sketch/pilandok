# D-PS24 — Preservation, recovery, and terminal disposition (Phase L)

## Candidate identity

- Security candidate branch: `commission/pilandok-security-01` =
  **`f1c57652ebddc2301a7f5b733c9ee826199a0f95`** (tree
  `1292f180710a3d31af8bf656ca72f992b946f44f`).
  - `b676878` — production remediation + restored/adversarial tests + harness.
  - `f1c5765` — evidence tree `security/` D-PS01…D-PS24.
- Admitted architecture candidate: `commission/pilandok-architecture-01` =
  `eb04cd90f288122130812de84cb14388574ddf0b` (tree
  `17281e64a6f0080b64f141c5bc4a0b349e7f2f09`), unchanged.
- Canonical `main` = `0303e55e59e995857c8fc4f8cdb74ffcbad4bd3b`, local and
  remote — **unmodified**; no merge, no force-push, no new tags (8 tags
  unchanged), license/history intact, `publish.yml.disabled` still disabled,
  repo visibility unchanged (public).

## Remote preservation and fresh recovery

- Branch pushed to origin; PR #1 (`head f1c5765`, `base 0303e55`) open as
  **draft**, `merged: false` — qualification vehicle only.
- Fresh `git clone` from origin into `D:\temp\pilandok-sec01\recovery`,
  fetched the commission branch, checked out `f1c5765`: branch, tree, and
  src diff verified (6 files, +458/−37 under `src/Penghou.Qingniao.Codex`),
  and the recovered candidate re-tested green: Codex 93/93/0-skipped on
  net8.0 and net10.0.
- Hosted CI on the final head: run `48049610300` — **success** on
  `ubuntu-latest` and `windows-latest` (build, format verify, all coverage
  gates, pack); earlier run `48041883665` on `b676878` also success on both.
  Logs: `ci-run-48041883665.log`, `ci-run-48049610300.log`
  (SHA-256 `A28BBE04F2CFAD5765B6AD3D3C2BD2A500CCD14F65CA6C457EB374FD952C20FE`).

## Acceptance gates

| Gate | Condition | Evidence | Verdict |
| --- | --- | --- | --- |
| G0 | Predecessor claims verified against repo/evidence; disposition normalized to B | D-PS02 | pass |
| G1 | Remote preservation before any mutation; no history rewrite | D-PS02, D-PS24 | pass |
| G2 | QH-02 reproduced on baseline (X1–X7) | D-PS03 | pass |
| G3 | Five substitution classes distinguished; negative control spawns on baseline | D-PS04, D-PS16 | pass |
| G4 | Contract + threat model + supported profiles written | D-PS05–D-PS07 | pass |
| G5 | Alternatives A–E evaluated; selection per platform | D-PS08 | pass |
| G6 | Production-source remediation implemented, minimal API delta | D-PS09, D-PS13 | pass |
| G7 | SEC-01…SEC-20 executed vs production path; negative controls; skips adjudicated | D-PS15–D-PS17 | pass (93/93, 0 skips, both TFMs, both OSes) |
| G8 | Architecture amendments recorded | D-PS18–D-PS20 | pass |
| G9 | Cross-platform feasibility: Windows + Ubuntu (hosted CI green both; WSL2 supplementary) | D-PS21 | pass |
| G10 | Full regression + format + coverage + pack + net8.0 consumer | D-PS22 | pass |
| G11 | Independent security challenge (self-review) | D-PS23 | pass |

All non-negotiables held: no publication, no tags, no workflow enablement, no
visibility change, no merge to `main`, no Mamag dependency, no unrelated
runtime features, no weakened authorization, no real workloads, no credential
exposure, no experiments against real workstation files, no untrusted binaries
outside the disposable environment, no isolation-from-path-validation claim,
no race-free claim, no historical security test removed.

## TERMINAL DISPOSITION: **A** — accepted (Stage-1 scope)

The security candidate meets every acceptance gate with executable evidence:
QH-02's five substitution classes are reproduced on the baseline and refused
with zero spawns on the candidate on both Windows and Ubuntu (local + hosted
CI); the adversarial suite passes 93/93 with zero skips per TFM; the negative
control proves the tests bite; the change is additive-only API-wise and
package-validation-green; the candidate is remotely preserved and freshly
recovered. Disposition A is assigned on that evidence, not merely on green
tests. **Scope of A**: the QH-02 filesystem execution boundary under supported
profile S1. It does **not** lift the owner's withhold: contract freeze,
canonical promotion, publication, and deployment remain owner decisions.

### Residual limitations (accepted, documented — not hidden)

1. Residual verify→spawn TOCTOU window is not closed by the adapter; governed
   by profile S1 (root + ancestors not writable by the subordinate). No
   race-free claim (D-PS07).
2. Windows identity assumes NTFS/ReFS-style file indices; FAT/exFAT roots may
   have unstable indices (D-PS11). Linux identity valid on linux-x64/arm64
   glibc+musl; 32-bit and other OSes fail closed.
3. Adjacent findings F1–F7 deferred with owners (D-PS14) — separate
   commissions.
4. Toolkit automation (pwsh 7.6) unavailable on this host; manual disposable
   discipline used instead (D-PS02).
5. Self-review only; no external audit was authorized (D-PS23).

## Canonical and publication status

- `main` = `0303e55` untouched; PR #1 remains an unmerged draft; no release
  tags; `publish.yml.disabled` disabled; no package pushed to any feed
  (local pack at `0.0.0-sec01.local` only, in the disposable workspace).
- Contract freeze: eligible for owner consideration — the candidate is
  stable, CI-green on both OSes, and API-additive.

## Recommended next commission

1. **SECURITY-02**: close adjacent findings F1–F7 (CLI path allowlist,
   environment filtering, prompt-over-argv, JSONL error classification,
   Kill failure handling, run deadline, Hufu attachment MAC + workspace
   binding check) — each needs its own design review.
2. **SECURITY-03**: OS-level boundary evaluation (Windows job object + ACL
   root restriction, Linux landlock/seccomp, container) for deployments that
   cannot meet profile S1 — requires separate infrastructure authorization.
3. **ARCHITECTURE-02**: fold the D-PS18–D-PS20 amendments into the D-PA tree
   at promotion time (D-PS20 ledger).

# D-PI134 — Coordinated release-candidate version proposal

## Current state (measured)

- All seven packages carry `0.1.0-preview.6` (`Directory.Build.props`).
- Published on NuGet (read-only check 2026-12-09): `Penghou.Qingniao.Codex`
  and `Penghou.Qingniao.Hufu` exist up to `0.1.0-preview.6`;
  `Penghou.Guihua` up to `0.1.0-preview.2`. (Other package IDs were queried;
  only these publish under these IDs.)

## Public API / behavioral deltas in the candidate vs published preview.6

- `Penghou.Qingniao.Codex`: additive only (admission, environment policy,
  stdin prompt transport, parser totality, termination report, deadline) —
  PublicAPI shows additions in Unshipped; no shipped API changed.
- `Penghou.Qingniao.Hufu`: `Encode`/`Decode`/`TryResolve` signature change +
  `EncodingVersion` — entirely unshipped (preview) surface, so this is a
  preview-breaking change documented in CHANGELOG; acceptable within a
  preview line.
- Runtime/Abstractions/Guihua: no public API change.

## Proposal (not reserved externally, not published)

| Package | Candidate version |
| --- | --- |
| All seven Pilandok packages | `0.1.0-preview.7` |

Rationale: semver preview bump; the Hufu preview-breaking change and the
Codex additive security surface fit a single coordinated preview increment.
Because `0.1.0-preview.6` is already published for Codex/Hufu, the candidate
**cannot** reuse it — a bump is required before any authorized publication.

## Withholds

No version is reserved on NuGet, no package is published, no tag is created.
The local qualification pack used `0.0.0-sec02.local` (SECURITY-02) and the
Phase H pack uses `-p:PackageVersion=0.1.0-preview.7.local` to keep local
artifacts distinguishable from anything publishable.

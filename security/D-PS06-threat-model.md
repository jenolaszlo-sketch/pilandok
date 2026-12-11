# D-PS06 — Threat model (Phase C)

## Assets

- A1: the approved workspace root and its contents (the agent's editable
  scope).
- A2: everything *outside* the root on the host (other projects, credentials
  directories, OS files).
- A3: the integrity of the launch decision itself (which directory the child
  starts in).

## Adversaries

- ADV1: a **subordinate or colluding local user/process** that can create or
  retarget directory links (Windows junctions need no privilege; Linux
  symlinks need none) inside a directory it can write.
- ADV2: a **compromised child** from an earlier run that persists and mutates
  the workspace tree between admission and launch.
- ADV3: a **caller** passing hostile path strings (traversal, case variants,
  interior links) — in scope only for admission-time rejection.

Out of scope: kernel-level attackers, hardware attacks, a hostile OS, network
attackers (no network surface in this boundary), and attackers who can already
write the root's ancestors (excluded by the supported profile, D-PS07).

## Attack classes addressed

| Class | Mechanism | Detected by |
| --- | --- | --- |
| Alias substitution (junction/symlink retarget after admission) | S-ALIAS | re-resolution of original inputs |
| Workspace replacement by link | S-WORKSPACE | containment + workspace identity |
| Same-path different-object replacement | S-TARGET | workspace identity (dev/ino, volume/file index) |
| Root substitution | S-ROOT | root identity pin |
| Ancestor substitution | S-ANCESTOR | ancestor-chain identity pins |
| Admission-time escape (traversal, escaping link, interior link, case tricks) | A-* | construction-time containment (pre-existing, retained) |

## Residual threats (accepted, documented)

- R1: substitution *inside* the residual verify→spawn window by an adversary
  that can write the root or its ancestors — governed by profile S1, not
  closed by code.
- R2: a root on a filesystem whose identity fields are unavailable/unstable —
  fails closed (admission refused), never silently weakens.
- R3: everything the child does after launch — outside this boundary; belongs
  to the sandbox/OS layer and the Phase F register (D-PS14).

# D-PS04 — The five substitution classes (Phase B)

QH-02 is not one bug. The negative-control harness
(`experiments/security-01/Pilandok.Security.NegativeControl`) drives the real
`CodexExecAdapter.StartAsync` path with a scripted process factory and
distinguishes five post-admission substitution classes. Identical program,
compiled against baseline `eb04cd9` (via `git archive`) and candidate
`b676878`.

## Classes and results

Windows (logs `baseline.jsonl` / `candidate.jsonl` / `comparison.json`):

| Id | Class | Baseline `eb04cd9` | Candidate `b676878` |
| --- | --- | --- | --- |
| A-OUTSIDE | workspace outside root at admission | `reject-at-admission` (ArgumentException) | same (regression guard) |
| A-TRAVERSAL | `..` traversal at admission | `reject-at-admission` | same |
| S-ALIAS | retarget the alias (junction/symlink) the workspace was admitted through | **spawned (1 spawn)** — QH-02 | `refused`, 0 spawns |
| S-WORKSPACE | replace the admitted workspace path with a link outside the root | raw `UnauthorizedAccessException` escapes the adapter unclassified | `refused` (`codex.workspace-refused`), 0 spawns |
| S-TARGET | delete and recreate the admitted directory at the same path (new object identity) | **spawned (1 spawn)** | `refused`, 0 spawns |
| S-ROOT | replace the approved root itself with a junction | **spawned (1 spawn)** | `refused`, 0 spawns |
| S-ANCESTOR | replace an ancestor of the root | **spawned (1 spawn)** | `refused`, 0 spawns |

Ubuntu (WSL2, log `negative-control-wsl-ubuntu.log`) — identical pattern:

| Class | Baseline | Candidate |
| --- | --- | --- |
| S-ALIAS | spawned | refused |
| S-WORKSPACE | raw `UnauthorizedAccessException` | refused |
| S-TARGET | spawned | refused |
| S-ROOT | spawned | refused |
| S-ANCESTOR | spawned | refused |

## Reading

- Baseline: 4 of 5 substitution classes reached the OS process spawn; the
  fifth leaked an unclassified exception. Path re-resolution of *stored*
  paths is insufficient (S-ALIAS), and containment alone is insufficient
  (S-ROOT, S-ANCESTOR, S-TARGET).
- Candidate: all five refused with `codex.workspace-refused`, zero spawns, on
  both platforms. Admission-time rejections (A-*) are unchanged, proving the
  harness is not vacuous.
- The classes map to the remediation mechanisms: S-ALIAS → re-resolve original
  inputs at launch; S-TARGET/S-WORKSPACE → workspace identity pinning;
  S-ROOT/S-ANCESTOR → ancestor-chain identity pinning.

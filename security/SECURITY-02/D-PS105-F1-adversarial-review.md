# D-PS105 — F1 adversarial review: executable and schema admission

## What was challenged

| Control | Challenge | Candidate result |
| --- | --- | --- |
| SEC21 | Replace the admitted executable with a different file before launch | refused `codex.executable-refused` naming `executable-identity-changed`; **0 spawns** |
| SEC21b | Rewrite the admitted executable in place (same object, new bytes) | refused naming `executable-content-changed`; 0 spawns |
| SEC21c | Replace the executable with a file symlink to another target | refused (identity or content class). Runs on Linux CI and WSL; an unprivileged Windows host records the environmental limit and the identity/hash pins are covered by SEC21/SEC21b instead |
| SEC21d | Legitimate CLI update applied under a stale admission | refused; accepted only through fresh host options; second adapter spawns once |
| SEC22 | Replace the admitted output schema | refused `codex.executable-refused` (schema class); 0 spawns |
| SEC22b | Rewrite the schema in place | refused naming `schema-content-changed`; 0 spawns |
| SEC23 | Stable pinned executable | spawns with the resolved absolute path, not the bare name |
| SEC24 | Shadow the name on `PATH` between admission and launch | refused `executable-resolution-changed`; 0 spawns |
| SEC25 | Schema missing at admission | rejected at admission |
| SEC26 | Refusal surfaces | summary carries the refusal class, never a filesystem path |
| SEC26b | Name unresolvable at admission, appears later | refused `executable-appeared` at launch; 0 spawns |

## Owner review questions

**Trusted vs untrusted configuration authority.** `CliPath`, the output-schema
path and the approved workspace root are host configuration. Admission is
performed from that configuration; nothing in an operation request can select
or replace the executable. A caller who can change host configuration is the
host, and is outside the boundary this pin claims.

**In-place modification.** Detected by SHA-256 over the pinned object
(SEC21b, SEC22b), not merely by object identity.

**PATH shadowing.** A bare name is resolved once at admission and the resolved
absolute path is pinned and spawned. Changing `PATH` afterwards cannot change
what a bound admission launches (SEC24). A name that never resolved is a
documented weak case: its later appearance is refused at launch
(`executable-appeared`, SEC26b) but cannot be pinned in advance.

**Appearance after unresolved admission.** Refused, 0 spawns.

**Replacement and link substitution.** Refused; links are a different object
and, when followed, different bytes. SEC21c executes the link case where the
host permits link creation.

**Residual TOCTOU.** Verification happens immediately before spawn, so the
window is narrow but not zero: a writer who can modify the object inside that
window wins. Recorded in D-PS104 and D-PS128; not claimed closed.

**Legitimate CLI updates.** Deliberately indistinguishable from tampering under
a stale admission. The supported workflow is re-admission through fresh host
options (SEC21d), which is the host's explicit act.

**Prerequisites.** Profile S1 remains a host obligation: the resolved CLI
location and every directory used to resolve it must not be writable by the
subordinate whose work the CLI executes. Without S1, the pin detects swaps but
cannot prevent a same-privilege writer from winning the verify→spawn race.

## Verdict

Implemented and qualified. The baseline controls N1 and N2 show the
predecessor launched by spawn-time `PATH` and passed any caller-supplied path
through unmodified; the candidate refuses both. Residuals: verify→spawn
TOCTOU and the bare-unresolved-name weak case. Both are named, not implied
closed.

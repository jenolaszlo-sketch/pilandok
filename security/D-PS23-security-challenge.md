# D-PS23 — Independent security challenge (Phase K, self-review)

Method: re-read the full diff of `b676878` adversarially, then re-run the
attacks. This is a self-review, not an external audit; no external party was
engaged (out of scope and not authorized).

## Findings and dispositions

| # | Challenge | Result |
| --- | --- | --- |
| C1 | Does the fix rely on path validation alone? | No — identity pinning of root/ancestors/workspace added; S-ROOT/S-ANCESTOR/S-TARGET now refused where pure containment passed (D-PS04) |
| C2 | Is any refusal masked or misclassified? | SEC-16 proves unexpected identity errors propagate unmasked; only `UnauthorizedAccessException` maps to `codex.workspace-refused` (D-PS10) |
| C3 | Can the refusal leak host paths? | SEC-20 asserts messages contain no root/parent path |
| C4 | Do verification handles leak? | SEC-19 (200 verifications then delete succeeds) |
| C5 | Is there a path-only fallback on unsupported hosts? | No — `PlatformNotSupportedException` fail-closed (SEC-13/14) |
| C6 | Is the residual race claimed closed? | No — D-PS07 documents the verify→spawn window and profile S1; no race-free claim anywhere in the diff |
| C7 | Windows-specific identity caveat? | Recorded in D-PS11: FAT/exFAT may lack stable file indices; NTFS/ReFS roots assumed; containment still enforced regardless |
| C8 | Linux struct-stat assumption? | Only first 16 bytes of `struct stat` read; valid on linux-x64/arm64 glibc+musl; verified empirically under WSL2 Ubuntu; 32-bit fails closed |
| C9 | Could the new tests pass only because of the harness? | No — SEC-11/15 use a test factory, but the negative control runs the identical scenarios against the baseline and they spawn there; production factory untouched |
| C10 | Did anything weaken authorization/approval elsewhere? | Diff touches only the Codex workspace boundary + tests + experiments; Hufu/Qingniao/Guihua untouched (F7 registered, not fixed) |
| C11 | Public API weakened? | No — additive-only, package validation green (D-PS13) |
| C12 | Historical tests removed for convenience? | No — opposite: six skip sites restored as real tests (D-PS17) |
| C13 | Credentials or real workloads touched? | No — synthetic fixtures only; confidentiality scan in D-PS02 |
| C14 | Merge/force-push/publication side effects? | No — branch push only; `main` untouched; draft PR unmerged; no tags; publish workflow disabled |

## Residual accepted risks (owned by the architecture, not hidden)

- Residual verify→spawn TOCTOU under profile S1 (D-PS07).
- FAT/exFAT identity caveat on Windows (D-PS11).
- Adjacent findings F1–F7 deferred with owners (D-PS14).
- Environmental: toolkit automation unavailable on this host (D-PS02).

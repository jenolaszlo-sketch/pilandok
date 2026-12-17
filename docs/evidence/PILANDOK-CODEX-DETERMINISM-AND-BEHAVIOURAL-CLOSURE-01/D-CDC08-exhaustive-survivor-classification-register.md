# D-CDC08 â€” Exhaustive Survivor Classification Register

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

Register inherited from `PILANDOK-CODEX-BEHAVIOUR-QUALITY-01`
(`survivors/codex-survivor-classified.txt`, 233 rows) and **re-triqued** against
the current working tree. Machine-readable companion of record remains the
predecessor register; the corrections made this commission are recorded below
rather than by editing it.

## 1. Population reconciliation

| Campaign | Executed | Survived | Note |
|----------|----------|----------|------|
| Predecessor baseline (F1, `11c17c0`) | 871 | 233 | register source |
| Predecessor batch 1 (CBQ1, `2b90f60e`) | 876 | 230 | population +5, survivors âˆ’3 |
| **This commission (CDC1, `7e10a6b6`)** | **871** | **230** | population back to 871; **survivors unchanged from CBQ1** |

The register's 233 rows therefore over-state the current survivor count by
three. Those three were killed by the contract witnesses added by the
predecessor's batch 1 and are already recorded in its D-CBQ18.

## 2. Class distribution (register basis, 233 rows)

| Class | Count | Revised this commission |
|-------|-------|-------------------------|
| `GAP-observable-side-effect` (K-6) | 48 | **split 35 load-bearing / 13 compile-equivalent** |
| `GAP-comparison-boundary` (K-7) | 34 | unchanged |
| `GAP-other-investigate` (K-11) | 33 | **partially resolved** (18 of 33) |
| `E1-libconv-ConfigureAwait` | 23 | unchanged â€” equivalence retained |
| `GAP-boundary-string-empty` | 23 | unchanged |
| `GAP-branch-observability` (K-9) | 18 | unchanged |
| `PLATFORM-UNREACHABLE-linux` | 14 | confirmed; the evidence is empirical |
| `GAP-assertion-retryable` (K-1) | 12 | **reduced by 3** â€” batch 1 killed three |
| `GAP-lifecycle-guard` (K-8) | 11 | unchanged |
| `GAP-predicate-combination` (K-10) | 10 | unchanged |
| `PLATFORM-CONDITIONAL-investigate` | 7 | unchanged â€” cause still unresolved |

## 3. Mandate classification mapping

| Mandate category | This commission's evidence |
|------------------|----------------------------|
| Reachable behavioural defect | K-6 rows proved by rehearsal (e.g. the malformed-line branch) |
| Missing behavioural witness | K-1 residue, K-5, K-9 |
| **Architectural testability limitation** | `MalformedLines` counter is **not** exposed on any public surface â€” confirmed by full `src/` search |
| Platform-specific reachability | the 14 `WindowsRequired` mutants (empirically demonstrated) |
| Equivalent mutation candidate | the 13 compile-equivalent K-6 rows; plus the 23 ConfigureAwait E1 retained by the predecessor's independent review |
| Tooling / measurement anomaly | the 6-mutant timeout swing between CBQ1 and CDC1 (D-CDC05 Â§4) |
| **Unresolved** | 15 K-11 rows and the 7 platform-conditional rows |

## 4. Equivalent-mutant and unreachability claims are kept separate

- **Compile-equivalent (13 K-6 rows):** proven by inspection â€” removing a
  close brace, a doc comment, a blank line or a parameter-default token cannot
  change behaviour. These are **equivalence claims**, not difficult tests.
- **Platform-unreachable (14 rows):** proven by rehearsal â€” the same mutation
  on the array the platform reads is caught by three existing witnesses, so the
  mutants are reachable in principle and unreachable only on Linux.
- **ConfigureAwait E1 (23 rows):** inherited equivalence from the predecessor's
  independent review; **not re-adjudicated here**, because re-adjudicating it
  would reopen a decision already taken with independent evidence.

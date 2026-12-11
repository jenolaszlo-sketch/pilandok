# D-PS129 — Owner decision table

The commission ends at owner review with exactly one disposition. The options
below are stated explicitly so the choice is auditable.

| Option | Meaning | Consequence |
| --- | --- | --- |
| **A** | Accept as fully closed: every finding implemented and qualified, no residual obligations | Would overstate F1/F7 residuals and S1; not supported by the evidence |
| **B** | Accept as qualified remediation with recorded prerequisites and residuals; no blocking defect | F1–F7 are implemented and qualified; S1, R1/R3, R8, and R9 remain owner-visible obligations; no promotion, freeze, tag, or publication |
| **C** | Return for remediation: at least one blocking defect | Not supported: no control fails at the final tree |
| **D** | Reject/withdraw the remediation | Not supported: baseline defects are reproduced and candidate controls pass |

## Selected disposition

**B — accepted as qualified remediation, with recorded host prerequisites and
residuals; no canonical promotion, no contract freeze, no release, no
publication.**

## Why B rather than A

- F1's pin cannot prevent a same-privilege writer inside the verify→spawn
  window; S1 is a host permission obligation.
- F7's attachment is deliberately not a MAC; authenticity needs a host-owned
  key (R9) and consumers must revalidate context (R8). Calling this “fully
  closed” would be false.
- F5 cannot confirm descendant termination on any supported platform; the
  honest status is “unsupported and reported”.

## Why not C or D

- Every finding has at least one executable control that fails at the baseline
  and passes at the candidate.
- The full solution, both TFMs, Linux leg, coverage, format, pack, consumers,
  hosted CI, and fresh-clone recovery are green (D-PS116–D-PS123).
- No blocking defect was found; returning for remediation would have no
  specified target.

## Conditions attached to acceptance

1. Hosts implement S1: the pinned CLI location and its resolution path are not
   writable by the subordinate.
2. Consumers treat a resolved attachment as unauthenticated input and
   revalidate it against host-owned records.
3. F1/F7 residuals (R1, R3, R8) remain in the risk register.
4. Any keyed attachment design is a separate commission with host key
   ownership.

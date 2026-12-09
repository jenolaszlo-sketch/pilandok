# D-PI128 — Equivalent-mutant and evidence-equivalence assessment

## Mutant equivalence classes (summary; per-mutant registers in D-PI122)

Equivalence is claimed only where the mutant's observable contract is
invariant, with the reason recorded per class (EQ-PLAT / EQ-CASE / EQ-FILTER /
EQ-TEXT / EQ-STMT). No "equivalent" claim is made for any deny/refuse guard:
those were either killed or killed by MW witnesses (P0 = 0, D-PI121/D-PI127).

## Evidence equivalence across revisions

- Production source of the mutation campaign working tree is identical to the
  sealed SECURITY-02 tree (`be6f1a8`) plus the Phase A commit (`1ce8d29`,
  tool pinning only). Verified: `git diff be6f1a8 1ce8d29 -- src components`
  is empty for production code; post-Phase-A changes are tests, docs, and
  mutation infrastructure only.
- Therefore SECURITY-02's sealed security-qualification evidence (CI run
  48253779185, consumers, fresh-clone) remains valid for the production code,
  and INTEGRATION-01 adds: mutation governance, witness tests, and the
  re-executed N1–N9 baseline controls (D-PI113).
- Ordinary-test evidence is NOT transferred: the full suite was re-executed
  on the candidate (D-PI108, and again after Phase F test additions —
  `logs/integ-full-solution-f.log`, exit 0).

## What is explicitly NOT claimed

- A 100% mutation score on Qingniao/Abstractions is not proof of defect-free
  code; it means every generated mutant in the executed scope was detected
  (GP-04).
- Timeout mutants are counted as not-killed; they are not evidence of weak
  assertions (L5).
- Windows-only execution of mutation scopes leaves platform-conditional
  mutants classified, not executed (L2).

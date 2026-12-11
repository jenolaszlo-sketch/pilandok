# D-PUB103 — Integrity verification (recomputed 2026-12-11)

Recompute-verify of all path-prefixed `INTEGRITY-MANIFEST.md` rows against the canonical evidence store `D:\projects\pilandok`.

**Command:** `powershell -File D:\temp\pilandok-id01\verify-prefixed.ps1` (script: recomputes SHA-256 for every manifest row prefixed `integration/`, `release/`, or `security/`).

**Result (2026-12-11):**

```
checked=357 mismatches=0 (of which IDENTITY-01 rows: 77)
INTEGRITY-VERIFY-OK (integration + release + security rows, incl. PILANDOK-IDENTITY-01)
```

- 357 prefixed rows checked, **0 mismatches, 0 missing** — matches the sealed predecessor expectation exactly.
- 77 of the rows are the `release/IDENTITY-01/` evidence section (`## PILANDOK-IDENTITY-01 Evidence`).
- Scope note: 16 bare-filename rows (no directory prefix) are section-root-relative pre-existing rows referencing files that live outside the prefixed scope; they are not part of the standard verify scope and were out of scope for the predecessor verifications as well (unchanged).

Integrity of the sealed predecessor evidence is intact at admission.

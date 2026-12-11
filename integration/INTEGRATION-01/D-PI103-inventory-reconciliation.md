# D-PI103 — Evidence inventory reconciliation (35 + 10 vs 46)

## Reported numbers

SECURITY-02 sealing reported "35 documents + 10 logs = 46 total files" in the
durable mirror `D:\projects\pilandok\security\SECURITY-02\`.

## Recomputed counts (2026-12-09)

| Measure | Count |
| --- | ---:|
| `*.md` documents (top level) | 35 |
| files under `logs/` | 10 |
| **files total** (`-File -Recurse`) | **45** |
| items total (`-Recurse`, includes directories) | 46 |
| directories | 1 (`logs/`) |
| manifest rows matching `security/SECURITY-02` | 46 = 45 file rows + 1 section heading |

## Reconciliation

The "46" figure came from a recursive item count that included the `logs/`
directory entry itself. The correct file accounting is **45 files
(35 documents + 10 logs)**, and the integrity manifest contains exactly 45
hashed file rows plus its section heading. No file is missing and no file is
unaccounted for; every one of the 45 files was re-hashed against the manifest
during admission (D-PI102) with 0 mismatches.

This admission ledger records the correction; sealed SECURITY-02 evidence is
not modified (GP-02).

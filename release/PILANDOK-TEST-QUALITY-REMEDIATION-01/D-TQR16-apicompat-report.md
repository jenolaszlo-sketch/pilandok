# D-TQR16 — ApiCompat Report vs v0.1.0-preview.7

Commission: PILANDOK-TEST-QUALITY-REMEDIATION-01
Method: line-level comparison of every `PublicAPI.Shipped.txt` /
`PublicAPI.Unshipped.txt` entry (14 files, 7 packages) between the sealed tag
`v0.1.0-preview.7` and the commission head. A removal of any API line that
exists at the tag is a compatibility break; additions are permitted but are
reported. Raw data:
`logs/apicompat/apicompat.json`.

## Result: 14 / 14 files byte-identical — PASS

| Package | Shipped lines (tag = head) | Unshipped lines (tag = head) | Missing at head | Added at head |
|---------|----------------------------|-------------------------------|------------------|----------------|
| Pilandok.Execution | 84 | 278 | 0 | 0 |
| Pilandok.Execution.Abstractions | 714 | 64 | 0 | 0 |
| Pilandok.Execution.Authorization | 0 | 14 | 0 | 0 |
| Pilandok.Execution.Codex | 0 | 213 | 0 | 0 |
| Pilandok.Planning | 0 | 860 | 0 | 0 |
| Pilandok.Planning.AI | 0 | 300 | 0 | 0 |
| Pilandok.Planning.Durable | 0 | 6 | 0 | 0 |

- Total API lines compared: 1 633. Removals: 0. Additions: 0.
- The commission made no public-API change: the only production edit
  (`ExecutableAdmission` refactor, D-TQR05) touches an `internal` type.
- The `PublicAPI` analyzers run inside every build and test run; the
  commission's ordinary suites (and every campaign gate) therefore also
  enforce API-surface consistency at compile time.

## Consumer smoke

A consumer-build smoke against the branch packages is executed as part of the
closure record (D-TQR17): a throwaway consumer project references the built
packages and compiles against the unchanged public surface.
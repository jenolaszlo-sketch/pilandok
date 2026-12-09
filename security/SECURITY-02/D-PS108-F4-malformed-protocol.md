# D-PS108 — F4 malformed protocol records

## Contract

`CodexJsonlEvent.TryParse` is total: it never throws, and every input maps to
a modelled event, an `Unknown` event, or `Malformed`. Malformed means invalid
JSON, a wrong field type, or a truncated record. A malformed record fails the
operation as `codex.protocol-malformed` (`Remote` → `Failed`), and the first
failure wins, so no later record can turn the operation into success. A
well-formed unmodelled event remains an ignorable `Unknown`; it is counted and
never converted into success.

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| SEC33 | Malformed record followed by a valid completion | `Failed`, `codex.protocol-malformed` |
| SEC34 | Valid completion followed by a malformed record | still `Failed`, protocol class |
| SEC39 | Truncated final record (no newline/close) | protocol failure, never success |
| SEC40 | Well-formed unknown extension event | counted `Unknown`; a genuine completion still succeeds |
| SEC41 | Conflicting terminal events (`error` then `turn.completed`) | first failure wins (`codex.remote-error`) |
| SEC42 | Oversized raw record | parsed as `Unknown` with raw capture bounded to 1,024 chars; no crash |

Existing parser tests also cover wrong field types (`{"type":42}`) and
non-object JSON; both are `Malformed` rather than exceptions.

## Owner review questions

**Malformed → valid completion.** Never success (SEC33).

**Valid completion → malformed.** Never success; the later malformed record
cannot retroactively validate (SEC34).

**Wrong field types.** Total parser; `Malformed`.

**Truncation.** SEC39.

**Unknown valid extensions.** Ignorable, so forward-compatible extension events
do not break an otherwise valid turn (SEC40).

**Oversized records.** Bounded capture, no crash (SEC42); the read pump also
enforces `MaxOutputBytes`.

**Unexpected exit / conflicting terminal events.** Conflicting terminal events
are first-failure-wins (SEC41). A clean exit without a completed turn fails as
`codex.incomplete-evidence`; a non-zero exit without a structured error fails
as `codex.exit-failed` (adapter pump). Exit alone never grants success.

**Protocol failure vs internal implementation failure.** Malformed records
produce `codex.protocol-malformed` and settle `Failed`. Adapter/pump
exceptions produce `codex.pump-failed` (`Transport`), which settles `Unknown`.
The two classes are distinguishable by code and state, and neither can yield
success.

## Baseline contrast

The Phase B controls observed the predecessor's parser returning
`Unknown(type="")` for `{not json` and therefore letting the operation succeed
after a malformed record (N5), and throwing `InvalidOperationException` on
`{"type":42}` (N5b). Both are removed by the total parser and the terminal
failure mapping.

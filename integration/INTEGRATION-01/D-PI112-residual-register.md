# D-PI112 — Residual security limitation register (carried, not weakened)

Per GP-03 these accepted SECURITY-02 limitations are carried verbatim into the
integration candidate; none was removed, weakened or reinterpreted. Retirement
would require new implementation plus executable evidence (none exists).

| ID | Limitation | Origin | Status in candidate | Verification that docs/API do not overclaim |
| --- | --- | --- | --- | --- |
| R1 | S1: pinned-location permissions are a host prerequisite | SECURITY-02 D-PS128 | carried; documented | `ExecutableAdmission.cs` XML docs state the host responsibility; no runtime guarantee claimed |
| R2 | Verify→spawn TOCTOU window | SECURITY-02 D-PS128 | carried; documented | `VerifyBeforeLaunch` doc comment states re-verification narrows but does not eliminate the window |
| R3 | Bare-name resolution weak case (`IsExecutableIdentityBound=false`) | SECURITY-02 D-PS104 | carried; documented weak case | property doc states identity is unbound for bare names |
| R4 | F7 attachment is not a MAC / not authenticated integrity / not tamper-resistant | SECURITY-02 D-PS111–113 | carried; contractual | `HufuExecutionAttachment.cs` and CHANGELOG explicitly say "not a bearer credential / MAC"; executable test `Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context` |
| R5 | Keyed F7 design is a future prerequisite | SECURITY-02 D-PS128 | deferred obligation | recorded in D-PI143 register |

Doc/API claim audit performed during this phase: grep over `src/**/*.cs` XML
docs, `CHANGELOG.md`, `docs/codex-protocol-support.md` for
`authenticated|cryptographic|tamper|MAC|guarantee` — the only occurrences are
explicit **negations** ("not a MAC", "not a bearer credential", "not an
OS-level resource-containment guarantee"). No stronger guarantee is implied.

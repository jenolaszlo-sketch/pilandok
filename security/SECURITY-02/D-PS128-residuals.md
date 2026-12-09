# D-PS128 — Residuals, prerequisites, and unsupported properties

| ID | Residual | Class | Who controls it | Evidence / disposition |
| --- | --- | --- | --- | --- |
| R1 | Verify→spawn TOCTOU: a writer who can modify the executable inside the final verification window can still win | Residual | Host (S1 permissions) | Documented in D-PS104/105; not claimed closed |
| R2 | Pinned location must not be writable by the subordinate | **Prerequisite S1** | Host | D-PS104/105; without it R1 is reachable |
| R3 | Bare executable name unresolved at admission cannot be pinned in advance | Residual (weak case) | Host (supply absolute path) | `IsExecutableIdentityBound=false`; later appearance refused (`executable-appeared`) |
| R4 | Full environment inheritance re-exposes ambient secrets | Opt-in weakness | Host | SEC29; explicit boolean and documentation |
| R5 | Environment filtering is not filesystem credential isolation | Non-claim | — | D-PS106; no sandbox claim |
| R6 | Real Codex CLI stdin form not probed on this host | Environmental limit | CI/host with CLI | Documented upstream; synthetic children + consumer qualify the adapter |
| R7 | Descendant termination is never confirmed | **Unsupported** | Platform | `DescendantTerminationConfirmed` always false; report note states it |
| R8 | Attachment authenticity: a party able to author v2 for the correct binding can fabricate context fields | Residual → **mitigated** | Consumer host | Executable test `Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context`; contract text; consumer must revalidate against host-owned records |
| R9 | Keyed attachment (MAC) requires a host-owned key with ownership, rotation, domain separation | **Prerequisite** for a future design | Host / future commission | D-PS111 option B |
| R10 | Documented QH-02 verify→spawn residual remains | Residual from SECURITY-01 | Host | Unchanged; not worsened by F1–F7 |

## Non-claims kept explicit

- The pin is continuity, not executable trust.
- The deadline bounds the operation; it does not prove the child died.
- The attachment is a bound transport record, not a bearer credential or MAC.
- No sandbox, privilege, network, or filesystem-isolation guarantee is added.

## Owner-visible consequences

If the owner accepts this remediation, the acceptance is conditional on S1
(host permissions) and on consumer revalidation for R8. Those are not
implementation gaps; they are boundary obligations that the library cannot
discharge from inside the process.

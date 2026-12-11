# D-PS113 — F7 adversarial review and residual

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| `Permit_returns_a_resolvable_attachment_carrying_only_the_child_context` | A permit produces an attachment derived from the child context only | resolves with the expected binding; carries only the child context |
| `Attachment_round_trip_is_exact_and_kind_scoped` | Round-trip fidelity / foreign kind | exact round-trip; foreign kind refused |
| `Attachment_copied_to_another_delegation_is_refused` | Copy a value to a different delegation | refused |
| `Attachment_from_an_earlier_generation_is_refused` | Stale generation | refused |
| `Legacy_unbound_encoding_is_refused_not_upgraded` | `hufu-context-v1` value | refused, never silently upgraded |
| `TryResolve_rejects_foreign_kind_malformed_value_and_missing_attachment` | Missing/foreign/malformed | false, no throw |
| `Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context` | A party authors a value for the **correct** binding with altered context fields | resolution succeeds by design; the test asserts this and therefore proves the consumer must revalidate. No authenticity is claimed. |
| `Workspace_mismatch_denies_without_authority_contact` | Announced workspace differs from host-resolved binding | denied `qingniao.start-workspace-mismatch`; authority never contacted |
| `Workspace_comparison_is_ordinal` | Case/normalization difference | ordinal comparison; no accidental match |
| `Unknown_binding_denies`, `Binding_resolver_failure_is_unavailable` | No/unknown binding | deny / unavailable, never permit |
| `Noncanonical_provider_denies_without_authority_contact` | Non-canonical provider path | denied before authority |
| `Denied_authority_denies_with_hufu_reason`, `Unavailable_authority_is_unavailable_not_permit` | Authority outcome mapping | deny preserves the Hufu reason; unavailable does not become permit |
| `Narrowing_between_attempts_is_respected` | Changed authority between attempts | each attempt re-evaluates current authority |
| `Permitted_start_builds_exact_request_with_snapshot_binding` | Request construction | exact binding from host state, `g0`/`provider-start`, fresh nonce |

## Baseline contrast

- N8: the predecessor's authorizer permitted a start whose announced workspace
  (`workspace-b`) differed from the authority-resolved workspace
  (`workspace-a`), and contacted authority once. The candidate denies before
  contact.
- N9: the predecessor's `hufu-context-v1` value resolved without any expected
  delegation, so any correctly shaped value was accepted. The candidate
  requires the expected binding and refuses v1.

## Residual (explicit, tested)

The attachment is a bound transport record, not a MAC. A party who can author
`hufu-context-v2` for the correct delegation/generation — i.e. can write the
attachment value — can fabricate the context fields. The executable control
`Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context` proves
this rather than hiding it.

Consumer obligation, stated in the public contract and the CHANGELOG: after a
successful `TryResolve`, revalidate tenant, subject, run, revision, and fence
against the host-owned execution record and current Hufu authority before
constructing an authorized execution. A false resolution must fail closed.

Closing this residual would require option B from D-PS111: a host-owned key
with ownership, rotation, and domain separation. That is a prerequisite for a
future keyed design, not part of this commission.

## Verdict

Implemented and qualified, with a documented and executable residual plus a
named consumer obligation. Status **mitigated** is the accurate word for the
authenticity half; the binding half is fully closed (foreign/stale/legacy
values refused).

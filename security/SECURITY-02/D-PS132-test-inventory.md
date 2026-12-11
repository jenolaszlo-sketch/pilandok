# D-PS132 — Adversarial test inventory

## Codex suite (`tests/Penghou.Qingniao.Codex.Tests/CodexSecurity02Tests.cs`)

| ID | Name | Finding |
| --- | --- | --- |
| SEC21 | Executable replacement after admission is refused without spawn | F1 |
| SEC21b | Executable in-place content rewrite is refused without spawn | F1 |
| SEC21c | Executable replaced by symlink is refused where links are available | F1 |
| SEC21d | A legitimate update is admitted only through fresh options | F1 |
| SEC22 | Schema replacement after admission is refused without spawn | F1 |
| SEC22b | Schema in-place content rewrite is refused without spawn | F1 |
| SEC23 | Stable pinned executable spawns with resolved path | F1 |
| SEC24 | Path shadowing between admission and launch is refused | F1 |
| SEC25 | Missing schema at admission is rejected | F1 |
| SEC26 | Refusals do not disclose paths | F1 |
| SEC26b | Executable appearing after unresolved admission is refused | F1 |
| SEC27 | Default environment excludes ambient canary | F2 |
| SEC27r | Real child process environment excludes ambient canary | F2 |
| SEC28 | Explicit host addition reaches the child environment | F2 |
| SEC28r | Real child receives only the explicit addition | F2 |
| SEC29 | Full inherit is an explicit weak profile | F2 |
| SEC30 | Invalid environment entry is rejected at construction | F2 |
| SEC31 | Prompt is absent from argv and delivered through stdin | F3 |
| SEC31r | Real child receives multiline and large prompt over stdin | F3 |
| SEC31b | Blocked stdin transmission never blocks the operation | F3 |
| SEC32 | Resume invocation carries no prompt and no stdin positional | F3 |
| SEC33 | Malformed record followed by valid completion never succeeds | F4 |
| SEC34 | Valid completion followed by malformed record still fails closed | F4 |
| SEC39 | Truncated final record is a protocol failure | F4 |
| SEC40 | Unknown valid extension event does not block success | F4 |
| SEC41 | Conflicting terminal events: first failure wins | F4 |
| SEC42 | Oversized raw record is truncated, not crashing | F4 |
| SEC35 | Cancellation reports observed exit, not confirmed tree termination | F5 |
| SEC36 | Kill failure is recorded and termination stays unconfirmed | F5 |
| SEC37 | Deadline bounds a hung child and retry cannot extend it | F6 |
| SEC37b | Continuous output cannot extend the run deadline | F6 |
| SEC38 | Non-positive deadline is rejected at construction | F6 |

The suite also retains 93 pre-existing Codex tests plus two parser expectations
updated by F4, for 127 executions per TFM.

## Hufu suite (F7)

| Name | Purpose |
| --- | --- |
| `Permit_returns_a_resolvable_attachment_carrying_only_the_child_context` | permit/attachment shape |
| `TryResolve_rejects_foreign_kind_malformed_value_and_missing_attachment` | fail-closed resolution |
| `Attachment_round_trip_is_exact_and_kind_scoped` | fidelity/kind |
| `Attachment_copied_to_another_delegation_is_refused` | foreign binding |
| `Attachment_from_an_earlier_generation_is_refused` | stale binding |
| `Legacy_unbound_encoding_is_refused_not_upgraded` | v1 refusal |
| `Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context` | explicit non-authenticity residual |
| `Workspace_mismatch_denies_without_authority_contact` | F7 workspace binding |
| `Workspace_comparison_is_ordinal` | comparison semantics |
| `Permitted_start_builds_exact_request_with_snapshot_binding` | request construction |
| `Unknown_binding_denies` | unknown binding |
| `Noncanonical_provider_denies_without_authority_contact` | provider canonicality |
| `Denied_authority_denies_with_hufu_reason` | deny mapping |
| `Unavailable_authority_is_unavailable_not_permit` | unavailable mapping |
| `Narrowing_between_attempts_is_respected` | re-evaluation |
| `Binding_resolver_failure_is_unavailable` | resolver failure |

## Phase B baseline controls (`tests/Sec02BaselineControls/Program.cs`)

| ID | Finding | Observation |
| --- | --- | --- |
| N1 | F1 | spawn-time PATH selects shim B after admission of shim A |
| N2 | F1 | caller-supplied path reaches spawn unvalidated |
| N3 | F2 | real child inherits 62 variables including canary |
| N4 | F3 | prompt is an argv element |
| N5 | F4 | malformed JSON → ignorable Unknown → success |
| N5b | F4 | wrong field type throws |
| N6 | F5 | kill failure escapes; state stays Running |
| N7 | F6 | no deadline; hung child runs until external cancel |
| N8 | F7 | workspace mismatch permitted |
| N9 | F7 | v1 value resolves without expected delegation |

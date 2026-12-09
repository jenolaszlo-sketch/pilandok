# D-PI124 — Phase F test additions (mutation witnesses MW-*)

Files added/changed on the candidate (all test-only):

- `tests/Penghou.Qingniao.Hufu.Tests/HufuMutationWitnessTests.cs` (new, 7 tests):
  - `MW_F7_Version_prefix_is_enforced_even_with_correct_part_count` — kills
    HufuExecutionAttachment.cs:98 logical survivor (forged 8-part value with
    wrong version prefix must throw).
  - `MW_F7_Binding_with_control_character_is_rejected` — kills :164 logical and
    `Any→All` survivors.
  - `MW_F7_Encode_null_context_throws`.
  - `MW_F7_Decode_empty_value_throws_argument_not_format`.
  - `MW_F7_Null_authorization_context_denies_without_throwing` — kills
    Authorizer:52 logical survivor; asserts Denied + `qingniao.start-context-invalid`
    + zero authority contacts (fail closed, no authority call on invalid input).
  - `MW_F7_Deny_without_decision_reason_uses_bounded_default_reason` — kills
    :119 null-coalescing survivor; asserts `qingniao.start-denied`.
  - `MW_F7_Unavailable_without_decision_reason_uses_bounded_default_reason` —
    kills :121 survivor; asserts `qingniao.start-unavailable`.
- `tests/Penghou.Qingniao.Codex.Tests/CodexSecurity02Tests.cs` (extended, 5 tests):
  - `MW_F2_Malformed_environment_key_is_rejected_at_construction` ("=x", "A=B") —
    kills EnvironmentPolicy:58 / CodexExecOptions:214 equality+logical survivors.
  - `MW_F2_Environment_key_with_null_character_is_rejected`.
  - `MW_F2_Environment_value_with_null_character_is_rejected` — kills :65/:221 NUL survivors.
  - `MW_F4_Non_object_usage_falls_back_to_flat_token_fields`.
  - `MW_F4_Partial_usage_is_preserved_not_discarded`.
  - `MW_F4_Zero_token_counts_are_valid_usage`.

Ordinary-suite validation of these tests: full solution run, results in
D-PI127 / `logs/integ-full-solution-f.log`.

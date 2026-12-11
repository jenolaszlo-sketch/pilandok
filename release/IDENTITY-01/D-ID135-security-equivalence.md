# D-ID135 — Security-scope test equivalence (Phase G)

Security-relevant scopes (AGENTS.md M2: `src/Pilandok.Execution.Codex/**`,
`src/Pilandok.Execution.Authorization/**` — paths renamed in Phase D, policy
text unchanged):

| Scope | Tests net8.0 | net10.0 | Baseline (RELEASE-01) | Match |
| --- | --- | --- | --- | --- |
| `Pilandok.Execution.Authorization.Tests` (Hufu preflight, attachment) | 29 | 29 | 29×2 | ✅ |
| `Pilandok.Execution.Codex.Tests` (process isolation, workspace containment) | 134 | 134 | 134×2 | ✅ |

- The security negative-control experiment
  `experiments/security-01/Pilandok.Security.NegativeControl` **builds clean**
  against the renamed project reference (`logs/experiments-build-20261211.log`);
  all three experiments (architecture-01, qh02, security-01) compile with 0
  errors after the path rewrite `..\..\..\components\guihua\src\…` →
  `..\..\..\src\Pilandok.*\…`.
- Security-observable contract strings are KEEP-class and unchanged
  (D-ID116): the consumer round-trip proves `HufuExecutionAttachment.EncodingVersion
  == "hufu-context-v2"` and binding/generation binding refusal still behave
  identically (D-ID134 checks `attachment-encoding-version-v2`,
  `attachment-resolves-with-binding`, `attachment-refused-for-other-delegation`).
- No security control was weakened: the diff is moves + mechanical identifier
  replacement only (reviewed per phase commits); `TreatWarningsAsErrors` and
  analyzer settings unchanged (guihua analyzer settings ported verbatim, D-ID118).

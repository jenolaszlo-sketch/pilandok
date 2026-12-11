# D-PS124 — Combined scenarios and QH-02 continuity

## Combined end-to-end scenario

The independent consumer (D-PS121) is a single executable scenario that
combines the findings rather than testing them in isolation:

1. Admit a CLI path and workspace (F1) and assert both identity-bound flags.
2. Start one operation through the adapter (F2/F3): the factory receives an
   argv without the prompt, a `-` sentinel, the prompt via stdin, and an
   allowlist environment without the ambient canary.
3. Deliver `thread.started` and `turn.completed`, reaching `Succeeded` (F4
   totality and completion-evidence rules).
4. Encode a v2 attachment and resolve it with the correct binding, then refuse
   it for another delegation (F7).

This runs on both `net8.0` and `net10.0` from packages only. It demonstrates
that the findings compose: the environment filter does not remove the stdin
transport, admission does not block the synthetic child, and the parser still
reaches success on valid input while failing malformed input.

## Additional combined controls inside the suite

- SEC21d combines admission refusal with legitimate re-admission and a real
  spawn.
- SEC27r/SEC28r combine the invocation config with a real child environment.
- SEC31r combines stdin transport with a real child and multiline/large
  content.
- SEC33/SEC34 combine malformed records with otherwise valid completion.
- SEC37 combines the deadline with cancellation-free hang and retry
  attachment.
- SEC37b combines continuous output with the deadline and pump shutdown.

## QH-02 continuity

QH-02 is the SECURITY-01 workspace-execution boundary. Its behaviour is
exercised in `Penghou.Qingniao.Tests` (467 executions on each TFM), including:

- an unauthorised workspace refusal produces
  `ExternalOperationProviderException(Transport, "codex.workspace-refused",
  retryable: false)` and **zero provider spawns**;
- contract-valid states stay `Unknown` on transport failure;
- the documented verify→spawn TOCTOU residual is unchanged;
- no sandbox claim is added.

The F1–F7 changes do not touch that refusal mapping. The full-solution run is
the regression evidence: 1,313 executions, 0 failed.

## Why this is not a new sandbox claim

Combining checks does not add isolation. The pin is continuity, the
environment filter is not filesystem isolation, and the attachment is not a
credential. D-PS128 keeps those residuals explicit.

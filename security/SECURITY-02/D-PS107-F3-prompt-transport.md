# D-PS107 — F3 prompt transport

## Contract

The prompt is never a command-line argument. Launch argv carries the CLI's
stdin sentinel `-`; `CodexProcessInvocation.PromptViaStandardInput` carries the
prompt text and the process factory writes it to the child's stdin, then
closes stdin. Resume and observer invocations carry neither the sentinel nor a
prompt. There is no argv fallback: if the stdin write fails, the operation
fails; it is never retried through argv.

## Controls

| Control | Challenge | Result |
| --- | --- | --- |
| SEC31 | Prompt text in argv | absent; argv contains `-`; the invocation carries the prompt via stdin |
| SEC31r | Real child, multiline and multi-kilobyte prompt | child receives the exact prompt over stdin and echoes a marker |
| SEC31b | A 4 MiB prompt to a child that never reads stdin | start is not blocked (bounded well under the 5 s assertion); kill plus disposal ends the writer within the test bound |
| SEC32 | Resume invocation | no prompt and no stdin positional |

## Owner review questions

**Actual supported CLI version.** `codex exec -` is the documented stdin form.
The recorded `0.157.0` live proof (2026-09-26) predates this change and used
argv; it is not reused as proof of the stdin path. The stdin path is qualified
against real synthetic children. The real CLI is not installed on this
workstation, so a live-CLI probe of the stdin form remains an environmental
limit, recorded rather than papered over (D-PS131).

**Prompt absent from argv.** SEC31 and SEC32; the independent consumer repeats
the argv assertion through the packed artifacts.

**Correct stdin delivery and closure.** SEC31r (real child, exact text) and
SEC31b (writer ends when the child is killed). The factory closes stdin at EOF
so the CLI sees a complete prompt.

**Unicode, multiline, large prompts.** SEC31r exercises multiline and
multi-kilobyte content including non-ASCII characters; prompt length is capped
at 32,768 characters at options construction, which is the contract's documented
bound rather than an accidental pipe limit.

**Cancellation/timeout during blocked transmission.** SEC31b blocks the child
from reading; the observable start is not held, and kill plus disposal ends
the writer. The run deadline (F6) independently bounds the operation.

**No argv fallback.** There is no code path that re-invokes with the prompt as
an argument; the invocation carries `-` and the prompt field, and the write is
one-shot.

**No diagnostic disclosure.** Refusal and failure summaries do not include the
prompt. The prompt is held in memory for the write; it is not logged.

## Residual

The real CLI's stdin behaviour is documented upstream and exercised with
synthetic children, not with the installed binary on this host. That gap is
environmental, not a design unknown.

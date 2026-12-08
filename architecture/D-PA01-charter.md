# D-PA01 — Charter and scope

## Objective

Converge the accepted components of the Pilandok platform into one coherent
architecture, and prove the essential runtime contracts are executable, without
changing canonical `main` and without publishing anything.

## Accepted inputs

- Canonical repository: `https://github.com/jenolaszlo-sketch/pilandok`
- Lifecycle baseline: `0303e55` (`Fix SkipAsync -> Skip for xUnit compatibility`)
- Commission branch: `commission/pilandok-architecture-01`
- Mamag/Zhinu source: `https://github.com/jenolaszlo-sketch/mamag` (read-only)

## Non-negotiable constraints

1. No history rewrite, force-push, tag move, or release tag creation.
2. No package publication, no feed push, no release artifact publication.
3. No production credentials and no real external agent workloads.
4. No security weakening and no removal of published APIs.
5. No mandatory dependency on Mamag, and no permanent fork of it.
6. No hidden coupling between planning and execution.
7. Every lifecycle claim is checked against source, not against prose.

## Phases and where they are answered

| Phase | Question | Answer |
| --- | --- | --- |
| A | What exists today? | D-PA03, D-PA04, D-PA06 |
| B | Are the proposed principles sound? | D-PA07 |
| C | What is a canonical plan? | D-PA08, D-PA09 |
| D | What is the lifecycle, transition by transition? | D-PA11 |
| E | What did the four Codex skips actually cover? | D-PA12, D-PA13 |
| F | What are the QH-07/QH-08 obligations? | D-PA14 |
| G | How is Mamag used without depending on it? | D-PA15 |
| H | How do packages and APIs converge? | D-PA16 |
| I | Does it run? | D-PA17 |
| J | What breaks it? | D-PA18 |
| K | In what order should work proceed? | D-PA19 |
| L | What was verified, and where? | D-PA20 |

## Non-goals

- No production runtime, host binary, CLI, or UI is implemented here.
- No playground implementation.
- No durable store suitable for production is claimed. The feasibility store is
  a single-writer, file-backed experiment.
- No "exactly-once" external effect is claimed anywhere.
- No claim that Ubuntu was executed locally; it is delegated to CI and is
  recorded as unexecuted in D-PA20.

## Terminal disposition

`ACCEPT WITH CONDITIONS` — the architecture is feasible at the contract level;
the conditions are listed in D-PA21 and D-PA24 and are all pre-production, not
pre-design.

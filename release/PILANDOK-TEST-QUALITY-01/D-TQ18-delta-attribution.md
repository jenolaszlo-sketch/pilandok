# D-TQ18 — Delta attribution: which mutants died, and to what (Phase H, G-TQ07)

**Date:** 2026-12-13 (UTC) · **Evidence:** native reports for runs 49047267474 (before), 49050101352, 49050536330, 49050815567 (after)

A percentage delta is not an explanation. This document attributes every one of the 29 killed mutants to a specific test (or test group), and names the 11 that remain.

## 1. Attribution table

| Test group | Tests | Mutants killed | Where they were |
|---|---:|---:|---|
| `TQ_A1/A2` — deny/unavailable reason propagation | 2 | 4 | `HufuProviderStartAuthorizer` null-coalescing defaults (158, 160) and the two decision reason branches |
| `TQ_A3` — cancellation observed before binding | 1 | 1 | `cancellationToken.ThrowIfCancellationRequested()` (124) |
| `TQ_A4` — blank tenant rejected | 1 | 1 | tenant guard statement (121) |
| `TQ_A5/A6` — host seam null guards | 2 | 4 | preflight constructor guards (1–4) + context null guard (6) |
| `TQ_A7/A8` — factory/context validation deny reasons | 2 | 3 | child-context messages (13, 17, 19) |
| `TQ_A13` — `TryResolve` fails closed on invalid context | 1 | 1 | `return false` → `true` (82) |
| `TQ_A14` — encode refuses empty field (+message token) | 1 | 2 | field guard statement + message (103, 104) |
| `TQ_R1` — action names case-sensitive | 1 | 1 | `ignoreCase: false` (39) |
| `TQ_R2` — binding resolver failure token | 1 | 1 | `start-binding-unavailable` (135) |
| `TQ_R3` — non-canonical provider refusal token | 1 | 1 | `start-request-invalid` (147) |
| `TQ_R4` — authority failure token | 1 | 1 | `start-authority-unavailable` (153) |
| `TQ_R5` — malformed derivation command | 1 | 1 | malformed-command reason (23) |
| `TQ_R6–R11` — attachment decode/encode diagnostics | 6 | 6 | 57, 64, 71, 97, 109, 115 |
| `TQ_R12` — tenant diagnostic token | 1 | 1 | 122 |
| **Total** | **26** | **29** | — |

Some tests carry more than one mutant (a single behavioural assertion frequently covers a statement and its message), which is why 26 tests kill 29 mutants. No test was written to raise the score: each was written because the behaviour was a contract a host relies on (fail closed, reason token, bounded input, diagnostic that names the cause).

## 2. The 11 survivors, and why they are not "deferred defects"

| Mutant(s) | Class | Mechanism |
|---|---|---|
| 10, 11, 143 | E3 | `Guid.ToString("")` is `Guid.ToString("D")` — verified by execution, not assumed |
| 25, 131, 149 | E1 | `ConfigureAwait(false)` → `true` with no `SynchronizationContext` |
| 34, 46, 47 | E2 | Guards/defaults on states the public constructors refuse |
| 21, 145 | N | Opaque request identity formatting; Hufu accepts any bounded token |

These are not "hard to kill"; they are unobservable through the contract. Killing them would require asserting internal representation, which the commission forbids (no weakening of acceptance criteria, no implementation-detail tests to dodge mutants).

## 3. Direction of the delta

- **Killed↑ 73 → 102, Survived↓ 40 → 11.** All 29 moved from Survived to Killed; none moved the other way. No mutant was removed from the population (162 constant), so this is not a denominator effect.
- **CompileError and Ignored constant (26 / 23)** across all four rounds — an independent confirmation that the engine saw the same code.
- **No production code changed.** The improvement is entirely behavioural assurance; if the implementation had been wrong, a witness would have failed before the fix (D-TQ15 records the one test that failed on first run and what it taught us).

## 4. Attribution of the other components' survivors

Not applicable to this document: the other components were not re-measured (D-TQ17 §5). Their survivors are attributed in D-TQ12 §5–6 and the open items in D-TQ13.

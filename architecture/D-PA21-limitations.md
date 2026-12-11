# D-PA21 — Limitations and explicit non-claims

## Environment

1. **Ubuntu was not executed.** Only Windows was run. CI defines the matrix; no
   Linux result is claimed.
2. No real Codex CLI process was started. All provider behaviour is deterministic
   fakes; process-level claims come from source reading, not from this run.
3. No real external agent workload was run.

## Durability

4. The feasibility store is a single-writer file store with atomic-replace
   semantics and optimistic revisions. It is **not** a production durable store:
   no fsync protocol, no crash-consistency proof, no multi-host fencing.
5. The coordinator mirrors Qingniao's aggregate contract; it does not host the
   real `InMemoryDelegationCoordinator`. Integration of the real coordinator is
   future work.
6. No **exactly-once** external effect is claimed for any path. Recovery is
   reconciliation, not deduplication.
7. No claim that the check-to-spawn window is race-free. Object-identity pinning
   and handle-relative spawn are required and are not implemented.

## Security

8. QH-02 is not closed. Alias-swap detection is unimplemented, refusal mapping is
   broken, and root substitution passes path-string containment. Severity is
   MEDIUM under shared roots (D-PA13).
9. `HufuExecutionAttachment` is base64 encoding, not a MAC. It is not an
   authenticator and must not be treated as a capability.
10. Child-process environment sanitisation, prompt-off-argv, `CliPath`
    verification and JSONL parser hardening are **not** implemented.
11. Redaction in the slice is a bounded regex, not a guarantee. It can miss
    formats it does not recognise.

## Architecture

12. `Pilandok.Host` and the durable sink adapter are specified, not built.
13. Zhinu is not adopted as a dependency; the unpublished `0.2.0-preview.10`
    line is not referenced.
14. Guihua's net8.0 assets are packed but not tested on net8.0 (test projects
    target net10.0 only).
15. The planning-loop defects listed in D-PA06 are documented, not fixed.

## Governance

16. Canonical `main` is unchanged; nothing is merged.
17. No package is published, no tag is created, no release exists.
18. This is architecture evidence, not an acceptance of production readiness.

## What would falsify the architecture

- A durable sink that cannot express handle-before-observe ordering.
- A provider that cannot answer "did attempt X start?" after a crash.
- A plan model that requires execution types inside Guihua.
- An authority system that cannot re-evaluate at the point of use.

None of these was observed; the design depends on all four being false.

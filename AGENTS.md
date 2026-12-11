# Pilandok repository agent instructions

## Test Quality, Negative Controls and Mutation Testing

The following policy is mandatory for all agents and contributors working in
this repository.

1. Ordinary tests must pass before mutation testing begins.
2. New behavioral contracts require positive and meaningful negative tests.
3. Defect corrections require regression tests that demonstrably fail against
   the defective behavior and pass against the corrected implementation.
4. Changes to security-sensitive decision logic require explicit adversarial
   or negative-control qualification.
5. Mutation testing must be performed for materially changed eligible
   production logic (see `mutation/README.md` for modes M1–M5).
6. Security-sensitive changes require focused mutation qualification
   (M2 security scope: `src/Pilandok.Execution.Codex/**`,
   `src/Pilandok.Execution.Authorization/**`) regardless of aggregate code coverage.
7. Full mutation qualification (M4) is required for release candidates,
   subject to recorded tooling limitations and explicit owner disposition.
8. Surviving mutants must be investigated according to risk (Priority 0
   security-critical survivors must be zero at release qualification).
9. Mutation exclusions require documented technical justification.
10. Mutation reports must record source revision, framework version, scope and
    outcome, and be retained with SHA-256 hashes.
11. Missing evidence must never be represented as passing evidence.
12. Mutation score regression requires investigation and explicit disposition.
13. Deliberately mutated production implementations must never enter canonical
    or release branches.
14. Test-quality requirements must not be satisfied through artificial
    assertions or metric manipulation.
15. Execution must respect repository resource constraints and environment
    safety (bounded concurrency, writable TEMP/TMP scratch, no orphaned
    processes).
16. Equivalent mutants and unsupported mutation classes require documented
    reasoning.
17. Publication remains prohibited unless separately authorized.

Framework: Stryker.NET (`dotnet-stryker`), pinned in `.config/dotnet-tools.json`.
Configurations and the runner live in `mutation/`. See `mutation/README.md`.

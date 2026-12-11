# Penghou reusable test-quality and mutation-testing policy

Repository-independent policy suitable for adoption across Penghou
repositories. Mandatory requirements are marked **[M]**; recommended are **[R]**.

## 1. Scope and applicability

- **[M]** Apply to all managed (.NET) production code in the repository.
- **[M]** Repositories containing native code, generated code, interop or
  non-.NET components: mutation-test the managed decision logic; for native
  components use semantic mutation witnesses and fault injection instead, and
  record the substitution explicitly.
- **[R]** Adopt gradually in established repositories: start with a versioned
  baseline on security-sensitive components, then expand.

## 2. Baseline discipline

- **[M]** Ordinary tests must pass before mutation testing begins.
- **[M]** Mutation framework and version are pinned in a repository-local tool
  manifest (e.g. `.config/dotnet-tools.json`); no unspecified global tools.
- **[M]** Missing evidence must never be represented as passing evidence;
  unexecuted scopes are reported as "not executed", never as 100% or zero
  survivors.

## 3. Test requirements for new/changed behavior

- **[M]** New behavioral contracts require positive and meaningful negative
  tests.
- **[M]** Defect corrections require regression tests that demonstrably fail on
  the defective behavior and pass on the corrected implementation.
- **[M]** Security-sensitive decision logic requires adversarial or
  negative-control qualification (historical defect reproduction, seeded
  semantic mutations, or contract tests).

## 4. Mutation testing

- **[M]** Materially changed eligible production logic must be mutation-tested
  (full scope for release candidates).
- **[M]** Security-sensitive changes require focused mutation qualification
  regardless of aggregate coverage.
- **[M]** Surviving mutants are investigated by risk; confirmed non-equivalent
  security-critical survivors must be zero at release qualification.
- **[M]** Exclusions require documented technical justification; mutants are
  never suppressed to improve scores.
- **[M]** Timeout-only detection is reported separately from assertion-driven
  kills; timeout clusters are investigated, not counted as proof of test
  effectiveness.
- **[M]** Equivalent mutants require a recorded semantic justification.
- **[M]** Reports record source revision, framework version, scope, operators
  and outcome, and are retained (hashed) as evidence. No external dashboard
  upload without owner authorization.
- **[M]** Mutation score regression requires investigation and explicit
  disposition; thresholds are never lowered without explicit owner approval.
- **[M]** Deliberately mutated production code must never enter canonical or
  release branches.
- **[R]** Use bounded concurrency derived from measured resource consumption;
  never destabilize shared machines or leave orphaned processes.
- **[R]** Prefer per-project and security scopes in PRs; full campaigns on a
  schedule or for release candidates, not on every commit.

## 5. Semantic mutation witnesses (security-critical)

- **[M]** Where automated operators cannot express a security defect, maintain a
  bounded, manually curated semantic mutation corpus covering applicable classes:
  validation bypass, allow/deny inversion, rejection→acceptance replacement,
  identity-verification removal, incorrect fallback, omitted error propagation,
  integrity-failure suppression, incorrect state transitions, removed
  synchronization/ordering.
- **[M]** Each witness: verify the unmodified code passes; introduce exactly one
  documented defect in an isolated environment; verify compilation and
  execution; identify the detecting assertion; verify the failure reason;
  restore; verify green again. A compilation failure is not detection evidence.
- **[M]** Historical negative controls, semantic witnesses and automated mutants
  are reported as separately identified evidence classes.

## 6. Release qualification and exception governance

- **[M]** Release candidates require full mutation qualification (subject to
  recorded tooling limitations) plus all security semantic witnesses detected,
  plus zero confirmed non-equivalent security-critical survivors.
- **[M]** Exceptions require an explicit owner disposition with rationale,
  impact assessment and closure path.
- **[M]** Publication remains prohibited unless separately authorized.

## 7. Adaptable AGENTS.md section

Repositories adopting this policy should include a section titled
**"Test Quality, Negative Controls and Mutation Testing"** in their root
`AGENTS.md` containing the mandatory points above, adapted to the repository's
tooling and scope. Check for nested agent instruction files and keep them
consistent; do not overwrite unrelated owner instructions.

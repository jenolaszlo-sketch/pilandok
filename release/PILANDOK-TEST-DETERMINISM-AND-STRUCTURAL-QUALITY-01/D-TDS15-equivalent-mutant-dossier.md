# D-TDS15 — Equivalent-Mutant Evidence Dossier

Commission: PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01
Supplementary analysis only. The governing metric remains DKR = K/(K+S); no
equivalent mutant is excluded from any DKR reported in this commission.

## 1. E1 — ConfigureAwait-equivalence (Planning.Durable, 25 mutants)

**Claim under test:** replacing `ConfigureAwait(false)` with
`ConfigureAwait(true)` on these awaits produces no observable behavioral
change.

**Evidence:**

1. **Source geometry:** all 25 awaits in
   `ZhinuPlanningExecutionHost.cs` carry `ConfigureAwait(false)`; there are
   no unadorned awaits (grep: 25 awaits / 25 ConfigureAwait / 0 bare).
2. **State audit:** the class's only mutable field is
   `ConcurrentDictionary<string, TrackedRun> _runs` — concurrent by
   construction; there is no thread-affine state, no `SynchronizationContext`
   capture, and no continuation that touches UI/ASP.NET context.
3. **Operation audit:** no await is followed by an operation whose
   correctness depends on the continuation thread (no lock held across an
   await that a different thread would need, no context-sensitive I/O).
4. **Test audit:** no test asserts continuation thread identity or context.

**Counter-evidence considered (context-relativity):** for library consumers
that *block* on the returned task under a non-pumping synchronization
context, `ConfigureAwait(true)` is a latent deadlock hazard. The equivalence
is therefore relative to the observed execution contexts (xUnit's pumping
context, the planning loop's async flow) — and the mitigation direction is
the opposite of deletion: the library convention *requires*
`ConfigureAwait(false)`.

**Verdict:** E1 classification upheld for all 25; **retain the production
code unchanged.** Deleting the arguments would introduce a real deadlock
regression while manufacturing score — rejected (D-TDS09/D-TDS10).

## 2. E3 — Boundary-equivalent (1 mutant)

Line 323: `Flatten` traverses `conditional.Then.Concat(conditional.Else)`;
the mutation replaces `Concat` with `Except`. Because compile-time node
uniqueness makes the `Then` and `Else` child sets disjoint,
`Then.Except(Else) == Then` for every producible plan — the replacement is
value-identical. Verified by the commission's own fork-point witnesses
(TQR_DUR32 executes both branches).

## 3. Reporting rules applied

- Equivalence classifications never remove a mutant from a reported DKR.
- Where an equivalence claim is context-relative (E1), the counter-evidence
  is recorded rather than suppressed.
- The supplementary "actionable-mutant" view (excluding E1/E2/E3) is
  available for analysis in D-TDS14 but is not used for any gate claim.
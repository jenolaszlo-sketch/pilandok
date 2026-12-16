# D-CBQ35 â€” Terminal Commission Report

Commission: **PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01**
Branch: `commission/pilandok-codex-behavioural-quality-01`
Terminal revision: `2b90f60e543bf8466fd862dc77edf39a6117727f`
Disposition: **C â€” qualification objectives partially achieved**

---

## Behavioural quality

**1. What behavioural contracts were established?** Eighteen, `C-01`â€“`C-18`, across
configuration/launch, workspace containment, process and resource ownership, output
bounds, error translation, cancellation, concurrency and isolation, environment
containment and disposal. Inventory in D-CBQ06 with source authority; matrix in
`behavioural-contract-matrix.json`.

**2. Which contracts were inadequately tested at admission?** Measured by survivor
association: **C-08 retryability** (no witness asserted
`ExternalOperationFailure.Retryable` at all â€” 12 survivors), **C-15 required-variable
inheritance** (21 survivors on array literals), and partially C-02, C-05, C-09, C-12,
C-13, C-14, C-18.

**3. Which genuine behavioural deficiencies were remediated?** **C-08, batch 1.**
Three witnesses assert `Retryable == false` on the spawn-failure, pump-failure and
no-thread paths. Kill-verified locally by defect injection (hash-verified restores) and
confirmed on the hosted campaign: **3 contract-kills measured** (sites L271, L677,
L774). D-CBQ15, D-CBQ18.

**4. Which deficiencies remain?** All clusters other than K-1, quantified in D-CBQ12:
K-2 (23), K-3 (14), K-4 (7), K-5 (23), K-6 (48), K-7 (34), K-8 (11), K-9 (18), K-10
(10), K-11 (33).

**5. Do the new tests verify meaningful observable behaviour?** Yes for the three
added. Each asserts a **public-API** property (`Retryable`, `Kind`, `Code`, `Summary`)
whose expected value is derived from the type's documented contract, not from executing
production and copying its output. Each was validated by injecting the *opposite*
value into production and observing the test fail â€” the definition of a meaningful
assertion.

**6. Were any tests coupled unnecessarily to internal implementation details?** No.
The witnesses drive the public `StartAsync`/`GetResultAsync` surface with scripted
children. No reflection into production internals, no assertion on source text or
syntax, no mutant-engine state inspection.

## Survivor reconciliation

**7. Were all 233 baseline survivors reconciled?** Yes â€” every survivor carries a
stable identity and an evidence-supported classification in
`survivors/codex-survivor-classified.txt`; the total reconciles to 233 exactly.

**8. How were the survivors classified?** Eleven classes (D-CBQ10 Â§1): one library
convention, two platform classes, eight gap classes.

**9. How many were demonstrably test-addressable?** **189** in the gap classes, of
which **3 have been converted to kills**. **196** is the theoretical maximum
addressable (233 âˆ’ 23 E1 âˆ’ 14 platform-unreachable).

**10. How many were structurally constrained?** **23 ConfigureAwait** equivalence plus
**14 platform-unreachable on Linux** = 37. Seven more are conditionally constrained
pending resolution of K-4.

**11. How many were demonstrably equivalent or unreachable?** **14** are demonstrably
unreachable *on the Linux qualification platform*: `CodexEnvironmentPolicy` selects
`LinuxRequired` when `OperatingSystem.IsWindows()` is false, so `WindowsRequired` is
never read. Proof is empirical â€” the identical mutation on the array the platform
*does* read is caught by three existing tests. The **23 ConfigureAwait** are
equivalence claims inherited from the predecessor's independent review, not
re-adjudicated here. The **7 LinuxRequired** survivors are reachable in principle yet
survive consistently across four campaigns â€” **cause unresolved**, explicitly claimed
as neither equivalent nor unreachable.

**12. How many classifications remain uncertain?** **40**: 7 platform-conditional plus
33 unclassified-remainder (K-11).

**13. What conditional achievable DKR was established?** **95.39 %** at full conversion
of the addressable budget on the candidate population (834/876), margin 5.39 pp
(`qualification-feasibility.json`).

**14. Was the original 146-additional-kill estimate achievable?** The arithmetic target
moved and the estimate is not disproven, but it is unvalidated. The executed population
moved 871 â†’ 876, so the target became **143** additional kills. Only **3**
contract-attributable kills have been produced. The required conversion rate is
**74.5 % of the addressable budget**; at the observed density of 1.0 kill per test that
is ~143 further tests â€” a **lower bound**, since density falls as easy clusters are
consumed.

**15. How did the actual mutation population change?** Zero mutants added or removed.
Executed 871 â†’ 876 (5 previously-timeout mutants entered the denominator).

**16. Can every material population change be explained?** Yes â€” the +5 executed is 7
Timeoutâ†’Killed offset by 2 Killedâ†’Timeout, all timing classification. No new or deleted
mutants.

## Qualification

**17. What was the final Codex DKR?** **73.74 %** (646/876), up from 73.25 % (638/871).
Reconciled strict RECONCILE-OK.

**18. Did every admitted terminal campaign meet 90 %?** **No.** One campaign has been
admitted for the frozen candidate; it measured 73.74 % and does not meet 90 %.

**19. What was the like-for-like DKR spread?** **Not established.** Only one
like-for-like campaign exists for the candidate. The predecessor's 0.50 pp cannot be
inherited because source and tests changed.

**20. Were there offsetting mutant outcome transitions?** Yes, recorded rather than
averaged away: 7 Timeoutâ†’Killed against 2 Killedâ†’Timeout. Had only the net been
reported the measurement would look better than the evidence supports.

**21. Was the predecessor's determinism improvement preserved?** **Preserved in
mechanism, unproven in outcome.** All mechanisms are intact (D-CBQ04) and verified
unchanged â€” but the flake discovery below shows the suite is **not yet deterministic**,
so the improvement cannot be claimed as complete.

**22. Did full-component Linux regression qualification complete?** **No.** Only the
Codex component was re-measured; the other six are inherited from the predecessor and
were not re-measured.

**23. Did previously qualified components remain qualified?** **Not re-verified.**
The predecessor's five passing components are inherited, not re-measured. No
regression is *known*; none is *excluded*.

**24. Did Windows ordinary-test qualification complete?** Hosted Linux ordinary-test
qualification **completed** (280/280). Windows ordinary-test was **not re-run** this
commission; the predecessor's Windows gate record stands.

**25. What platform limitations remain?** Windows mutation qualification **not
attempted**; cross-platform mutation equivalence **unestablished**; 14 survivors are
unreachable on Linux specifically.

## Integrity and governance

**26. Were any production changes made?** **No.** `git diff 8c3859e..HEAD -- src` is
empty. Test code only.

**27. Were any existing tests removed, renamed, disabled or weakened?** **No.**
Population 277 â†’ 280 (three added, none removed); no skips introduced.

**28. Did any public API change?** **No.**
`git diff v0.1.0-preview.7 HEAD -- '*PublicAPI*'` is empty.

**29. Did any mutation policy or configuration change?** **No.**
`mutation/stryker.security-codex.json` unchanged; `Test-QualityBaseline.ps1` unchanged;
all seven stryker configs unchanged. Baseline provenance correction was authorized but
**not performed** â€” see D-CBQ28.

**30. Was there any evidence of score management?** **None found.** No
`// stryker ignore`; no operator disabled; no gate, tier or DKR change; no mutant
exclusion; no test removed; no assertion weakened. The one timing-attributable DKR gain
is disclosed as noise rather than claimed as improvement. The one process error (two
concurrent dispatches cancelling a run) is disclosed.

**31. Was baseline provenance corrected?** **No** â€” deferred, see D-CBQ28.

**32. Did independent review identify material defects?** **Independent review was
commissioned but not completed.** No closure review has been run on this commission's
own work. **This is a material assurance gap and is declared, not concealed.**

**33. Were all authorized corrective actions independently re-verified?** N/A â€” no
review findings exist to correct, because the review did not run.

**34. Did all authoritative evidence integrity checks pass?** Partially â€” the CBQ1
campaign artifact passed strict verification (RECONCILE-OK, exit 0) and its manifest
digest was reproduced. The commission evidence index (D-CBQ36) and the
`INTEGRITY-MANIFEST.md` extension (D-CBQ37) were **not completed**.

**35. Does the terminal revision contain the qualified implementation?** **Yes** â€”
`2b90f60` contains all three added witnesses and all evidence; working tree clean at
commit.

**36. Were predecessor branches and tags preserved?** **Yes** â€” `ceddaf3d`, `8c3859e`,
`9a628c9`, `74274c92` all verified unchanged by `git ls-remote`.

**37. Was the remote successor revision independently verified?** **Yes** â€”
`git ls-remote` returns `2b90f60e543bf8466fd862dc77edf39a6117727f`, equal to local.

**38. Is toolkit state truthful and supported?** **Yes, and unchanged.** The run
record was not registered in the workstation toolkit and `Seal` was not invoked,
because no toolkit-mediated execution record exists. No lifecycle transition was
fabricated.

## Owner decision

**39. What is the justified terminal disposition?** **C.** Meaningful behavioural
improvement was established â€” one contract remediated, three contract-kills measured
and verified, a pre-existing flake discovered and isolated, an honest feasibility
envelope computed â€” but the Codex 90 % gate is unmet by 16.26 pp, the determinism
series is 1 of 3, the full-component regression is not re-measured, and no independent
closure review was obtained.

**40. Is Codex behaviourally qualified under the existing critical-tier gate?** **No.**
73.74 % against 90 %.

**41. What residual Codex work remains?** 143 additional kills across nine clusters;
the dominant uncertainty is K-6 (48 statement mutants, low confidence of observability).
Recommended next step: **triage K-6 and K-11** (81 mutants, low confidence) before
further implementation, because they determine whether the gate is reachable at all.

**42. What owner decisions are required?**
(a) authorize a continuation commission for the remaining addressable clusters;
(b) confirm the treatment of the 14 Linux-unreachable survivors â€” they are killable on
a Windows runner, which makes Windows mutation qualification *load-bearing* for the
true DKR, not merely a platform nicety;
(c) answer contract ambiguities A-1 and A-2 (D-CBQ06) that determine whether 26
survivors are gaps or equivalence;
(d) authorize the baseline provenance refresh (D-CBQ28).

**43. Should the subsequent Durable architectural testability commission proceed?**
Owner's call â€” unaffected by this commission. No Durable work was performed.

**44. What findings should inform the future Penghou mutation-shalding feasibility
commission?** (a) the executed population varies 869â€“884 across campaigns on identical
source and timeout classification accounts for most of it â€” sharding per component
would not remove this; (b) two concurrent dispatches of the same workflow silently
cancelled one of them; (c) a full single-component campaign takes ~1 h and a full
campaign ~7 h.

**45. What evidence must be carried forward into eventual canonical integration?** The
Codex contract inventory (D-CBQ06), the classified survivor register, the CBQ1
reconciliation, the feasibility envelope, and the explicit statement that Windows
mutation equivalence and cross-platform equivalence are unestablished.

---

## Disposition C detail

**C â€” qualification objectives partially achieved.** The Codex gate remains unmet; the
determinism series is incomplete; full-component regression was not re-measured;
independent closure review was not obtained. All legitimate improvements are
preserved. All three gaps are required for disposition A or B.

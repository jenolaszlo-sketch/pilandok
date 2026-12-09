# D-PS135 — Terminal disposition report (PILANDOK-SECURITY-02)

1. **Commission.** PILANDOK-SECURITY-02, executed under the owner's
   “Continuation 01” directive, closing adjacent findings F1–F7 from
   SECURITY-01 D-PS14.
2. **Predecessor.** SECURITY-01 is sealed at
   `366fe2d3de54fd617736c5b73855fd4b2d1469f8` with Disposition A; it is not
   reopened or amended.
3. **Branch and head.** `commission/pilandok-security-02`; final code commit
   `d6f6f16`; predecessor `366fe2d`; draft PR #2 is the qualification vehicle.
4. **Preserved work.** F1–F6 were first committed at `e8a405a` explicitly
   labelled *UNQUALIFIED intermediate*; later commits qualify, not rewrite,
   that history.
5. **Baseline verification.** The checkpoint measured 95/95 Codex tests per
   TFM; the final tree measures 1,313 executions, 0 failed, 0 skipped
   (D-PS103).
6. **F1 implementation.** Canonical admission, OS object identity + SHA-256
   content pin, pre-spawn re-verification, fixed refusal classes, no child on
   refusal (D-PS104).
7. **F1 qualification.** SEC21–SEC26b; baseline N1/N2 show spawn-time PATH
   selection and unvalidated caller paths (D-PS105, D-PS115).
8. **F1 residual.** Verify→spawn TOCTOU and bare-unresolved-name weak case;
   prerequisite S1 (host permissions) is owner-visible (D-PS128).
9. **F2.** Default allowlist environment, additive host map, explicit weaker
   full-inherit, fail-fast validation; SEC27–SEC30 including real children;
   baseline N3 inherited 62 variables including a canary (D-PS106).
10. **F3.** Prompt over stdin with `-` sentinel, never argv; multiline/large
    real-child proof, blocked-transmission bound, resume carries no prompt;
    baseline N4 had the prompt in argv (D-PS107).
11. **F4.** Total parser, `Malformed`, `codex.protocol-malformed`,
    first-failure-wins; SEC33/34/39/40/41/42; baseline N5 succeeded after
    malformed input and N5b threw (D-PS108).
12. **F5.** Kill is a request; `codex.kill-failed`; termination report with
    `KillRequestedUnconfirmed`; descendants never confirmed; SEC35/36;
    baseline N6 left the operation `Running` after a failed kill (D-PS109).
13. **F6.** `MaxRunDuration` from launch, watchdog, retry attachment, validated;
    SEC37/37b/38 plus SEC31b; baseline N7 had no deadline (D-PS110).
14. **F7 adjudication.** No HMAC: no host-owned key exists at the boundary; a
    library-internal key would be security theater; options A–E assessed;
    option C chosen (D-PS111).
15. **F7 implementation.** Ordinal workspace comparison against host-resolved
    binding before authority contact; `hufu-context-v2` bound to
    delegation+generation; legacy v1 refused; consumer revalidation documented
    (D-PS112).
16. **F7 residual.** Attachment is not a MAC; a party able to author the correct
    binding can fabricate context. Recorded as an executable test; keyed design
    is a future prerequisite (D-PS113, D-PS128).
17. **Phase B method.** Detached worktree at `366fe2d`, harness referencing
    baseline projects only, N1–N9, disposable (D-PS114).
18. **Phase B result.** All ten baseline defects reproduced: N1/N2 (admission),
    N3/N4 (environment/argv), N5/N5b (parser), N6 (kill), N7 (deadline),
    N8/N9 (workspace/attachment) (D-PS115).
19. **QH-02 continuity.** The 467-test runtime suite on both TFMs is green;
    unauthorised-workspace refusal → `codex.workspace-refused`, zero spawns;
    no sandbox claim added (D-PS124).
20. **Windows qualification.** Full solution, both TFMs, 1,313 executions,
    0 failed (D-PS116).
21. **Linux qualification.** WSL2 Ubuntu `net10.0` green for Codex/Hufu/runtime;
    hosted Ubuntu CI is the authoritative gate (D-PS117, D-PS122).
22. **Coverage.** Seven scopes, all above thresholds; Codex 89.53% line /
    81.06% branch; Hufu 86.24% / 72.22% (D-PS118).
23. **Format and public API.** `dotnet format --verify-no-changes` exit 0;
    Codex API additive; Hufu change unshipped-only and preview-breaking,
    documented (D-PS119).
24. **Pack.** Seven `.nupkg` artifacts plus symbols at
    `0.0.0-sec02.local`, hashes recorded; nothing published (D-PS120).
25. **Consumers.** Package-only consumers on net8.0 and net10.0 pass 13/13
    checks, including canary exclusion and attachment binding (D-PS121).
26. **Hosted CI.** Final head `d6f6f16` green on ubuntu-latest and
    windows-latest (D-PS122).
27. **Fresh clone.** Clone of the pushed branch at the final head passes the
    full suite (D-PS123).
28. **Evidence.** D-PS101–D-PS135, hashed manifest, durable mirror under
    `D:\projects\pilandok\security\SECURITY-02\` (D-PS125, D-PS133).
29. **Withholds.** No promotion, freeze, predecessor modification, tag,
    publication, workflow activation, deployment, evidence disposal, or
    successor commission; PR #1 untouched (D-PS126).
30. **Closure and decision.** F1–F7 closure matrix distinguishes
    qualified/mitigated/prerequisite/unsupported; no blocking defect; owner
    decision table selects **B** (D-PS127, D-PS129, D-PS130).
31. **Disposition.** **B — accepted as qualified remediation with recorded host
    prerequisites and residuals; no canonical promotion, no contract freeze, no
    release, no publication.** This commission stops at owner review.

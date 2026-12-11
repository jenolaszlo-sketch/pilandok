# D-PS126 — Withholds and non-actions

The commission's withholds are preserved. For each, the evidence that it was
not violated:

| Withhold | Status | Evidence |
| --- | --- | --- |
| No canonical promotion | Honoured | `main` unchanged; SECURITY-02 lives on `commission/pilandok-security-02`; PR #2 is draft |
| No contract freeze | Honoured | Public API remains unshipped for Hufu; Codex additions are additive; no freeze document or shipped-API move |
| No predecessor-branch modification | Honoured | `commission/pilandok-security-01` untouched; PR #1 head still `366fe2d`; baseline worktree was detached and disposable |
| No release tags | Honoured | No tag created; existing 8 tags unchanged |
| No package publication | Honoured | Packages built locally as `0.0.0-sec02.local`; nothing pushed to a feed |
| No publish-workflow activation | Honoured | `publish.yml.disabled` remains disabled |
| No deployment | Honoured | No deployment action taken |
| No evidence disposal | Honoured | All durable evidence written to `security/SECURITY-02/` and mirrored; temp logs retained (D-PS134) |
| No SECURITY-03 / ARCHITECTURE-02 commencement | Honoured | This commission stops at owner review; no successor work started |
| PR #1 untouched | Honoured | Only PR #2 was created and used as the CI vehicle |
| No merge | Honoured | PR #2 remains draft and unmerged |

## Actions deliberately not taken

- No HMAC/keyed attachment (D-PS111 explains why; it would require unowned key
  material).
- No machine-wide permission changes to work around `C:\Windows\TEMP`
  (D-PS131).
- No test deletion or threshold lowering to make qualification pass.
- No claim that `Kill` confirms tree termination, that the pin prevents all
  substitution, or that the attachment is authentic.
- No canonical branch, tag, release, or package publication.

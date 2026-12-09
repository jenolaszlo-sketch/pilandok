# D-PI131 — Repository agent instruction amendments

## Change

Created root `AGENTS.md` (none existed; recursive check found no nested
`AGENTS.md` files anywhere in the tree, so no nested files required updates).

It contains the mandatory section **"Test Quality, Negative Controls and
Mutation Testing"** with the 17 policy points required by commission G.3:
ordinary tests before mutation; positive+negative tests for new contracts;
regression tests that fail on the defect and pass on the fix; adversarial
qualification of security-sensitive logic; mutation testing of materially
changed logic; focused security-scope mutation regardless of coverage; full
mutation for release candidates; risk-ranked survivor investigation;
justified exclusions; hashed reports recording revision/version/scope/outcome;
no missing-evidence-as-passing; score-regression investigation; no mutated code
in canonical/release branches; no artificial assertions or metric
manipulation; resource-bounded execution; documented equivalent mutants;
publication prohibition.

Existing owner instructions were not overwritten (there were none in-repo).
The workstation-level `C:\Users\Laszlos\.config\opencode\AGENTS.md` policies
(workstation engineering; ANDIRIT-MCP-PROD-01-R1 test-quality gates) remain in
force and are cross-referenced in D-PI129.

## Reusable policy

Repository-independent policy extracted to `docs/penghou-test-quality-policy.md`
(D-PI132); it is Penghou-generic (no Pilandok package names), defines
mandatory vs recommended requirements, covers native/generated/interop
components, tool-limitation vs test-inadequacy distinction, gradual baseline
adoption, security semantic witnesses, release qualification and exception
governance, and includes the adaptable AGENTS.md section. No other Penghou
repository was modified (withhold).

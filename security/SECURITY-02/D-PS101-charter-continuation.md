# D-PS101 — Charter, continuation compliance, and deliverable map

Commission: **PILANDOK-SECURITY-02**, executed under the owner's
"Continuation 01" directive. Predecessor: PILANDOK-SECURITY-01, sealed at
`366fe2d3de54fd617736c5b73855fd4b2d1469f8` with terminal Disposition A. The
predecessor is not reopened, reinterpreted, or amended here.

## Continuation 01 requirements and where each is answered

| Directive | Answer |
| --- | --- |
| Preserve existing work; commit F1–F6 as an explicitly unqualified checkpoint | `e8a405a` is labelled *UNQUALIFIED intermediate* in its subject and body; later commits supersede it as qualification, not as history |
| Verify the regression baseline, do not assume it | D-PS103: measured at the checkpoint (95/95 both TFMs at that time) and again at the final code tree (1,313 executions) |
| Complete adversarial qualification SEC21–SEC42+ with review questions per finding | D-PS105–D-PS110 (findings F1–F6) and D-PS113 (F7); full inventory in D-PS132 |
| Phase B negative controls against the admitted SECURITY-01 baseline through isolated historical checkouts | D-PS114/115, executed in a detached worktree at `366fe2d` (N1–N9) |
| Full F7 architectural adjudication before implementing; no predetermined HMAC; workspace binding compared against independently trusted expected context | D-PS111 (adjudication, alternatives, no key exists at the boundary) and D-PS112/113 |
| Integrated qualification: QH-02 regression, combined scenarios, Windows full solution, Linux, both TFMs, coverage, format, PublicAPI, 7-package pack, independent consumers, hosted CI both OSes, fresh-clone recovery | D-PS116–D-PS124 |
| Durable evidence D-PS101–D-PS135, manifest, mirror | this tree, D-PS125, D-PS133 |
| One terminal disposition with an F1–F7 closure matrix distinguishing implemented / qualified / mitigated / prerequisites / unsupported / deferred / blocking defects | D-PS127 (findings), D-PS129 (decision), D-PS135 (terminal report) |
| Do not claim closure before executable qualification | every closure statement in this tree names the executable evidence that supports it |

## Findings in scope

F1 executable/schema admission, F2 child environment, F3 prompt transport,
F4 malformed protocol records, F5 kill failure and termination reporting,
F6 whole-run deadline, F7 Hufu attachment/workspace binding.

## Withholds preserved

No canonical promotion; no contract freeze; no predecessor-branch
modification; no release tags; no package publication; no publish-workflow
activation; no deployment; no evidence disposal; no SECURITY-03 or
ARCHITECTURE-02 commencement. `publish.yml.disabled` remains disabled. PR #1
is untouched. SECURITY-02 uses its own draft PR (#2) only as the hosted-CI
qualification vehicle.

## What "closed" means in this tree

A finding may be called **implemented** only when the change exists in the
tree; **qualified** only when an executable control fails at the baseline and
passes at the candidate (or, for properties with no baseline counterpart,
passes at the candidate with an explicit statement of what is not proven);
**mitigated** when a residual is real and a named consumer obligation is the
control; **prerequisite** when closure depends on host configuration outside
this repository; **unsupported** when the platform cannot express the
property. No finding is "closed" on argument alone.

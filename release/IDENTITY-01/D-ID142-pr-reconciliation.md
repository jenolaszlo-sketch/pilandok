# D-ID142 — PR #1–#4 reconciliation proposal (NO ACTION TAKEN)

Hard withhold: no closing/promoting of PRs #1–#4. Verified at seal (D-ID145):
all four remain **open drafts**, untouched by this commission. Only **new draft
PR #5** was created as the qualification vehicle (allowed).

| PR | Title (as found) | State at seal | Proposal (owner decision, not executed) |
| --- | --- | --- | --- |
| #1 | PILANDOK-SECURITY-01: QH-02 workspace execution boundary remediation (qualification only) | open draft | Keep open; superseded in identity terms by PR #5's branch only after owner merge decision. No action. |
| #2 | PILANDOK-SECURITY-02: adjacent execution-boundary findings F1–F7 (qualification vehicle) | open draft | Keep open. No action. |
| #3 | PILANDOK-INTEGRATION-01: integration candidate + mutation testing (qualification vehicle) | open draft | Keep open; its mutation debt (incl. guihua 44.69%) is carried into the Pilandok.Planning scope per D-ID136. No action. |
| #4 | RELEASE-01 qualification: unified preview 0.1.0-preview.7 (DRAFT — do not merge) | open draft | Keep open; RELEASE-01 remains sealed on `commission/pilandok-release-01` @ `1ac6add` (verified via ls-remote). No action. |
| #5 | PILANDOK-IDENTITY-01 (this commission) | open draft | Qualification vehicle; hosted CI green (D-ID137, D-ID145 receipt) |

Reconciliation rule proposed for the owner: when PR #5 is merged to `main` by
owner decision, PRs #1–#4 should be re-based or closed per their own owner
dispositions — this commission neither closes nor promotes them.

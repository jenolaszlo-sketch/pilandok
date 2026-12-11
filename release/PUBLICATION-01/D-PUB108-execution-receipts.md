# D-PUB108 — Integration execution receipts (2026-12-11)

| Step | Command | Result |
|---|---|---|
| Undraft PR #5 | `gh pr ready 5` | ✓ "Pull request jenolaszlo-sketch/pilandok#5 is marked as ready for review"; state open/draft=false/mergeable=true |
| Merge | `gh pr merge 5 --merge --subject "Merge PR #5: PILANDOK-IDENTITY-01 qualified candidate into main (PUBLICATION-01 Phase B)"` | ✓ merge commit **`4970c39860ab2d151241dc099cc96654857ceb75`** on `main`; PR #5 state=closed, merged=true |
| Fetch + ref check | `git fetch origin` | `0303e55..4970c39 main -> origin/main` |
| Tree equality | `git rev-parse 'origin/main^{tree}'` vs `git rev-parse '50c0300^{tree}'` | **`62f12c972977de334dbc412ccf11679df309fcbd` == `62f12c972977de334dbc412ccf11679df309fcbd`** |
| Content diff | `git diff origin/main 50c0300` | **0 lines** — integrated main is byte-identical in tree to the qualified candidate |
| History integrity | `git merge-base --is-ancestor 0303e55e origin/main` | **YES** — old main is an ancestor; no force-push, no rewrite |
| Main log | `git log --oneline -3 origin/main` | `4970c39` (merge) → `50c0300` → `af5f14b` |

Push output contained the usual benign RemoteException noise; success criterion (remote ref == local expectations) met via `git ls-remote`.

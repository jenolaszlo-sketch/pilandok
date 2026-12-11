# D-PUB110 — PR disposition register (2026-12-11)

| PR | Head branch | Disposition | Mechanism |
|---|---|---|---|
| #5 | commission/pilandok-identity-01 (`50c0300`) | **merged** into main as `4970c39` (merge commit, no force) | `gh pr ready 5` + `gh pr merge 5 --merge` |
| #1 | commission/pilandok-security-01 (`366fe2d`) | **closed (merged)** — superseded | supersession comment 7620710168; GitHub auto-detected head ∈ main after the merge |
| #2 | commission/pilandok-security-02 (`be6f1a8`) | **closed (merged)** — superseded | supersession comment 7620711025; auto-detected |
| #3 | commission/pilandok-integration-01 (`6628216`) | **closed (merged)** — superseded | supersession comment 7620711869; auto-detected |
| #4 | commission/pilandok-release-01 (`1ac6add`) | **closed (merged)** — superseded | supersession comment 7620712723; auto-detected |
| #6 | commission/pilandok-publication-01 (`bdc07c0`→`acaacda`) | **open draft** — PUBLICATION-01 qualification vehicle (CI receipts; not for merge) | created this phase |

Supersession comment text (posted on each of #1–#4): head is an ancestor of `50c0300`, merged into main as `4970c39` (tree `62f12c97`); all changes fully incorporated; branch retained, not deleted.

**Branches retained (no deletion), verified via `git ls-remote origin`:** `commission/pilandok-architecture-01` `eb04cd9`, `-identity-01` `50c0300`, `-integration-01` `6628216`, `-publication-01` `bdc07c0`→`acaacda`, `-release-01` `1ac6add`, `-security-01` `366fe2d`, `-security-02` `be6f1a8`.

Final PR listing after dispositions: #1–#5 closed, #6 open draft. Gate G-PUB-02: **PASS**.

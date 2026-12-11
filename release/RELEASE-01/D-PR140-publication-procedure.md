# D-PR140 — Publication procedure (dependency-ordered) and partial-failure plan

To be executed only after owner authorization (D-PR138). Uses the sealed candidate
artifacts from D-PR124 (hashes pinned) — or an equivalent re-pack from the tagged
commit, verifying hashes match D-PR124 before push.

1. Pre-flight: confirm `0.1.0-preview.7` still unpublished on all 7 IDs (flatcontainer
   HTTP 404 per ID, as D-PR118); confirm branch/tag head == sealed head; confirm
   workflow scope fix (D-PR139) applied.
2. Push in dependency order (D-PR121), verifying each ID's version listing after push:
   a. `Penghou.Qingniao.Abstractions`
   b. `Penghou.Qingniao`, `Penghou.Qingniao.Codex`
   c. `Penghou.Qingniao.Hufu`
   d. `Penghou.Guihua`
   e. `Penghou.Guihua.Zhinu`, `Penghou.Guihua.Baize`
   Push `.nupkg` first, then matching `.snupkg` per package (symbol-pair rule).
3. Partial-failure plan:
   - Any push failure/timeout: stop; `--skip-duplicate` makes re-push idempotent;
     re-run from the first unverified ID in the order above (dependents have not been
     pushed yet, so no consumer can resolve a partial closure).
   - If a dependent fails after prerequisites published: the version is partially
     visible — acceptable for previews (document in release notes), or publish the
     remainder in a follow-up; do NOT delete published packages (immutability).
   - If the tag push fired but the workflow failed before packing: fix workflow, re-run
     via `workflow_dispatch` on the same tag (version check short-circuits safely).
   - Never force-push, never delete/replace a published version; recovery = next
     preview number.
4. Record every push receipt (HTTP 200/201, package content hash from feed response)
   into the release receipt.

# D-PUB132 — Publish run #2 ledger + trusted-publisher gap (Phase F)

**Date:** 2026-12-12 (UTC) · Run **48912803838** · `workflow_dispatch` @ `716ddd3` (E1b) · https://github.com/jenolaszlo-sketch/pilandok/actions/runs/48912803838

## Bound held again
This was the single owner-authorized retry (E1b). It progressed past the fixed integrity step and **failed at `NuGet/login`, before any push** — push steps `skipped`; no push lines in the log; nuget.org re-probed after failure: all `pilandok.*` still HTTP 404. **Nothing published; no key minted; no partial registry state.** Sanitized log: `phaseF-run48912803838-sanitized.log` (40 redaction passes; `user:` and the username inside the error are GitHub-masked `***`).

## Step outcomes
| Step | Result |
|---|---|
| Checkout (E1b 716ddd3) / Setup .NET / Resolve version + feed | success — version `0.1.0-preview.7`, all 7 IDs HTTP 404 → proceed |
| Pack (7 csproj, dependency order) | success — 14 artifacts |
| Verify artifact integrity | **success** (E1b casing fix effective: 7 nupkg present, SHA256SUMS written) |
| **NuGet login (OIDC → temp API key)** | **failure — HTTP 401** |
| Push nupkg / snupkg | skipped |

## Exact login error (sanitized)
> Token exchange failed (HTTP 401) at https://www.nuget.org/api/v2/token. Make sure you are using the username of the policy creator, not the policy owner: **No matching trust policy owned by user '***' was found.**

## Diagnosis
The nuget.org **trusted-publisher policy does not exist yet** for the `NUGET_USER` account. The workflow side is correct (OIDC `id-token: write`, `NuGet/login@v1`, `user: ${{ secrets.NUGET_USER }}` — GitHub masked it as `***` in the log).

## Required owner-side config (nuget.org)
On nuget.org, signed in as the account that owns the `NUGET_USER` secret value: **Profile → Trusted Publishers → Add**:
- Policy provider: GitHub Actions (OIDC)
- Repository owner: `jenolaszlo-sketch` · Repository name: `pilandok` · Workflow filename: `publish.yml` · Environment: *(none — the repo defines no environments)*
- Audience: `https://www.nuget.org` (default)

The policy is matched on repository + workflow (+ environment); the ref (`refs/heads/commission/pilandok-publication-01-publish` for dispatch, `refs/tags/v0.1.0-preview.7` for the tag run) is not a policy field, so one policy covers both the dispatch and the later tag-push no-op run.

## Verdict
Run #2 recorded. Publication remains blocked solely on the missing nuget.org trusted-publisher policy — exactly the owner-side item flagged when option A was chosen. Next dispatch awaits (a) the policy existing and (b) owner go-ahead.

# D-PI133 — Mutation automation and workflow qualification

## What exists (version-controlled, reproducible)

| Artifact | Role | Qualification |
| --- | --- | --- |
| `.config/dotnet-tools.json` | pins `dotnet-stryker` 5.2.0, `rollForward: false` | `dotnet tool restore` executed and used for every run in this commission |
| `mutation/stryker.smoke.json` | M1 smoke | executed, 32 killed / 15 survived / 0 timeout, exit 0 (D-PI117) |
| `mutation/stryker.security-codex.json` / `security-hufu.json` | M2 security scopes | executed (D-PI119–D-PI122) |
| `mutation/stryker.project-qingniao.json` / `-abstractions.json` / `-guihua.json` | M3 project scopes | executed (D-PI119–D-PI122) |
| `mutation/run-mutation.ps1` | runner: restore + run + report hashing into `integration/INTEGRATION-01/logs/mutation/` | exercised for the campaign modes (equivalent direct invocations logged; runner script committed for reuse) |
| `mutation/README.md` | usage incl. M4 full and M5 `--since` incremental | M5 supported by tool; labelled incremental-only in docs |
| `.github/workflows/mutation.yml.disabled` | draft CI definition (matrix modes, PR incremental, scheduled full) | **qualified as a file only — never executed, never activated** (withhold) |

## What was deliberately not done

- No scheduled workflow activated (file is `.disabled`, triggers on nothing).
- No branch protection changes.
- No external dashboard upload (no API key; not authorized).
- No full M4 campaign in this bounded session — reported as not executed
  (D-PI119), with M2/M3 executed instead.

## Operating model (prepared, not activated)

Local dev → focused M1–M3 runs; PRs → M5 incremental on changed scope;
security-sensitive changes → mandatory M2; scheduled → M4 full; release
candidates → M4 + semantic witnesses. Full campaigns never run per-commit.

## Publication suppression preserved

`publish.yml.disabled` remains disabled and untouched; `ci.yml` unchanged;
the new draft workflow cannot publish anything (permissions `contents: read`,
no secrets).

# D-PS121 — Integrated qualification: independent consumers

## Purpose

Prove that the packed artifacts, not the repository's project references, expose
and enforce the changed behaviour. A consumer that references the source
projects can accidentally use internals; a package-only consumer cannot.

## Setup

- Two console projects under `D:\temp\pilandok-sec02\consumers\` targeting
  `net8.0` and `net10.0`.
- `PackageReference` only, version `0.0.0-sec02.local`, restored from the local
  artifact folder plus nuget.org.
- Shared `Program.cs` drives: a synthetic process factory, the Codex adapter,
  environment inspection, prompt transport, parser totality, and the Hufu
  attachment. The local Penghou package cache is cleared before the run so the
  new artifacts are actually consumed.

## Result

Both TFMs exit 0 with all 13 checks passing:

```
PASS executable-identity-bound
PASS workspace-identity-bound
PASS turn-succeeds
PASS prompt-not-in-argv
PASS stdin-sentinel-present
PASS prompt-over-stdin
PASS environment-is-allowlist
PASS canary-excluded
PASS platform-path-present
PASS malformed-json-is-malformed
PASS wrong-type-is-malformed
PASS attachment-resolves-with-binding
PASS attachment-refused-for-other-delegation
consumer-failures=0
```

Logs: `consumer-net8.log`, `consumer-net10.log`.

## What it establishes

- `IsExecutableIdentityBound` / `IsWorkspaceIdentityBound` are reachable and
  true for a valid admission through the package surface.
- The prompt is absent from argv, `-` is present, and the prompt is carried by
  `PromptViaStandardInput`.
- The invocation environment is an allowlist; the consumer's ambient canary is
  excluded and `PATH` is present.
- Malformed JSON and wrong field types are `Malformed`, not exceptions.
- The v2 attachment resolves only with the correct delegation/generation and
  is refused for another delegation.

## Limitation

The consumer uses a synthetic child, not the real Codex CLI (not installed on
this host). It qualifies the adapter surface and the packed API, not the CLI's
runtime behaviour.

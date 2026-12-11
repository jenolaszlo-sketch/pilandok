# D-PS119 — Integrated qualification: formatting and public API

## Formatting

```
dotnet format Pilandok.slnx --verify-no-changes --no-restore
```

Exit 0 at the final tree, including after SEC37b was added. Log:
`format-verify.log`. (The tool prints an environment warning about a log
directory; it is not a formatting change and the exit code is 0.)

## Public API

Every package tracks public API in `PublicAPI.Shipped.txt` /
`PublicAPI.Unshipped.txt`; the analyzer runs in the normal build, and the final
solution builds cleanly on both TFMs.

### Penghou.Qingniao.Codex — additive

New unshipped entries include:

- `CodexExecOptions.MaxRunDuration`, `DefaultMaxRunDuration`
- `CodexExecOptions.AdditionalEnvironmentVariables`, `InheritFullEnvironment`,
  `IsExecutableIdentityBound`, `ValidateExecutableBeforeLaunch()`
- `CodexJsonlEvent.Malformed`
- `CodexProcessInvocation.Environment`, `PromptViaStandardInput`
- `CodexExecAdapter.GetTerminationReportAsync`
- `CodexTerminationReport`, `CodexProcessTerminationKind`

No shipped line changed or was removed.

### Penghou.Qingniao.Hufu — unshipped-only, preview-breaking

`PublicAPI.Shipped.txt` contains only `#nullable enable`, so all Hufu surface is
unshipped. The diff replaces:

```
Encode(AuthenticatedAuthorityContext) -> string
Decode(string) -> AuthenticatedAuthorityContext
TryResolve(DelegationExecutionAttachment?, out AuthenticatedAuthorityContext?) -> bool
```

with:

```
Encode(string delegationId, string generation, AuthenticatedAuthorityContext) -> string
Decode(string value, string expectedDelegationId, string expectedGeneration) -> AuthenticatedAuthorityContext
TryResolve(DelegationExecutionAttachment?, string expectedDelegationId, string expectedGeneration, out AuthenticatedAuthorityContext?) -> bool
```

and adds `const EncodingVersion = "hufu-context-v2"`. This is a
preview-breaking signature change, documented in `CHANGELOG.md` as such. No
shipped contract was broken because none was shipped for Hufu.

The Codex additions are source- and binary-compatible; the Hufu change is not,
and is called out for the owner rather than hidden in a patch release note.

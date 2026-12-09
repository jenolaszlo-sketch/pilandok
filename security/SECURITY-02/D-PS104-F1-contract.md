# D-PS104 — F1 contract: what the executable pin does and does not claim

## Claims made

1. **Continuity, not trust creation.** Admission records what was resolved at
   a point in time and refuses to launch if that exact object is no longer
   what would run. It does not decide whether the CLI is trustworthy.
2. **Two independent pins.** The filesystem object identity (volume serial +
   file index on Windows, device + inode on Unix) detects substitution by a
   different object. A SHA-256 content hash of the same object detects an
   in-place rewrite that keeps the identity. Both are re-verified immediately
   before spawn; either mismatch refuses the launch.
3. **Configuration authority.** The CLI path and output-schema path are host
   configuration. They are resolved once at admission, with a bare name
   resolved through the host `PATH` at that moment; the resolved absolute path
   is what is pinned and what is passed to the spawn seam. A later `PATH`
   change cannot silently select a different executable for a bound
   admission.
4. **No child on refusal.** Every refusal path throws
   `ExternalOperationProviderException` before the process factory is called;
   the controls assert zero spawns.
5. **No path disclosure.** Refusal summaries name the refusal class, not the
   filesystem path, so an error surface does not become a path oracle.
6. **No shell.** The executable runs with an argv array, `UseShellExecute =
   false`.
7. **Schema parity.** A supplied output schema is pinned by the same two
   mechanisms and re-verified before launch.

## Explicit non-claims

- **Not content integrity against a privileged writer.** The pin is an
  application-level boundary. A writer who can modify the pinned object
  *after* the final verification but *before* the OS loads it wins; that
  residual verify→spawn interval is the same documented TOCTOU as QH-02 and
  is not closed here.
- **Not executable trust.** Pinning does not make a hostile binary safe. It
  makes a swap observable.
- **Not a sandbox.** No claim about filesystem, network, or privilege
  isolation is added.
- **Not proof of executability.** A file can be identity-pinned and still be
  non-executable; the OS refuses the spawn and the adapter reports
  `codex.spawn-failed`.
- **Bare unresolved names are weak.** If the name does not resolve at
  admission (`IsExecutableIdentityBound == false`), later appearance is
  detectable only at launch (`executable-appeared`) and cannot be pinned; the
  host should supply an absolute path.
- **Not update-blocking.** A legitimate CLI update changes both pins; the host
  must admit fresh options. Silent in-place updates are deliberately
  indistinguishable from tampering.

## Prerequisites that belong to the host (profile S1)

- The resolved CLI location, and every directory on the resolution path, must
  not be writable by the subordinate whose work the CLI executes.
- The approved workspace root remains a trusted-host configuration, not tool
  input.
- Hosts must supply absolute paths where possible; the weak bare-name case is
  reported, not hidden.

## Refusal taxonomy (fixed strings, no paths)

`executable-resolution-changed`, `executable-appeared`,
`executable-missing`, `executable-identity-changed`,
`executable-content-changed`, `executable-unreadable`,
`executable-unresolvable`, `schema-missing`, `schema-identity-changed`,
`schema-content-changed`, `schema-unreadable`.

# D-ID110 — Versioning and historical package migration proposal

**Version decision**: retain `0.1.0-preview.7` as the candidate version for the renamed
packages. Rationale: the new IDs are free on NuGet (D-ID106), so version 0.1.0-preview.7
is available for them; the versioning policy (SemVer previews, per CHANGELOG) is
identity-independent; RELEASE-01 already qualified the code at this version and the
identity change is a new *package identity*, not a new code version — reusing
`0.1.0-preview.7` under the new IDs gives a clean first publication of the Pilandok
surface (a fresh version counter per ID family). Owner ratification requested
(D-ID144 item). No tag is created.

**Historical packages**: previously published Penghou.Qingniao*/Penghou.Guihua* versions
stay published and immutable. Recommendations only (not executed): deprecate old IDs
with a message pointing at the new IDs, add alternate-package links, publish migration
notes (D-ID123), disclose the AGPL-3.0→Apache-2.0 licensing divergence (old Qingniao
previews are AGPL-3.0-only; new IDs Apache-2.0). No shim packages (not authorized).

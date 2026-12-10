# D-PR120 — Public API and behavioural compatibility assessment

Method: reflection-based public API dump (MetadataLoadContext, no dependency
execution) of the **published** assemblies (preview.6 / preview.2, downloaded from
NuGet) vs the **candidate** build at `6628216`, diffed per package. Logs:
`logs/api-*-pub.txt`, `logs/api-*-cand.txt` (apidump tool in scratch).

| Package | Removed/changed | Added | Classification |
| --- | ---:| ---:| --- |
| Penghou.Qingniao.Abstractions | 0 | 0 | binary- and source-compatible with preview.6 |
| Penghou.Qingniao | 0 | 0 | compatible; **behavioural** changes only (see below) |
| Penghou.Qingniao.Codex | 0 | +61 members / 3 types (`CodexTerminationReport`, `CodexProcessTerminationKind`, `CodexJsonlEvent.Malformed` + options surface) | **additive, source- and binary-compatible**; behaviourally security-hardening (see below) |
| Penghou.Qingniao.Hufu | 3 (v1 `Encode(ctx)`, `Decode(value)`, `TryResolve(attachment, out ctx)`) | 4 (v2 bound signatures + `EncodingVersion`) | **source-breaking on the attachment API only** (preview-surface, unshipped in-repo); security-required breaking change; binary-breaking for preview.6 consumers of those methods |
| Penghou.Guihua | 0 | 0 | compatible with preview.2 |
| Penghou.Guihua.Zhinu | 0 | 0 | compatible |
| Penghou.Guihua.Baize | 0 | +5 (incl. `PromptTemplateException`) | additive, compatible |

## Behavioural (non-signature) changes vs published previews — security-required

- Codex: default child environment is now an allowlist (ambient credentials no
  longer inherited); prompt travels via stdin, never argv; malformed JSONL fails
  closed (`codex.protocol-malformed`); kill is reported as a request
  (`codex.kill-failed`, termination unconfirmed); bounded run deadline
  (`codex.deadline-exceeded`); executable/schema substitution refused without spawn.
  Signatures unchanged, but **behaviour is deliberately breaking** for insecure
  configurations — documented as security-required, not "universally non-breaking".
- Hufu: attachments are `hufu-context-v2` bound to delegation+generation; v1
  refused, never upgraded; workspace compared ordinally to host binding before
  authority contact.
- Qingniao: unchanged API; start-authorization gate outcomes now include
  workspace-mismatch denial.

Migration guidance: D-PR137. Mixed-version resolution check: D-PR131.

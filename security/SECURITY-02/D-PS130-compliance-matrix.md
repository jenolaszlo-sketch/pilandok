# D-PS130 — Commission compliance matrix

| Requirement | Where answered | Result |
| --- | --- | --- |
| Preserve existing work; F1–F6 as an explicitly unqualified checkpoint | D-PS102; commit `e8a405a` subject/body | Met |
| Verify, not assume, the regression baseline | D-PS103 | Met: 95/95 at checkpoint; 1,313/1,313 at final tree |
| Adversarial qualification SEC21–SEC42+ with per-finding review questions | D-PS105–D-PS113, D-PS132 | Met: 32 new Codex controls + 7 Hufu controls |
| Phase B negative controls against the admitted baseline via isolated historical checkouts | D-PS114/115 | Met: detached worktree at `366fe2d`, N1–N9 |
| Full F7 adjudication before implementation; no predetermined HMAC; binding compared to independently trusted context | D-PS111, D-PS112 | Met: alternatives A–E; option C chosen; workspace compared to host-resolved binding |
| QH-02 regression | D-PS124 | Met: 467 tests/TFM green; refusal mapping unchanged |
| Combined scenarios | D-PS124, D-PS121 | Met: end-to-end consumer + combined SEC controls |
| Windows full solution, both TFMs | D-PS116 | Met: 1,313 executions, 0 failed |
| Linux | D-PS117, D-PS122 | Met: WSL `net10.0` green; hosted ubuntu-latest authoritative |
| Coverage | D-PS118 | Met: 7/7 scopes above thresholds |
| Format | D-PS119 | Met: `--verify-no-changes` exit 0 |
| PublicAPI | D-PS119 | Met: additive Codex; Hufu preview-breaking unshipped-only, documented |
| 7-package pack | D-PS120 | Met: 7 nupkgs + symbols |
| Independent consumers | D-PS121 | Met: 13/13 checks on net8.0 and net10.0 |
| Hosted CI both OSes | D-PS122 | Met: PR #2 checks green on ubuntu-latest and windows-latest |
| Fresh-clone recovery | D-PS123 | Met: clone at final head, full suite green |
| Durable evidence D-PS101–D-PS135, manifest, mirror | D-PS125, D-PS133 | Met: this tree, manifest, mirror |
| One terminal disposition with closure matrix and status distinctions | D-PS127, D-PS129, D-PS135 | Met: Disposition B |
| No closure before executable qualification | all findings docs | Met: each status cites executable evidence |
| Withholds preserved | D-PS126 | Met: no promotion/freeze/tag/publication/deployment/disposal/successor work |

## Deviations (recorded, not concealed)

- Toolkit automation not used (PowerShell 7.6 absent); manual disposable
  procedure substituted (D-PS131).
- Local Linux is WSL2 `.NET 10` only; hosted CI is the authoritative Linux gate.
- Real Codex CLI not installed; F3 real-CLI probe is environmental, not
  executable here.

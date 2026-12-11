# D-PS127 — F1–F7 closure matrix

Status vocabulary:

- **implemented** — the change exists in the final tree;
- **qualified** — an executable control fails at the baseline and passes at the
  candidate (or, where no baseline counterpart exists, passes at the candidate
  with an explicit statement of what is not proven);
- **mitigated** — a real residual remains and a named, tested consumer
  obligation is the control;
- **prerequisite** — closure depends on host configuration outside the repo;
- **unsupported** — the platform cannot express/verify the property;
- **deferred** — explicitly out of scope;
- **blocking defect** — would prevent acceptance.

| Finding | Implemented | Qualified | Residual / prerequisite | Status |
| --- | --- | --- | --- | --- |
| **F1** executable & schema admission | Yes: canonical resolution, OS identity pin, SHA-256, pre-spawn re-verification, refusal taxonomy | Yes: SEC21/21b/21c/21d/22/22b/23/24/25/26/26b; baseline N1/N2 | Verify→spawn TOCTOU (mitigated by S1 host permissions); bare unresolved name is a documented weak case (`executable-appeared`) | **Qualified with prerequisite S1 and residual** |
| **F2** child environment | Yes: allowlist default, additive host map, explicit full-inherit, fail-fast validation | Yes: SEC27/27r/28/28r/29/30; baseline N3/N4 | Full inherit is an explicit weaker mode; env filtering is not filesystem credential isolation | **Qualified** |
| **F3** prompt transport | Yes: `-` sentinel + stdin, no argv fallback | Yes: SEC31/31r/31b/32; baseline N4 | Real CLI stdin probe limited (CLI not installed); documented upstream + synthetic children | **Qualified with environmental limit** |
| **F4** malformed records | Yes: total parser + `Malformed` + `codex.protocol-malformed`, first failure wins | Yes: SEC33/34/39/40/41/42 + parser tests; baseline N5/N5b | None identified | **Qualified (closed)** |
| **F5** kill failure & reporting | Yes: `codex.kill-failed`, termination report, descendants never confirmed | Yes: SEC35/36/37/37b; baseline N6 | Descendant termination cannot be confirmed on any supported platform | **Qualified; descendant confirmation unsupported (honestly reported)** |
| **F6** run deadline | Yes: `MaxRunDuration` from launch, watchdog, retry attachment, validated | Yes: SEC37/37b/38 + SEC31b; baseline N7 | None identified | **Qualified (closed)** |
| **F7** workspace & attachment binding | Yes: ordinal workspace comparison before authority; v2 binding; v1 refused | Yes: 14 Hufu controls incl. mismatch, ordinal, foreign/stale/legacy, non-MAC residual; baseline N8/N9 | Authenticity requires host-owned key (prerequisite for future keyed design); consumer must revalidate context (mitigation, tested) | **Binding qualified; authenticity mitigated with prerequisite** |

## Blocking defects

None. No control fails at the final tree; no finding is closed on argument
alone; every “qualified” row names at least one executable control and, for
F1–F7, a Phase B baseline observation.

## Explicitly unsupported / deferred

- **Unsupported:** descendant-process termination confirmation (no platform
  mechanism is used, and none is claimed).
- **Deferred:** keyed attachment authenticity (needs host key ownership,
  rotation, domain separation) — D-PS111 option B.
- **Deferred:** a live real-CLI stdin probe on this host (CLI absent).
- **Deferred:** native (non-WSL) Linux local qualification (hosted CI covers
  it).

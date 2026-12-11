# D-PR144 — Dispositions and owner decision package

## Sub-dispositions (exactly one each)

| Disposition | Value | Meaning |
| --- | --- | --- |
| **FRZ** | **FRZ-B** | Contract freeze is *eligible* subject to the bounded, explicit qualifications R1–R5, L1/L2/L5/L6, Guihua test debt (D-PR110, D-PR115–116). No unresolved contract defect. **Freeze NOT executed** — owner decision #9. |
| **PUB** | **PUB-B** | Publication is *ready with one required pre-activation fix*: extend the disabled publish workflow from 4 to all 7 packages/IDs (D-PR139). Version `0.1.0-preview.7` verified free on all 7 IDs; candidate packs sealed (D-PR124). **Nothing published** — owner decisions #7/#10/#11. |
| **MUT** | **MUT-B** | Risk-based preview qualification: P0 security survivors = 0 (independently re-verified, D-PR113); 100%-scopes valid (D-PR114); 44 timeouts adjudicated as non-assertion, non-guard (D-PR112); L6 targets exception proposed explicitly (D-PR116). 90/85 targets preserved as standing requirements. |
| **Overall** | **B** | **Qualified for release**: the unified `0.1.0-preview.7` candidate is buildable, testable (1,341 green), packable (7 sealed packages), consumable package-only on net8/net10, CI-green on ubuntu+windows, recoverable from a fresh clone — with the explicit debt register above. Promotion/publication remain withheld pending the owner decisions below. |

(Scale: A = unqualified ready; B = ready with explicit bounded qualifications; C = rework required; D = blocked/rejected.)

## Owner decision package (17 items; none self-executed)

| # | Decision requested | Recommendation |
| --- | --- | --- |
| 1 | Accept overall Disposition B for RELEASE-01 | accept |
| 2 | Accept PUB-B (publish readiness incl. mandatory workflow scope fix) | accept |
| 3 | Accept FRZ-B (freeze eligibility, bounded qualifications) | accept |
| 4 | Accept MUT-B (risk-based mutation qualification for this preview) | accept |
| 5 | Authorize merge of draft PR #4 / promotion of `commission/pilandok-release-01` to `main` | owner's call; evidence supports it |
| 6 | Ratify the one-time L6 exception (security scopes 64.60%/59.53% < 90/85 targets; P0=0; W1–W8 8/8) | ratify for preview only; targets unchanged |
| 7 | Authorize tag `v0.1.0-preview.7` on the promoted head | after #5 |
| 8 | Authorize GitHub release from D-PR136 notes | with #7 |
| 9 | Authorize contract-freeze execution (FRZ) | after #5 |
| 10 | Authorize activation of `publish.yml` **after** the D-PR139 scope fix (7 packages) | after #7 |
| 11 | Authorize NuGet publication of all 7 packages at `0.1.0-preview.7` per D-PR140 order | with #10 |
| 12 | Acknowledge/approve the license-change disclosure (Qingniao previews .1–.6 AGPL-3.0-only → .7 Apache-2.0; ADR 0022) in release notes | approve |
| 13 | Acknowledge carried qualifications R1–R5, L1, L2, L5, L6, Guihua 44.69% as open debt (D-PR142) | acknowledge |
| 14 | Accept the 44-timeout adjudication (not assertion-based kills; concurrency-1 re-run scheduled) | accept |
| 15 | Accept compatibility/mixed-version determination and migration guide (D-PR120, D-PR131, D-PR137) | accept |
| 16 | Authorize mutation-CI activation (`mutation.yml.disabled` → active, per D-PR117 proposal) | optional; defer if cost concern |
| 17 | Set the next review checkpoint and whether to open a successor commission (e.g., keyed-F7 R5 work) | owner's call |

Until these are decided, the withhold list of D-PR101 applies in full.

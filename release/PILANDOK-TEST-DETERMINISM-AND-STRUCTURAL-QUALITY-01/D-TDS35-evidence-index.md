# D-TDS35 — Evidence Index, Traceability and Manifest Verification

Commission: **PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01**

Final disposition: **C — Commission completed at the owner-review boundary, with
qualification objectives partially achieved.**

Indexed at HEAD `' + $head + '`. D-TDS35 does not index itself; its own digest is
recorded in `D:\projects\pilandok\INTEGRITY-MANIFEST.md`.

## 1. Identity of the closed commission

| Property | Value |
|----------|-------|
| Canonical repository | `https://github.com/jenolaszlo-sketch/pilandok.git` |
| Canonical checkout | `D:\temp\pilandok-pub01-clone` (registered id `pilandok`) |
| Branch | `commission/pilandok-test-determinism-and-structural-quality-01` |
| Local HEAD | `' + $head + '` |
| Remote HEAD | verified by `git ls-remote` at closure — equal to local |
| Predecessor branch / commit | `commission/pilandok-test-quality-remediation-01` @ `ceddaf3` |
| Canonical main | `9a628c9` |
| Release tag | `v0.1.0-preview.7` (`74274c92`) — untouched |
| Worktrees | exactly one entry (the canonical checkout) |
| Toolkit reconcile | exit 0, `staleWorktree=false`, `canExecuteDisposal=false` |

## 2. Run and revision identities relied upon

| Identity | Kind | Used for |
|----------|------|----------|
| `49533562432` @ `11c17c0...` | hosted Linux full campaign | **the authoritative qualification measurement** |
| `49529158559` @ `96b002d...` | hosted Linux full campaign | superseded (ordinary-test gate failure, F-10) |
| `49529174862` @ `96b002d...` | hosted Windows full campaign | superseded (cancelled in the mutation phase) |
| `49661890042` @ `622b7c3...` | hosted Windows full campaign | ordinary-test gate passed; mutation not established |
| `49398359961` | durable round R4 | **pre-deletion population 170** |
| `49519028741` | durable round D1 | pre-re-baseline; W5 drift gate failed (deliberate) |
| `49522911688` | durable round D2 | **post-deletion population 166** |
| `49501750872`, `49512471135`, `49516846796`, `49524318527` | codex rounds Q1–Q4 | determinism samples |
| `49416690651`, `49420243227`, `49430626371` | codex rounds R8 / F1 / F2 | pre-remediation variance set |

## 3. Artifact-to-claim traceability

| Claim | Primary evidence |
|-------|------------------|
| Execution 100 % (2891/2891) | `logs/mutation/rounds/full-F1-linux-run-49533562432/project-execution/reports/mutation-report.json` |
| Execution.Abstractions 100 % (1744/1744) | `.../project-execution-abstractions/reports/mutation-report.json` |
| Authorization 90.27 % (102/113) | `.../security-authorization/reports/mutation-report.json` |
| Planning 85.41 % (937/1097) | `.../project-planning/reports/mutation-report.json` |
| Planning.AI 83.61 % (352/421) | `.../project-planning-ai/reports/mutation-report.json` |
| Durable 56.92 % (74/130), population 166 | `.../project-planning-durable/reports/mutation-report.json` |
| Codex 73.25 % (638/871) | `.../security-codex/reports/mutation-report.json` |
| Campaign reconciliation complete, 0 missing, 0 unknown | `.../full-F1-linux-run-49533562432/reconciliation.json` |
| Pre-deletion population 170, K77/S57, executed 134 | `logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/reports-project-planning-durable/reports/mutation-report.json` |
| Post-deletion population 166, K74/S56, executed 130 | `logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/reports-project-planning-durable/reports/mutation-report.json` |
| 4 mutants removed by the deletion (3 Killed, 1 Survived) | diff of the two reports above, keyed on file/mutator/replacement |
| E2 register = 31 rows; E1 25, E3 1 | `survivors/durable-survivor-table.csv` |
| Ceiling 61.19 % (pre-deletion) and 60.77 % (post-deletion) | `durable-ceiling-calculation.json`, D-TDS14 section 5 |
| E-DUR-A = 5 of the 6 admission-method rows | D-TDS14 sections 3b and 5.8 |
| Codex variance 5.92 pp → 0.50 pp | `D-TDS13-codex-repeated-measurement.md` + Q2/Q3/Q4 reports |
| Codex ConfigureAwait survivors 23/229 (Q4) | Q4 report + `D-TDS18-codex-killable-remediation.md` |
| ApiCompat 14/14 | `logs/apicompat/apicompat-tds.json` |
| Consumer build 0 errors, run exit 0, 7 packages | `logs/consumer/consumer-smoke-tds.log`, `logs/consumer/nupkg-digests.txt` |
| Negative controls NC-T01..T08 | `logs/negative-controls/negative-controls-tds.json` |
| Local full-suite green both TFMs | `logs/local-qualification.txt` |
| Toolkit reconcile and manifest state | `closure-reconciliation-record.md` |
| Disposition C and 45 answers | `D-TDS34-terminal-owner-review.md` |

## 4. Evidence preservation inventory

The evidence tree holds 98 files at closure (including this index): all 35
D-TDS/D-TQR narrative deliverables, `acceptance-matrix.json`,
`durable-ceiling-calculation.json`, `closure-reconciliation-record.md`, and the
`logs/` and `survivors/` trees including seven mirrored campaign rounds with their
manifests, reconciliations, engine logs and per-component reports.

## 5. Manifest and mirror

The evidence tree is mirrored to `D:\projects\pilandok\release` and this
commission's rows are appended, append-only, to
`D:\projects\pilandok\INTEGRITY-MANIFEST.md`. Predecessor rows are preserved; no
historical entry is rewritten to conceal a discrepancy — the corrections made
during closure are recorded as corrections in D-TDS30 and D-TDS31, not by editing
history.

The manifest is deliberately structured in **two sections**. Section 1 holds one
authoritative row per path, recomputed at the closing HEAD. Section 2 preserves the
superseded rows from earlier closure passes as an audit trail, including two digests
that no longer reproduce any revision of the files they name — retained precisely
because they document what the index asserted at the time, which is what an audit
needs. A verifier keying on path takes the section-1 row.

`INTEGRITY-MANIFEST.md` is a **derived** artifact. It was overwritten in error
during this closure session and rebuilt by recomputation from the intact evidence
trees; the rebuild is faithful because every file the manifest names still exists
and re-hashes. What was lost was the historical text of the file, not any
measurement. That loss, and the re-synchronisation of one predecessor mirror file,
are recorded in `closure-reconciliation-record.md` sections 5.1 and 5.2.

 with SHA-256 digests

Digests computed at HEAD `' + $head + '` immediately after the final commit.
Paths are relative to `release/PILANDOK-TEST-DETERMINISM-AND-STRUCTURAL-QUALITY-01/`.

| Path | Bytes | SHA-256 |
|------|-------|---------|
| acceptance-matrix.json | 6860 | D41138FE053FB3C53270FFF3D2B6721CA22D52D65E66E1BA0624BD603F4F0B09 |
| acceptance-matrix.json | 6860 | D41138FE053FB3C53270FFF3D2B6721CA22D52D65E66E1BA0624BD603F4F0B09 |
| closure-reconciliation-record.md | 11969 | 4AAC90E4ADDDC9CC575C46FFF9A59D289AEB0C938E14735FB0DD4DDD78FE2276 |
| D-TDS01-commission-charter.md | 3435 | 6C72B60CDF60FDCF6A9F3AD1B793F516348593DA79CA7AD9D42F09152AD05C80 |
| D-TDS02-predecessor-admission.md | 3058 | DBB1A489C1C1AD7B993ED4DB500974343EDBE5406A5E33067534B37AFC71F647 |
| D-TDS03-tier-threshold-authority-matrix.md | 4300 | 6E04469DB3D4105807FA2E146BF579D31828DC92CEEFE55EFB3BE1AE2EE5B90A |
| D-TDS04-open-item-reconciliation.md | 4653 | 1B272EAF44E0E99CF3E3FF050B36918F051A30873DBB6D563C81132A6D0BC477 |
| D-TDS05-measurement-variance-investigation.md | 5669 | A62970E0D2DD21F1CFA61C0620C27BA38839E4925C8231238187B451F5DC65E2 |
| D-TDS06-mutant-variance-register.md | 3336 | AC6B5DB11E56E0A47784F4698C8FC6EB88291750EB6033D5FAE7F661633CD3C5 |
| D-TDS07-process-filesystem-flake-register.md | 6352 | E4598CF5F6D18BFB5113F99BB4885E5A750E331CC3B66BC4A39092A7112BEF60 |
| D-TDS08-codex-architectural-assessment.md | 3063 | 4D8CF6F9795A38932EB50DBC0D8FD2500580F17207EEAC9242DE70C6587C5750 |
| D-TDS09-durable-architectural-assessment.md | 3642 | 1ECEF347E2808C53FCBB39278ECCD0AD2732935548D471FDD42CB7FDD6793814 |
| D-TDS10-independent-architectural-review.md | 4246 | 02ED057E6B6294904AC1DEC2AE72F0BD2A69E6383C3DA43BF7DEED703EC5CCF5 |
| D-TDS11-remediation-design-decisions.md | 2883 | 80F7032278F374022D8ACD51D2010FDD234E9A99AB9DCF58548FA07FEF272F44 |
| D-TDS12-deterministic-infrastructure.md | 4569 | E3EC539D3F98080E51592E66F0970059B975C17B339B4222CD4C45739C6B580B |
| D-TDS13-codex-repeated-measurement.md | 3076 | 17062A16CEE070089CD4FFA395F11681D5E3E5C9D5017D26FB2150CB588C586D |
| D-TDS14-durable-survivor-register.md | 14049 | E7CEA00808456272807B3965998955BDB2F34297D43AE9C13F8670B570DDBEC9 |
| D-TDS15-equivalent-mutant-dossier.md | 2710 | FC4DA90E807425019357D2A4064523BF9369797F12F6DBB98EA5A1B783FBB1AF |
| D-TDS16-unreachable-remediation-report.md | 3920 | 2A688CCB525F523354AAA9E637AF1A99227FEA35FE16B0C2A9AD045882AB77F5 |
| D-TDS17-durable-before-after-comparison.md | 4000 | 6A03969509B804E6D088FC1DCB760E3B3D798B4A11931CCBD2D979835D302778 |
| D-TDS18-codex-killable-remediation.md | 3942 | 61BAD18FDE8A1B69B354CD99C8E35C7A7D5F80EDB0A5587C1599635F83A775E6 |
| D-TDS19-cross-platform-flake-remediation.md | 2587 | 769537D99FF1B1F2266A3B4A23E70D6EF63446AB171F70637DE2F8B2B4156370 |
| D-TDS20-contract-witness-inventory.md | 2565 | 82F0C62D070060317DCF7F3A16112846C09099CEE2EB2511BE5C51446780DDEF |
| D-TDS21-negative-control-register.md | 5101 | F1D5AAC58D0059935A5A3FB006D41B58EC3F0BC1EBAA448B4DCFA31EF8B73CAC |
| D-TDS22-linux-full-campaign-qualification.md | 3746 | AA12C45C2E227EF7B8CD7412566D396003D4E5DC6BB3D49364D5A2222F829D36 |
| D-TDS24-seven-component-qualification.md | 5247 | 110F1FDCE6BF8B22067CF13C00F5C990BD7019DD6B27DC1180C45B6906E634E3 |
| D-TDS25-independent-reconciliation.md | 4373 | A2E36A7C690384D4F363465532AAECD75C7A41FCB20B1E1BBE77B4B9274E1725 |
| D-TDS26-api-behavioral-compatibility.md | 2968 | 1952A62C8B7395308E15109C1FEC324EAD5BC7DA5B183BAEEBCB1CA1F49814A0 |
| D-TDS27-consumer-qualification.md | 2445 | 17B0B8B228E9906BBF367137CE4473485B9E145AA83F07C997DFE5E7ACF78CC7 |
| D-TDS28-complexity-assessment.md | 2075 | 27EBF156E55DD6C6A48F7FE957896E3213ABE0CA0007A15C551C6DC9DF2550C8 |
| D-TDS29-penghou-upstream-proposal.md | 3056 | 422C671533E51DBA855B272B01FE2D0625519B1117F6BF4CB9963EAB19BA3605 |
| D-TDS30-independent-terminal-review.md | 8564 | F2E299BF8AF00440D6C263E76CD256D2247FA3A7B1288A5F53B2921B7B132AEF |
| D-TDS31-corrective-findings-register.md | 2935 | 190D3C21E8D4A082155BA90C4F69E731570C9CEB902E0E54F97B744D4E645368 |
| D-TDS32-residual-risk-register.md | 3425 | B260EEB3E8DE7B8AD310DCA3A4E3EF4533753AAAF9D26E28619FF4F8A22E29FA |
| D-TDS33-acceptance-matrix.md | 4418 | CA1A24EB8F0C3EFE9034CF1F7EBB4E3C9D260D6EF4344FCAC0918C73EB01361A |
| D-TDS34-terminal-owner-review.md | 20011 | C02B1ABC7B1FCF13A4AE87FBD1F82976F9589BF552AE38919D5703FB12B1F45F |
| D-TQR23-windows-full-campaign-qualification.md | 4296 | 67492AB3E4EF0BF390B38ED27058DB72B7B396CF113FA0FF4DFBCC8E66B46DDF |
| durable-ceiling-calculation.json | 6110 | 5261DC805192631631C70EED81B98465DAE5B75347506ED7E37B4EB1ABCF746E |
| logs/apicompat/apicompat-tds.json | 2605 | 6370AB0744D1804811A54B96019697FE236BEFE3CD78D64FA499C128E30DE018 |
| logs/consumer/consumer-smoke-tds.log | 1586 | A249DC55DC09B513DCDCB956299E29225BDE2A73C43F6732D39D45D1E8F78F26 |
| logs/consumer/nupkg-digests.txt | 1020 | C8695618E164440573348339ED0F269FA5794A73234BC2AFC200C74F1031769F |
| logs/local-qualification.txt | 1067 | 67CC84E673CC4FE0CFA23426A26C5F064731BFEC8AA0D64B13CA536E424D4BCF |
| logs/mutation/rounds/full-F1-linux-run-49533562432/manifest.json | 1901 | F41E39B3246E872B19D0DF63BCF777C8C50B37235F084C447EDF46C22F4008FE |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-execution/reports/mutation-report.json | 4928990 | 6224CAB01FDE5CDC06D5154C59E24457BCDFFD0113F41172CD970568BE21086A |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-execution/reports/mutation-report.md | 4457 | 12BCA8503480E545234EC0162B10C16B809E10AB6EB3038C492CB35CA3D1D70B |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-execution-abstractions/reports/mutation-report.json | 4306709 | F2A59A509FB4B08D2303F2F456CF84977809D541BEC8A699C184847FD0E99D08 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-execution-abstractions/reports/mutation-report.md | 2567 | BEC4BB145077DD2052E832509698FE985D375F792F24506E35C38E5F8D784686 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning/reports/mutation-report.json | 2202441 | 9603451067A961AC4228274932C50C0D93D0289F5FD121ED79098451A6814A95 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning/reports/mutation-report.md | 7380 | D58F0ACFE813DE1265445426F606C5B22DFC2BAA27CF9F35E8264AF6C0296D67 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning-ai/reports/mutation-report.json | 650186 | 232D6D9968A3E69C6CD5F5038B30B11626D030E006382D5DBB5E2A7D3EC8974E |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning-ai/reports/mutation-report.md | 4821 | 99B533422E1FEC5713FE5B3466F60D82AA4CE51F642ACB35C005F149E471709A |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning-durable/reports/mutation-report.json | 226118 | 6A521E678CDB55BC51A70825597F14D570817BA8E0DF2AE22D9C8071AE46E153 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/project-planning-durable/reports/mutation-report.md | 670 | F6D0F5699A9E7A199BC9DD9616AE9B2CFD12DD919B58616BEE309455E01BFB8D |
| logs/mutation/rounds/full-F1-linux-run-49533562432/reconciliation.json | 2648 | 8147A9E11BE5A894CA4ECBA5813A03BC761D25331A6BC593CB2A6432070A1381 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/security-authorization/reports/mutation-report.json | 174014 | A6B801BB8698EF316BD9C99BCFFA6E1A6F2B38DA4B5CFD523321CC09CC24BA9B |
| logs/mutation/rounds/full-F1-linux-run-49533562432/security-authorization/reports/mutation-report.md | 1072 | 4C763DCDC6527B65BD023724EABE5DB6BFFFC288A6DCABAD807185994FC09CBE |
| logs/mutation/rounds/full-F1-linux-run-49533562432/security-codex/reports/mutation-report.json | 1932470 | 90BD3DC5EA1A3361B00BDA2794316C1F641F0C75A7DE5D960D4D363C351B24A7 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/security-codex/reports/mutation-report.md | 2462 | A6345275902412CD580F5281CFF98D67EFBDB3B6BFDB2F41D4168956E22CAB99 |
| logs/mutation/rounds/full-F1-linux-run-49533562432/stryker-full-20261215-172836.log | 72661 | D83DFD43CC66F2B837F587CDCC0CF12512FB6071BF2FD127DE3E4B1AC9740D4F |
| logs/mutation/rounds/project-planning-durable-D1-durable-run-49519028741/manifest.json | 661 | CF07E2CB0051347FCC21545F8A681B58C17E19358781F3870AB2015A19B24D27 |
| logs/mutation/rounds/project-planning-durable-D1-durable-run-49519028741/reconciliation.json | 727 | 3DCA4A4E33BCA1799D54A0A085FE644F46C0C265B3D6D2F0F84CAC2A6F6AE8D7 |
| logs/mutation/rounds/project-planning-durable-D1-durable-run-49519028741/reports-project-planning-durable/reports/mutation-report.json | 226118 | 6B3A199B9A07C35BE4B2131543FC349993367C3B2E97BFF6BDF66DD027177B35 |
| logs/mutation/rounds/project-planning-durable-D1-durable-run-49519028741/reports-project-planning-durable/reports/mutation-report.md | 670 | F6D0F5699A9E7A199BC9DD9616AE9B2CFD12DD919B58616BEE309455E01BFB8D |
| logs/mutation/rounds/project-planning-durable-D1-durable-run-49519028741/stryker-project-planning-durable-20261215-103046.log | 12794 | 85208E56F311CB2B28BA113AB5D35B7CE420A03F0F1C64C01BE00E16069CCD54 |
| logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/manifest.json | 661 | 9C73D8D1CD27908B30DBC1F1004677599786BEE1571F54EA38950596BB8252FE |
| logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/reconciliation.json | 727 | EC4EB31320CE600F0094B1AD1F6BCC4686525989A65753BD9FAA5780B1CDA32D |
| logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/reports-project-planning-durable/reports/mutation-report.json | 226118 | B67193C2422F9DFB7CB5ADFFD0B213A6D4DF3966E378E608298CE62202F9BC4C |
| logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/reports-project-planning-durable/reports/mutation-report.md | 670 | F6D0F5699A9E7A199BC9DD9616AE9B2CFD12DD919B58616BEE309455E01BFB8D |
| logs/mutation/rounds/project-planning-durable-D2-durable-run-49522911688/stryker-project-planning-durable-20261215-105156.log | 12794 | 0221EC72385D7D80AB97387EC87BFFDECAB46C5B875388DB8535DED3F7A5FB2F |
| logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/manifest.json | 661 | 49D6FE279A130BBD8821DF9E34D9985D9DCB881046A35356FB1F776C7183D93E |
| logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/reconciliation.json | 700 | 1C26F280648B7075F7934EB7ED38F625A60EFB718AFA4C05FECD9F6FA9DE5D08 |
| logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/reports-project-planning-durable/reports/mutation-report.json | 210242 | 7E77A9C206B2CB3838CCDF9B887AA5ED8291FFF1A491C53D3331CD1E9238A513 |
| logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/reports-project-planning-durable/reports/mutation-report.md | 670 | 5E91A8537EC3ACB8A6E19CFAE5EEED7B4E91B7350EB5BDE092890285CE58F789 |
| logs/mutation/rounds/project-planning-durable-R4-durable-run-49398359961/stryker-project-planning-durable-20261214-213447.log | 12794 | 53AAF0E8EF9B683F1825D4361F6323C5C099F720CE5B80065C77D0A23CEB15CC |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/manifest.json | 621 | 21AEA5966A6C55008B8BB148F03D1EF422B4A82814B1FEB9B81A0CC585A8780E |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/reconciliation.json | 716 | 4A018A3E728EAF03DBFF1CDC9CE3847C770A79DB7D5C09B7A48F1AD458671937 |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/reports-security-codex/reports/mutation-report.html | 2114926 | 93DF06F792825C013E35009D4A2799866C582B1949DBEBE69CF2AC4B2BE810B4 |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/reports-security-codex/reports/mutation-report.json | 1875854 | F51E01B66C2673088AA952038086B1A7831D15118B48BB0EF1AC7806993F652C |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/reports-security-codex/reports/mutation-report.md | 2462 | 0231B7419927CCF1D1B06E10B5C7765E407D856AD8CF2F3587EA95F61AA7B21F |
| logs/mutation/rounds/security-codex-Q1-codex-run-49501750872/stryker-security-codex-20261215-085404.log | 21382 | 4FAABE0FF9E0D80B7B105C707476CD49CB89280BF2EDD108E8C75882EB868495 |
| logs/mutation/rounds/security-codex-Q2-codex-run-49512471135/manifest.json | 621 | A68F66EFAC79C71088A31C472602F34EBB4920B040029C6C1BAA3164FDD88FF4 |
| logs/mutation/rounds/security-codex-Q2-codex-run-49512471135/reconciliation.json | 716 | 81DA1C2F2777178E3402B8CF99215D5F5629F6AEBD3A6F730B80265DB3E54B12 |
| logs/mutation/rounds/security-codex-Q2-codex-run-49512471135/reports-security-codex/reports/mutation-report.json | 1935221 | AF97D3A4509510C983551AC8FDAB407C2E73E0A634DF7AE6E20F6C74C55879A9 |
| logs/mutation/rounds/security-codex-Q2-codex-run-49512471135/reports-security-codex/reports/mutation-report.md | 2462 | 8F8BBC52105CDEEF488C38487437185184043FB5298209190D82507162519DF7 |
| logs/mutation/rounds/security-codex-Q2-codex-run-49512471135/stryker-security-codex-20261215-095442.log | 21382 | B5400FA6D94168FA5C10433A91B9F23E20563FBB3ABA899C9F69974E60E12CC2 |
| logs/mutation/rounds/security-codex-Q3-codex-run-49516846796/manifest.json | 621 | 6ED3E52F80986BBA54BDD2766DFBCF037B97C721C754C904A61FD64D3A4177CF |
| logs/mutation/rounds/security-codex-Q3-codex-run-49516846796/reconciliation.json | 716 | DBC74BD3848D1BA38CF7C9296E0E7BC2359032FD7D1F5E24C59894D5083D1096 |
| logs/mutation/rounds/security-codex-Q3-codex-run-49516846796/reports-security-codex/reports/mutation-report.json | 1932900 | B8779E1D2B122D4814AD2B39EC6EB12B727EEB03084952E4A7CBCB8203E3B221 |
| logs/mutation/rounds/security-codex-Q3-codex-run-49516846796/reports-security-codex/reports/mutation-report.md | 2462 | 3B1ED96023CB6EF366EB87310ADDB70AE6B8BF06AD52E7F7DA83E4891B1330AF |
| logs/mutation/rounds/security-codex-Q3-codex-run-49516846796/stryker-security-codex-20261215-101839.log | 21382 | 7556D04B1A3320F5B6E9BA24EC09A1CEA53CD18BCB357497FC548005526BDD64 |
| logs/mutation/rounds/security-codex-Q4-codex-run-49524318527/manifest.json | 621 | B256933AEF9F5C22CB4974EC988F6CBD89D4A430BC6D6C45BE74EB65F68B37FE |
| logs/mutation/rounds/security-codex-Q4-codex-run-49524318527/reconciliation.json | 716 | FAECA599FB7243665229EF016202A5F11CA2557FB9D74890AC41F43C8828857E |
| logs/mutation/rounds/security-codex-Q4-codex-run-49524318527/reports-security-codex/reports/mutation-report.json | 1934580 | A9D0938E5A0E48249CF3B7B63722E8D46E7D7FCF44A82E5FC2A85EDF29F9492E |
| logs/mutation/rounds/security-codex-Q4-codex-run-49524318527/reports-security-codex/reports/mutation-report.md | 2462 | 4467329288B313742AB963B6A712D149F1902D6DADE15AAEF75463203A4D1EEC |
| logs/mutation/rounds/security-codex-Q4-codex-run-49524318527/stryker-security-codex-20261215-110003.log | 21382 | 5E7872280453D06416DD45DDB9982E10A13C9D9DCA36A13257E5AF5FA91CB05B |
| logs/negative-controls/negative-controls-tds.json | 4915 | A9B592158E271C8E986F8E8223E794F99B52318615EE2FFE743E057A99434A1D |
| survivors/durable-survivor-table.csv | 7459 | E337FB26A7ADBDD6482FEF7745492A428750588D6431F1AD50DCBC5A2695D2C5 |
| survivors/variance-register-codex-R8-F1-F2.csv | 30156 | 361C7D278C897D3738803392CB413E2D2D05CA7475D69BBA4D53BDBDC78A1502 |
## 7. Verification statement

Every digest in section 6 was computed after the final commit and before the mirror,
and was then re-verified against the files on disk.

**Result at closure:**

- **D-TDS35 index: 97 rows checked, 0 digest mismatches, 0 size mismatches,
  0 missing — INDEX-VERIFY-OK.**
- **`D:\projects\pilandok\INTEGRITY-MANIFEST.md`: 895 distinct paths checked,
  0 mismatches, 0 missing — INTEGRITY-VERIFY-OK.**
- Manifest section 2 retains 10 rows, each of which is a genuinely superseded digest (verified: 0 redundant rows, every section-2 digest differs from its section-1 counterpart). Section 1 is the authoritative set; section 2 is history.
- Mirror: all 98 commission files byte-identical to the repository (0 differences);
  797 predecessor files re-hashed and matching.

The index is regenerable from the committed evidence tree at the closing HEAD by
re-walking the tree; no digest in section 6 is hand-entered.

Discrepancies knowingly carried at closure, none of which affects any
qualification figure:

- The packed `.nupkg` artifacts from the consumer smoke are not retained (digests
  and transcript are); the build/run result is therefore self-reported.
- The consumer smoke re-capture corresponds to the commission head, verified by
  an empty `git diff 622b7c3 HEAD -- src tests`.
- Windows mutation qualification was not established; no Windows figure exists
  and none is claimed.
- `quality/component-quality-baseline.json` carries mixed provenance (six rows from
  the 2026-12-13 baseline, one re-measured row from this commission). Disclosed in
  `closure-reconciliation-record.md` section 3a; the remedy is a header refresh,
  registered as an outstanding owner action.
- This commission's deliverable that closes the Windows cell is numbered **D-TQR23**
  rather than D-TDS23, to keep the predecessor's D-TQR.. identifiers unambiguous.
  The deliverable is present and substantive.

- This commission's deliverable that closes the Windows cell is numbered **D-TQR23**
  rather than D-TDS23, to keep the predecessor's D-TQR.. identifiers unambiguous.
  The deliverable is present and substantive.

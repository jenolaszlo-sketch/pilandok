# D-PA22 — Evidence index

Generated from the working tree at closure. SHA256 is lowercase hexadecimal via `Get-FileHash`.

## Architecture documents

| File | Bytes | SHA256 |
| --- | ---: | --- |
| `architecture/D-PA01-charter.md` | 2383 | 8015147543B80579E170D0E09F857D73559A69043649646BBC77E94E7E9BC79D |
| `architecture/D-PA02-evidence-ledger.md` | 4622 | F1CEE4E6529947EBFD57BA557444944486AD569B4C6DD6ADBE6DCC2FE1C07818 |
| `architecture/D-PA03-component-inventory.md` | 3302 | B5405503FF59A9976A443F022F25B276401723733CD5004BA0090CD5579FC1F8 |
| `architecture/D-PA04-dependency-graph.md` | 2427 | 3657C0D54D7708CCA26452812D8BF4D212A5DAEC69C6ACA0CC431AD6FC8B5F09 |
| `architecture/D-PA05-historical-reconciliation.md` | 3071 | 2F01D6EC9BAC5DEDAEFA19E731E24F551A610D9155CFBB130D44353F03FC0B00 |
| `architecture/D-PA06-execution-semantics.md` | 4163 | B2A3CB2A1E7EF0E432387DD06A12E8DB53C702E33BE22347B01807900AF16B5D |
| `architecture/D-PA07-challenged-principles.md` | 7498 | F39E9E1439E9B8A843E3BD060471BBE45F8283F8FC26A1A702429E992DD79F5C |
| `architecture/D-PA08-canonical-plan-model.md` | 5914 | 8259325D674EB7D1E112D968D5E22C48EFF5CB7891F161E7F2C2FA2ED928F962 |
| `architecture/D-PA09-integration-alternatives.md` | 2899 | AE93F075C0786B5C34CAB2E8BF5137A70AABFC41451EC0F734BD88157C94463A |
| `architecture/D-PA10-target-architecture.md` | 4607 | 463AF4E1FB95F2653AB5DF309103E6FDF1F4DFB3AC52FE0E4927A18F5C1B2F31 |
| `architecture/D-PA11-lifecycle-state-machine.md` | 6474 | EABB8FCFD951503F551F8EAC060539739CD65B7F2BE8467A4DEEDDC95C0FD190 |
| `architecture/D-PA12-qh02-skip-recovery.md` | 4993 | 17278D82DF49FB1A9B42A1C7BDA573F7D1F4BA7EC54DB756CF082CC235D363C0 |
| `architecture/D-PA13-qh02-experiments.md` | 4067 | 7441AA9B24FD333006DC3C1F18FBDF4550193814EA05BD70D00E9764D5A71F81 |
| `architecture/D-PA14-qh07-qh08-assessment.md` | 3642 | 7565441DCF1D0125E7E247B220C4793A86C1EE9EB0CBF520881A384D837BCA18 |
| `architecture/D-PA15-mamag-strategy.md` | 2592 | B64357C7D32A3A40E666046C2A28756C9D77C014F8B38297BD620CC435839B3E |
| `architecture/D-PA16-package-api-convergence.md` | 3232 | 143AC82C15AF7E708D1AC53D53C6C78E8E2557BDDFE8F7EF8E1F16C66BEE3F11 |
| `architecture/D-PA17-feasibility-slice.md` | 4176 | 7D22B9A272501ACB306FCA4644C9549F8B07942EEC11A8CE9F28A7C4366A6A4E |
| `architecture/D-PA18-adversarial-register.md` | 4517 | 82D932B083AF50875B116BD3753DF9C7444E1DA3AA821A5FC7CA1905FECE1539 |
| `architecture/D-PA19-roadmap.md` | 2852 | A36681B63B57432046DAFEE65FC9C78271CD3AEDAF05251D33D802EB6BC332FE |
| `architecture/D-PA20-regression-compatibility.md` | 3990 | A57A174A29129659E7A45D4AB916D7C2B92025E627D4545F3862437558DA379C |
| `architecture/D-PA21-limitations.md` | 2623 | 06FB1A015096D1018CD1526809927FEAFE65FABC0CA038158F1C80A8BD27BFB9 |
| `architecture/D-PA23-decision-log.md` | 2997 | 5322D7CDA28BB46F9E212D4D94F365956140AEED4710081844010096C64E7F79 |
| `architecture/D-PA24-closure-receipt.md` | 2696 | A37AE203C9EBE74922D43348289CD954F7FBD940290E39F32F6B89F6BF318099 |

## Generated experiment evidence

| File | Bytes | SHA256 |
| --- | ---: | --- |
| `experiments\architecture-01\evidence\latest\report.md` | 24765 | DF8F805CB38F9E3E180309A34CEE012604B9AAE09BC81E1BC2906F6D30623A97 |
| `experiments\architecture-01\evidence\latest\results.json` | 27405 | B280CD804C0E178285EA8FDCD48AA3E6BA390DB94D6C3EC9B4C6D9E870076899 |
| `experiments\qh02\Pilandok.Architecture.Qh02\bin\Release\net10.0\qh02-experiment-results.json` | 4601 | 012A1907CFB1B43B3E3F1D077BCE778F129085D0E623D7E0D83B7BBC5E907556 |

## Source anchors

- `src/Penghou.Qingniao/DelegationLifecycle.cs` — lifecycle and transition rules
- `src/Penghou.Qingniao/InMemoryDelegationCoordinator.cs` — admission, authorization, recovery
- `src/Penghou.Qingniao.Codex/WorkspacePathResolution.cs` — containment walk and TOCTOU model
- `src/Penghou.Qingniao.Codex/CodexExecOptions.cs` — stored resolved paths and launch re-validation
- `components/guihua/src/Penghou.Guihua/PlanningStageValidator.cs` — plan admission
- `components/guihua/src/Penghou.Guihua/PlanningLoop.cs` — loop orchestration
- `docs/decisions/0018-qh07-upstream-durability-audit.md` — capability matrix
- `docs/qh08-durable-host-handoff.md` — host mapping and crash matrix

## Reproduction

```powershell
$env:TEMP='D:\temp\pilandok-arch01\temp'; $env:TMP=$env:TEMP
dotnet build Pilandok.slnx -c Release
dotnet test Pilandok.slnx -c Release --no-build
dotnet pack Pilandok.slnx -c Release -o <disposable-output>

cd experiments\architecture-01\Pilandok.Architecture.Feasibility
dotnet run -c Release

cd ..\..\qh02\Pilandok.Architecture.Qh02
dotnet run -c Release -- D:\temp\pilandok-arch01\qh02-experiment
```

## Integrity note

Hashes cover the documents and the top-level generated results. Per-scenario
stores and journals are committed as produced; they are evidence, not fixtures.
The canonical solution does not reference either experiment project.

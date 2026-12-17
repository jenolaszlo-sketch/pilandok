# D-CDC10 â€” Windows Mutation Qualification Report

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

## 1. Campaign dispatched

| Property | Value |
|----------|-------|
| Run | **50097967154** (`mutation-ci.yml`, mode `security-codex`, os `windows-latest`) |
| Commit | `7e10a6b6da2fc832aa3a30932461a64679b8a1c8` |
| Ordinary-test gate | **success** â€” 280 tests on `windows-latest`, both TFMs |
| Mutation campaign | **in progress** at document time |
| Reconciliation / baseline gate | not reached |

No duplicate dispatch was made (the process error recorded by the predecessor
was avoided by checking for live runs before dispatch).

## 2. Infrastructure qualification status

**Established so far:** the qualified Penghou harness and `dotnet-stryker 5.2.0`
toolchain **do** execute the registered Windows mutation campaign â€” the run
progressed past the ordinary-test gate and into the mutation phase, which the
predecessor's earlier Windows cells did not achieve.

**Not yet established:** whether the campaign **completes** within the runner
budget and reconciles. The predecessor's experience is that a full seven-component
Windows campaign exceeds the runner's time budget; a single-component campaign
may not.

## 3. Outcome

Recorded on completion in D-CDC11 (cross-platform reconciliation). Until then
this document records the Windows mutation outcome as **PENDING** and no figure
is asserted.

## 4. What Windows qualification would establish

Under owner decision A-2 (D-CDC09), 14 survivors on `WindowsRequired` literals
are unreachable on Linux. A Windows campaign would measure whether legitimate
behavioural witnesses can kill them â€” the predecessor already proved by rehearsal
that the equivalent mutation on the array the platform reads **is** detected by
three existing witnesses.

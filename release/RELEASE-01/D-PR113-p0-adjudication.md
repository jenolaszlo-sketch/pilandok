# D-PR113 — P0 security mutant adjudication (independent re-verification)

Method: re-queried the post-remediation per-mutant registers
(`logs/mutation-registers/`, `integration/.../mutants-post-*.csv`) at the exact guard
locations; did not rely on the reported count.

| Guard (deny/refuse path) | Location | Post-remediation status |
| --- | --- | --- |
| Attachment part-count + version prefix | `HufuExecutionAttachment.cs:98` | all 4 mutants **Killed** (MW-F7) |
| Attachment delegation/generation binding | `:105–106` | **Killed** |
| Control-character binding rejection | `:164` | all variants **Killed** (MW-F7) |
| Null/invalid start context | `HufuProviderStartAuthorizer.cs:52` | **Killed** (MW-F7) |
| Workspace ordinal mismatch deny | `:76` | **Killed** |
| Pre-launch executable re-verify / shadowing refuse | `ExecutableAdmission.cs:169–173` | **Killed** |
| Workspace admission identity/ancestor checks | `WorkspaceAdmission.cs:95, 244` | Killed / context-branch survivor (non-guard) |
| Unix permission refusal (world-writable non-sticky) | `WorkspaceAdmission.cs:250–252` | Survived = **EQ-PLAT** (not executable on Windows runner; Linux CI covers) |
| Env entry validation (malformed key / NUL) | `CodexEnvironmentPolicy.cs:58,65` + `CodexExecOptions.cs:214,221` | primary variants **Killed** (MW-F2); one residual logical-variant each classified EQ (all documented malformed classes rejected) |

**Adjudicated P0 security survivor count: 0** — confirmed independently. Surviving
mutants in security files are EQ-PLAT / EQ-CASE / EQ-FILTER / EQ-TEXT / EQ-STMT classes
with per-mutant rationale in the registers (D-PI122 classes); none is a plausible
critical security defect. The 44 timeouts (D-PR112) are all in non-guard hot paths
(pump/IO, artifact catalog); where a security invariant is involved, the invariant's
guard mutants are killed and W1–W8 provide semantic detection.

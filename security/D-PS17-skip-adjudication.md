# D-PS17 — Historical skip adjudication (Phase G)

Six skip sites existed at the architecture baseline. Dispositions:

| Site (test) | Before | Adjudication | After |
| --- | --- | --- | --- |
| `CodexWorkspaceTests.Real_escaping_symlink_rejected_or_skipped` | unconditional skip on link-creation failure | **corrected**: real test using junction (Windows) / symlink (Linux); skips only if the host cannot create links at all, with the reason reported | runs (passes on Windows + WSL Ubuntu) |
| `CodexWorkspaceTests.Validate_before_launch_refuses_swapped_link` | architectural skip ("needs original-path storage") | **restored**: now satisfiable by the remediation; asserts `UnauthorizedAccessException` after retarget | runs, passes |
| `CodexWorkspaceTests.Case_variant_sibling_follows_platform_identity` | platform-branched expectations | kept, now backed by identity-bound admission | runs, passes |
| `CodexWorkspaceTests.Rejects_escaping_intermediate_junction` | Windows-only skip | **replaced** with cross-platform link test | runs, passes |
| `CodexWorkspaceTests.Accepts_contained_intermediate_junction` | Windows-only skip | **replaced** with cross-platform link test, now also asserts `IsWorkspaceIdentityBound` | runs, passes |
| `CodexExecAdapterTests.StartAsync_refuses_workspace_that_escaped_after_admission` | architectural skip stub | **restored**: real `StartAsync` refusal test (`codex.workspace-refused`, 0 spawns, no capture) | runs, passes |

Result: **no unconditional architectural skip remains** in the Codex suite
(0 skipped of 93 per TFM on both platforms). The only remaining skip
condition is environmental (host cannot create directory links at all), is
reported with the exception type, and the containment logic is covered by
the fake-FS unit tests in that case. No historical security test was removed.

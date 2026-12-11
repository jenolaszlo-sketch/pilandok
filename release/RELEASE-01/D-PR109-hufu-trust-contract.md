# D-PR109 — Definitive Hufu integrity and trust contract

Evidence: D-PS14 F7, SECURITY-02 F7 tests (incl. `Attachment_value_is_not_a_mac_…`),
W8 witness (v1 acceptance detected), D-PI121/D-PI122 survivor adjudication, and direct
inspection of `HufuExecutionAttachment.cs` / `HufuProviderStartAuthorizer.cs` at
`6628216`.

## What the `hufu-context-v2` attachment actually provides

| Property | Provided? | Mechanism |
| --- | --- | --- |
| Structural validation | yes | 8-part dotted format, version prefix, base64 fields, control-char rejection, empty-value rejection |
| Accidental corruption detection | yes (format-level only) | structural checks; no cryptographic checksum |
| Payload consistency | yes | delegation+generation binding compared ordinally in `Decode`/`TryResolve` |
| Workspace-context comparison | yes | authorizer compares announced workspace to host-resolved binding ordinally before authority contact |
| Execution-context comparison | yes | same binding in attachment resolution |
| Authenticated origin | **NO** | no host-owned key at the boundary |
| Tamper resistance | **NO** | proven executable: `Attachment_value_is_not_a_mac_so_consumers_must_revalidate_the_context` — a party that can author the value for the correct delegation can fabricate context fields |
| Replay handling | binding-scoped only | redelivery for the same delegation+generation resolves (consistent with at-least-once); cross-delegation/cross-generation replay refused; no nonce/epoch |

## Release determination

- The initial preview supports an **explicitly trusted attachment lifecycle**
  (trusted-host producer and consumer, host-owned context source, persistence and
  transport inside the trusted host boundary). This is legitimate and is the
  architecture actually implemented and tested.
- An **untrusted attachment profile** (attachments crossing a trust boundary) is
  **unsupported** until keyed authentication (R5) is implemented and qualified.
  No documentation may describe the unkeyed attachment as authenticated integrity.
- Not release-blocking for the preview: the qualified profile S1 keeps attachment
  production/consumption inside the trusted host. Recorded as deferred capability
  (D-PR142), not a cosmetic MAC.

Legacy handling: v1 values are refused, never upgraded (W8-detected); foreign kind,
malformed value, missing attachment all fail closed.

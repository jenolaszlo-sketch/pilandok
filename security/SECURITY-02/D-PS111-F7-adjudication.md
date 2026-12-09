# D-PS111 — F7 adjudication: is a MAC required at the attachment boundary?

## Question

The SECURITY-01 register recorded that `HufuExecutionAttachment` was an
unauthenticated encoding: any correctly shaped value resolved, with no binding
to the delegation or generation it was issued for. The commission asked for a
full architectural adjudication before implementing, explicitly warning against
a predetermined HMAC.

## Alternatives considered

| Option | Content | Why not chosen |
| --- | --- | --- |
| A. HMAC with a library-internal key | Hufu/Qingniao holds a key and signs the value | No host owns that key. A key compiled into or generated inside the library is present in every process that can call `Encode`, so any party who can fabricate a value can also sign one. It would look like authentication while providing none — security theater, and an unowned key lifecycle. |
| B. MAC with a host-supplied key | Host injects a key, Hufu verifies | Correct in principle, but requires key ownership, rotation, domain separation, persistence, and a decision about which host component holds it. None exists at this boundary today; inventing one in this commission would exceed its scope and create an unowned secret. Recorded as the prerequisite for a future keyed design. |
| C. Bind to delegation + generation, refuse foreign/stale/legacy values | The transport record names what it was issued for; the consumer must supply the expected binding from host-owned durable state | Chosen. It does not claim authenticity, but it removes the "any correctly shaped value resolves" defect and makes the consumer's obligation explicit and testable. |
| D. Drop the attachment and carry context another way | Replace the field entirely | Larger public-contract change with no security gain over C; the attachment is still a useful, now-bound, transport record. |
| E. Encrypt the value | Confidentiality via encryption | Confidentiality is not the missing property; encryption without authentication is no better and still needs a key. |

## Why C is the smallest defensible mechanism

- No key exists at the attachment boundary, and none can be created here
  without inventing host ownership. A MAC without an owned key is not a MAC.
- The actual defect is binding: a value issued for delegation A/generation 1
  resolved for delegation B/generation 2. C requires the caller to supply the
  expected delegation and generation from host-owned durable state and refuses
  anything else.
- The workspace defect is separate: the authorizer previously compared nothing
  and let authority decide a different workspace than the one announced. C's
  companion change compares the announced workspace to the host-resolved
  binding before any authority contact.
- C's residual — a party able to author a value for the correct binding can
  still fabricate context fields — is recorded as an executable test rather
  than a footnote, so no consumer can infer authenticity from a successful
  resolution.

## Decision

Implement option C, and document explicitly that the value is **not** a bearer
credential and **not** a MAC. A keyed design (option B) is a prerequisite for a
future commission, not a deliverable of this one.

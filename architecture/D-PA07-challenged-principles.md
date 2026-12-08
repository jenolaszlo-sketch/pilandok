# D-PA07 — The fourteen principles, challenged

Each principle is stated, then attacked. `Disposition` is `accept`,
`accept with amendment`, or `reject`.

---

## P1 — Planning and execution are separate concerns

- **Motivation:** plans are model-proposed and untrusted; execution is policy-bound.
- **Evidence:** Guihua and Qingniao have no reference in either direction.
- **Counterexample:** a plan that encodes a shell command forces the planner to
  understand execution policy, collapsing the boundary.
- **Trade-off:** a translation layer exists and must be versioned.
- **Consequence:** the bridge is a host component, not a library inside either half.
- **Disposition:** accept.

## P2 — A plan is an immutable, content-addressed revision

- **Motivation:** approvals and audits must bind to exact content.
- **Evidence:** catalogue and artifact hashes already exist (`CanonicalJsonContentHash` v2).
- **Counterexample:** mutating a plan after approval while keeping its id.
- **Trade-off:** any edit invalidates prior approvals, by design.
- **Consequence:** S19 rejects a tampered plan in the executable slice.
- **Disposition:** accept.

## P3 — Models propose; deterministic validation admits

- **Motivation:** a model must never be the admission authority.
- **Evidence:** `PlanningStageValidator` owns kind flow, acyclicity, revisions.
- **Counterexample:** a model emitting a cycle or an undeclared input kind.
- **Trade-off:** valid but unusual plans need a definition update.
- **Consequence:** S02/S03 reject inadmissible plans before durable state exists.
- **Disposition:** accept.

## P4 — Execution is a durable state machine, not a function call

- **Motivation:** external work outlives the caller.
- **Evidence:** Qingniao models nine states; Zhinu models run/step transitions.
- **Counterexample:** a coordinator that treats "started" as "finished".
- **Trade-off:** more states and explicit recovery paths.
- **Consequence:** S13a-c distinguish three crash windows.
- **Disposition:** accept with amendment — "durable" requires a durable substrate;
  the kernel alone is not durable.

## P5 — Every external effect has an identity and a handle

- **Motivation:** without identity, recovery cannot ask "did it happen?".
- **Evidence:** `WorkflowRunExecutionReference`, `ProviderExecutionAttemptReference`,
  Codex thread handle, Zhinu external-operation handles.
- **Counterexample:** fire-and-forget spawn with no attempt id.
- **Trade-off:** handles must be persisted before observation.
- **Consequence:** the slice records `AttemptId` and `RuntimeHandle` before observing.
- **Disposition:** accept.

## P6 — Authorization is evaluated at the point of use, never cached into a token

- **Motivation:** authority narrows over time.
- **Evidence:** `HufuProviderStartAuthorizer` is fresh per attempt; "Allowed
  evidence is not a completed effect".
- **Counterexample:** treating an approval record as a bearer capability.
- **Trade-off:** every dispatch pays an authorization call.
- **Consequence:** S04/S05 fail closed; S07/S08 reject stale or untrusted approvals.
- **Disposition:** accept.

## P7 — Approval binds identity, revision, work item, attempt, grantor, expiry

- **Motivation:** an approval for one thing must not authorize another.
- **Evidence:** the slice's `ApprovalRecord` and binding checks.
- **Counterexample:** a global "approved" flag or an approval reused across revisions.
- **Trade-off:** six-field binding is verbose.
- **Consequence:** S06 succeeds only with a fully bound approval; S07/S08 refuse.
- **Disposition:** accept.

## P8 — Absence of authorization is denial

- **Motivation:** fail-open is how agent platforms leak.
- **Evidence:** `FailClosedProviderStartAuthorizer` returns `Unavailable`;
  the coordinator publishes `AuthorityDenied` on anything but `Permitted`.
- **Counterexample:** a null authorizer treated as "allowed".
- **Trade-off:** an unwired host cannot start providers.
- **Consequence:** S05 proves unavailability is denial.
- **Disposition:** accept.

## P9 — No exactly-once claim for external effects

- **Motivation:** the platform does not control the external system.
- **Evidence:** Zhinu's own semantics say "no silent exactly-once external effects".
- **Counterexample:** re-dispatching after a crash because the coordinator marker
  exists but the runtime never started.
- **Trade-off:** recovery needs an external journal and a reconciliation path.
- **Consequence:** S13b refuses to re-dispatch and requires reconciliation.
- **Disposition:** accept.

## P10 — Cancellation is durable intent, not a transport signal

- **Motivation:** a dropped connection must not cancel work, and a cancel must
  not be lost.
- **Evidence:** `CancelAsync` keys by request key and reason.
- **Counterexample:** passing a `CancellationToken` as the cancel channel.
- **Trade-off:** replay and conflict rules are needed.
- **Consequence:** S15 proves idempotent replay and conflict refusal.
- **Disposition:** accept.

## P11 — Observation is evidence; a dispatch marker is not proof

- **Motivation:** the coordinator's own write cannot witness the external world.
- **Evidence:** X-series and S13a-c.
- **Counterexample:** `SideEffectMayHaveOccurred = false` used as proof of no effect.
- **Trade-off:** every recovery needs a runtime query.
- **Consequence:** recovery reads the runtime journal, never the marker alone.
- **Disposition:** accept.

## P12 — Components communicate through contracts, never shared storage

- **Motivation:** shared tables make components undeployable independently.
- **Evidence:** Abstractions package is a leaf; Guihua has no execution types.
- **Counterexample:** the host reading Qingniao's in-memory store directly.
- **Trade-off:** more interfaces and mapping code.
- **Consequence:** the slice's store and adapters are behind interfaces.
- **Disposition:** accept.

## P13 — Durability is provided by a substrate, not by the kernel

- **Motivation:** exactly the Qingniao gap.
- **Evidence:** `DelegationRuntime.cs:11-19` defers restart recovery to Zhinu.
- **Counterexample:** claiming "durable" because a file was written once.
- **Trade-off:** the host must run a substrate.
- **Consequence:** QH-08's entry gate is now satisfiable (D-PA14).
- **Disposition:** accept.

## P14 — Security is enforced at the OS/tool boundary; path checks are TOCTOU-limited

- **Motivation:** a path string is not a directory object.
- **Evidence:** `WorkspacePathResolution.cs:110-123`; X5/X6.
- **Counterexample:** treating "resolved at admission" as "same directory at spawn".
- **Trade-off:** object-identity pinning and handle-relative spawn are required for
  a strong claim.
- **Consequence:** D-PA13 downgrades QH-02 from "LOW, done" to "MEDIUM residual".
- **Disposition:** accept with amendment — explicitly state the residual instead of
  implying it is closed.

---

## Principles rejected or narrowed

| Candidate principle | Why rejected/narrowed |
| --- | --- |
| "Approval is a global precondition for execution" | false in code; approval is checkpoint-scoped resume |
| "Supervision actions are supported" | only `Approve` is implemented |
| "The in-memory runtime is durable" | explicitly not; Zhinu required |
| "Path validation is a sandbox" | TOCTOU-limited; not an OS boundary |
| "Exactly-once external effects" | no component can guarantee it |
| "A single merged package is simpler" | would create a cycle and destroy isolation |

# D-CDC06 — Behavioural Contract Matrix

Commission: **PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01**

Inherited inventory from `release/PILANDOK-CODEX-BEHAVIOURAL-QUALITY-01/behavioural-contract-matrix.json`
(18 contracts, C-01–C-18) and re-stated with **this** commission's changes only.

## 1. Status at this commission's admission

| ID | Source | Contract | Status at admission | Change this commission |
|----|--------|----------|---------------------|------------------------|
| C-01 | `CodexExecOptions` / adapter ctor | Constructor validation | covered | unchanged |
| C-02 | `WorkspacePathResolution` | Workspace containment | partial | unchanged |
| C-03 | `ExecutableAdmission` | Executable admission | partial | unchanged |
| C-04 | `CodexProcess` | Child lifecycle / kill | covered | unchanged |
| C-05 | `CodexExecAdapter` | Output bounds | partial | **partially tightened by batch 2** |
| C-06 | `CodexExecAdapter` | Pump failure kills child | covered | unchanged |
| C-07 | `CodexExecAdapter` | Failure classification | covered | unchanged |
| C-08 | `ExternalOperationFailure` | Retryability classification | remediated-batch1 (predecessor) | unchanged |
| C-09 | `CodexExecAdapter` | Terminal receipt identity | partial | unchanged |
| C-10 | `CodexExecAdapter` | Exit-without-structured-error | partial | unchanged |
| C-11 | `CodexExecAdapter` | Cancellation key binding | covered | unchanged |
| C-12 | `CodexExecAdapter` | Cancellation kills child | partial | unchanged |
| C-13 | `CodexExecAdapter` | Slot publication | partial | unchanged |
| C-14 | `CodexExecAdapter` | **Thread identity** (the JSONL decode path that produces it) | partial | **partially tightened by batch 2** |
| C-15 | `CodexEnvironmentPolicy` | Required-variable inheritance | deficient-platform-split | unchanged — **blocked on owner decision A-2** |
| C-16 | `CodexEnvironmentPolicy` | Credential exclusion | covered | unchanged |
| C-17 | `CodexEnvironmentPolicy` | Addition validation | covered | unchanged |
| C-18 | `CodexEnvironmentPolicy` | Platform name matching | partial | unchanged |

## 2. What batch 2 actually pinned

Batch 2's four witnesses (`TqRCdcCounterWitnessTests`, commit `63111d0`) pin the
**malformed-stdout-line classification** of the adapter's JSONL decode loop:

1. a line that is not well-formed JSONL fails the operation closed with
   `codex.protocol-malformed`, Kind `Remote`, `Retryable == false`;
2. the offending line remains visible in the frozen `Summary` (transcript tail),
   so the failure is attributable;
3. first failure wins the terminal outcome even when a later well-formed
   `turn.completed` was seen;
4. a *valid* JSON line of an unrecognised event type is counted
   (`UnknownEvents == 1`) and does **not** fail the run.

Before batch 2 the classification of a malformed line was **unpinned**:
Phase D rehearsal proved that silencing that branch left the entire suite green.

## 3. Contract-attribution note (labelling correction)

An earlier draft of D-CDC13 labelled C-14 as "protocol decoding". The
predecessor's contract matrix defines **C-14 as "Thread identity"** whose source
is the same adapter JSONL decode path. The correction is recorded here and in
the D-CDC13 erratum; the *substance* of the batch-2 attribution (the adapter
decode loop, C-05/C-14) is unchanged.

## 4. Remaining deficient contracts

| ID | Status | Blocking item |
|----|--------|---------------|
| C-15 | deficient-platform-split | owner decision **A-2** and Windows mutation qualification (D-CDC10) |
| C-02, C-03, C-09, C-10, C-12, C-13, C-18 | partial | survivor clusters K-7, K-8, K-9, K-10 (planned batches 3–6) |
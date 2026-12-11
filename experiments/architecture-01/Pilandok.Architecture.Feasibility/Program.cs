using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pilandok.Planning;
using Pilandok.Execution;

namespace Pilandok.Architecture.Feasibility;

/// <summary>
/// Executable feasibility slice for PILANDOK-ARCHITECTURE-01. Every scenario
/// records its objective, hypothesis, inputs, expected result, observed result,
/// individual assertions and retained evidence before the process exits.
/// </summary>
internal static class Program
{
    private static readonly JsonSerializerOptions ReportJson = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private static readonly List<ScenarioReport> Reports = [];
    private static string _root = string.Empty;

    public static async Task<int> Main(string[] args)
    {
        _root = Path.GetFullPath(
            args.Length > 0
                ? args[0]
                : Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "evidence", "latest"));

        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }

        Directory.CreateDirectory(_root);

        await RunAsync(
            "S01",
            "Happy path",
            "Prove that a Guihua-admitted plan can be translated into work items, dispatched through a runtime adapter, observed and recorded as completed with durable evidence.",
            "A three-stage acyclic plan with one capable adapter reaches Completed with three completed work items and exactly three adapter starts.",
            ["plan: analysis/intake -> code/core -> evidence/verify", "capability: stage.deterministic", "idempotencyKey: key-happy"],
            "Status Completed; three completed work items; adapter StartCalls = 3; durable record reloads as Completed.",
            HappyPathAsync).ConfigureAwait(false);

        await RunAsync(
            "S02",
            "Structural rejection: cyclic plan",
            "Prove that an inadmissible plan never creates durable execution state and never reaches a runtime adapter.",
            "Guihua's own validator rejects the dependency cycle, so the coordinator returns Rejected with no execution record and zero adapter starts.",
            ["plan: analysis/intake depends on evidence/verify (cycle)", "capability: stage.deterministic"],
            "Status Rejected; no execution record; adapter StartCalls = 0; diagnostics name the cycle.",
            CyclicPlanAsync).ConfigureAwait(false);

        await RunAsync(
            "S03",
            "Capability rejection",
            "Prove that a plan requiring a capability no adapter advertises is rejected before any durable execution state exists.",
            "Admission compares the plan's capability profile against the coordinator's advertised capabilities and rejects the mismatch.",
            ["plan capability: stage.unavailable", "advertised capability: stage.deterministic"],
            "Status Rejected; diagnostics name the unsupported capability; no execution record.",
            UnsupportedCapabilityAsync).ConfigureAwait(false);

        await RunAsync(
            "S04",
            "Authorization denied",
            "Prove that an explicit authorization denial fails closed: terminal failure, recorded evidence, and no provider start.",
            "A Denied outcome drives the work item to AuthorityDenied and the execution to Failed without invoking the adapter.",
            ["authorization provider: Denied", "policy reason: workspace is not trusted"],
            "Status Failed; work item AuthorityDenied; authorization evidence recorded; adapter StartCalls = 0.",
            AuthorizationDeniedAsync).ConfigureAwait(false);

        await RunAsync(
            "S05",
            "Authorization unavailable",
            "Prove that an unavailable authorization decision is treated as denial, not as permission.",
            "An Unavailable outcome produces the same fail-closed path as Denied, because absence of a decision is never consent.",
            ["authorization provider: Unavailable"],
            "Status Failed; work item AuthorityDenied; adapter StartCalls = 0.",
            AuthorizationUnavailableAsync).ConfigureAwait(false);

        await RunAsync(
            "S06",
            "Approval gate",
            "Prove that a required approval halts execution before dispatch and that a correctly bound approval releases it.",
            "The execution stops at AwaitingApproval with zero starts; an approval bound to execution identity, plan revision, work item and attempt moves it back to Ready and completes.",
            ["approval authority: Required for analysis/intake", "grantor scope: approver.human", "expiry: +30 minutes"],
            "PendingApproval with zero starts; after submission, Completed with three starts and a recorded approval.",
            ApprovalGateAsync).ConfigureAwait(false);

        await RunAsync(
            "S07",
            "Negative control: stale-revision approval",
            "Prove that an approval issued for a different plan revision cannot authorize the current execution.",
            "The binding check on plan revision throws ApprovalBindingException and leaves the execution awaiting approval with zero starts.",
            ["approval bound to revision: sha256:plan/v1:stale", "execution revision: the current canonical revision"],
            "ApprovalBindingException; execution remains AwaitingApproval; adapter StartCalls = 0.",
            StaleApprovalAsync).ConfigureAwait(false);

        await RunAsync(
            "S08",
            "Negative control: untrusted approval grantor",
            "Prove that approval authority is scoped: a structurally valid approval from an untrusted grantor is refused.",
            "A grantor scope outside the trusted approval set throws ApprovalBindingException even when identity, revision, attempt and decision are correct.",
            ["grantor scope: approver.attacker", "trusted scopes: approver.human"],
            "ApprovalBindingException; no state change; zero starts.",
            UntrustedGrantorAsync).ConfigureAwait(false);

        await RunAsync(
            "S09",
            "Idempotent submission and revision conflict",
            "Prove that idempotency keys identify one execution and that reusing a key for a different plan revision is refused.",
            "The same key and plan return the same execution identity; a different plan revision under the same key is rejected without extra dispatch.",
            ["key: key-idem", "plan A: original rationale", "plan B: different rationale, different revision"],
            "Same execution id for the replay; Rejected for the conflicting revision; exactly three starts in total.",
            IdempotencyAsync).ConfigureAwait(false);

        await RunAsync(
            "S10",
            "Concurrent submission",
            "Prove that two simultaneous submissions of the same work do not create duplicate executions or duplicate external attempts.",
            "Optimistic concurrency on the durable store admits exactly one execution and exactly one start per work item, even under contention.",
            ["two concurrent ExecuteAsync calls", "same idempotency key", "same store instance"],
            "One execution record; both callers see one execution identity; three adapter starts; final state Completed.",
            ConcurrencyAsync).ConfigureAwait(false);

        await RunAsync(
            "S11",
            "Runtime failure mid-plan",
            "Prove that a deterministic runtime failure terminates the plan, preserves completed work, and does not re-dispatch finished items.",
            "Failure on the second work item yields Failed with the first item completed, the second failed, the third untouched, and exactly two starts.",
            ["adapter behaviour: code/core => Failed"],
            "Status Failed; work items [Completed, Failed, Queued]; adapter StartCalls = 2; terminal reason recorded.",
            RuntimeFailureAsync).ConfigureAwait(false);

        await RunAsync(
            "S12",
            "Indeterminate outcome and reconciliation",
            "Prove that an indeterminate external outcome is not treated as failure or success, and that only an authoritative external observation can resolve it.",
            "The execution enters Indeterminate with the work item needing supervision; reconciliation with an authoritative outcome resumes and completes the plan.",
            ["adapter behaviour: code/core => Indeterminate", "reconciliation observation: Succeeded"],
            "Indeterminate after the first pass; Completed after reconciliation and resumption; three starts in total.",
            IndeterminateAsync).ConfigureAwait(false);

        await RunAsync(
            "S13a",
            "Crash window A: dispatch marker without runtime evidence",
            "Prove that a durable dispatch marker alone never justifies repeating an effect, and that replay is allowed only when the runtime journal proves the attempt never started.",
            "Recovery queries the runtime journal, finds NotStarted, resets the item to Queued, and safely re-dispatches it.",
            ["injected crash: during StartAsync, before the runtime journal entry", "idempotencyKey: key-crash-a"],
            "Interrupted execution is Running with an empty journal; recovery returns Ready with a no-effect note; resumption completes with three starts.",
            CrashBeforeStartAsync).ConfigureAwait(false);

        await RunAsync(
            "S13b",
            "Crash window B: runtime journal entry without observation",
            "Prove that when the runtime may have started the effect, recovery refuses to guess and requires reconciliation instead of re-dispatch.",
            "Recovery observes an InProgress journal entry, enters RecoveryRequired, and dispatches nothing; reconciliation with authoritative success resolves it.",
            ["injected crash: after the runtime journal entry, before observation", "reconciliation observation: Succeeded"],
            "RecoveryRequired with zero recovery starts; reconciliation marks the attempt completed; only the two remaining items are dispatched.",
            CrashAfterStartAsync).ConfigureAwait(false);

        await RunAsync(
            "S13c",
            "Crash window C: runtime proof of completion",
            "Prove that runtime evidence of completion is adopted, and that recovery does not repeat an effect the runtime already recorded as successful.",
            "Recovery sees Succeeded in the runtime journal, marks the crashed work item completed without dispatching it, and only runs the remaining items.",
            ["injected crash after start", "runtime journal seeded: Succeeded"],
            "First work item completed by reconciliation; exactly two further starts; final state Completed.",
            CrashWithCompletionProofAsync).ConfigureAwait(false);

        await RunAsync(
            "S14",
            "Duplicate and late observations",
            "Prove that observation ingestion is idempotent for duplicates and that a late observation can never reopen a terminal execution.",
            "An identical observation is ignored without appending evidence; a conflicting late observation is retained as refused evidence and the terminal state is unchanged.",
            ["duplicate: same attempt, same outcome, same summary", "late: different outcome after completion"],
            "Duplicate adds no evidence; late observation is marked refused; state remains Completed.",
            ObservationIngestionAsync).ConfigureAwait(false);

        await RunAsync(
            "S15",
            "Cancellation semantics",
            "Prove that cancellation is a durable terminal intent with idempotent replay and conflict detection, and that cancelling before dispatch causes no side effects.",
            "The first cancellation key terminates the execution; the same key and reason replay idempotently; a different reason is refused; zero starts occur.",
            ["execution awaiting approval", "cancelKey: cancel-1", "conflicting request: same key, different reason"],
            "Cancelled; replay reports idempotent; conflicting request throws InvalidOperationException; adapter StartCalls = 0.",
            CancellationAsync).ConfigureAwait(false);

        await RunAsync(
            "S16",
            "Two adapters and capability routing",
            "Prove that the coordinator is adapter-independent: two different adapter implementations serve two distinct capabilities without cross-talk.",
            "Each plan dispatches only through the adapter advertising its capability, and each adapter starts exactly its own three work items.",
            ["adapter A: file-backed, stage.deterministic", "adapter B: in-memory, stage.alternate", "two plans, two idempotency keys"],
            "Both plans complete; adapter A StartCalls = 3; adapter B StartCalls = 3; two capabilities advertised.",
            TwoAdaptersAsync).ConfigureAwait(false);

        await RunAsync(
            "S17",
            "Secret redaction before persistence",
            "Prove that runtime observation text is redacted before it becomes durable evidence.",
            "A summary carrying a bearer credential is persisted with the credential replaced, and no stored file contains the raw value.",
            ["adapter summary: 'runtime ok; Authorization: Bearer sk-live-SECRET-TOKEN'"],
            "Completed; every observation summary contains '<redacted>'; no stored JSON file contains the raw token.",
            RedactionAsync).ConfigureAwait(false);

        await RunAsync(
            "S18",
            "Durability and revision fencing",
            "Prove that records survive a store restart and that stale writers cannot overwrite durable state.",
            "A new store instance reads the completed record with its revision intact; an update with an obsolete expected revision throws StoreConcurrencyException and writes nothing.",
            ["completed execution", "stale write: expectedRevision = 0", "attempted field: TerminalReason = tampered"],
            "Record reloads as Completed; stale write refused; durable TerminalReason unchanged.",
            DurabilityAsync).ConfigureAwait(false);

        await RunAsync(
            "S19",
            "Negative control: plan tampering",
            "Prove that plan revision identity is content-bound: mutating a plan after admission invalidates it.",
            "Changing the plan's rationale without recomputing the revision causes admission to reject the plan as inconsistent.",
            ["plan mutated after creation: rationale changed, revision preserved"],
            "Status Rejected; diagnostics name the revision mismatch; no execution record.",
            TamperedPlanAsync).ConfigureAwait(false);

        var failed = Reports.Where(report => !report.Passed).ToArray();
        await WriteReportsAsync(failed.Length == 0).ConfigureAwait(false);

        Console.WriteLine();
        Console.WriteLine($"Scenarios: {Reports.Count}, passed: {Reports.Count - failed.Length}, failed: {failed.Length}");
        Console.WriteLine($"Evidence: {_root}");
        foreach (var report in Reports)
        {
            Console.WriteLine($"  {(report.Passed ? "PASS" : "FAIL")}  {report.Id}  {report.Title}");
            foreach (var failure in report.Failures)
            {
                Console.WriteLine($"        {failure}");
            }
        }

        return failed.Length == 0 ? 0 : 1;
    }

    private static async Task RunAsync(
        string id,
        string title,
        string objective,
        string hypothesis,
        IReadOnlyList<string> inputs,
        string expected,
        Func<ScenarioContext, Task<string>> body)
    {
        var context = new ScenarioContext(id, Path.Combine(_root, id));
        Directory.CreateDirectory(context.Directory);

        var report = new ScenarioReport
        {
            Id = id,
            Title = title,
            Objective = objective,
            Hypothesis = hypothesis,
            Inputs = inputs,
            Expected = expected,
            EvidenceDirectory = context.Directory,
        };

        try
        {
            report.Actual = await body(context).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            report.Actual = "scenario aborted";
            report.Failures.Add(
                $"Unhandled {exception.GetType().Name}: {exception.Message}");
        }

        report.Assertions.AddRange(context.Assertions);
        report.Failures.AddRange(context.Failures);
        report.Passed = report.Failures.Count == 0;
        Reports.Add(report);

        Console.WriteLine($"{(report.Passed ? "PASS" : "FAIL")} {id} {title}");
    }

    private static async Task WriteReportsAsync(bool allPassed)
    {
        var summary = new
        {
            Commission = "PILANDOK-ARCHITECTURE-01",
            Objective = "Executable feasibility of the unified plan-execution architecture",
            GeneratedAt = DateTimeOffset.UtcNow,
            Runtime = Environment.Version.ToString(),
            OperatingSystem = Environment.OSVersion.ToString(),
            AllPassed = allPassed,
            ScenarioCount = Reports.Count,
            PassedCount = Reports.Where(report => report.Passed).Count(),
            FailedCount = Reports.Where(report => !report.Passed).Count(),
            Scenarios = Reports,
        };

        await File.WriteAllTextAsync(
            Path.Combine(_root, "results.json"),
            JsonSerializer.Serialize(summary, ReportJson)).ConfigureAwait(false);

        var markdown = new StringBuilder();
        markdown.AppendLine("# PILANDOK-ARCHITECTURE-01 â€” feasibility slice results");
        markdown.AppendLine();
        markdown.AppendLine($"- Generated: {DateTimeOffset.UtcNow:O}");
        markdown.AppendLine($"- .NET: {Environment.Version}");
        markdown.AppendLine($"- Overall: {(allPassed ? "PASS" : "FAIL")} ({Reports.Count(report => report.Passed)}/{Reports.Count})");
        markdown.AppendLine();
        markdown.AppendLine("| Id | Scenario | Result |");
        markdown.AppendLine("| --- | --- | --- |");
        foreach (var report in Reports)
        {
            markdown.AppendLine($"| {report.Id} | {report.Title} | {(report.Passed ? "PASS" : "FAIL")} |");
        }

        foreach (var report in Reports)
        {
            markdown.AppendLine();
            markdown.AppendLine($"## {report.Id} â€” {report.Title}");
            markdown.AppendLine();
            markdown.AppendLine($"**Result:** {(report.Passed ? "PASS" : "FAIL")}");
            markdown.AppendLine();
            markdown.AppendLine($"**Objective:** {report.Objective}");
            markdown.AppendLine();
            markdown.AppendLine($"**Hypothesis:** {report.Hypothesis}");
            markdown.AppendLine();
            markdown.AppendLine("**Inputs:**");
            foreach (var input in report.Inputs)
            {
                markdown.AppendLine($"- {input}");
            }

            markdown.AppendLine();
            markdown.AppendLine($"**Expected:** {report.Expected}");
            markdown.AppendLine();
            markdown.AppendLine($"**Actual:** {report.Actual}");
            markdown.AppendLine();
            markdown.AppendLine("**Assertions (negative controls included):**");
            foreach (var assertion in report.Assertions)
            {
                markdown.AppendLine($"- {assertion}");
            }

            if (report.Failures.Count > 0)
            {
                markdown.AppendLine();
                markdown.AppendLine("**Failures:**");
                foreach (var failure in report.Failures)
                {
                    markdown.AppendLine($"- {failure}");
                }
            }

            markdown.AppendLine();
            markdown.AppendLine($"**Evidence directory:** `{report.EvidenceDirectory}`");
        }

        await File.WriteAllTextAsync(
            Path.Combine(_root, "report.md"),
            markdown.ToString()).ConfigureAwait(false);
    }

    private static async Task<string> HappyPathAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-happy").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Completed, "aggregate status is Completed");
        var record = result.Record;
        context.Check(record is not null, "a durable execution record was returned");
        if (record is null)
        {
            return "no execution record";
        }

        context.Check(record.WorkItems.Count == 3, "the plan translated into three work items");
        context.Check(record.WorkItems.All(item => item.Completed), "every work item is completed");
        context.Check(
            record.WorkItems.Select(item => item.WorkItemId)
                .SequenceEqual(["analysis/intake", "code/core", "evidence/verify"], StringComparer.Ordinal),
            "work items were dispatched in dependency order");
        context.Check(adapter.StartCalls == 3, "the adapter started exactly three attempts");
        context.Check(record.Observations.Count == 3, "three observations were recorded as evidence");
        context.Check(record.Authorizations.Count == 0, "no authorization evidence exists when no provider is configured");
        context.Check(record.State == PlanExecutionState.Completed, "record state is Completed");

        var reloaded = await new FileExecutionStore(context.StorePath)
            .GetAsync(record.ExecutionId).ConfigureAwait(false);
        context.Check(reloaded?.State == PlanExecutionState.Completed, "the durable record reloads as Completed");

        return $"Completed after {adapter.StartCalls} adapter starts at revision {record.Revision}.";
    }

    private static async Task<string> CyclicPlanAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue, cyclic: true);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-cycle").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Rejected, "status is Rejected");
        context.Check(result.Record is null, "no execution record is produced for a rejected plan");
        context.Check(adapter.StartCalls == 0, "the adapter was never invoked");
        context.Check(
            result.Diagnostics.Any(diagnostic => diagnostic.Contains("cycle", StringComparison.OrdinalIgnoreCase)),
            "diagnostics name the dependency cycle");

        var stored = await context.Store().ListAsync().ConfigureAwait(false);
        context.Check(stored.Count == 0, "the durable store contains no execution");

        return $"Rejected with {result.Diagnostics.Count} diagnostic(s); store empty.";
    }

    private static async Task<string> UnsupportedCapabilityAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue, capability: PlanFixtures.UnsupportedCapability);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-capability").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Rejected, "status is Rejected");
        context.Check(
            result.Diagnostics.Any(diagnostic => diagnostic.Contains("unsupported capability", StringComparison.Ordinal)),
            "diagnostics name the unsupported capability");
        context.Check(adapter.StartCalls == 0, "no adapter was invoked");
        context.Check(
            (await context.Store().ListAsync().ConfigureAwait(false)).Count == 0,
            "no durable execution record exists");

        return "Rejected before any durable state or dispatch.";
    }

    private static async Task<string> AuthorizationDeniedAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(),
            [adapter],
            new FixedAuthorization(AuthorizationOutcomeKind.Denied, "policy: workspace is not trusted"));

        var result = await coordinator.ExecuteAsync(plan, "key-denied").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Failed, "status is Failed");
        context.Check(adapter.StartCalls == 0, "no provider start was attempted after denial");
        var record = result.Record;
        context.Check(record is not null, "the failed execution is recorded");
        if (record is null)
        {
            return "no record";
        }

        context.Check(record.State == PlanExecutionState.Failed, "record state is Failed");
        context.Check(record.Authorizations.Count == 1, "one authorization decision is recorded");
        context.Check(
            record.Authorizations[0].Outcome == AuthorizationOutcomeKind.Denied,
            "the recorded decision is Denied");
        context.Check(
            record.WorkItems[0].State == DelegationState.AuthorityDenied,
            "the work item is AuthorityDenied");
        context.Check(
            record.TerminalReason?.Contains("Denied", StringComparison.Ordinal) == true,
            "the terminal reason preserves the denial");

        return "Denied and terminal with zero starts.";
    }

    private static async Task<string> AuthorizationUnavailableAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(),
            [adapter],
            new FixedAuthorization(AuthorizationOutcomeKind.Unavailable, "authority service unreachable"));

        var result = await coordinator.ExecuteAsync(plan, "key-unavailable").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Failed, "status is Failed");
        context.Check(adapter.StartCalls == 0, "no provider start was attempted");
        context.Check(
            result.Record?.WorkItems[0].State == DelegationState.AuthorityDenied,
            "the work item is AuthorityDenied");
        context.Check(
            result.Record?.TerminalReason?.Contains("Unavailable", StringComparison.Ordinal) == true,
            "the terminal reason records unavailability");

        return "Unavailable treated as denial with zero starts.";
    }

    private static async Task<string> ApprovalGateAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(), [adapter], approval: new ScriptedApprovalAuthority());

        var first = await coordinator.ExecuteAsync(plan, "key-approval").ConfigureAwait(false);
        context.Check(first.Status == ExecutionStatusKind.PendingApproval, "execution halts at AwaitingApproval");
        context.Check(adapter.StartCalls == 0, "no dispatch happens before approval");
        var executionId = first.ExecutionId;
        context.Check(executionId is not null, "an execution identity was created");
        if (executionId is null)
        {
            return "no execution id";
        }

        var approval = new ApprovalRecord(
            "approval-001",
            executionId,
            plan.Revision,
            "analysis/intake",
            1,
            "approver.human",
            "Approved",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMinutes(30));

        var submitted = await coordinator.SubmitApprovalAsync(executionId, approval).ConfigureAwait(false);
        context.Check(
            submitted.Record?.State == PlanExecutionState.Ready,
            "approval moves the execution back to Ready");
        context.Check(submitted.Record?.Approvals.Count == 1, "the approval is recorded durably");

        var resumed = await coordinator.ResumeAsync(executionId).ConfigureAwait(false);
        context.Check(resumed.Status == ExecutionStatusKind.Completed, "execution completes after approval");
        context.Check(
            resumed.Record?.WorkItems.All(item => item.Completed) == true,
            "all work items completed");
        context.Check(adapter.StartCalls == 3, "exactly one start per work item");

        return $"Held for approval then completed with {adapter.StartCalls} starts.";
    }

    private static async Task<string> StaleApprovalAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(), [adapter], approval: new ScriptedApprovalAuthority());

        var pending = await coordinator.ExecuteAsync(plan, "key-stale").ConfigureAwait(false);
        var executionId = pending.ExecutionId;
        context.Check(executionId is not null, "pending execution exists");
        if (executionId is null)
        {
            return "no execution id";
        }

        var stale = new ApprovalRecord(
            "approval-stale",
            executionId,
            "sha256:plan/v1:stale",
            "analysis/intake",
            1,
            "approver.human",
            "Approved",
            DateTimeOffset.UtcNow,
            null);

        var refused = false;
        try
        {
            await coordinator.SubmitApprovalAsync(executionId, stale).ConfigureAwait(false);
        }
        catch (ApprovalBindingException)
        {
            refused = true;
        }

        context.Check(refused, "a stale-revision approval is refused");
        context.Check(
            (await context.Store().GetAsync(executionId).ConfigureAwait(false))?.State
            == PlanExecutionState.AwaitingApproval,
            "the refusal leaves the execution awaiting approval");
        context.Check(adapter.StartCalls == 0, "no dispatch occurred");

        return "Stale approval refused with zero starts.";
    }

    private static async Task<string> UntrustedGrantorAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(), [adapter], approval: new ScriptedApprovalAuthority());

        var pending = await coordinator.ExecuteAsync(plan, "key-untrusted").ConfigureAwait(false);
        var executionId = pending.ExecutionId;
        context.Check(executionId is not null, "pending execution exists");
        if (executionId is null)
        {
            return "no execution id";
        }

        var forged = new ApprovalRecord(
            "approval-forged",
            executionId,
            plan.Revision,
            "analysis/intake",
            1,
            "approver.attacker",
            "Approved",
            DateTimeOffset.UtcNow,
            null);

        var refused = false;
        try
        {
            await coordinator.SubmitApprovalAsync(executionId, forged).ConfigureAwait(false);
        }
        catch (ApprovalBindingException)
        {
            refused = true;
        }

        context.Check(refused, "an untrusted grantor is refused");
        context.Check(
            (await context.Store().GetAsync(executionId).ConfigureAwait(false))?.State
            == PlanExecutionState.AwaitingApproval,
            "no state change occurred");
        context.Check(adapter.StartCalls == 0, "no dispatch occurred");

        return "Untrusted grantor refused with zero starts.";
    }

    private static async Task<string> IdempotencyAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var first = await coordinator.ExecuteAsync(plan, "key-idem").ConfigureAwait(false);
        var replay = await coordinator.ExecuteAsync(plan, "key-idem").ConfigureAwait(false);

        context.Check(first.ExecutionId == replay.ExecutionId, "the replay returns the same execution identity");
        context.Check(replay.Status == ExecutionStatusKind.Completed, "the replay reports the completed state");
        context.Check(adapter.StartCalls == 3, "the replay caused no additional starts");

        var alteredStagePlan = plan.StagePlan with { Rationale = "a different objective with the same plan id" };
        var altered = PlanFixtures.CreatePlanFromStagePlan(
            plan.PlanId, alteredStagePlan, catalogue.Version, PlanFixtures.Capability);
        context.Check(altered.Revision != plan.Revision, "the altered plan has a different revision");

        var conflict = await coordinator.ExecuteAsync(altered, "key-idem").ConfigureAwait(false);
        context.Check(conflict.Status == ExecutionStatusKind.Rejected, "the conflicting revision is rejected");
        context.Check(conflict.ExecutionId == first.ExecutionId, "the conflict is reported against the original execution");
        context.Check(
            conflict.Diagnostics.Any(diagnostic =>
                diagnostic.Contains("different plan revision", StringComparison.Ordinal)),
            "diagnostics name the revision conflict");
        context.Check(adapter.StartCalls == 3, "the conflicting request caused no extra dispatch");

        return "One execution, one set of effects, conflict refused.";
    }

    private static async Task<string> ConcurrencyAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var first = coordinator.ExecuteAsync(plan, "key-concurrent");
        var second = coordinator.ExecuteAsync(plan, "key-concurrent");
        var results = await Task.WhenAll(first, second).ConfigureAwait(false);

        context.Check(
            results.Select(result => result.ExecutionId).Distinct(StringComparer.Ordinal).Count() == 1,
            "both callers observe one execution identity");
        context.Check(adapter.StartCalls == 3, "contention produced exactly one start per work item");

        var stored = await context.Store()
            .GetAsync(results[0].ExecutionId!).ConfigureAwait(false);
        context.Check(stored?.State == PlanExecutionState.Completed, "the execution completes");
        context.Check(
            (await context.Store().ListAsync().ConfigureAwait(false)).Count == 1,
            "exactly one execution record exists");

        return $"Two concurrent callers, one execution, {adapter.StartCalls} starts.";
    }

    private static async Task<string> RuntimeFailureAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath,
            "adapter-a",
            PlanFixtures.Capability,
            new Dictionary<string, ObservationOutcome>(StringComparer.Ordinal)
            {
                ["code/core"] = ObservationOutcome.Failed,
            });
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-failure").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Failed, "status is Failed");
        var record = result.Record;
        context.Check(record is not null, "the failed execution is recorded");
        if (record is null)
        {
            return "no record";
        }

        context.Check(record.WorkItems[0].Completed, "the first work item remains completed");
        context.Check(
            record.WorkItems[1].State == DelegationState.Failed,
            "the second work item is Failed");
        context.Check(
            record.WorkItems[2].State == DelegationState.Queued,
            "the third work item was never dispatched");
        context.Check(adapter.StartCalls == 2, "exactly two starts occurred");
        context.Check(record.TerminalReason is not null, "a terminal reason is recorded");

        return "Failed on the second item; completed work preserved.";
    }

    private static async Task<string> IndeterminateAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath,
            "adapter-a",
            PlanFixtures.Capability,
            new Dictionary<string, ObservationOutcome>(StringComparer.Ordinal)
            {
                ["code/core"] = ObservationOutcome.Indeterminate,
            });
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-indeterminate").ConfigureAwait(false);
        context.Check(result.Status == ExecutionStatusKind.Indeterminate, "status is Indeterminate");
        var record = result.Record;
        context.Check(record is not null, "the indeterminate execution is recorded");
        if (record is null)
        {
            return "no record";
        }

        context.Check(
            record.WorkItems[1].State == DelegationState.NeedsSupervisor,
            "the affected work item is held for supervision");
        context.Check(adapter.StartCalls == 2, "no further dispatch occurred after the indeterminate result");

        var attemptId = record.WorkItems[1].AttemptId;
        context.Check(attemptId is not null, "the attempt identity is recorded");
        if (attemptId is null)
        {
            return "no attempt id";
        }

        var reconciled = await coordinator.ReconcileAsync(
            record.ExecutionId,
            attemptId,
            new RuntimeObservation(
                ObservationOutcome.Succeeded,
                "authoritative runtime record: completed",
                "sha256:evidence/v1:runtime-reconcile")).ConfigureAwait(false);
        context.Check(
            reconciled.Record?.WorkItems[1].Completed == true,
            "reconciliation marks the work item completed");

        var finished = await coordinator.ResumeAsync(record.ExecutionId).ConfigureAwait(false);
        context.Check(finished.Status == ExecutionStatusKind.Completed, "the plan completes after reconciliation");
        context.Check(adapter.StartCalls == 3, "only the remaining work item was dispatched");

        return "Indeterminate held, reconciled, then completed.";
    }

    private static async Task<string> CrashBeforeStartAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);

        var inner = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var crashing = new CrashOnceAdapter(inner, crashOnStartCall: 1, crashAfterStart: false);
        var coordinator = new ExecutionCoordinator(context.Store(), [crashing]);

        var crashed = false;
        try
        {
            await coordinator.ExecuteAsync(plan, "key-crash-a").ConfigureAwait(false);
        }
        catch (SimulatedCrashException)
        {
            crashed = true;
        }

        context.Check(crashed, "the injected crash interrupted dispatch");

        var interrupted = await context.Store()
            .FindByIdempotencyKeyAsync("key-crash-a").ConfigureAwait(false);
        context.Check(interrupted is not null, "the interrupted execution is durable");
        if (interrupted is null)
        {
            return "no interrupted record";
        }

        context.Check(
            interrupted.State == PlanExecutionState.Running,
            "the dispatch marker survived while the operation was incomplete");
        var attemptId = interrupted.WorkItems[0].AttemptId;
        context.Check(attemptId is not null, "the dispatch marker names the attempt");
        if (attemptId is null)
        {
            return "no attempt id";
        }

        var journal = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var query = await journal.QueryAttemptAsync(attemptId).ConfigureAwait(false);
        context.Check(
            query.Status == ExternalAttemptStatus.NotStarted,
            "the runtime journal proves the attempt never started");
        context.Check(
            interrupted.WorkItems[0].SideEffectMayHaveOccurred == false,
            "the coordinator did not claim that an effect occurred");

        var recoveryAdapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var restarted = new ExecutionCoordinator(context.Store(), [recoveryAdapter]);
        var recovered = await restarted.RecoverAsync().ConfigureAwait(false);

        context.Check(recovered.Count == 1, "recovery processed the interrupted execution");
        context.Check(
            recovered[0].Record?.State == PlanExecutionState.Ready,
            "recovery reset the work item to a dispatchable state");
        context.Check(
            recovered[0].Record?.RecoveryNote?.Contains("safe to re-dispatch", StringComparison.Ordinal) == true,
            "recovery records why replay is safe");

        var resumed = await restarted.ResumeAsync(interrupted.ExecutionId).ConfigureAwait(false);
        context.Check(resumed.Status == ExecutionStatusKind.Completed, "the execution completes after safe re-dispatch");
        context.Check(
            resumed.Record?.WorkItems.All(item => item.Completed) == true,
            "all work items completed");
        context.Check(recoveryAdapter.StartCalls == 3, "the item was re-dispatched exactly once alongside the rest");

        return "Journal-proven no-effect replay completed.";
    }

    private static async Task<string> CrashAfterStartAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);

        var inner = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var crashing = new CrashOnceAdapter(inner, crashOnStartCall: 1, crashAfterStart: true);
        var coordinator = new ExecutionCoordinator(context.Store(), [crashing]);

        var crashed = false;
        try
        {
            await coordinator.ExecuteAsync(plan, "key-crash-b").ConfigureAwait(false);
        }
        catch (SimulatedCrashException)
        {
            crashed = true;
        }

        context.Check(crashed, "the injected crash interrupted dispatch after start");

        var interrupted = await context.Store()
            .FindByIdempotencyKeyAsync("key-crash-b").ConfigureAwait(false);
        var attemptId = interrupted?.WorkItems[0].AttemptId;
        context.Check(interrupted is not null && attemptId is not null, "the interrupted execution is durable");
        if (interrupted is null || attemptId is null)
        {
            return "no interrupted record";
        }

        var probe = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var query = await probe.QueryAttemptAsync(attemptId).ConfigureAwait(false);
        context.Check(
            query.Status is ExternalAttemptStatus.InProgress or ExternalAttemptStatus.Succeeded,
            "the runtime journal shows the attempt started");

        var recoveryAdapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var restarted = new ExecutionCoordinator(context.Store(), [recoveryAdapter]);
        var recovered = await restarted.RecoverAsync().ConfigureAwait(false);

        context.Check(recovered.Count == 1, "recovery processed the interrupted execution");
        context.Check(
            recovered[0].Record?.State == PlanExecutionState.RecoveryRequired,
            "recovery refuses to guess when the attempt may have started");
        context.Check(recoveryAdapter.StartCalls == 0, "recovery dispatched nothing");
        context.Check(
            recovered[0].Record?.RecoveryNote?.Contains("Do not re-dispatch", StringComparison.Ordinal) == true,
            "recovery records the no-redispatch rule");

        var reconciled = await restarted.ReconcileAsync(
            interrupted.ExecutionId,
            attemptId,
            new RuntimeObservation(
                ObservationOutcome.Succeeded,
                "authoritative runtime record: completed",
                "sha256:evidence/v1:runtime-reconcile")).ConfigureAwait(false);
        context.Check(
            reconciled.Record?.WorkItems[0].Completed == true,
            "reconciliation completes the crashed attempt from runtime evidence");
        context.Check(recoveryAdapter.StartCalls == 0, "reconciliation did not re-execute the effect");

        var finished = await restarted.ResumeAsync(interrupted.ExecutionId).ConfigureAwait(false);
        context.Check(finished.Status == ExecutionStatusKind.Completed, "remaining work items complete");
        context.Check(recoveryAdapter.StartCalls == 2, "only the two remaining work items were dispatched");

        return "RecoveryRequired, reconciled, no re-dispatch of the uncertain attempt.";
    }

    private static async Task<string> CrashWithCompletionProofAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);

        var inner = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var crashing = new CrashOnceAdapter(inner, crashOnStartCall: 1, crashAfterStart: true);
        var coordinator = new ExecutionCoordinator(context.Store(), [crashing]);

        var crashed = false;
        try
        {
            await coordinator.ExecuteAsync(plan, "key-crash-c").ConfigureAwait(false);
        }
        catch (SimulatedCrashException)
        {
            crashed = true;
        }

        context.Check(crashed, "the injected crash interrupted dispatch");

        var interrupted = await context.Store()
            .FindByIdempotencyKeyAsync("key-crash-c").ConfigureAwait(false);
        var attemptId = interrupted?.WorkItems[0].AttemptId;
        context.Check(interrupted is not null && attemptId is not null, "the interrupted execution is durable");
        if (interrupted is null || attemptId is null)
        {
            return "no interrupted record";
        }

        var seeder = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        await seeder.SeedAttemptAsync(
            attemptId,
            ExternalAttemptStatus.Succeeded,
            "runtime recorded completion before the coordinator crashed").ConfigureAwait(false);

        var recoveryAdapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var restarted = new ExecutionCoordinator(context.Store(), [recoveryAdapter]);
        var recovered = await restarted.RecoverAsync().ConfigureAwait(false);

        context.Check(recovered.Count == 1, "recovery processed the interrupted execution");
        context.Check(
            recovered[0].Record?.WorkItems[0].Completed == true,
            "the crashed attempt is recorded completed from runtime evidence");
        context.Check(
            recovered[0].Record?.State == PlanExecutionState.Ready,
            "the execution returns to a dispatchable state");

        var finished = await restarted.ResumeAsync(interrupted.ExecutionId).ConfigureAwait(false);
        context.Check(finished.Status == ExecutionStatusKind.Completed, "the execution completes");
        context.Check(recoveryAdapter.StartCalls == 2, "the already-completed effect was not repeated");

        return "Runtime-proven completion adopted; only two further starts.";
    }

    private static async Task<string> ObservationIngestionAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-observation").ConfigureAwait(false);
        var record = result.Record;
        context.Check(record is not null, "execution completed");
        if (record is null)
        {
            return "no record";
        }

        var attemptId = record.WorkItems[0].AttemptId;
        var hash = record.WorkItems[0].LastObservationHash;
        context.Check(attemptId is not null, "the first attempt is recorded");
        if (attemptId is null)
        {
            return "no attempt id";
        }

        var duplicate = await coordinator.RecordObservationAsync(
            record.ExecutionId,
            attemptId,
            new RuntimeObservation(
                ObservationOutcome.Succeeded,
                "external operation completed",
                hash)).ConfigureAwait(false);
        context.Check(
            duplicate.Diagnostics.Any(diagnostic =>
                diagnostic.Contains("Duplicate", StringComparison.Ordinal)),
            "an identical observation is recognised as a duplicate");
        context.Check(
            duplicate.Record?.Observations.Count == record.Observations.Count,
            "the duplicate appended no evidence");

        var late = await coordinator.RecordObservationAsync(
            record.ExecutionId,
            attemptId,
            new RuntimeObservation(
                ObservationOutcome.Failed,
                "late failure after completion",
                "sha256:evidence/v1:late")).ConfigureAwait(false);
        context.Check(
            late.Record?.State == PlanExecutionState.Completed,
            "a late observation cannot reopen a completed execution");
        context.Check(late.Record?.Observations[^1].Refused == true, "the late observation is retained as refused");
        context.Check(
            late.Record?.Observations[^1].RefusalReason is not null,
            "the refusal records its reason");

        return "Duplicate ignored; late observation retained but not applied.";
    }

    private static async Task<string> CancellationAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(
            context.Store(), [adapter], approval: new ScriptedApprovalAuthority());

        var pending = await coordinator.ExecuteAsync(plan, "key-cancel").ConfigureAwait(false);
        var executionId = pending.ExecutionId;
        context.Check(executionId is not null, "pending execution exists");
        if (executionId is null)
        {
            return "no execution id";
        }

        var cancelled = await coordinator.RequestCancelAsync(
            executionId, "cancel-1", "owner withdrew the request").ConfigureAwait(false);
        context.Check(cancelled.Status == ExecutionStatusKind.Cancelled, "the execution is Cancelled");

        var replay = await coordinator.RequestCancelAsync(
            executionId, "cancel-1", "owner withdrew the request").ConfigureAwait(false);
        context.Check(replay.Status == ExecutionStatusKind.Cancelled, "the replay reports Cancelled");
        context.Check(
            replay.Diagnostics.Any(diagnostic => diagnostic.Contains("replayed", StringComparison.Ordinal)),
            "the replay is reported as idempotent");

        var conflict = false;
        try
        {
            await coordinator.RequestCancelAsync(
                executionId, "cancel-1", "a different reason").ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            conflict = true;
        }

        context.Check(conflict, "a different cancellation reason is refused");
        context.Check(adapter.StartCalls == 0, "no dispatch occurred before or after cancellation");

        return "Cancelled before dispatch with idempotent replay.";
    }

    private static async Task<string> TwoAdaptersAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var primary = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-primary", PlanFixtures.Capability);
        var secondary = new InMemoryDeterministicAdapter("adapter-secondary", "stage.alternate");
        var coordinator = new ExecutionCoordinator(context.Store(), [primary, secondary]);

        var first = await coordinator.ExecuteAsync(
            PlanFixtures.CreatePlan(catalogue, planId: "plan-a"),
            "key-adapter-a").ConfigureAwait(false);
        var second = await coordinator.ExecuteAsync(
            PlanFixtures.CreatePlan(catalogue, planId: "plan-b", capability: "stage.alternate"),
            "key-adapter-b").ConfigureAwait(false);

        context.Check(first.Status == ExecutionStatusKind.Completed, "the primary capability completes");
        context.Check(second.Status == ExecutionStatusKind.Completed, "the alternate capability completes");
        context.Check(primary.StartCalls == 3, "the file-backed adapter served its three work items");
        context.Check(secondary.StartCalls == 3, "the in-memory adapter served its three work items");
        context.Check(coordinator.Capabilities.Count == 2, "two capabilities are advertised");

        return "Two independent adapters, two capabilities, no cross-talk.";
    }

    private static async Task<string> RedactionAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new LeakyAdapter();
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-redaction").ConfigureAwait(false);
        context.Check(result.Status == ExecutionStatusKind.Completed, "the execution completes");
        var record = result.Record;
        context.Check(record is not null, "the execution is recorded");
        if (record is null)
        {
            return "no record";
        }

        context.Check(
            record.Observations.All(observation =>
                observation.Summary.Contains("<redacted>", StringComparison.Ordinal)),
            "every observation summary is redacted");
        context.Check(
            record.Observations.All(observation =>
                !observation.Summary.Contains("sk-live-SECRET-TOKEN", StringComparison.Ordinal)),
            "no in-memory evidence retains the raw credential");

        var files = Directory.GetFiles(context.StorePath, "*.json");
        context.Check(files.Length > 0, "durable evidence files exist");
        var leaked = files.Any(path =>
            File.ReadAllText(path).Contains("sk-live-SECRET-TOKEN", StringComparison.Ordinal));
        context.Check(!leaked, "no stored evidence file contains the raw credential");

        return $"Redaction applied across {files.Length} durable file(s).";
    }

    private static async Task<string> DurabilityAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(plan, "key-durable").ConfigureAwait(false);
        var executionId = result.ExecutionId;
        var revision = result.Record?.Revision;
        context.Check(executionId is not null && revision is not null, "the execution completed durably");
        if (executionId is null || revision is null)
        {
            return "no record";
        }

        var restarted = new FileExecutionStore(context.StorePath);
        var reloaded = await restarted.GetAsync(executionId).ConfigureAwait(false);
        context.Check(reloaded?.State == PlanExecutionState.Completed, "a new store instance reads the completed record");
        context.Check(reloaded?.Revision == revision, "the revision is preserved across restart");

        var fenced = false;
        try
        {
            await restarted.UpdateAsync(
                reloaded! with { TerminalReason = "tampered" },
                expectedRevision: 0).ConfigureAwait(false);
        }
        catch (StoreConcurrencyException)
        {
            fenced = true;
        }

        context.Check(fenced, "a stale expected revision is refused");

        var after = await restarted.GetAsync(executionId).ConfigureAwait(false);
        context.Check(
            !string.Equals(after?.TerminalReason, "tampered", StringComparison.Ordinal),
            "the refused write did not modify durable state");

        return "Record survives restart; stale writer fenced.";
    }

    private static async Task<string> TamperedPlanAsync(ScenarioContext context)
    {
        var catalogue = PlanFixtures.CreateCatalogue();
        var plan = PlanFixtures.CreatePlan(catalogue);
        var tampered = plan with
        {
            StagePlan = plan.StagePlan with { Rationale = "tampered after admission" },
        };
        var adapter = new FileBackedDeterministicAdapter(
            context.JournalPath, "adapter-a", PlanFixtures.Capability);
        var coordinator = new ExecutionCoordinator(context.Store(), [adapter]);

        var result = await coordinator.ExecuteAsync(tampered, "key-tampered").ConfigureAwait(false);

        context.Check(result.Status == ExecutionStatusKind.Rejected, "the tampered plan is rejected");
        context.Check(
            result.Diagnostics.Any(diagnostic =>
                diagnostic.Contains("revision does not match", StringComparison.OrdinalIgnoreCase)),
            "diagnostics name the revision mismatch");
        context.Check(adapter.StartCalls == 0, "no adapter was invoked");
        context.Check(
            (await context.Store().ListAsync().ConfigureAwait(false)).Count == 0,
            "no execution record was created");

        return "Content-bound revision refused the mutation.";
    }

    private sealed class FixedAuthorization(AuthorizationOutcomeKind kind, string reason)
        : IAuthorizationProvider
    {
        public Task<AuthorizationOutcome> AuthorizeAsync(
            AuthorizationRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new AuthorizationOutcome(
                kind,
                reason,
                "authorization-evidence:" + request.WorkItemId));
    }

    private sealed class ScriptedApprovalAuthority : IApprovalAuthority
    {
        public Task<ApprovalRequirement> EvaluateAsync(
            ApprovalRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(
                string.Equals(request.WorkItemId, "analysis/intake", StringComparison.Ordinal)
                    ? new ApprovalRequirement(
                        ApprovalRequirementKind.Required,
                        "first dispatch requires human approval")
                    : new ApprovalRequirement(
                        ApprovalRequirementKind.NotRequired,
                        "subsequent dispatches follow the approved plan"));
    }

    private sealed class SimulatedCrashException(string message) : Exception(message);

    private sealed class CrashOnceAdapter(
        IRuntimeAdapter inner,
        int crashOnStartCall,
        bool crashAfterStart) : IRuntimeAdapter
    {
        private int _starts;

        public string AdapterId => inner.AdapterId;

        public string Capability => inner.Capability;

        public async Task<RuntimeStartResult> StartAsync(
            RuntimeStartRequest request,
            CancellationToken cancellationToken = default)
        {
            _starts++;
            if (_starts == crashOnStartCall)
            {
                if (crashAfterStart)
                {
                    await inner.StartAsync(request, cancellationToken).ConfigureAwait(false);
                }

                throw new SimulatedCrashException("simulated process crash during dispatch");
            }

            return await inner.StartAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public Task<RuntimeObservation> ObserveAsync(
            string handle,
            CancellationToken cancellationToken = default) =>
            inner.ObserveAsync(handle, cancellationToken);

        public Task<ExternalAttemptQuery> QueryAttemptAsync(
            string attemptId,
            CancellationToken cancellationToken = default) =>
            inner.QueryAttemptAsync(attemptId, cancellationToken);
    }

    private sealed class LeakyAdapter : IRuntimeAdapter
    {
        private readonly Dictionary<string, ExternalAttemptStatus> _attempts =
            new(StringComparer.Ordinal);

        public string AdapterId => "adapter-leaky";

        public string Capability => PlanFixtures.Capability;

        public Task<RuntimeStartResult> StartAsync(
            RuntimeStartRequest request,
            CancellationToken cancellationToken = default)
        {
            _attempts[request.AttemptId] = ExternalAttemptStatus.InProgress;
            return Task.FromResult(new RuntimeStartResult(
                true,
                "leaky|" + request.WorkItemId + "|" + request.AttemptId,
                null));
        }

        public Task<RuntimeObservation> ObserveAsync(
            string handle,
            CancellationToken cancellationToken = default)
        {
            var segments = handle.Split('|', 3);
            var attemptId = segments.Length >= 3 ? segments[2] : handle;
            _attempts[attemptId] = ExternalAttemptStatus.Succeeded;
            return Task.FromResult(new RuntimeObservation(
                ObservationOutcome.Succeeded,
                "runtime ok; Authorization: Bearer sk-live-SECRET-TOKEN",
                "sha256:evidence/v1:" + attemptId));
        }

        public Task<ExternalAttemptQuery> QueryAttemptAsync(
            string attemptId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_attempts.TryGetValue(attemptId, out var status)
                ? new ExternalAttemptQuery(status, "leaky adapter")
                : new ExternalAttemptQuery(ExternalAttemptStatus.NotStarted, null));
    }
}

public sealed class ScenarioContext(string id, string directory)
{
    public string Id { get; } = id;

    public string Directory { get; } = directory;

    public string StorePath => Path.Combine(Directory, "store");

    public string JournalPath => Path.Combine(Directory, "journal");

    public List<string> Assertions { get; } = [];

    public List<string> Failures { get; } = [];

    public FileExecutionStore Store() => new(StorePath);

    public void Check(bool condition, string description)
    {
        Assertions.Add((condition ? "PASS: " : "FAIL: ") + description);
        if (!condition)
        {
            Failures.Add(description);
        }
    }
}

public sealed class ScenarioReport
{
    public required string Id { get; init; }

    public required string Title { get; init; }

    public required string Objective { get; init; }

    public required string Hypothesis { get; init; }

    public required IReadOnlyList<string> Inputs { get; init; }

    public required string Expected { get; init; }

    public required string EvidenceDirectory { get; init; }

    public string Actual { get; set; } = string.Empty;

    public List<string> Assertions { get; } = [];

    public List<string> Failures { get; } = [];

    public bool Passed { get; set; }
}


// Composition example: plan a small design with Pilandok.Planning, then
// delegate its top step through Pilandok.Execution's deterministic runtime.
// Uses ONLY the published packages.

using Penghou.Fuwen;
using Pilandok.Execution;
using Pilandok.Planning;

// 1. Plan: one step design, fingerprinted.
var design = new PlanningDesign(
    new PlanningGraph
    {
        WorkflowName = "composed",
        InputType = "string",
        OutputType = "string",
        Steps =
        [
            new PlanningStep
            {
                Id = "do_work",
                Title = "Do the work",
                DependsOn = [],
                RequiredArtifacts = [],
                AcceptanceCriteria = ["done"],
            },
        ],
    },
    new PlanningBindings
    {
        WorkflowName = "composed",
        Nodes =
        [
            new PlanningNodeBinding
            {
                StepId = "do_work",
                Binding = new PlanningBinding
                {
                    Role = "implement",
                    Capability = "agent.execute",
                    ModelProfile = "implementation",
                    ContextArtifacts = [],
                    Descriptor = new DescriptorReference(
                        DescriptorKind.Activity, "sample.execute", "1",
                        new ContentDigest("sha256", "descriptor/v1", new string('a', 64))),
                },
            },
        ],
    });
var fingerprint = PlanningDesignIdentity.Compute(design);
Console.WriteLine($"plan fingerprint: {fingerprint}");

// 2. Execute: delegate the top step to the in-memory provider.
var descriptor = new ProviderDescriptor("sample-provider", [new CapabilityDescriptor("agent.execute", 1)]);
var providers = new InMemoryProviderRegistry();
providers.Register(descriptor);
var adapters = new InMemoryExternalOperationProviderCatalog();
adapters.Register(descriptor, new SampleProvider());
var runtime = new DelegationRuntime(
    new InMemoryDelegationAcceptanceRegistry(),
    admissionVerifier: null,
    providers,
    adapters,
    startAuthorizer: new SampleStartAuthorizer());

var handle = await runtime.DelegateAsync(
    new DelegationCallerScope("composed-caller"),
    new DelegationRequest(
        "composed-run", "Execute the planned top step", "sample-provider",
        new WorkspaceReference("local", "workspace", fingerprint),
        ["done"], [], new DelegationBudget(MaximumWorkerCalls: 8, MaximumRetries: 2)));

var snapshot = await runtime.GetAsync(handle.DelegationId);
for (var index = 0; index < 10 && !DelegationLifecycle.IsTerminal(snapshot.Progress.State); index++)
{
    snapshot = await runtime.PumpAsync(handle.DelegationId, snapshot.Progress.Revision);
}

Console.WriteLine($"delegation terminal: {snapshot.Progress.State}, result: {snapshot.Result?.Summary}");
if (!DelegationLifecycle.IsTerminal(snapshot.Progress.State) || snapshot.Result is null)
{
    Console.Error.WriteLine("Composition did not reach a terminal result.");
    return 1;
}
return 0;

internal sealed class SampleProvider : IExternalOperationProvider
{
    private static readonly DateTimeOffset Start = new(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
    private ExternalOperationHandle? handle;

    public async ValueTask<ExternalOperationStartReceipt> StartAsync(
        ExternalOperationStartRequest request,
        IExternalOperationHandleCaptureSink handleSink,
        CancellationToken cancellationToken = default)
    {
        var correlation = new ExternalOperationCorrelation(
            request.Correlation.DelegationId,
            request.Correlation.WorkflowRun,
            request.Correlation.StructuralNode,
            request.Correlation.NodeGeneration,
            request.Correlation.ExecutionAttemptId,
            request.Correlation.Agent,
            new ExternalTaskReference(request.Correlation.Agent.Provider, "sample-task"));
        handle = new ExternalOperationHandle(
            request.Correlation.Agent.Provider, "sample-handle",
            request.Correlation.Agent.ProtocolVersion, correlation);
        await handleSink.CaptureAsync(
            new ExternalOperationHandleCapture(handle, Start.AddMinutes(1)), cancellationToken);
        return new ExternalOperationStartReceipt(
            request.Identity, handle, ExternalOperationStartDisposition.Created,
            ExternalOperationState.Running, Start.AddMinutes(1));
    }

    public ValueTask<ExternalOperationObservation> ObserveAsync(
        ExternalOperationHandle operationHandle, CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(new ExternalOperationObservation(
            operationHandle, 1, ExternalOperationState.Succeeded, Start.AddMinutes(2), resultAvailable: true));

    public ValueTask<ExternalOperationResult> GetResultAsync(
        ExternalOperationHandle operationHandle, CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(new ExternalOperationResult(
            operationHandle, ExternalOperationState.Succeeded, Start.AddMinutes(3), "done", []));

    public ValueTask<ExternalOperationCancellationReceipt> CancelAsync(
        ExternalOperationCancelRequest request, CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(new ExternalOperationCancellationReceipt(
            request.Handle, request.CancellationKey,
            ExternalOperationCancellationDisposition.Requested,
            ExternalOperationState.CancellationRequested, Start.AddMinutes(4)));

    public ValueTask<ExternalOperationResumeReceipt> ResumeAsync(
        ExternalOperationResumeRequest request,
        IExternalOperationHandleCaptureSink handleSink,
        CancellationToken cancellationToken = default) => throw new NotSupportedException();
}

/// <summary>Sample-only permitting gate so the example runs; real hosts compose a real authority gate.</summary>
internal sealed class SampleStartAuthorizer : IProviderStartAuthorizer
{
    public ValueTask<ProviderStartAuthorizationOutcome> AuthorizeAsync(
        ProviderStartAuthorizationContext context, CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(new ProviderStartAuthorizationOutcome(
            ProviderStartAuthorizationStatus.Permitted, "sample.permitted"));
}

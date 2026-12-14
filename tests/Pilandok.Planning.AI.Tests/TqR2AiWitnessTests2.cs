#pragma warning disable xUnit1030
using System.Reflection;
using FluentAssertions;
using Penghou.Baize;
using Penghou.Fuwen;
using Penghou.Fuwen.Compiler;
using Pilandok.Planning.AI;

namespace Pilandok.Planning.AI.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning.AI) batch 2: exact-output
/// witnesses for <see cref="CatalogueSummaryBuilder"/> (descriptor lines,
/// signature rendering, every <see cref="FuwenType"/> description), the
/// <see cref="PlanningDecisionPromptBuilder"/> validation contract and the
/// rendered decision-pack template model (trim, yes/no, "(none)", joined
/// lists, conditional tokens and previous-failure), plus the
/// <see cref="FilePromptLoader"/> and <see cref="EmbeddedPromptLoader"/>
/// path-safety contracts.
/// </summary>
public sealed class TqR2AiWitnessTests2 : IDisposable
{
    private readonly string _promptRoot = Path.Combine(
        Path.GetTempPath(), "tqr-prompts", Guid.NewGuid().ToString("N"));

    // ------------------------------------------------------ catalogue summary

    private static ContentDigest Dg(char c) => new("sha256", "descriptor/v1", new string(c, 64));
    private static DescriptorReference Ref(string name, string version, char digest) =>
        new(DescriptorKind.Activity, name, version, Dg(digest));

    private static TrustedCatalogueDescriptor Descriptor(
        string name = "guihua.execute", string version = "1", char digest = 'a',
        CallableContract? contract = null) =>
        new(Ref(name, version, digest), callableContract: contract);

    private static CallableContract Contract(params CallableParameter[] parameters) =>
        new(new CallableSignature(parameters, new PrimitiveType(FuwenPrimitiveKind.String)),
            CallableEffect.Read, CallableIdempotency.Idempotent, CallableRetrySafety.Safe);

    [Fact]
    public void TQR_AI20_Render_rejects_null_descriptors()
    {
        ((Action)(() => CatalogueSummaryBuilder.Render(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("descriptors");
    }

    [Fact]
    public void TQR_AI21_Render_emits_exact_descriptor_lines()
    {
        var nl = Environment.NewLine;
        var withContract = Descriptor(contract: Contract(
            new CallableParameter("task", new PrimitiveType(FuwenPrimitiveKind.String)),
            new CallableParameter("retries", new PrimitiveType(FuwenPrimitiveKind.Integer))));
        var without = Descriptor("guyabano.fetch", "2", 'b');

        CatalogueSummaryBuilder.Render([withContract, without]).Should().Be(
            "Activity guihua.execute@1#" + new string('a', 64) +
            " (retries: integer, task: string) -> string" + nl +
            "Activity guyabano.fetch@2#" + new string('b', 64) + nl);
    }

    [Theory]
    [InlineData(FuwenPrimitiveKind.String, "string")]
    [InlineData(FuwenPrimitiveKind.Integer, "integer")]
    [InlineData(FuwenPrimitiveKind.Number, "number")]
    [InlineData(FuwenPrimitiveKind.Boolean, "boolean")]
    [InlineData(FuwenPrimitiveKind.Duration, "duration")]
    public void TQR_AI22_Primitive_kinds_render_exact_names(FuwenPrimitiveKind kind, string expected)
    {
        var line = CatalogueSummaryBuilder.Render([Descriptor(contract: Contract(
            new CallableParameter("p", new PrimitiveType(kind))))]);
        line.Should().Contain($"p: {expected})");
    }

    [Fact]
    public void TQR_AI23_Composite_type_descriptions_are_exact()
    {
        var str = new PrimitiveType(FuwenPrimitiveKind.String);
        var schema = new NamedTypeReference(
            new DescriptorReference(DescriptorKind.Schema, "schemas.order", "3", Dg('c')));
        var contract = Contract(
            new CallableParameter("opt", new OptionalType(str)),
            new CallableParameter("list", new ListType(str, 5)),
            new CallableParameter("named", schema),
            new CallableParameter("art", new ArtifactType(
                new DescriptorReference(DescriptorKind.Artifact, "artifacts.file", "1", Dg('d')))));

        var line = CatalogueSummaryBuilder.Render([Descriptor(contract: contract)]);

        line.Should().Contain(
            "art: artifact, list: list<string>[5], named: schemas.order, opt: string?) -> string");
    }

    // ------------------------------------------------------ decision prompt builder

    private static PlanningDecisionPromptContext Ctx(
        string goal = "Ship it", string plan = "plan", string fingerprint = "fp",
        string version = "v1", bool complete = false, string evidence = "evidence",
        string[]? fresh = null, string[]? pins = null,
        int iterations = 3, int mutations = 2, int structural = 1, int modelCalls = 7,
        int? tokens = null, string? previousFailure = null) =>
        new(goal, plan, fingerprint, version, complete, evidence,
            fresh ?? [], pins ?? [], iterations, mutations, structural, modelCalls,
            tokens, MaxTokens: 2000, PreviousFailure: previousFailure);

    private static PlanningDecisionPromptBuilder NewBuilder() =>
        new(new ScribanPromptTemplateEngine(new EmbeddedPromptLoader()));

    private static string TextOf(LlmRequest request) => string.Concat(request.Messages
        .SelectMany(m => m.Parts)
        .OfType<LlmTextContent>()
        .Select(p => p.Text));

    [Theory]
    [InlineData("goal")]
    [InlineData("plan")]
    [InlineData("fingerprint")]
    [InlineData("version")]
    [InlineData("evidence")]
    public async Task TQR_AI24_Decision_context_guards_carry_exact_parameter_names(string which)
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = NewBuilder();
        var context = which switch
        {
            "goal" => Ctx(goal: " "),
            "plan" => Ctx(plan: ""),
            "fingerprint" => Ctx(fingerprint: "\t"),
            "version" => Ctx(version: " "),
            _ => Ctx(evidence: ""),
        };
        var expected = which switch
        {
            "goal" => "context.Goal",
            "plan" => "context.ExecutionPlan",
            "fingerprint" => "context.DesignFingerprint",
            "version" => "context.WorkflowVersion",
            _ => "context.EvidenceSummary",
        };
        var act = () => builder.BuildAsync(context, ct);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be(expected);
    }

    [Fact]
    public async Task TQR_AI25_Null_fresh_artifacts_and_negative_budgets_are_rejected()
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = NewBuilder();
        var nullFresh = Ctx() with { FreshArtifacts = null! };
        (await ((Func<Task>)(() => builder.BuildAsync(nullFresh, ct)))
            .Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("context.FreshArtifacts");

        foreach (var bad in new[] { -1 })
        {
            var negative = Ctx(iterations: bad, mutations: bad, structural: bad, modelCalls: bad);
            var act = () => builder.BuildAsync(negative, ct);
            var exception = (await act.Should().ThrowAsync<ArgumentException>()).Which;
            exception.Message.Should().Be("Remaining budgets must not be negative. (Parameter 'context')");
            exception.ParamName.Should().Be("context");
        }
    }

    [Fact]
    public async Task TQR_AI26_Rendered_pack_carries_the_exact_template_model()
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = NewBuilder();
        var context = Ctx(
            goal: "  Ship it  ", complete: true, evidence: " all green ",
            fresh: ["contracts/a@2", "code/b@1"], pins: ["code/b@1 supersedes code/b@0"],
            tokens: 12345, previousFailure: "stale basis");

        var request = await builder.BuildAsync(context, ct);
        var text = TextOf(request);

        text.Should().Contain("Ship it", "the goal is trimmed");
        text.Should().NotContain("  Ship it  ");
        text.Should().Contain("Complete: yes");
        text.Should().Contain("all green");
        text.Should().Contain("contracts/a@2, code/b@1", "fresh artifacts join with ', '");
        text.Should().Contain("code/b@1 supersedes code/b@0", "pins join with '; '");
        text.Should().Contain("tokens: 12345");
        text.Should().Contain("Iterations: 3, mutations: 2, structural iterations: 1, model calls: 7");
    }

    [Fact]
    public async Task TQR_AI27_Empty_collections_render_none_and_omitted_optionals()
    {
        var ct = TestContext.Current.CancellationToken;
        var builder = NewBuilder();
        var request = await builder.BuildAsync(Ctx(complete: false), ct);
        var text = TextOf(request);

        text.Should().Contain("Complete: no");
        text.Should().Contain("(none)");
        text.Should().NotContain("tokens:");
        text.Should().NotContain("previous decision was rejected");
    }

    // ------------------------------------------------------ prompt loaders

    [Fact]
    public async Task TQR_AI28_FilePromptLoader_ctor_and_name_guards()
    {
        ((Action)(() => _ = new FilePromptLoader(" ")))
            .Should().Throw<ArgumentException>().Which.ParamName.Should().Be("promptRoot");
        var loader = new FilePromptLoader(_promptRoot);
        var ct = TestContext.Current.CancellationToken;
        var emptyName = (await ((Func<Task>)(() => loader.LoadAsync("", ct)))
            .Should().ThrowAsync<ArgumentException>()).Which;
        emptyName.Message.Should().Be("Prompt name cannot be empty. (Parameter 'promptName')");
        emptyName.ParamName.Should().Be("promptName");
    }

    [Fact]
    public async Task TQR_AI29_FilePromptLoader_rejects_rooted_and_escaping_names()
    {
        var loader = new FilePromptLoader(_promptRoot);
        var ct = TestContext.Current.CancellationToken;
        var rooted = Path.Combine(_promptRoot, "x.sbn");
        (await ((Func<Task>)(() => loader.LoadAsync(rooted, ct)))
            .Should().ThrowAsync<InvalidOperationException>())
            .WithMessage($"Prompt name must be relative: {rooted}");
        (await ((Func<Task>)(() => loader.LoadAsync("../escape.sbn", ct)))
            .Should().ThrowAsync<InvalidOperationException>())
            .WithMessage("Prompt path escapes prompt root: ../escape.sbn");
    }

    [Fact]
    public async Task TQR_AI30_FilePromptLoader_missing_file_and_happy_path()
    {
        var loader = new FilePromptLoader(_promptRoot);
        var ct = TestContext.Current.CancellationToken;
        var missing = Path.Combine(_promptRoot, "pack", "none.sbn");
        (await ((Func<Task>)(() => loader.LoadAsync("pack/none.sbn", ct)))
            .Should().ThrowAsync<FileNotFoundException>())
            .WithMessage($"Prompt file not found: {missing}");

        Directory.CreateDirectory(Path.Combine(_promptRoot, "pack"));
        await File.WriteAllTextAsync(Path.Combine(_promptRoot, "pack", "hello.sbn"), "hi there", ct);
        (await loader.LoadAsync("pack/hello.sbn", ct)).Should().Be("hi there");
    }

    [Fact]
    public async Task TQR_AI31_EmbeddedPromptLoader_rejects_unsafe_names_and_missing_resources()
    {
        var loader = new EmbeddedPromptLoader();
        var ct = TestContext.Current.CancellationToken;
        foreach (var name in new[] { "/abs.sbn", "a\\b.sbn", "a/../b.sbn" })
        {
            var bad = name;
            _ = await ((Func<Task>)(() => loader.LoadAsync(bad, ct)))
                .Should().ThrowAsync<InvalidOperationException>();
        }
        _ = await ((Func<Task>)(() => loader.LoadAsync("", ct)))
            .Should().ThrowAsync<ArgumentException>();
        _ = await ((Func<Task>)(() => loader.LoadAsync(" ", ct)))
            .Should().ThrowAsync<ArgumentException>();
        (await ((Func<Task>)(() => loader.LoadAsync("no/such-prompt.sbn", ct)))
            .Should().ThrowAsync<FileNotFoundException>())
            .WithMessage("Embedded prompt 'no/such-prompt.sbn' was not found.");

        var system = await loader.LoadAsync("planning-decision/system.sbn", ct);
        system.Should().Contain("planning loop iteration");
    }

    public void Dispose()
    {
        if (Directory.Exists(_promptRoot))
            Directory.Delete(_promptRoot, recursive: true);
    }
}

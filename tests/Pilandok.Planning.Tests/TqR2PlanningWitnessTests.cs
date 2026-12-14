using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Penghou.Fuwen;
using Pilandok.Planning;

namespace Pilandok.Planning.Tests;

/// <summary>
/// PILANDOK-TEST-QUALITY-REMEDIATION-01 (Planning) batch 1: golden-vector
/// witnesses for <see cref="CanonicalJsonContentHash"/> (ordinal property
/// ordering, array order, STJ string escaping, number normalization, envelope
/// input sorting) and <see cref="PlanningGraphSummary"/> (exact rendered
/// plan text, missing-binding failure, descriptor reference format), plus the
/// <see cref="WorkflowPatch.AffectedStepIds"/> union contract.
/// </summary>
public sealed class TqR2PlanningWitnessTests
{
    private static string HashOf(string canonicalJson) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalJson))).ToLowerInvariant();

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement.Clone();

    // ------------------------------------------------- canonical JSON vectors

    [Fact]
    public void TQR_PL01_Object_properties_are_ordered_ordinal()
    {
        // Ordinal puts 'B' (0x42) before 'a' (0x61); a case-insensitive or
        // descending comparer would produce a different canonical form.
        CanonicalJsonContentHash.Compute(Parse("{\"a\":2,\"B\":1,\"c\":{\"z\":true,\"y\":null}}"))
            .Should().Be(HashOf("{\"B\":1,\"a\":2,\"c\":{\"y\":null,\"z\":true}}"));
    }

    [Fact]
    public void TQR_PL02_Arrays_preserve_order_and_strings_use_stj_escaping()
    {
        CanonicalJsonContentHash.Compute(Parse("[\"b\",\"a\",\"x\\ny\",\"é\"]"))
            .Should().Be(HashOf("[\"b\",\"a\",\"x\\ny\",\"\\u00E9\"]"));
    }

    [Theory]
    [InlineData("42", "42")]
    [InlineData("-7", "-7")]
    [InlineData("1.50", "1.5")]
    [InlineData("1.5", "1.5")]
    [InlineData("1e3", "1000")]
    [InlineData("2.5E+2", "250")]
    [InlineData("0.0", "0")]
    [InlineData("-0.0", "0")]
    [InlineData("1e300", "1e300")]
    [InlineData("1.5e-7", "1.5E-07")]
    [InlineData("0.1", "0.1")]
    [InlineData("9007199254740993", "9007199254740993")]
    public void TQR_PL03_Numbers_are_normalized(string input, string canonical)
    {
        CanonicalJsonContentHash.Compute(Parse(input)).Should().Be(HashOf(canonical), $"input {input}");
    }

    [Fact]
    public void TQR_PL04_Non_finite_numbers_are_rejected()
    {
        var act = () => CanonicalJsonContentHash.Compute(Parse("1e400"));
        act.Should().Throw<JsonException>()
            .Which.Message.Should().Be("Canonical JSON does not support non-finite numbers.");
    }

    [Fact]
    public void TQR_PL05_Booleans_and_null_are_verbatim()
    {
        CanonicalJsonContentHash.Compute(Parse("[true,false,null]"))
            .Should().Be(HashOf("[true,false,null]"));
    }

    [Fact]
    public void TQR_PL06_Envelope_hash_sorts_input_artifact_ids_ordinal()
    {
        const string envelope = """
            {"reference":{"kind":"activity","schemaVersion":1},
             "status":"ok",
             "inputs":[{"artifactId":"b"},{"artifactId":"a"},{"artifactId":"B"}],
             "payload":{"x":1}}
            """;
        // Ordinal: "B" < "a" < "b". Canonical content keys: inputArtifactIds,
        // kind, payload, schemaVersion, status (ordinal).
        const string canonical =
            "{\"inputArtifactIds\":[\"B\",\"a\",\"b\"],\"kind\":\"activity\",\"payload\":{\"x\":1},\"schemaVersion\":1,\"status\":\"ok\"}";

        CanonicalJsonContentHash.ComputeEnvelopeContent(Parse(envelope))
            .Should().Be(HashOf(canonical));

        const string reordered = """
            {"reference":{"kind":"activity","schemaVersion":1},
             "status":"ok",
             "inputs":[{"artifactId":"a"},{"artifactId":"B"},{"artifactId":"b"}],
             "payload":{"x":1}}
            """;
        CanonicalJsonContentHash.ComputeEnvelopeContent(Parse(reordered))
            .Should().Be(CanonicalJsonContentHash.ComputeEnvelopeContent(Parse(envelope)),
                "input order must not affect the envelope hash");

        const string differentPayload = """
            {"reference":{"kind":"activity","schemaVersion":1},
             "status":"ok",
             "inputs":[{"artifactId":"b"},{"artifactId":"a"},{"artifactId":"B"}],
             "payload":{"x":2}}
            """;
        CanonicalJsonContentHash.ComputeEnvelopeContent(Parse(differentPayload))
            .Should().NotBe(CanonicalJsonContentHash.ComputeEnvelopeContent(Parse(envelope)));
    }

    [Fact]
    public void TQR_PL07_Canonical_version_is_v2()
    {
        CanonicalJsonContentHash.Version.Should().Be("v2");
        // The versioned hash is stable for a fixed canonical input.
        CanonicalJsonContentHash.Compute(Parse("{\"k\":[1,2,3]}"))
            .Should().Be(HashOf("{\"k\":[1,2,3]}"))
            .And.MatchRegex("^[0-9a-f]{64}$");
    }

    // ------------------------------------------------------ graph summary render

    private static string Digest(char c) => new string(c, 64);

    private static PlanningNodeBinding Binding(string stepId, string capability = "code.modify") => new()
    {
        StepId = stepId,
        Binding = new PlanningBinding
        {
            Role = "implement",
            Capability = capability,
            ModelProfile = "implementation",
            ContextArtifacts = [],
            Descriptor = new DescriptorReference(
                DescriptorKind.Activity, "guihua.execute", "1",
                new ContentDigest("sha256", "descriptor/v1", Digest('a'))),
        },
    };

    private static PlanningDesign Design() => new(
        new PlanningGraph
        {
            WorkflowName = "implementation",
            InputType = "string",
            OutputType = "string",
            Steps =
            [
                new PlanningStep
                {
                    Id = "implement_a", Title = "Implement todos",
                    DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [],
                },
                new PlanningStep
                {
                    Id = "implement_billing", Title = "Implement billing",
                    DependsOn = ["implement_a"], RequiredArtifacts = ["contracts/billing@2"], AcceptanceCriteria = [],
                },
            ],
        },
        new PlanningBindings
        {
            WorkflowName = "implementation",
            Nodes = [Binding("implement_a"), Binding("implement_billing", capability: "code.billing")],
        });

    [Fact]
    public void TQR_PL08_Render_produces_the_exact_plan_text()
    {
        var nl = Environment.NewLine;
        var expected =
            "Workflow: implementation(input: string) -> string" + nl + nl +
            "Steps:" + nl +
            "- implement_a [Activity \"guihua.execute@1#" + Digest('a') + "\" capability=code.modify profile=implementation role=implement]" + nl +
            "  title: Implement todos" + nl +
            "  depends on: (none)" + nl +
            "  requires artifacts: (none)" + nl +
            "- implement_billing [Activity \"guihua.execute@1#" + Digest('a') + "\" capability=code.billing profile=implementation role=implement]" + nl +
            "  title: Implement billing" + nl +
            "  depends on: implement_a" + nl +
            "  requires artifacts: contracts/billing@2" + nl;

        PlanningGraphSummary.Render(Design()).Should().Be(expected);
    }

    [Fact]
    public void TQR_PL09_Render_rejects_a_step_without_binding_with_the_exact_message()
    {
        var design = Design();
        var broken = design with
        {
            Bindings = design.Bindings with { Nodes = [Binding("implement_a")] },
        };
        var act = () => PlanningGraphSummary.Render(broken);
        act.Should().Throw<InvalidOperationException>()
            .Which.Message.Should().Be("Execution step 'implement_billing' has no binding.");
    }

    [Fact]
    public void TQR_PL10_Reference_is_the_exact_quoted_descriptor_form()
    {
        var descriptor = new DescriptorReference(
            DescriptorKind.Activity, "guihua.execute", "2",
            new ContentDigest("sha256", "descriptor/v1", Digest('b')));
        PlanningGraphSummary.Reference(descriptor).Should().Be($"guihua.execute@2#{Digest('b')}");
        ((Action)(() => PlanningGraphSummary.Reference(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("descriptor");
        ((Action)(() => PlanningGraphSummary.Render(null!)))
            .Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("design");
    }

    // ------------------------------------------------------ patch affected ids

    [Fact]
    public void TQR_PL11_AffectedStepIds_is_the_ordinal_union_of_all_patch_sections()
    {
        var patch = new WorkflowPatch
        {
            BaseDesignFingerprint = "x",
            DerivedFromArtifacts = [],
            Rationale = "r",
            AddSteps = [new PlanningStep { Id = "added", Title = "t", DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [] }],
            ReplaceSteps = [new PlanningStep { Id = "replaced", Title = "t", DependsOn = [], RequiredArtifacts = [], AcceptanceCriteria = [] }],
            RemoveStepIds = ["removed"],
            AddBindings = [Binding("bind-added")],
            ReplaceBindings = [Binding("bind-replaced")],
            DependencyEdits = [new StepDependencyEdit { StepId = "edited", DependsOn = [] }],
        };

        patch.AffectedStepIds().Should().BeEquivalentTo(
            ["added", "replaced", "removed", "bind-added", "bind-replaced", "edited"]);
        // Ordinal comparer: 'B' and 'a' are distinct, case-sensitively.
        patch.AffectedStepIds().Should().Contain("added").And.NotContain("ADDED");
    }
}
